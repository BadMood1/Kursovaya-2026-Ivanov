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
                                 Dock = DockStyle.Fill, Padding = new Padding(30, 55, 0, 0) });
        Controls.Add(
            new StatusStrip { Items = { new ToolStripStatusLabel("Пользователь: " + s.Login + "    База: " +
                                                                 Path.GetFileName(Db.PathName)) } });
        Controls.Add(strip);
        if (PermissionService.CanManage(session))
        {
            var permissions = Ui.Button("Права пользователей", (a, b) =>
            {
                try
                {
                    PermissionService.Require(session);
                    OpenModule("Agency.Settings.dll", "OpenPermissions");
                }
                catch (Exception e) { Ui.Error(e); }
            });
            permissions.SetBounds(30, 200, 250, 42);
            Controls.Add(permissions);
            permissions.BringToFront();
        }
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
                OpenModule(row["dll_name"].ToString(), row["function_name"].ToString());
            }
            catch (Exception e)
            {
                Ui.Error(e);
            }
        };
        return item;
    }
    void OpenModule(string name, string function)
    {
        if (!new[] { "Agency.References.dll", "Agency.Operations.dll", "Agency.Reports.dll",
                     "Agency.Settings.dll", "Agency.Help.dll" }.Contains(name))
            throw new Exception("Недопустимый модуль.");
        Assembly module;
        try
        {
            // Resolve bundled modules in the application load context. LoadFrom treats downloaded DLLs as remote.
            module = Assembly.Load(new AssemblyName(Path.GetFileNameWithoutExtension(name)));
        }
        catch (Exception e)
        {
            if (!(e is FileNotFoundException || e is FileLoadException || e is BadImageFormatException))
                throw;
            throw new Exception("Не удалось загрузить модуль «" + name +
                                "». Распакуйте полный архив проекта в новую папку.", e);
        }
        var type = module.GetType("Agency.Modules.Entries");
        var method = type == null ? null : type.GetMethod(function, BindingFlags.Public | BindingFlags.Static,
                                                         null, new[] { typeof(Session) }, null);
        if (method == null)
            throw new Exception("Раздел не найден в модуле «" + name +
                                "». Распакуйте полный архив проекта в новую папку.");
        method.Invoke(null, new object[] { session });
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
