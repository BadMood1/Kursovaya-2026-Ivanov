using System;
using System.IO;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace Agency
{
/// <summary>Компонент LoginForm информационной системы рекламного агентства.</summary>
public class LoginForm : Form
{
    TextBox login = new TextBox { Left = 165, Top = 70, Width = 235 },
            password = new TextBox { Left = 165, Top = 115, Width = 235, UseSystemPasswordChar = true };
    public Session Result;
    public LoginForm()
    {
        Ui.Style(this);
        Text = "Рекламное агентство — вход";
        ClientSize = new Size(480, 260);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Controls.AddRange(
            new Control[] { new Label { Text = "Вход в информационную систему", Left = 35, Top = 20,
                                        Width = 415, Height = 30, Font = new Font(Font, FontStyle.Bold) },
                            new Label { Text = "Логин", Left = 45, Top = 75 }, login,
                            new Label { Text = "Пароль", Left = 45, Top = 120 }, password });
        var ok = Ui.Button("Войти", (a, b) =>
                                    {
                                        try
                                        {
                                            Result = Db.Login(login.Text, password.Text);
                                            DialogResult = DialogResult.OK;
                                            Close();
                                        }
                                        catch (Exception e)
                                        {
                                            Ui.Error(e);
                                            password.Clear();
                                            password.Focus();
                                        }
                                    });
        ok.SetBounds(165, 165, 110, 35);
        var cancel = Ui.Button("Закрыть", (a, b) => Close());
        cancel.SetBounds(290, 165, 110, 35);
        Controls.Add(ok);
        Controls.Add(cancel);
        AcceptButton = ok;
        CancelButton = cancel;
        Shown += (a, b) => login.Focus();
    }
}
/// <summary>Компонент PasswordForm информационной системы рекламного агентства.</summary>
public class PasswordForm : Form
{
    public PasswordForm(Session s)
    {
        s.Require(71, "r");
        Ui.Style(this);
        Text = "Сменить пароль";
        ClientSize = new Size(570, 270);
        TextBox old = new TextBox { UseSystemPasswordChar = true },
                next = new TextBox { UseSystemPasswordChar = true },
                repeat = new TextBox { UseSystemPasswordChar = true };
        var fields = new[] { old, next, repeat };
        var labels = new[] { "Текущий пароль", "Новый пароль", "Повтор нового пароля" };
        for (int i = 0; i < 3; i++)
        {
            Controls.Add(new Label { Text = labels[i], Left = 20, Top = 28 + i * 50, Width = 230 });
            fields[i].SetBounds(260, 25 + i * 50, 270, 30);
            Controls.Add(fields[i]);
        }
        var save =
            Ui.Button("Сохранить", (a, b) =>
                                   {
                                       try
                                       {
                                           s.Require(71, "r");
                                           Db.Login(s.Login, old.Text);
                                           if (next.Text.Length < 8 || next.Text.Length > 128)
                                               throw new Exception("Новый пароль: от 8 до 128 символов.");
                                           if (next.Text != repeat.Text)
                                               throw new Exception("Новые пароли не совпадают.");
                                           Db.SetPassword(s.UserId, next.Text);
                                           Ui.Notice("Пароль изменён.", "Готово");
                                           Close();
                                       }
                                       catch (Exception e)
                                       {
                                           Ui.Error(e);
                                       }
                                   });
        save.SetBounds(270, 190, 130, 35);
        Controls.Add(save);
        AcceptButton = save;
    }
}
/// <summary>Компонент Support информационной системы рекламного агентства.</summary>
public static class Support
{
    public static void Settings(Session s)
    {
        s.Require(70, "r");
        var f = new Form { Text = "Настройка", Size = new Size(520, 260) };
        Ui.Style(f);
        var n =
            new NumericUpDown { Minimum = 9, Maximum = 16, Value = 10, Left = 260, Top = 40, Width = 100 };
        f.Controls.Add(
            new Label { Text = "Размер шрифта в открытом окне", Left = 20, Top = 40, Width = 230 });
        f.Controls.Add(n);
        var save = Ui.Button("Применить", (a, b) =>
                                          {
                                              foreach (Form open in Application.OpenForms)
                                                  open.Font = new Font("DejaVu Sans", (float)n.Value);
                                              f.Close();
                                          });
        save.SetBounds(250, 110, 150, 35);
        f.Controls.Add(save);
        f.ShowDialog();
    }
    public static void Help(Session s)
    {
        s.Require(80, "r");
        var f = new Form { Text = "Справка — содержание", Size = new Size(850, 640) };
        Ui.Style(f);
        f.Controls.Add(new TextBox {
            Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill,
            Text = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "help.txt"))
        });
        f.Shown += (a, b) => f.BeginInvoke((MethodInvoker)delegate {
            var text = (TextBox)f.Controls[0];
            text.SelectionStart = 0;
            text.SelectionLength = 0;
        });
        f.ShowDialog();
    }
    public static void About(Session s)
    {
        s.Require(81, "r");
        Ui.Notice("Информационная система «Рекламное агентство»\nВариант 13.\nИванов Андрей Сергеевич, " +
                  "АП-426\nC# / Windows Forms / SQLite\n2026",
                  "О программе");
    }
}
}
