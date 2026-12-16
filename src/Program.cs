using System;
using System.IO;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Collections.Generic;
using System.Windows.Forms;
using Agency;
/// <summary>Компонент MainForm информационной системы рекламного агентства.</summary>
public class MainForm : Form
{
    Session session;
    DataTable menu;
    MenuStrip strip = new MenuStrip();
    public MainForm(Session s)
    {
        session = s;
        Ui.Style(this);
        Text = "Рекламное агентство — " + s.Login;
        Size = new Size(1120, 700);
        MainMenuStrip = strip;
        menu = Db.Query("SELECT * FROM lr6_menu ORDER BY display_order,menu_item_id");
        foreach (DataRow row in menu.Select("parent_menu_item_id=0", "display_order"))
        {
            var item = Build(row);
            if (item != null)
                strip.Items.Add(item);
        }
        var exit = new ToolStripMenuItem("Выход из профиля");
        exit.Click += (a, b) => Close();
        strip.Items.Add(exit);
        Controls.Add(new Label { Text = "Рекламное агентство\n\nВыберите раздел меню.\nДоступные пункты и " +
                                        "действия определяются вашими разрешениями.",
                                 Dock = DockStyle.Fill, Padding = new Padding(30, 55, 0, 0),
                                 Font = new Font("DejaVu Sans", 14) });
        Controls.Add(
            new StatusStrip { Items = { new ToolStripStatusLabel("Пользователь: " + s.Login + "    База: " +
                                                                 Path.GetFileName(Db.PathName)) } });
        Controls.Add(strip);
        FormClosed += (a, b) => session.Active = false;
    }
    ToolStripMenuItem Build(DataRow row)
    {
        int id = Convert.ToInt32(row["menu_item_id"]);
        var item = new ToolStripMenuItem(row["menu_name"].ToString());
        if (row.IsNull("dll_name"))
        {
            foreach (var child in menu.Select("parent_menu_item_id=" + id, "display_order"))
            {
                var c = Build(child);
                if (c != null)
                    item.DropDownItems.Add(c);
            }
            return item.DropDownItems.Count == 0 ? null : item;
        }
        if (!session.Can(id, "r"))
            return null;
        item.Click += (a, b) =>
        {
            try
            {
                session.Require(id, "r");
                string name = row["dll_name"].ToString();
                if (!new[] { "Agency.References.dll", "Agency.Operations.dll", "Agency.Reports.dll",
                             "Agency.Settings.dll", "Agency.Help.dll" }
                         .Contains(name))
                    throw new Exception("Недопустимый модуль.");
                var asm = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name));
                var type = asm.GetType("Agency.Modules.Entries", true);
                var method =
                    type.GetMethod(row["function_name"].ToString(), BindingFlags.Public | BindingFlags.Static,
                                   null, new[] { typeof(Session) }, null);
                if (method == null)
                    throw new Exception("Функция модуля не найдена.");
                method.Invoke(null, new object[] { session });
            }
            catch (Exception e)
            {
                Ui.Error(e);
            }
        };
        return item;
    }
}
/// <summary>Компонент Program информационной системы рекламного агентства.</summary>
public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException += (a, b) => Ui.Error(b.Exception);
        try
        {
            Db.PathName = args.Length == 2 && args[0] == "--db"
                              ? Path.GetFullPath(args[1])
                              : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "agency.sqlite");
            if (!File.Exists(Db.PathName))
                throw new Exception("Не найден файл базы: " + Db.PathName);
            Db.Initialize();
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;
                    using (var main = new MainForm(login.Result)) main.ShowDialog();
                }
            }
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
}
