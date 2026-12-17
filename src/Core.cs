using System;
using System.IO;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Globalization;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Forms;
using Mono.Data.Sqlite;
namespace Agency
{
internal enum FieldTextFormat { Plain, Phone, PersonName, BankAccount }

/// <summary>Компонент FieldDef информационной системы рекламного агентства.</summary>
public class FieldDef
{
    public string Name, Label, Type, Ref, RefKey;
    public bool Required, Auto;
    public int Pk, Max;
    internal FieldTextFormat TextFormat;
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
            if (Pk > 0 && Ref == "" && Type == "INTEGER")
                return "Код";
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
        return Login(login, password, "Неверный логин или пароль.");
    }
    internal static Session Login(string login, string password, string incorrectCredentialsMessage)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            throw new Exception(incorrectCredentialsMessage);
        var t = Query("SELECT u.user_id,u.password,p.salt,p.iterations FROM lr6_users u LEFT JOIN " +
                      "lr78_password_params p USING(user_id) WHERE u.login=@p0",
                      login.Trim());
        if (t.Rows.Count != 1)
            throw new Exception(incorrectCredentialsMessage);
        var r = t.Rows[0];
        bool legacy = r.IsNull("salt");
        string hash =
            legacy ? Hash(password) : Derive(password, (string)r["salt"], Convert.ToInt32(r["iterations"]));
        if (!Equal(hash, (string)r["password"]))
            throw new Exception(incorrectCredentialsMessage);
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
    internal const string RentalDatesMessage = "Дата начала аренды не может быть позже даты окончания аренды.";
    internal const string OwnerContractDatesMessage = "Дата начала действия не может быть позже даты окончания действия.";
    internal const string BankRequiredMessage = "Выберите банк в поле «Банк», если указан номер счёта.";
    internal const string PartialPaymentDateMessage = "При частичной оплате оставьте поле «Дата полной оплаты» пустым.";
    internal const string FullPaymentDateMessage = "Укажите дату в поле «Дата полной оплаты» после полного расчёта.";

