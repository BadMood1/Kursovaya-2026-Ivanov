using System;
using System.IO;
using System.Data;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Globalization;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Forms;
using Mono.Data.Sqlite;
namespace Agency
{
/// <summary>Компонент FieldDef информационной системы рекламного агентства.</summary>
public class FieldDef
{
    public string Name, Label, Type, Ref, RefKey;
    public bool Required, Auto;
    public int Pk, Max;
    public FieldDef(string n, string l, string t, bool r, int p, bool a, string rf, string rk, int max)
    {
        Name = n;
        Label = l;
        Type = t;
        Required = r;
        Pk = p;
        Auto = a;
        Ref = rf;
        RefKey = rk;
        Max = max;
    }
    public bool Money
    {
        get {
            return Label.Contains("(коп.)");
        }
    }
    public bool Date
    {
        get {
            return Name.EndsWith("_on") || Name.EndsWith("_date") || Name == "valid_from" ||
                   Name == "valid_to" || Name == "rent_from" || Name == "rent_to";
        }
    }
    public string Caption
    {
        get {
            return Label.Replace("(коп.)", "(руб.)");
        }
    }
}
/// <summary>Компонент TableDef информационной системы рекламного агентства.</summary>
public class TableDef
{
    public int Id;
    public string Name, Title;
    public FieldDef[] Fields;
    public TableDef(int id, string n, string t, FieldDef[] f)
    {
        Id = id;
        Name = n;
        Title = t;
        Fields = f;
    }
}
/// <summary>Компонент Db информационной системы рекламного агентства.</summary>
public static class Db
{
    public static string PathName;
    public static SqliteConnection Open()
    {
        var options = new SqliteConnectionStringBuilder { DataSource = PathName, Version = 3, Pooling = false,
                                                          FailIfMissing = true };
        var c = new SqliteConnection(options.ConnectionString);
        c.Open();
        using (var q = c.CreateCommand())
        {
            q.CommandText = "PRAGMA foreign_keys=ON;PRAGMA busy_timeout=5000;";
            q.ExecuteNonQuery();
        }
        return c;
    }
    public static SqliteCommand Cmd(SqliteConnection c, string sql, params object[] args)
    {
        var q = c.CreateCommand();
        q.CommandText = sql;
        for (int i = 0; i < args.Length; i++)
            q.Parameters.AddWithValue("@p" + i, args[i] ?? DBNull.Value);
        return q;
    }
    public static DataTable Query(string sql, params object[] args)
    {
        using (var c = Open()) using (var q = Cmd(c, sql, args)) using (var a = new SqliteDataAdapter(q))
        {
            var t = new DataTable();
            a.Fill(t);
            return t;
        }
    }
    public static object Scalar(string sql, params object[] args)
    {
        using (var c = Open()) using (var q = Cmd(c, sql, args)) return q.ExecuteScalar();
    }
    public static int Exec(string sql, params object[] args)
    {
        using (var c = Open()) using (var q = Cmd(c, sql, args)) return q.ExecuteNonQuery();
    }
    public static string Q(string s)
    {
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }
    public static string Hash(string s)
    {
        using (var h = SHA256.Create()) return Hex(h.ComputeHash(Encoding.UTF8.GetBytes(s)));
    }
    public static string Hex(byte[] b)
    {
        return BitConverter.ToString(b).Replace("-", "").ToLowerInvariant();
    }
    public static string Derive(string password, string salt, int iterations)
    {
        using (var h = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), iterations,
                                              HashAlgorithmName.SHA256)) return Hex(h.GetBytes(32));
    }
    public static bool Equal(string a, string b)
    {
        if (a == null || b == null || a.Length != b.Length)
            return false;
        int n = 0;
        for (int i = 0; i < a.Length; i++)
            n |= a[i] ^ b[i];
        return n == 0;
    }
    public static void Initialize()
    {
        using (var c = Open()) using (var tr = c.BeginTransaction())
        {
            bool newMapping, newMenu;
            using (
                var q = Cmd(
                    c, "SELECT count(*) FROM sqlite_master WHERE type='table' AND name='lr78_user_employee'"))
            {
                q.Transaction = tr;
                newMapping = Convert.ToInt32(q.ExecuteScalar()) == 0;
            }
            using (var q = Cmd(c, "SELECT count(*) FROM lr6_menu WHERE menu_item_id=12"))
            {
                q.Transaction = tr;
                newMenu = Convert.ToInt32(q.ExecuteScalar()) == 0;
            }
            using (
                var q = Cmd(
                    c,
                    @"CREATE TABLE IF NOT EXISTS lr78_password_params(user_id INTEGER PRIMARY KEY REFERENCES lr6_users(user_id),salt TEXT NOT NULL,iterations INTEGER NOT NULL CHECK(iterations>=100000)) STRICT;
 CREATE TABLE IF NOT EXISTS lr78_user_employee(user_id INTEGER PRIMARY KEY REFERENCES lr6_users(user_id),employee_id INTEGER NOT NULL REFERENCES employee(employee_id)) STRICT;"))
            {
                q.Transaction = tr;
                q.ExecuteNonQuery();
            }
            if (newMapping)
                using (var q = Cmd(c, "INSERT INTO lr78_user_employee VALUES(2,1),(4,11)"))
                {
                    q.Transaction = tr;
                    q.ExecuteNonQuery();
                }
            if (newMenu)
                using (
                    var q = Cmd(
                        c,
                        @"INSERT INTO lr6_menu VALUES(12,200,'Владельцы мест установки','Agency.Operations.dll','OpenOwners',12);
 INSERT INTO lr6_permissions VALUES(1,12,1,1,1,1);"))
                {
                    q.Transaction = tr;
                    q.ExecuteNonQuery();
                }
            tr.Commit();
        }
    }
    // Legacy Lab6 hashes are upgraded only after a successful password check.
    public static Session Login(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            throw new Exception("Неверный логин или пароль.");
        var t = Query("SELECT u.user_id,u.password,p.salt,p.iterations FROM lr6_users u LEFT JOIN " +
                      "lr78_password_params p USING(user_id) WHERE u.login=@p0",
                      login.Trim());
        if (t.Rows.Count != 1)
            throw new Exception("Неверный логин или пароль.");
        var r = t.Rows[0];
        bool legacy = r.IsNull("salt");
        string hash =
            legacy ? Hash(password) : Derive(password, (string)r["salt"], Convert.ToInt32(r["iterations"]));
        if (!Equal(hash, (string)r["password"]))
            throw new Exception("Неверный логин или пароль.");
        int id = Convert.ToInt32(r["user_id"]);
        if (legacy)
            SetPassword(id, password);
        return new Session(id, login.Trim());
    }
    public static void SetPassword(int id, string password)
    {
        var bytes = new byte[16];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
        string salt = Convert.ToBase64String(bytes);
        const int n = 100000;
        string hash = Derive(password, salt, n);
        using (var c = Open()) using (var tr = c.BeginTransaction())
        {
            using (var q = Cmd(c, "UPDATE lr6_users SET password=@p0 WHERE user_id=@p1", hash, id))
            {
                q.Transaction = tr;
                q.ExecuteNonQuery();
            }
            using (var q =
                       Cmd(c, "INSERT OR REPLACE INTO lr78_password_params VALUES(@p0,@p1,@p2)", id, salt, n))
            {
                q.Transaction = tr;
                q.ExecuteNonQuery();
            }
            tr.Commit();
        }
    }
}
/// <summary>Компонент Session информационной системы рекламного агентства.</summary>
public class Session
{
    public int UserId;
    public string Login;
    public bool Active = true;
    public long? Employee;
    public Session(int id, string login)
    {
        UserId = id;
        Login = login;
        object e = Db.Scalar("SELECT employee_id FROM lr78_user_employee WHERE user_id=@p0", id);
        if (e != null && e != DBNull.Value)
            Employee = Convert.ToInt64(e);
    }
    public bool Can(int menu, string flag)
    {
        if (!Active)
            return false;
        if (!new[] { "r", "w", "e", "d" }.Contains(flag))
            return false;
        return Convert.ToInt32(Db.Scalar(
                   "SELECT count(*) FROM lr6_permissions WHERE user_id=@p0 AND menu_item_id=@p1 AND " + flag +
                       "=1",
                   UserId, menu)) == 1;
    }
    public void Require(int menu, string flag)
    {
        if (!Can(menu, flag))
            throw new Exception("Нет разрешения на это действие.");
    }
    public string Scope(string table, string alias = "")
    {
        if (!Employee.HasValue)
            return "1=1";
        string p = alias == "" ? "" : alias + ".";
        string e = Employee.Value.ToString(CultureInfo.InvariantCulture);
        if (table == "client")
            return p + "manager_id=" + e;
        if (table == "contact_history")
            return p + "manager_id=" + e;
        if (table == "customer_contract")
            return p + "responsible_id=" + e;
        if (table == "design_work")
            return p + "designer_id=" + e;
        if (table == "contract_item" && Can(5, "r") && !Can(1, "r"))
            return p + "item_id IN(SELECT item_id FROM design_work WHERE designer_id=" + e + ")";
        if (table == "contract_item" || table == "payment")
            return p + "contract_id IN(SELECT contract_id FROM customer_contract WHERE responsible_id=" + e +
                   ")";
        return "1=1";
    }
    public DataTable Read(TableDef t)
    {
        Require(t.Id, "r");
        return Db.Query("SELECT * FROM " + Db.Q(t.Name) + " WHERE " + Scope(t.Name));
    }
    public string LabelExpr(TableDef t, string alias = "")
    {
        string p = alias == "" ? "" : alias + ".";
        if (t.Name == "contract_item")
            return p + "item_id || ': ' || " + p +
                   ("billboard_no || ' / договор ' || (SELECT contract_no FROM customer_contract WHERE " +
                    "contract_id=") +
                   p + "contract_id)";
        var f = t.Fields.FirstOrDefault(x => x.Name == "full_name" || x.Name == "organization_name" ||
                                             x.Name == "registration_no" || x.Name == "contract_no" ||
                                             x.Name.EndsWith("_name"));
        if (f != null)
            return p + Db.Q(f.Name);
        if (t.Name == "owner_contract")
            return "'Договор ' || " + p + "owner_contract_id || ': ' || " + p + "document_uri";
        return p + Db.Q(t.Fields.First(x => x.Pk > 0).Name);
    }
    public DataTable Lookup(FieldDef f, params object[] include)
    {
        if (!Active)
            throw new Exception("Сеанс завершён. Войдите снова.");
        var t = Catalog.Named(f.Ref);
        string scope = Scope(f.Ref, "src");
        if (Employee.HasValue && f.Ref == "employee" &&
            (f.Name == "manager_id" || f.Name == "responsible_id" || f.Name == "designer_id"))
            scope = "src.employee_id=" + Employee.Value.ToString(CultureInfo.InvariantCulture);
        var keys = include.Where(o => o != null && o != DBNull.Value).Distinct().ToArray();
        // Keep names of references already present in accessible rows; new choices remain scoped.
        if (keys.Length > 0)
            scope = "(" + scope + " OR src." + Db.Q(f.RefKey) + " IN(" +
                    string.Join(",", keys.Select((o, i) => "@p" + i)) + "))";
        return Db.Query("SELECT src." + Db.Q(f.RefKey) + " AS k, " + LabelExpr(t, "src") + " AS v FROM " +
                            Db.Q(f.Ref) + " src WHERE " + scope + " ORDER BY v",
                        keys);
    }
    public void Save(TableDef t, Dictionary<string, object> values, DataRow old)
    {
        Require(t.Id, old == null ? "w" : "e");
        Validate(t, values);
        if (Employee.HasValue)
        {
            string fld = t.Name == "client" || t.Name == "contact_history" ? "manager_id"
                         : t.Name == "customer_contract"                   ? "responsible_id"
                         : t.Name == "design_work"                         ? "designer_id"
                                                                           : null;
            if (fld != null && Convert.ToInt64(values[fld]) != Employee.Value)
                throw new Exception("Можно назначить только сотрудника, связанного с вашей учётной записью.");
            foreach (var f in t.Fields.Where(f => f.Ref == "client" || f.Ref == "customer_contract" ||
                                                  f.Ref == "contract_item"))
                if (values[f.Name] != DBNull.Value &&
                    (old == null || Convert.ToString(values[f.Name], CultureInfo.InvariantCulture) !=
                                        Convert.ToString(old[f.Name], CultureInfo.InvariantCulture)))
                {
                    if (Convert.ToInt32(Db.Scalar("SELECT count(*) FROM " + Db.Q(f.Ref) + " WHERE " +
                                                      Db.Q(f.RefKey) + "=@p0 AND " + Scope(f.Ref),
                                                  values[f.Name])) == 0)
                        throw new Exception("Выбранная запись недоступна.");
                }
        }
        var fields = t.Fields.Where(f => !f.Auto).ToArray();
        var args = fields.Select(f => values[f.Name]).ToList();
        string sql;
        if (old == null)
            sql = "INSERT INTO " + Db.Q(t.Name) + "(" + string.Join(",", fields.Select(f => Db.Q(f.Name))) +
                  ") VALUES(" + string.Join(",", fields.Select((f, i) => "@p" + i)) + ")";
        else
        {
            sql = "UPDATE " + Db.Q(t.Name) + " SET " +
                  string.Join(",", fields.Select((f, i) => Db.Q(f.Name) + "=@p" + i)) + " WHERE " +
                  WhereKey(t, old, args) + " AND " + Scope(t.Name);
        }
        using (var c = Db.Open()) using (var tr = c.BeginTransaction()) using (
            var q = Db.Cmd(c, sql, args.ToArray()))
        {
            q.Transaction = tr;
            if (q.ExecuteNonQuery() != 1)
                throw new Exception("Запись уже изменена, удалена или недоступна. Обновите список.");
            tr.Commit();
        }
    }
    public void Delete(TableDef t, DataRow old)
    {
        Require(t.Id, "d");
        var args = new List<object>();
        string sql =
            "DELETE FROM " + Db.Q(t.Name) + " WHERE " + WhereKey(t, old, args) + " AND " + Scope(t.Name);
        using (var c = Db.Open()) using (var tr = c.BeginTransaction()) using (
            var q = Db.Cmd(c, sql, args.ToArray()))
        {
            q.Transaction = tr;
            if (q.ExecuteNonQuery() != 1)
                throw new Exception("Запись недоступна или уже удалена.");
            tr.Commit();
        }
    }
    string WhereKey(TableDef t, DataRow r, List<object> args)
    {
        var parts = new List<string>();
        foreach (var f in t.Fields)
        {
            parts.Add(Db.Q(f.Name) + " IS @p" + args.Count);
            args.Add(r[f.Name]);
        }
        return string.Join(" AND ", parts);
    }
    public static void Validate(TableDef t, Dictionary<string, object> v)
    {
        foreach (var f in t.Fields.Where(f => !f.Auto))
        {
            object o = v.ContainsKey(f.Name) ? v[f.Name] : DBNull.Value;
            string s = o == DBNull.Value ? "" : Convert.ToString(o, CultureInfo.InvariantCulture);
            if (f.Required && string.IsNullOrWhiteSpace(s))
                throw new Exception("Заполните поле «" + f.Caption + "».");
            if (o == DBNull.Value)
                continue;
            if (f.Max > 0 && s.Length > f.Max)
                throw new Exception("Поле «" + f.Caption + "»: не более " + f.Max + " символов.");
            if (f.Date || f.Name == "appointment_at")
            {
                DateTime dt;
                string fmt = f.Name == "appointment_at" ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd";
                if (!DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.None,
                                            out dt))
                    throw new Exception("Неверная дата: " + f.Caption);
            }
            if ((f.Type == "REAL" || f.Type == "INTEGER") && f.Pk == 0 && f.Ref == "" &&
                Convert.ToDecimal(o, CultureInfo.InvariantCulture) < 0)
                throw new Exception("Отрицательное значение: " + f.Caption);
        }
        if (v.ContainsKey("tax_id") && v["tax_id"] != DBNull.Value)
        {
            string s = v["tax_id"].ToString();
            if ((s.Length != 10 && s.Length != 12) || s.Any(x => x < '0' || x > '9'))
                throw new Exception("ИНН должен содержать 10 или 12 цифр.");
        }
    }
}
/// <summary>Компонент SearchFilter информационной системы рекламного агентства.</summary>
public static class SearchFilter
{
    public static string Escape(string value)
    {
        var b = new StringBuilder();
        foreach (char c in value)
        {
            switch (c)
            {
            case '\'':
                b.Append("''");
                break;
            case '[':
                b.Append("[[]");
                break;
            case ']':
                b.Append("[]]");
                break;
            case '%':
                b.Append("[%]");
                break;
            case '*':
                b.Append("[*]");
                break;
            default:
                b.Append(c);
                break;
            }
        }
        return b.ToString();
    }
    public static string Expression(DataColumnCollection columns, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "";
        string p = Escape(value.Trim());
        return string.Join(
            " OR ", columns.Cast<DataColumn>()
                        .Where(c => c.ColumnName != "__index")
                        .Select(c => "Convert([" + c.ColumnName + "], 'System.String') LIKE '%" + p + "%'"));
    }
}
/// <summary>Компонент Ui информационной системы рекламного агентства.</summary>
public static class Ui
{
    public static void Style(Form f)
    {
        f.Font = new Font("DejaVu Sans", 10);
        f.StartPosition = FormStartPosition.CenterScreen;
        f.BackColor = SystemColors.Control;
        f.MinimumSize = new Size(500, 250);
    }
    public static Button Button(string text, EventHandler click)
    {
        var b = new Button { Text = text, AutoSize = true, Height = 32, Margin = new Padding(5) };
        b.Click += click;
        return b;
    }
    public static string ErrorText(Exception e)
    {
        if (e is System.Reflection.TargetInvocationException && e.InnerException != null)
            e = e.InnerException;
        string m = e.Message;
        if (m.Contains("FOREIGN KEY"))
            return "Запись связана с другими данными. Сначала измените или удалите зависимые записи.";
        if (m.Contains("UNIQUE"))
            return "Такая запись или значение уникального поля уже существует.";
        if (m.Contains("NOT NULL"))
            return "Не заполнено обязательное поле.";
        if (m.Contains("CHECK constraint"))
            return "Данные нарушают ограничение: проверьте суммы, даты, ИНН и обязательные условия.";
        if (m.Contains("overlap") || m.Contains("пересеч"))
            return "Щит уже арендован в выбранный период. Укажите свободные даты.";
        if (m.Contains("locked"))
            return "База занята другой программой. Закройте её и повторите действие.";
        return m;
    }
    /// <summary>Показывает сообщение с явно подписанной кнопкой подтверждения.</summary>
    public static void Notice(string text, string title, bool warning = false)
    {
        using (var f = new Form { Text = title, ClientSize = new Size(560, 210),
                                  FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false,
                                  MinimizeBox = false, ShowInTaskbar = false })
        {
            Style(f);
            f.MinimumSize = Size.Empty;
            f.ClientSize = new Size(560, 210);
            if (warning)
            {
                var icon = new PictureBox { Image = SystemIcons.Warning.ToBitmap(),
                                            SizeMode = PictureBoxSizeMode.CenterImage,
                                            Left = 15,
                                            Top = 20,
                                            Width = 48,
                                            Height = 48 };
                f.Controls.Add(icon);
            }
            f.Controls.Add(new Label { Text = text, Left = warning ? 75 : 24, Top = 24,
                                       Width = warning ? 460 : 510, Height = 125 });
            var ok = Button("ОК", (a, b) =>
                                  {
                                      f.DialogResult = DialogResult.OK;
                                      f.Close();
                                  });
            ok.SetBounds(225, 160, 110, 34);
            f.Controls.Add(ok);
            f.AcceptButton = ok;
            f.CancelButton = ok;
            f.ShowDialog();
        }
    }
    public static void Error(Exception e)
    {
        Notice(ErrorText(e), "Проверка данных", true);
    }
    public static DataGridView Grid()
    {
        return new DataGridView { Dock = DockStyle.Fill,
                                  ReadOnly = true,
                                  AllowUserToAddRows = false,
                                  AllowUserToDeleteRows = false,
                                  SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                                  MultiSelect = false,
                                  AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                                  BackgroundColor = Color.White,
                                  RowHeadersVisible = false,
                                  AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells };
    }
    public static void OpenTable(Session s, int id)
    {
        s.Require(id, "r");
        new TableForm(s, Catalog.Get(id)).ShowDialog();
    }
}
/// <summary>Компонент TableForm информационной системы рекламного агентства.</summary>
public class TableForm : Form
{
    Session s;
    TableDef t;
    DataGridView grid = Ui.Grid();
    DataTable raw, shown;
    TextBox search = new TextBox { Width = 240 };
    Label info = new Label { AutoSize = true, Padding = new Padding(5, 9, 0, 0) };
    public TableForm(Session session, TableDef table)
    {
        s = session;
        t = table;
        grid.DataBindingComplete += (a, b) => Configure();
        Ui.Style(this);
        Text = t.Title;
        Size = new Size(1120, 650);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
        var add = Ui.Button("Добавить", (a, b) => Edit(null));
        var edit = Ui.Button("Изменить", (a, b) => EditSelected());
        var del = Ui.Button("Удалить", (a, b) => Remove());
        add.Enabled = s.Can(t.Id, "w");
        edit.Enabled = s.Can(t.Id, "e");
        del.Enabled = s.Can(t.Id, "d");
        bar.Controls.AddRange(
            new Control[] { add, edit, del, Ui.Button("Обновить", (a, b) => LoadRows()),
                            new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) },
                            search, Ui.Button("Найти", (a, b) => Filter()),
                            Ui.Button("Сброс", (a, b) =>
                                               {
                                                   search.Text = "";
                                                   Filter();
                                               }) });
        search.KeyDown += (a, b) =>
        {
            if (b.KeyCode == Keys.Enter)
            {
                Filter();
                b.SuppressKeyPress = true;
            }
        };
        var foot = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 37 };
        foot.Controls.Add(info);
        foot.Controls.Add(Ui.Button("Закрыть", (a, b) => Close()));
        Controls.Add(grid);
        Controls.Add(bar);
        Controls.Add(foot);
        Shown += (a, b) => LoadRows();
    }
    void Configure()
    {
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        foreach (DataGridViewColumn col in grid.Columns)
        {
            if (col.Name == "__index")
            {
                col.Visible = false;
                continue;
            }
            var f = t.Fields.FirstOrDefault(x => x.Name == col.Name);
            if (f == null)
                continue;
            col.HeaderText = f.Caption;
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            col.Width = f.Pk > 0 ? 100 : Math.Max(170, Math.Min(340, f.Caption.Length * 8 + 32));
            col.SortMode = DataGridViewColumnSortMode.Automatic;
        }
    }
    public void LoadRows()
    {
        try
        {
            raw = s.Read(t);
            shown = new DataTable();
            foreach (var f in t.Fields)
                shown.Columns.Add(f.Name, f.Ref != "" || f.Type == "TEXT" ? typeof(string)
                                          : f.Money                       ? typeof(decimal)
                                          : f.Type == "INTEGER"           ? typeof(long)
                                                                          : typeof(double));
            shown.Columns.Add("__index", typeof(int));
            var lookup = new Dictionary<string, Dictionary<string, string>>();
            foreach (var f in t.Fields.Where(f => f.Ref != ""))
            {
                var map = new Dictionary<string, string>();
                foreach (DataRow r in s.Lookup(f, raw.Rows.Cast<DataRow>().Select(r => r[f.Name]).ToArray())
                             .Rows)
                    map[Convert.ToString(r["k"])] = Convert.ToString(r["v"]);
                lookup[f.Name] = map;
            }
            for (int i = 0; i < raw.Rows.Count; i++)
            {
                var r = shown.NewRow();
                foreach (var f in t.Fields)
                {
                    object v = raw.Rows[i][f.Name];
                    string text = v == DBNull.Value ? "" : Convert.ToString(v, CultureInfo.InvariantCulture);
                    if (f.Ref != "")
                    {
                        var map = lookup[f.Name];
                        text = map.ContainsKey(text) ? map[text] : text == "" ? "" : "(недоступная запись)";
                    }
                    else if (f.Money && v != DBNull.Value)
                        text = (Convert.ToDecimal(v) / 100m).ToString("F2", CultureInfo.InvariantCulture);
                    r[f.Name] = v == DBNull.Value                                  ? (object)DBNull.Value
                                : shown.Columns[f.Name].DataType == typeof(string) ? (object)text
                                : f.Money ? Convert.ToDecimal(v) / 100m
                                          : v;
                }
                r["__index"] = i;
                shown.Rows.Add(r);
            }
            grid.DataSource = shown;
            grid.Columns["__index"].Visible = false;
            foreach (var f in t.Fields)
            {
                grid.Columns[f.Name].HeaderText = f.Caption;
                grid.Columns[f.Name].MinimumWidth = f.Pk > 0 ? 80 : 150;
                grid.Columns[f.Name].SortMode = DataGridViewColumnSortMode.Automatic;
                if (grid.Columns[f.Name].Width > 320)
                {
                    grid.Columns[f.Name].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    grid.Columns[f.Name].Width = 320;
                }
            }
            Filter();
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
    void Filter()
    {
        try
        {
            if (shown == null)
                return;
            shown.DefaultView.RowFilter = SearchFilter.Expression(shown.Columns, search.Text);
            info.Text = "Пользователь: " + s.Login + ". Найдено записей: " + shown.DefaultView.Count;
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
    DataRow Selected()
    {
        if (grid.CurrentRow == null)
            throw new Exception("Выберите запись.");
        var row = (DataRowView)grid.CurrentRow.DataBoundItem;
        return raw.Rows[(int)row["__index"]];
    }
    void EditSelected()
    {
        try
        {
            Edit(Selected());
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
    void Edit(DataRow r)
    {
        try
        {
            using (var f = new EditForm(s, t, r)) if (f.ShowDialog(this) == DialogResult.OK) LoadRows();
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
    void Remove()
    {
        try
        {
            var r = Selected();
            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            s.Delete(t, r);
            LoadRows();
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
}
/// <summary>Компонент EditForm информационной системы рекламного агентства.</summary>
public class EditForm : Form
{
    Session s;
    TableDef t;
    DataRow old;
    Dictionary<string, Control> inputs = new Dictionary<string, Control>();
    public EditForm(Session session, TableDef table, DataRow row)
    {
        s = session;
        t = table;
        old = row;
        s.Require(t.Id, old == null ? "w" : "e");
        Ui.Style(this);
        Text = (old == null ? "Добавление — " : "Изменение — ") + t.Title;
        Size = new Size(830, Math.Min(820, 145 + t.Fields.Length * 46));
        var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        int y = 14;
        foreach (var f in t.Fields)
        {
            if (f.Auto)
                continue;
            var label = new Label { Text = f.Caption + (f.Required ? " *" : ""), Left = 14, Top = y + 5,
                                    Width = 340, Height = 36 };
            panel.Controls.Add(label);
            object val = old == null ? Default(f) : old[f.Name];
            Control ctl;
            if (f.Ref != "")
            {
                var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
                                           BindingContext = new BindingContext() };
                var dt = s.Lookup(f, old == null ? new object[0] : new[] { val });
                if (!f.Required)
                {
                    var r = dt.NewRow();
                    r["k"] = DBNull.Value;
                    r["v"] = "— не указано —";
                    dt.Rows.InsertAt(r, 0);
                }
                combo.DisplayMember = "v";
                combo.ValueMember = "k";
                combo.DataSource = dt;
                if (val != DBNull.Value && val != null)
                    combo.SelectedValue = val;
                else
                    combo.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
                ctl = combo;
            }
            else if (f.Date || f.Name == "appointment_at")
            {
                var d = new DateTimePicker { Format = DateTimePickerFormat.Custom,
                                             CustomFormat = f.Name == "appointment_at" ? "yyyy-MM-dd HH:mm:ss"
                                                                                       : "yyyy-MM-dd",
                                             ShowCheckBox = !f.Required };
                DateTime parsed;
                if (val != null && val != DBNull.Value &&
                    DateTime.TryParseExact(val.ToString(),
                                           f.Name == "appointment_at" ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd",
                                           CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                {
                    d.Value = parsed;
                    d.Checked = true;
                }
                else
                {
                    d.Value = DateTime.Today;
                    d.Checked = f.Required;
                }
                ctl = d;
            }
            else if (f.Name == "gender" || f.Name == "state_name" || f.Name == "result_name" ||
                     f.Name == "event_type_name")
            {
                var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                string[] list = f.Name == "gender" ? new[] { "М", "Ж" }
                                : f.Name == "state_name"
                                    ? new[] { "свободен", "в аренде", "ремонт", "арбитраж" }
                                : f.Name == "result_name" ? new[] { "отказ", "согласие" }
                                                          : new[] { "приём", "увольнение", "перевод" };
                c.Items.AddRange(list);
                if (old != null && val != DBNull.Value && !c.Items.Contains(Convert.ToString(val)))
                    c.Items.Add(Convert.ToString(val));
                c.SelectedItem = Convert.ToString(val);
                if (c.SelectedIndex < 0)
                    c.SelectedIndex = 0;
                ctl = c;
            }
            else
            {
                string v = val == null || val == DBNull.Value ? ""
                           : f.Money
                               ? (Convert.ToDecimal(val) / 100m).ToString("F2", CultureInfo.InvariantCulture)
                               : Convert.ToString(val, CultureInfo.InvariantCulture);
                ctl = new TextBox { Text = v, MaxLength = f.Max > 0 ? f.Max : 2000 };
            }
            ctl.SetBounds(360, y, 415, 30);
            panel.Controls.Add(ctl);
            inputs[f.Name] = ctl;
            y += 48;
        }
        var foot = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48,
                                         FlowDirection = FlowDirection.RightToLeft };
        var cancel = Ui.Button("Отмена", (a, b) => Close());
        var save = Ui.Button("Сохранить", (a, b) => Save());
        foot.Controls.AddRange(new Control[] { cancel, save });
        CancelButton = cancel;
        AcceptButton = save;
        Controls.Add(panel);
        Controls.Add(foot);
    }
    object Default(FieldDef f)
    {
        if (f.Ref != "" && s.Employee.HasValue &&
            (f.Name == "manager_id" || f.Name == "responsible_id" || f.Name == "designer_id"))
            return s.Employee.Value;
        if (f.Date)
            return DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (f.Name == "appointment_at")
            return DBNull.Value;
        if (f.Ref != "")
            return DBNull.Value;
        if (f.Type == "INTEGER" || f.Type == "REAL")
            return f.Name == "usable_area" || f.Name == "planned_amount" ? 1 : 0;
        return f.Required ? "" : (object)DBNull.Value;
    }
    void Save()
    {
        try
        {
            var v = new Dictionary<string, object>();
            foreach (var f in t.Fields.Where(f => !f.Auto))
            {
                var c = inputs[f.Name];
                object value;
                if (c is ComboBox)
                {
                    var cb = (ComboBox)c;
                    value = f.Ref != "" ? (cb.SelectedValue ?? DBNull.Value) : (object)cb.Text;
                }
                else if (c is DateTimePicker)
                {
                    var d = (DateTimePicker)c;
                    value = d.ShowCheckBox && !d.Checked
                                ? (object)DBNull.Value
                                : d.Value.ToString(f.Name == "appointment_at" ? "yyyy-MM-dd HH:mm:ss"
                                                                              : "yyyy-MM-dd",
                                                   CultureInfo.InvariantCulture);
                }
                else
                {
                    string text = c.Text.Trim();
                    if (text == "")
                        value = DBNull.Value;
                    else if (f.Money)
                    {
                        decimal money;
                        if (!decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number,
                                              CultureInfo.InvariantCulture, out money) ||
                            money < 0 || decimal.Round(money, 2) != money)
                            throw new Exception("Укажите неотрицательную сумму с точностью до копейки.");
                        value = checked((long)(money * 100));
                    }
                    else if (f.Type == "INTEGER")
                    {
                        long n;
                        if (!long.TryParse(text, out n))
                            throw new Exception("Введите целое число: " + f.Caption);
                        value = n;
                    }
                    else if (f.Type == "REAL")
                    {
                        double n;
                        if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float,
                                             CultureInfo.InvariantCulture, out n) ||
                            double.IsNaN(n) || double.IsInfinity(n))
                            throw new Exception("Введите число: " + f.Caption);
                        value = n;
                    }
                    else
                        value = text;
                }
                v[f.Name] = value;
            }
            s.Save(t, v, old);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
}
}
