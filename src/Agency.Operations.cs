using Agency;
namespace Agency.Modules
{
/// <summary>Компонент Entries информационной системы рекламного агентства.</summary>
public static class Entries
{
    public static void OpenClients(Session s)
    {
        Ui.OpenTable(s, 1);
    }
    public static void OpenContacts(Session s)
    {
        Ui.OpenTable(s, 2);
    }
    public static void OpenContracts(Session s)
    {
        Ui.OpenTable(s, 3);
    }
    public static void OpenBillboards(Session s)
    {
        Ui.OpenTable(s, 4);
    }
    public static void OpenDesignWorks(Session s)
    {
        Ui.OpenTable(s, 5);
    }
    public static void OpenPayments(Session s)
    {
        Ui.OpenTable(s, 6);
    }
    public static void OpenEmployees(Session s)
    {
        Ui.OpenTable(s, 7);
    }
    public static void OpenPersonnelEvents(Session s)
    {
        Ui.OpenTable(s, 8);
    }
    public static void OpenOwnerContracts(Session s)
    {
        Ui.OpenTable(s, 9);
    }
    public static void OpenManagerDistricts(Session s)
    {
        Ui.OpenTable(s, 10);
    }
    public static void OpenContractItems(Session s)
    {
        Ui.OpenTable(s, 11);
    }
    public static void OpenOwners(Session s)
    {
        Ui.OpenTable(s, 12);
    }
}
}
