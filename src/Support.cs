using System;
using System.IO;
using System.Linq;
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
                            new Label { Text = "Логин", Left = 45, Top = 75, AutoSize = true }, login,
                            new Label { Text = "Пароль", Left = 45, Top = 120, AutoSize = true }, password });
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
                                           Db.Login(s.Login, old.Text, "Текущий пароль указан неверно.");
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
        using (var f = new Form { Text = "Настройка", Size = new Size(520, 260) })
        {
            Ui.Style(f);
            var n = new NumericUpDown { Minimum = Ui.MinFontSize, Maximum = Ui.MaxFontSize, Value = Ui.FontSize,
                                       Left = 260, Top = 40, Width = 100 };
            f.Controls.Add(new Label { Text = "Размер шрифта", Left = 20, Top = 40, AutoSize = true });
            f.Controls.Add(n);
            var save = Ui.Button("Применить", (a, b) =>
            {
                try
                {
                    Ui.SaveFontSize((int)n.Value);
                    f.Close();
                }
                catch (IOException)
                {
                    Ui.Notice("Не удалось сохранить размер шрифта в папке приложения.", "Проверка данных", true);
                }
                catch (UnauthorizedAccessException)
                {
                    Ui.Notice("Не удалось сохранить размер шрифта в папке приложения.", "Проверка данных", true);
                }
            });
            save.SetBounds(250, 110, 150, 35);
            f.Controls.Add(save);
            f.AcceptButton = save;
            f.ShowDialog();
        }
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
/// <summary>Индивидуальные разрешения существующих пользователей.</summary>
public static class PermissionService
{
    static readonly string[] Flags = { "r", "w", "e", "d" };
    static string TableIds
    {
        get { return string.Join(",", Catalog.Tables.Select(t => t.Id.ToString()).ToArray()); }
    }
    static object Scalar(Mono.Data.Sqlite.SqliteConnection c, Mono.Data.Sqlite.SqliteTransaction tr,
                         string sql, params object[] args)
    {
        using (var q = Db.Cmd(c, sql, args)) { q.Transaction = tr; return q.ExecuteScalar(); }
    }
    static bool CanManage(Session s, Mono.Data.Sqlite.SqliteConnection c,
                          Mono.Data.Sqlite.SqliteTransaction tr)
    {
        if (s == null || !s.Active) return false;
        if (Convert.ToInt32(Scalar(c, tr,
            "SELECT count(*) FROM lr78_user_employee WHERE user_id=@p0", s.UserId)) != 0) return false;
        int full = Convert.ToInt32(Scalar(c, tr,
            "SELECT count(*) FROM lr6_permissions WHERE user_id=@p0 AND menu_item_id IN (" +
            TableIds + ") AND r=1 AND w=1 AND e=1 AND d=1", s.UserId));
        if (full != Catalog.Tables.Count()) return false;
        return Convert.ToInt32(Scalar(c, tr,
            "SELECT count(*) FROM lr6_menu m WHERE m.dll_name IS NOT NULL AND NOT EXISTS " +
            "(SELECT 1 FROM lr6_permissions p WHERE p.user_id=@p0 " +
            "AND p.menu_item_id=m.menu_item_id AND p.r=1)", s.UserId)) == 0;
    }
    public static bool CanManage(Session s)
    {
        using (var c = Db.Open()) return CanManage(s, c, null);
    }
    public static void Require(Session s)
    {
        if (!CanManage(s)) throw new Exception("Управление правами доступно только пользователю с полным доступом.");
    }
    public static DataTable Users(Session s)
    {
        Require(s);
        return Db.Query("SELECT user_id,login FROM lr6_users WHERE user_id<>@p0 ORDER BY login", s.UserId);
    }
    static void CheckTarget(Session s, int target, Mono.Data.Sqlite.SqliteConnection c,
                            Mono.Data.Sqlite.SqliteTransaction tr)
    {
        if (target == s.UserId) throw new Exception("Собственные права в этом окне изменять нельзя.");
        if (Convert.ToInt32(Scalar(c, tr, "SELECT count(*) FROM lr6_users WHERE user_id=@p0", target)) != 1)
            throw new Exception("Пользователь не найден.");
    }
    static DataTable ReadRows(Mono.Data.Sqlite.SqliteConnection c,
                              Mono.Data.Sqlite.SqliteTransaction tr, int target)
    {
        var result = new DataTable();
        result.Columns.Add("menu_item_id", typeof(int));
        result.Columns.Add("section", typeof(string));
        foreach (string flag in Flags) result.Columns.Add(flag, typeof(bool));
        result.Columns.Add("crud", typeof(bool));
        using (var q = Db.Cmd(c,
            "SELECT m.menu_item_id,coalesce(g.menu_name||' → ','')||m.menu_name AS section," +
            "coalesce(p.r,0),coalesce(p.w,0),coalesce(p.e,0),coalesce(p.d,0) " +
            "FROM lr6_menu m LEFT JOIN lr6_menu g ON g.menu_item_id=m.parent_menu_item_id " +
            "LEFT JOIN lr6_permissions p ON p.menu_item_id=m.menu_item_id AND p.user_id=@p0 " +
            "WHERE m.dll_name IS NOT NULL ORDER BY g.display_order,m.display_order,m.menu_item_id", target))
        {
            q.Transaction = tr;
            using (var reader = q.ExecuteReader())
                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader[0]);
                    bool crud = Catalog.Tables.Any(t => t.Id == id);
                    result.Rows.Add(id, reader[1].ToString(), Convert.ToInt32(reader[2]) == 1,
                        crud && Convert.ToInt32(reader[3]) == 1,
                        crud && Convert.ToInt32(reader[4]) == 1,
                        crud && Convert.ToInt32(reader[5]) == 1, crud);
                }
        }
        return result;
    }
    public static DataTable Read(Session s, int target)
    {
        using (var c = Db.Open())
        {
            if (!CanManage(s, c, null)) throw new Exception("Нет разрешения на управление правами.");
            CheckTarget(s, target, c, null);
            return ReadRows(c, null, target);
        }
    }
    public static string Signature(DataTable rows)
    {
        return string.Join(";", rows.Rows.Cast<DataRow>().OrderBy(r => Convert.ToInt32(r["menu_item_id"]))
            .Select(r => r["menu_item_id"] + ":" + string.Join("", Flags.Select(f =>
                Convert.ToBoolean(r[f]) ? "1" : "0").ToArray())).ToArray());
    }
    public static void Save(Session s, int target, DataTable changes, string expected)
    {
        // A single write transaction protects the authorization check, conflict check and all updates.
        using (var c = Db.Open()) using (var tr = c.BeginTransaction())
        {
            if (!CanManage(s, c, tr)) throw new Exception("Нет разрешения на управление правами.");
            CheckTarget(s, target, c, tr);
            var current = ReadRows(c, tr, target);
            if (Signature(current) != expected)
                throw new Exception("Права уже изменены в другом окне. Нажмите «Отменить изменения» и повторите настройку.");
            var ids = current.Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r["menu_item_id"]))
                .OrderBy(x => x).ToArray();
            var posted = changes.Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r["menu_item_id"]))
                .OrderBy(x => x).ToArray();
            if (!ids.SequenceEqual(posted)) throw new Exception("Список пунктов меню изменён. Откройте окно заново.");
            foreach (DataRow row in changes.Rows)
            {
                int id = Convert.ToInt32(row["menu_item_id"]);
                bool read = Convert.ToBoolean(row["r"]);
                bool write = Convert.ToBoolean(row["w"]), edit = Convert.ToBoolean(row["e"]),
                     delete = Convert.ToBoolean(row["d"]);
                if (!read && (write || edit || delete))
                    throw new Exception("Для добавления, изменения или удаления нужно разрешить просмотр.");
                if (!Catalog.Tables.Any(t => t.Id == id) && (write || edit || delete))
                    throw new Exception("Для документов и служебных команд доступно только разрешение просмотра.");
            }
            foreach (DataRow row in changes.Rows)
                using (var q = Db.Cmd(c,
                    "INSERT INTO lr6_permissions(user_id,menu_item_id,r,w,e,d) VALUES(@p0,@p1,@p2,@p3,@p4,@p5) " +
                    "ON CONFLICT(user_id,menu_item_id) DO UPDATE SET r=excluded.r,w=excluded.w,e=excluded.e,d=excluded.d",
                    target, row["menu_item_id"], Convert.ToBoolean(row["r"]) ? 1 : 0,
                    Convert.ToBoolean(row["w"]) ? 1 : 0, Convert.ToBoolean(row["e"]) ? 1 : 0,
                    Convert.ToBoolean(row["d"]) ? 1 : 0))
                {
                    q.Transaction = tr;
                    q.ExecuteNonQuery();
                }
            tr.Commit();
        }
    }
}
/// <summary>Настройка разрешений на пункты меню для существующего пользователя.</summary>
public class PermissionsForm : Form
{
    readonly Session session;
    readonly ComboBox users = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
    readonly DataGridView grid = new DataGridView();
    readonly Label status = new Label { AutoSize = false };
    readonly Button save;
    DataTable data;
    int? target;
    string original;
    bool loading = true;
    public PermissionsForm(Session s)
    {
        PermissionService.Require(s);
        session = s;
        Ui.Style(this);
        Text = "Права пользователей";
        Size = new Size(1120, 740);
        MinimumSize = new Size(900, 520);
        Padding = new Padding(12);
        var top = new Panel { Dock = DockStyle.Top, Height = 92 };
        top.Controls.Add(new Label { Text = "Пользователь", Left = 0, Top = 16, Width = 130 });
        users.SetBounds(135, 10, 220, 30);
        users.DisplayMember = "login";
        users.ValueMember = "user_id";
        users.DataSource = PermissionService.Users(s);
        top.Controls.Add(users);
        var all = Ui.Button("Отметить всё", (a, b) => SetAll(true, true));
        all.SetBounds(380, 9, 150, 34); top.Controls.Add(all);
        var read = Ui.Button("Только просмотр", (a, b) => SetAll(true, false));
        read.SetBounds(540, 9, 180, 34); top.Controls.Add(read);
        var none = Ui.Button("Снять всё", (a, b) => SetAll(false, false));
        none.SetBounds(730, 9, 135, 34); top.Controls.Add(none);
        top.Controls.Add(new Label { Left = 0, Top = 51, Width = 1030, Height = 36,
            Text = "Права задаются для каждого пункта. Ограничения по закреплённому сотруднику сохраняются." });
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 95 };
        save = Ui.Button("Сохранить", (a, b) => SaveChanges());
        save.Enabled = false;
        save.SetBounds(0, 9, 140, 35); bottom.Controls.Add(save);
        var cancel = Ui.Button("Отменить изменения", (a, b) => Reload());
        cancel.SetBounds(155, 9, 220, 35); bottom.Controls.Add(cancel);
        var close = Ui.Button("Закрыть", (a, b) => Close());
        close.SetBounds(390, 9, 130, 35); bottom.Controls.Add(close);
        CancelButton = close;
        status.SetBounds(0, 52, 1040, 38); bottom.Controls.Add(status);
        grid.Dock = DockStyle.Fill;
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        grid.MultiSelect = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "section", DataPropertyName = "section",
            HeaderText = "Раздел и пункт меню", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            MinimumWidth = 350 });
        string[] flags = { "r", "w", "e", "d" };
        string[] labels = { "Просмотр", "Добавление", "Изменение", "Удаление" };
        for (int i = 0; i < flags.Length; i++)
            grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = flags[i], DataPropertyName = flags[i],
                HeaderText = labels[i], Width = 120, SortMode = DataGridViewColumnSortMode.NotSortable });
        grid.FontChanged += (a, b) => FitHeaders();
        grid.CurrentCellDirtyStateChanged += (a, b) => {
            if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        grid.CellValueChanged += Changed;
        grid.DataError += (a, b) => { b.ThrowException = false; Ui.Error(new Exception("Не удалось изменить разрешение.")); };
        Controls.Add(grid); Controls.Add(bottom); Controls.Add(top);
        users.SelectedIndexChanged += SelectionChanged;
        users.SelectedValueChanged += SelectionChanged;
        users.DataSourceChanged += SelectionChanged;
    }
    protected override void OnLoad(EventArgs e)
    {
        FitHeaders();
        loading = true;
        users.SelectedIndex = HasUsers ? 0 : -1;
        Reload();
        base.OnLoad(e);
    }
    void FitHeaders()
    {
        grid.ColumnHeadersDefaultCellStyle.Font = grid.Font;
        foreach (DataGridViewColumn column in grid.Columns)
            if (column.Name != "section")
                Ui.FitColumn(column, 120, false);
    }
    bool HasUsers
    {
        get
        {
            var list = users.DataSource as DataTable;
            return list != null && list.DefaultView.Count > 0;
        }
    }
    int? SelectedUserId
    {
        get
        {
            var user = users.SelectedIndex < 0 ? null : users.SelectedItem as DataRowView;
            return user == null || user.Row.Table != users.DataSource || !HasUsers
                ? (int?)null : Convert.ToInt32(user["user_id"]);
        }
    }
    void SelectionChanged(object sender, EventArgs e)
    {
        if (!loading && (SelectedUserId != target || !HasUsers))
            Reload();
    }
    void Reload()
    {
        try
        {
            loading = true;
            save.Enabled = false;
            users.Enabled = true;
            target = null;
            data = null;
            original = null;
            grid.DataSource = null;
            int? selected = SelectedUserId;
            status.Text = HasUsers ? "Выберите пользователя." : "Других пользователей нет.";
            if (!selected.HasValue) return;

            var rights = PermissionService.Read(session, selected.Value);
            grid.DataSource = rights;
            foreach (DataGridViewRow row in grid.Rows)
            {
                var item = (DataRowView)row.DataBoundItem;
                if (!Convert.ToBoolean(item["crud"]))
                    foreach (string flag in new[] { "w", "e", "d" })
                    {
                        row.Cells[flag].ReadOnly = true;
                        row.Cells[flag].Style.BackColor = SystemColors.Control;
                        row.Cells[flag].Style.ForeColor = SystemColors.GrayText;
                    }
            }
            original = PermissionService.Signature(rights);
            data = rights;
            target = selected;
            status.Text = "Отметьте разрешения и нажмите «Сохранить». Собственные права защищены от изменения.";
        }
        catch (Exception e)
        {
            grid.DataSource = null;
            status.Text = "Не удалось загрузить права выбранного пользователя.";
            Ui.Error(e);
        }
        finally { loading = false; }
    }
    void Changed(object sender, DataGridViewCellEventArgs e)
    {
        if (loading || data == null || e.RowIndex < 0 || e.ColumnIndex <= 0) return;
        loading = true;
        try
        {
            var row = grid.Rows[e.RowIndex];
            string flag = grid.Columns[e.ColumnIndex].Name;
            if (flag == "r" && !Convert.ToBoolean(row.Cells["r"].Value))
                foreach (string other in new[] { "w", "e", "d" }) row.Cells[other].Value = false;
            else if (flag != "r" && Convert.ToBoolean(row.Cells[flag].Value)) row.Cells["r"].Value = true;
            save.Enabled = true;
            users.Enabled = false;
            status.Text = "Есть несохранённые изменения. Сохраните их или нажмите «Отменить изменения».";
        }
        finally { loading = false; }
    }
    void SetAll(bool read, bool crud)
    {
        if (data == null) return;
        loading = true;
        try
        {
            grid.EndEdit();
            foreach (DataRow row in data.Rows)
            {
                row["r"] = read;
                foreach (string flag in new[] { "w", "e", "d" }) row[flag] = crud && Convert.ToBoolean(row["crud"]);
            }
            save.Enabled = true;
            users.Enabled = false;
            status.Text = "Есть несохранённые изменения. Нажмите «Сохранить» для применения.";
        }
        finally { loading = false; }
    }
    void SaveChanges()
    {
        try
        {
            var rights = data;
            int? selected = target;
            if (rights == null || !selected.HasValue || SelectedUserId != selected)
                return;
            if (!grid.EndEdit()) return;
            ((CurrencyManager)BindingContext[rights]).EndCurrentEdit();
            if (data != rights || SelectedUserId != selected) return;
            PermissionService.Save(session, selected.Value, rights, original);
            Reload();
            if (data != null)
                status.Text = "Права сохранены. Новое меню появится у пользователя после повторного входа.";
        }
        catch (Exception e) { Ui.Error(e); }
    }
}
}
