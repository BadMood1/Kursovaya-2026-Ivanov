using Agency;
namespace Agency.Modules
{
/// <summary>Компонент Entries информационной системы рекламного агентства.</summary>
public static class Entries
{
    public static void ShowFreeBillboards(Session s)
    {
        new ReportForm(s, 50).ShowDialog();
    }
    public static void ShowPaymentViolations(Session s)
    {
        new ReportForm(s, 51).ShowDialog();
    }
    public static void ShowClientStatistics(Session s)
    {
        new ReportForm(s, 52).ShowDialog();
    }
    public static void ShowCurrentContracts(Session s)
    {
        new ReportForm(s, 53).ShowDialog();
    }
    public static void ShowContractDynamics(Session s)
    {
        new ReportForm(s, 54).ShowDialog();
    }
    public static void ShowManagerEvents(Session s)
    {
        new ReportForm(s, 55).ShowDialog();
    }
    public static void ShowUnfinishedDesign(Session s)
    {
        new ReportForm(s, 56).ShowDialog();
    }
}
}
