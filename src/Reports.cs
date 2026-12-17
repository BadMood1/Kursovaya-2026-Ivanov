using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Data;
using System.Text;
using System.Xml;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
namespace Agency
{
/// <summary>Компонент Reports информационной системы рекламного агентства.</summary>
public static class Reports
{
    public static string Sql(Session s, int id)
    {
        string cc = s.Scope("customer_contract", "c"), cl = s.Scope("client", "c"),
               ch = s.Scope("contact_history", "h");
        switch (id)
        {
        case 50:
            return @"SELECT b.registration_no AS [Регистрационный номер щита],d.district_name AS [Район],st.street_name||', " +
                   @"'||b.address_details AS [Адрес],b.location_description AS " +
                   @"[Местоположение],b.usable_area AS [Площадь, м²] FROM billboard b JOIN district d " +
                   @"USING(district_id) JOIN street st USING(street_id) JOIN billboard_state bs " +
                   @"USING(state_id) WHERE bs.state_name IN ('свободен','в аренде') AND NOT EXISTS(SELECT 1 FROM " +
                   @"contract_item i WHERE i.billboard_no=b.registration_no AND i.rent_from<=@p1 AND " +
                   @"i.rent_to>=@p0) ORDER BY d.district_name,b.registration_no";
        case 51:
            return @"SELECT c.contract_no AS [Договор],cl.organization_name AS [Клиент],p.due_on AS [Срок " +
                   @"оплаты],p.planned_amount/100.0 AS [Начислено, руб.],p.paid_amount/100.0 AS [Оплачено, " +
                   @"руб.],(p.planned_amount-p.paid_amount)/100.0 AS [Долг, руб.] FROM payment p JOIN " +
                   @"customer_contract c USING(contract_id) JOIN client cl USING(client_id) WHERE " +
                   @"p.due_on<=@p1 AND p.paid_amount<p.planned_amount AND " +
                   cc + " ORDER BY p.due_on";
        case 52:
            return @"SELECT st.status_name AS [Статус],count(c.client_id) AS [Количество клиентов] FROM " +
                   @"client_status st LEFT JOIN client c ON c.status_id=st.status_id AND " +
                   cl + " GROUP BY st.status_id,st.status_name ORDER BY st.status_name";
        case 53:
            return @"SELECT c.contract_no AS [Договор],c.signed_on AS [Дата " +
                   @"подписания],cl.organization_name AS [Клиент],e.full_name AS " +
                   @"[Ответственный],c.total_cost/100.0 AS [Стоимость, руб.] FROM customer_contract c JOIN " +
                   @"client cl USING(client_id) JOIN employee e ON e.employee_id=c.responsible_id WHERE " +
                   @"strftime('%Y-%m',c.signed_on)=substr(@p0,1,7) AND " +
                   cc + " ORDER BY c.signed_on";
        case 54:
            return @"SELECT strftime('%Y',c.signed_on) AS [Год],strftime('%m',c.signed_on) AS " +
                   @"[Месяц],count(*) AS [Договоров],sum(c.total_cost)/100.0 AS [Стоимость, руб.] FROM " +
                   @"customer_contract c WHERE c.signed_on BETWEEN @p0 AND @p1 AND " +
                   cc + " GROUP BY strftime('%Y-%m',c.signed_on) ORDER BY strftime('%Y-%m',c.signed_on)";
        case 55:
            return @"SELECT cl.organization_name AS [Клиент],e.full_name AS [Менеджер],count(*) AS " +
                   @"[Контактов],sum(CASE WHEN r.result_name='согласие' THEN 1 ELSE 0 END) AS " +
                   @"[Согласий],sum(CASE WHEN r.result_name='отказ' THEN 1 ELSE 0 END) AS [Отказов] FROM " +
                   @"contact_history h JOIN client cl USING(client_id) JOIN employee e ON " +
                   @"e.employee_id=h.manager_id JOIN contact_result r USING(result_id) WHERE " +
                   @"h.contact_date BETWEEN @p0 AND @p1 AND " +
                   ch + " GROUP BY cl.client_id,e.employee_id ORDER BY cl.organization_name";
        case 56:
            return @"SELECT c.contract_no AS [Договор],i.billboard_no AS [Регистрационный номер щита],count(*) AS [Незавершённых " +
                   @"работ],sum(w.estimated_hours) AS [План, часов],sum(w.work_cost)/100.0 AS [Стоимость, " +
                   @"руб.] FROM design_work w JOIN contract_item i USING(item_id) JOIN customer_contract c " +
                   @"USING(contract_id) WHERE w.completed_on IS NULL AND (" +
                   cc + " OR " + s.Scope("design_work", "w") + ")" +
                   " GROUP BY c.contract_id,i.billboard_no ORDER BY c.contract_no,i.billboard_no";
        default:
            throw new Exception("Неизвестный документ.");
        }
    }
    public static DataTable Run(Session s, int id, DateTime from, DateTime to)
    {
        s.Require(id, "r");
        if (new[] { 50, 54, 55 }.Contains(id) && from.Date > to.Date)
            throw new Exception("Дата начала периода не может быть позже даты окончания периода.");
        return Db.Query(Sql(s, id), from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }
    public static void Csv(DataTable t, string file)
    {
        ExportFile(t, file, false);
    }
    public static void Xlsx(DataTable t, string file)
    {
        ExportFile(t, file, true);
    }
    public static void ExportFile(DataTable t, string file, bool excel)
    {
        if (t == null)
            throw new Exception("Сначала сформируйте документ кнопкой «Показать».");
        string full = Path.GetFullPath(file);
        string ext = excel ? ".xlsx" : ".csv";
        if (!string.Equals(Path.GetExtension(full), ext, StringComparison.OrdinalIgnoreCase))
            throw new Exception("Для этого экспорта выберите файл с расширением " + ext + ".");
        if (string.Equals(full, Path.GetFullPath(Db.PathName),
                          Environment.OSVersion.Platform == PlatformID.Win32NT
                              ? StringComparison.OrdinalIgnoreCase
                              : StringComparison.Ordinal))
            throw new Exception("Нельзя сохранять документ поверх рабочей базы данных.");
        string temp =
            Path.Combine(Path.GetDirectoryName(full), ".agency_export_" + Guid.NewGuid().ToString("N") + ext);
        try
        {
            if (excel)
                WriteXlsx(t, temp);
            else
                WriteCsv(t, temp);
            if (File.Exists(full))
                File.Replace(temp, full, null);
            else
                File.Move(temp, full);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }
    static void WriteCsv(DataTable t, string file)
    {
        using (var w = new StreamWriter(file, false, new UTF8Encoding(true)))
        {
            Func<string, string> quote = x => "\"" + x.Replace("\"", "\"\"") + "\"";
            w.WriteLine(string.Join(";", t.Columns.Cast<DataColumn>().Select(c => quote(c.ColumnName))));
            foreach (DataRow r in t.Rows)
                w.WriteLine(string.Join(
                    ";", r.ItemArray.Select(o => quote(Convert.ToString(o, CultureInfo.InvariantCulture)))));
        }
    }
    static string XmlText(string text)
    {
        var b = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];
            if (char.IsHighSurrogate(ch) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                b.Append(ch);
                b.Append(text[++i]);
            }
            else if (XmlConvert.IsXmlChar(ch))
                b.Append(ch);
            else
                b.Append('\ufffd');
        }
        return b.ToString();
    }
    static void Part(ZipArchive z, string name, string text)
    {
        var e = z.CreateEntry(name);
        using (var w = new StreamWriter(e.Open(), new UTF8Encoding(false))) w.Write(text);
    }
    internal static bool IsMoneyColumn(string name)
    {
        return name.EndsWith(", руб.", StringComparison.Ordinal);
    }
    static void WriteXlsx(DataTable t, string file)
    {
        using (var fs = File.Create(file)) using (var z = new ZipArchive(fs, ZipArchiveMode.Create))
        {
            Part(z, "[Content_Types].xml",
                 "<?xml version=\"1.0\"?><Types " +
                 "xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default " +
                 "Extension=\"rels\" " +
                 "ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default " +
                 "Extension=\"xml\" ContentType=\"application/xml\"/><Override " +
                 "PartName=\"/xl/workbook.xml\" " +
                 "ContentType=\"application/" +
                 "vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override " +
                 "PartName=\"/xl/worksheets/sheet1.xml\" " +
                 "ContentType=\"application/" +
                 "vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                 "<Override PartName=\"/xl/styles.xml\" " +
                 "ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
            Part(z, "_rels/.rels",
                 "<Relationships " +
                 "xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship " +
                 "Id=\"rId1\" " +
                 "Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/" +
                 "officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
            Part(z, "xl/workbook.xml",
                 "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" " +
                 "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/" +
                 "relationships\"><sheets><sheet name=\"Документ\" sheetId=\"1\" " +
                 "r:id=\"rId1\"/></sheets></workbook>");
            Part(z, "xl/_rels/workbook.xml.rels",
                 "<Relationships " +
                 "xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship " +
                 "Id=\"rId1\" " +
                 "Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" " +
                 "Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" " +
                 "Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" " +
                 "Target=\"styles.xml\"/></Relationships>");
            Part(z, "xl/styles.xml",
                 "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                 "<fonts count=\"1\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
                 "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill>" +
                 "<fill><patternFill patternType=\"gray125\"/></fill></fills><borders count=\"1\"><border/></borders>" +
                 "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                 "<cellXfs count=\"2\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                 "<xf numFmtId=\"4\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                 "</cellXfs><cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/>" +
                 "</cellStyles></styleSheet>");
            var entry = z.CreateEntry("xl/worksheets/sheet1.xml");
            using (var stream = entry.Open()) using (
                var w =
                    XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false) }))
            {
                string ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                w.WriteStartDocument();
                w.WriteStartElement("worksheet", ns);
                w.WriteStartElement("sheetData", ns);
                for (int ri = -1; ri < t.Rows.Count; ri++)
                {
                    w.WriteStartElement("row", ns);
                    for (int ci = 0; ci < t.Columns.Count; ci++)
                    {
                        object v = ri < 0 ? t.Columns[ci].ColumnName : t.Rows[ri][ci];
                        w.WriteStartElement("c", ns);
                        bool number = ri >= 0 && (v is long || v is int || v is double || v is decimal);
                        if (!number)
                            w.WriteAttributeString("t", "inlineStr");
                        if (number)
                        {
                            if (IsMoneyColumn(t.Columns[ci].ColumnName))
                                w.WriteAttributeString("s", "1");
                            w.WriteElementString("v", ns, Convert.ToString(v, CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            w.WriteStartElement("is", ns);
                            w.WriteStartElement("t", ns);
                            w.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace",
                                                   "preserve");
                            w.WriteString(XmlText(Convert.ToString(v)));
                            w.WriteEndElement();
                            w.WriteEndElement();
                        }
                        w.WriteEndElement();
                    }
                    w.WriteEndElement();
                }
                w.WriteEndElement();
                w.WriteEndElement();
                w.WriteEndDocument();
            }
        }
    }
}
/// <summary>Компонент ReportForm информационной системы рекламного агентства.</summary>
public class ReportForm : Form
{
    Session s;
    int id;
    DataGridView grid = Ui.Grid();
    DataTable result;
    DateTimePicker from = new DateTimePicker { Format = DateTimePickerFormat.Custom,
                                               CustomFormat = "yyyy-MM-dd", Width = 125 },
                   to = new DateTimePicker { Format = DateTimePickerFormat.Custom,
                                             CustomFormat = "yyyy-MM-dd", Width = 125 };
    Button csvButton, xlsxButton;
    TextBox filter = new TextBox { Width = 150 };
    Label status = new Label { Dock = DockStyle.Bottom, Height = 30 };
    public ReportForm(Session session, int menu)
    {
        s = session;
        id = menu;
        grid.DataBindingComplete += (a, b) => ConfigureGrid();
        grid.FontChanged += (a, b) => ConfigureGrid();
        s.Require(id, "r");
        Ui.Style(this);
        Text = Convert.ToString(Db.Scalar("SELECT menu_name FROM lr6_menu WHERE menu_item_id=@p0", id));
        Size = new Size(1120, 650);
        from.Value = new DateTime(DateTime.Today.Year, 1, 1);
        to.Value = DateTime.Today;
        if (id == 53)
            from.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        csvButton = Ui.Button("CSV", (a, b) => Export(false));
        xlsxButton = Ui.Button("Excel", (a, b) => Export(true));
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 90 };
        bar.Controls.AddRange(new Control[] {
            new Label { Text = "С:", AutoSize = true }, from, new Label { Text = "По:", AutoSize = true }, to,
            Ui.Button("Показать", (a, b) => RefreshData()), csvButton, xlsxButton,
            Ui.Button("SQL",
                      (a, b) =>
                      {
                          using (var f = new Form { Text = "SQL документа", Size = new Size(950, 520) })
                          {
                              Ui.Style(f);
                              f.Controls.Add(new TextBox { Multiline = true, ReadOnly = true,
                                                           Dock = DockStyle.Fill, ScrollBars = ScrollBars.Both,
                                                           Text = Reports.Sql(s, id),
                                                           Font = new Font("DejaVu Sans Mono", f.Font.Size) });
                              f.ShowDialog(this);
                          }
                      }),
            new Label { Text = "Поиск в результате:", AutoSize = true }, filter,
            Ui.Button("Найти", (a, b) => Filter())
        });
        Controls.Add(grid);
        Controls.Add(bar);
        Controls.Add(status);
        from.Enabled = new[] { 50, 53, 54, 55 }.Contains(id);
        to.Enabled = new[] { 50, 51, 54, 55 }.Contains(id);
        from.ValueChanged += (a, b) => InvalidateResult();
        to.ValueChanged += (a, b) => InvalidateResult();
        filter.KeyDown += (a, b) =>
        {
            if (b.KeyCode == Keys.Enter)
            {
                Filter();
                b.SuppressKeyPress = true;
            }
        };
        RefreshData();
    }
    void InvalidateResult()
    {
        result = null;
        grid.DataSource = null;
        csvButton.Enabled = false;
        xlsxButton.Enabled = false;
        status.Text = "Параметры изменены. Нажмите «Показать».";
    }
    void ConfigureGrid()
    {
        if (result == null)
            return;
        foreach (DataGridViewColumn col in grid.Columns)
        {
            col.HeaderText = result.Columns[col.DataPropertyName].Caption;
            col.SortMode = DataGridViewColumnSortMode.Automatic;
            Ui.FitColumn(col, 150, Reports.IsMoneyColumn(col.HeaderText));
        }
    }
    public void RefreshData()
    {
        try
        {
            var data = Reports.Run(s, id, from.Value, to.Value);
            // DataView uses commas to split sort keys, including keys made from SQL column headings.
            foreach (DataColumn column in data.Columns)
            {
                column.Caption = column.ColumnName;
                column.ColumnName = "column_" + column.Ordinal.ToString(CultureInfo.InvariantCulture);
            }
            result = data;
            grid.DataSource = result;
            ConfigureGrid();
            Filter();
            csvButton.Enabled = true;
            xlsxButton.Enabled = true;
        }
        catch (Exception e)
        {
            InvalidateResult();
            Ui.Error(e);
        }
    }
    void Filter()
    {
        try
        {
            if (result == null)
                return;
            result.DefaultView.RowFilter = SearchFilter.Expression(result.Columns, filter.Text);
            status.Text = "Строк: " + result.DefaultView.Count +
                          (". Для «Договоров текущего месяца» используется месяц даты «С». Свободные щиты " +
                           "проверяются на весь период.");
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
    void Export(bool excel)
    {
        try
        {
            s.Require(id, "r");
            if (result == null)
                throw new Exception("Сначала сформируйте документ кнопкой «Показать».");
            using (var dlg = new SaveFileDialog {
                Filter = excel ? "Excel (*.xlsx)|*.xlsx" : "CSV (*.csv)|*.csv",
                FileName = "Документ_" + id + (excel ? ".xlsx" : ".csv")
            }) if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var dt = ExportRows();
                if (excel)
                    Reports.Xlsx(dt, dlg.FileName);
                else
                    Reports.Csv(dt, dlg.FileName);
                Ui.Notice("Файл сохранён: " + dlg.FileName, "Экспорт");
            }
        }
        catch (Exception e)
        {
            Ui.Error(e);
        }
    }
    DataTable ExportRows()
    {
        var data = result.DefaultView.ToTable();
        foreach (DataColumn column in data.Columns)
            column.ColumnName = result.Columns[column.Ordinal].Caption;
        return data;
    }
}
}