    static readonly Regex PhonePattern = new Regex(
        @"\A\p{Zs}*\+?(?:[0-9]|\([0-9]+\))(?:(?:\p{Zs}*-\p{Zs}*|\p{Zs}*)(?:[0-9]|\([0-9]+\)))*\p{Zs}*\z");
    const string NameWord = @"\p{L}[\p{L}\p{M}]*(?:-\p{L}[\p{L}\p{M}]*)*";
    static readonly Regex PersonNamePattern = new Regex(
        @"\A\p{Zs}*" + NameWord + @"(?:\p{Zs}+" + NameWord + @")+\p{Zs}*\z");
    static readonly Regex SingleNamePattern = new Regex(@"\A\p{Zs}*" + NameWord + @"\p{Zs}*\z");
    internal const string NameNumbersMessage = "В ФИО запрещены цифры.";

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
        Validate(t, values, old);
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
        var args = new List<object>(fields.Length);
        foreach (var f in fields)
        {
            object value = values[f.Name];
            if (f.TextFormat == FieldTextFormat.Phone && value != null && value != DBNull.Value &&
                (old == null || !Equals(value, old[f.Name])))
                value = NormalizePhone(Convert.ToString(value, CultureInfo.InvariantCulture));
            args.Add(value);
        }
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
        Validate(t, v, null);
    }
    static string PhoneDigits(string text)
    {
        return new string(text.Where(IsAsciiDigit).ToArray());
    }
    static bool IsAsciiDigit(char ch) { return ch >= '0' && ch <= '9'; }
    internal static bool ContainsNumber(string text)
    {
        return Enumerable.Range(0, text.Length).Any(i => char.IsNumber(text, i));
    }

    static string PhoneError(string text)
    {
        if (text.Any(char.IsLetter))
            return "Удалите буквы из номера телефона.";
        if (Regex.IsMatch(text, @"[^0-9+()\p{Zs}-]"))
            return "Используйте цифры от 0 до 9, пробелы, скобки, дефисы и «+» в начале.";
        string number = text.TrimStart();
        if (number.LastIndexOf('+') > 0)
            return "Оставьте один знак «+» в начале номера.";

        int digits = text.Count(IsAsciiDigit);
        if (digits == 0)
            return "В номере нет цифр. Укажите номер из 10–15 цифр.";
        if (number[0] == '+' && char.IsWhiteSpace(number[1]))
            return "Уберите пробел после знака «+».";
        if (!PhonePattern.IsMatch(text))
            return "Заключайте в скобки группы цифр и ставьте дефис между группами. Пример — +7 (913) 123-45-67.";
        if (digits < 10 || digits > 15)
            return "Укажите номер из 10–15 цифр. Сейчас указано " + digits + ".";
        return null;
    }

    static string PersonNameError(string text)
    {
        if (PersonNamePattern.IsMatch(text))
            return null;
        if (ContainsNumber(text))
            return NameNumbersMessage;
        if (Regex.IsMatch(text, @"[^\p{L}\p{M}\p{Zs}-]"))
            return "Используйте буквы, пробелы и дефис.";
        if (SingleNamePattern.IsMatch(text))
            return "Укажите фамилию и имя, например Иванов Иван.";
        return "Ставьте дефис только между частями слова, например Иванов-Петров Иван.";
    }

    static string BankAccountError(string text)
    {
        if (text.Any(ch => !IsAsciiDigit(ch)))
            return "Номер счёта должен содержать только цифры от 0 до 9.";
        if (text.Length != 20)
            return "Введите 20 цифр. Сейчас указано " + text.Length + ".";
        return null;
    }
    static string NormalizePhone(string text)
    {
        string digits = PhoneDigits(text);
        if (!text.TrimStart().StartsWith("+", StringComparison.Ordinal))
        {
            if (digits.Length == 10)
                return "+7" + digits;
            if (digits.Length == 11 && digits[0] == '8')
                return "+7" + digits.Substring(1);
        }
        return "+" + digits;
    }
    static void Validate(TableDef t, Dictionary<string, object> v, DataRow old)
    {
        foreach (var f in t.Fields.Where(f => !f.Auto))
        {
            object o;
            if (!v.TryGetValue(f.Name, out o) || o == null)
                o = DBNull.Value;
            if (f.TextFormat != FieldTextFormat.Plain && old != null && Equals(o, old[f.Name]))
                continue;

            string s = o == DBNull.Value ? "" : Convert.ToString(o, CultureInfo.InvariantCulture);
            if (f.Required && string.IsNullOrWhiteSpace(s))
                throw new Exception("Заполните поле «" + f.Caption + "».");
            if (o == DBNull.Value)
                continue;
            if (f.TextFormat != FieldTextFormat.BankAccount && f.Max > 0 && s.Length > f.Max)
                throw new Exception("Сократите значение в поле «" + f.Caption + "» до " + f.Max + " символов.");
            string error = null;
            if (f.TextFormat == FieldTextFormat.Phone)
                error = PhoneError(s);
            else if (f.TextFormat == FieldTextFormat.PersonName)
                error = PersonNameError(s);
            else if (f.TextFormat == FieldTextFormat.BankAccount)
                error = BankAccountError(s);
            if (error != null)
                throw new Exception("Поле «" + f.Caption + "». " + error);
            if (f.Date || f.Name == "appointment_at")
            {
                DateTime dt;
                string fmt = f.Name == "appointment_at" ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd";
                if (!DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.None,
                                            out dt))
                    throw new Exception("Укажите правильную дату в поле «" + f.Caption + "».");
            }
            if ((f.Type == "REAL" || f.Type == "INTEGER") && f.Pk == 0 && f.Ref == "")
            {
                decimal number;
                if (!decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                    throw new Exception("Проверьте число в поле «" + f.Caption + "».");
                if (number < 0)
                    throw new Exception("Укажите число не меньше нуля в поле «" + f.Caption + "».");
            }
        }
        object account, bank;
        if (t.Name == "client" &&
            v.TryGetValue("account_no", out account) && account != null && account != DBNull.Value &&
            (!v.TryGetValue("bank_id", out bank) || bank == null || bank == DBNull.Value))
            throw new Exception(BankRequiredMessage);
        if (v.ContainsKey("tax_id") && v["tax_id"] != null && v["tax_id"] != DBNull.Value)
        {
            string s = v["tax_id"].ToString();
            if ((s.Length != 10 && s.Length != 12) || s.Any(x => x < '0' || x > '9'))
                throw new Exception("ИНН должен содержать 10 или 12 цифр.");
        }
        if (t.Name == "contract_item" && string.CompareOrdinal((string)v["rent_from"], (string)v["rent_to"]) > 0)
            throw new Exception(RentalDatesMessage);
        if (t.Name == "owner_contract" && string.CompareOrdinal((string)v["valid_from"], (string)v["valid_to"]) > 0)
            throw new Exception(OwnerContractDatesMessage);
        if (t.Name == "payment")
        {
            decimal planned = Convert.ToDecimal(v["planned_amount"], CultureInfo.InvariantCulture);
            decimal paid = Convert.ToDecimal(v["paid_amount"], CultureInfo.InvariantCulture);
            object date;
            bool hasDate = v.TryGetValue("paid_on", out date) && date != null && date != DBNull.Value;
            if (paid < planned && hasDate)
                throw new Exception(PartialPaymentDateMessage);
            if (planned > 0 && paid == planned && !hasDate)
                throw new Exception(FullPaymentDateMessage);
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
    internal const int MinFontSize = 9, MaxFontSize = 16;
    internal static readonly CultureInfo MoneyCulture = CultureInfo.GetCultureInfo("ru-RU");
    static readonly string SettingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "agency.settings");
    static int fontSize = ReadFontSize();

    static int ReadFontSize()
    {
        try
        {
            int size;
            if (int.TryParse(File.ReadAllText(SettingsPath), NumberStyles.Integer, CultureInfo.InvariantCulture,
                             out size) && size >= MinFontSize && size <= MaxFontSize)
                return size;
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return 10;
    }
    internal static int FontSize { get { return fontSize; } }

    internal static void SaveFontSize(int size)
    {
        string temp = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, size.ToString(CultureInfo.InvariantCulture));
            if (File.Exists(SettingsPath))
                File.Replace(temp, SettingsPath, null);
            else
                File.Move(temp, SettingsPath);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
        fontSize = size;
        foreach (Form open in Application.OpenForms)
            open.Font = new Font(open.Font.FontFamily, size, open.Font.Style);
    }
    public static void Style(Form f)
    {
        f.Font = new Font("DejaVu Sans", fontSize);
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
        // The application uses plain Exception for prepared user messages.
        if (e.GetType() == typeof(Exception))
            return e.Message;
        var dbError = e as SqliteException;
        if (dbError == null)
            return "Не удалось выполнить действие. Повторите попытку.";

        if (dbError.ErrorCode == SQLiteErrorCode.Busy || dbError.ErrorCode == SQLiteErrorCode.Locked)
            return "База данных занята. Повторите действие через несколько секунд.";
        string m = e.Message;
        if (m.Contains("FOREIGN KEY"))
            return "Запись связана с другими данными. Сначала измените или удалите зависимые записи.";
        if (m.Contains("UNIQUE constraint failed:") || m.Contains("NOT NULL constraint failed:"))
        {
            var captions = Regex.Matches(m.Substring(m.LastIndexOf(':') + 1), @"(\w+)\.(\w+)")
                .Cast<Match>().Select(match =>
                {
                    var table = Catalog.Named(match.Groups[1].Value);
                    return table == null ? null : table.Fields.FirstOrDefault(x => x.Name == match.Groups[2].Value);
                }).Where(field => field != null).Select(field => "«" + field.Caption + "»").ToArray();
            if (m.Contains("NOT NULL constraint failed:"))
                return captions.Length > 0 ? "Заполните поле " + captions[0] + "."
                                           : "Заполните все обязательные поля.";
            return captions.Length > 0 ? "Такие значения уже есть. Проверьте поля " + string.Join(", ", captions) + "."
                                       : "Такая запись уже существует. Проверьте введённые данные.";
        }
        if (m.Contains("overlap") || m.Contains("Период аренды щита пересекается"))
            return "Щит уже арендован в выбранный период.";
        if (m.Contains("ck_client_account_has_bank"))
            return Session.BankRequiredMessage;
        if (m.Contains("ck_contract_item_rent_dates"))
            return Session.RentalDatesMessage;
        if (m.Contains("ck_owner_contract_valid_dates"))
            return Session.OwnerContractDatesMessage;
        if (m.Contains("ck_payment_settlement_date"))
            return Session.PartialPaymentDateMessage + " " + Session.FullPaymentDateMessage;
        if (m.Contains("CHECK constraint"))
            return "Проверьте введённые даты и числа. Значения должны соответствовать условиям записи.";
        return "Не удалось выполнить действие с базой данных. Повторите попытку.";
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
        var grid = new DataGridView { Dock = DockStyle.Fill,
                                  ReadOnly = true,
                                  AllowUserToAddRows = false,
                                  AllowUserToDeleteRows = false,
                                  SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                                  MultiSelect = false,
                                  AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                                  ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                                  ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.False },
                                  BackgroundColor = Color.White,
                                  RowHeadersVisible = false,
                                  AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells };
        grid.FontChanged += (a, b) => grid.ColumnHeadersDefaultCellStyle.Font = grid.Font;
        return grid;
    }
    internal static void FitColumn(DataGridViewColumn column, int minimumWidth, bool money)
    {
        if (money)
        {
            column.DefaultCellStyle.Format = "N2";
            column.DefaultCellStyle.FormatProvider = MoneyCulture;
            minimumWidth = Math.Max(minimumWidth,
                                    column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.DisplayedCells, false));
        }
        int headerWidth = column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.ColumnHeader, false);
        column.MinimumWidth = Math.Max(minimumWidth, headerWidth);
        column.Width = column.MinimumWidth;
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
        grid.FontChanged += (a, b) => Configure();
        Ui.Style(this);
        Text = t.Title;
        Size = new Size(1120, 650);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, MinimumSize = new Size(0, 48) };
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
        if (t.Name == "contract_item")
            bar.Controls.Add(Ui.Button("Фото", (a, b) => ShowPhoto()));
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
            col.SortMode = DataGridViewColumnSortMode.Automatic;
            Ui.FitColumn(col, f.Pk > 0 && f.Ref == "" ? 90 : 150, f.Money);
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
                    r[f.Name] = v == DBNull.Value                                  ? (object)DBNull.Value
                                : shown.Columns[f.Name].DataType == typeof(string) ? (object)text
                                : f.Money ? Convert.ToDecimal(v) / 100m
                                          : v;
                }
                r["__index"] = i;
                shown.Rows.Add(r);
            }
            grid.DataSource = shown;
            Configure();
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
    void ShowPhoto()
    {
        try
        {
            s.Require(t.Id, "r");
            string path = Convert.ToString(Selected()["photo_uri"]).Trim();
            if (path.Length == 0)
                throw new Exception("У выбранной позиции договора нет фотографии.");
            path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                          path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar)));
            if (!File.Exists(path))
                throw new Exception("Файл фотографии не найден. Проверьте путь в позиции договора.");
            using (var photo = Image.FromFile(path))
            using (var viewer = new Form { Text = "Фото щита", ClientSize = new Size(900, 600) })
            {
                Ui.Style(viewer);
                viewer.StartPosition = FormStartPosition.CenterParent;
                viewer.Controls.Add(new PictureBox { Image = photo, Dock = DockStyle.Fill,
                                                     SizeMode = PictureBoxSizeMode.Zoom });
                viewer.ShowDialog(this);
            }
        }
        catch (ArgumentException)
        {
            Ui.Notice("Не удалось открыть фотографию. Проверьте путь и формат файла.", "Проверка данных", true);
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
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
        int nameFieldCount = t.Fields.Count(f => f.TextFormat == FieldTextFormat.PersonName);
        Size = new Size(830, Math.Min(820, 145 + t.Fields.Length * 46 + nameFieldCount * 22));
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
                               ? (Convert.ToDecimal(val) / 100m).ToString("N2", Ui.MoneyCulture)
                               : Convert.ToString(val, CultureInfo.InvariantCulture);
                var input = new TextBox { Text = v, MaxLength = f.Max > 0 ? f.Max : 2000 };
                ctl = input;
            }
            ctl.SetBounds(360, y, 415, 30);
            panel.Controls.Add(ctl);
            inputs[f.Name] = ctl;
            if (f.TextFormat == FieldTextFormat.PersonName)
            {
                var nameError = new Label { ForeColor = Color.Firebrick, AutoSize = true,
                                           Left = ctl.Left, Top = ctl.Bottom + 3 };
                panel.Controls.Add(nameError);
                RejectNumbers((TextBox)ctl, nameError);
                y += 22;
            }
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
    static void RejectNumbers(TextBox input, Label error)
    {
        string previous = input.Text;
        input.KeyPress += (a, args) =>
        {
            if (char.IsNumber(args.KeyChar))
            {
                args.Handled = true;
                error.Text = Session.NameNumbersMessage;
            }
        };
        input.TextChanged += (a, b) =>
        {
            string text = input.Text;
            if (text == previous)
                return;
            if (Session.ContainsNumber(text))
            {
                int caret = Math.Min(input.SelectionStart, previous.Length);
                input.Text = previous;
                input.SelectionStart = caret;
                error.Text = Session.NameNumbersMessage;
                return;
            }
            previous = text;
            error.Text = "";
        };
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
                if (f.TextFormat != FieldTextFormat.Plain && old != null &&
                    c.Text == Convert.ToString(old[f.Name], CultureInfo.InvariantCulture))
                {
                    value = old[f.Name];
                }
                else if (c is ComboBox)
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
                    string text = f.TextFormat == FieldTextFormat.Plain || f.TextFormat == FieldTextFormat.BankAccount
                        ? c.Text.Trim() : c.Text;
                    if (text == "")
                        value = DBNull.Value;
                    else if (f.Money)
                    {
                        decimal money;
                        string amount = text.Replace(" ", "").Replace("\u00a0", "").Replace("\u202f", "").Replace(',', '.');
                        if (!decimal.TryParse(amount, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                              CultureInfo.InvariantCulture, out money) ||
                            money < 0 || money > long.MaxValue / 100m || decimal.Round(money, 2) != money)
                            throw new Exception("Проверьте поле «" + f.Caption +
                                                "». Укажите неотрицательную сумму с точностью до копейки.");
                        value = (long)(money * 100);
                    }
                    else if (f.Type == "INTEGER")
                    {
                        long n;
                        if (!long.TryParse(text, out n))
                            throw new Exception("Введите целое число в поле «" + f.Caption + "».");
                        value = n;
                    }
                    else if (f.Type == "REAL")
                    {
                        double n;
                        if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float,
                                             CultureInfo.InvariantCulture, out n) ||
                            double.IsNaN(n) || double.IsInfinity(n))
                            throw new Exception("Введите число в поле «" + f.Caption + "».");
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
