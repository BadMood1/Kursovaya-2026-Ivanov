using Agency;
namespace Agency.Modules
{
/// <summary>Компонент Entries информационной системы рекламного агентства.</summary>
public static class Entries
{
    public static void OpenBanks(Session s)
    {
        Ui.OpenTable(s, 20);
    }
    public static void OpenBillboardTypes(Session s)
    {
        Ui.OpenTable(s, 21);
    }
    public static void OpenBillboardStates(Session s)
    {
        Ui.OpenTable(s, 22);
    }
    public static void OpenDistricts(Session s)
    {
        Ui.OpenTable(s, 23);
    }
    public static void OpenStreets(Session s)
    {
        Ui.OpenTable(s, 24);
    }
    public static void OpenLegalForms(Session s)
    {
        Ui.OpenTable(s, 25);
    }
    public static void OpenClientStatuses(Session s)
    {
        Ui.OpenTable(s, 26);
    }
    public static void OpenContactResults(Session s)
    {
        Ui.OpenTable(s, 27);
    }
    public static void OpenPaymentKinds(Session s)
    {
        Ui.OpenTable(s, 28);
    }
    public static void OpenPositions(Session s)
    {
        Ui.OpenTable(s, 29);
    }
    public static void OpenProfessions(Session s)
    {
        Ui.OpenTable(s, 30);
    }
    public static void OpenSpecialties(Session s)
    {
        Ui.OpenTable(s, 31);
    }
    public static void OpenQualifications(Session s)
    {
        Ui.OpenTable(s, 32);
    }
    public static void OpenDepartments(Session s)
    {
        Ui.OpenTable(s, 33);
    }
    public static void OpenPersonnelEventTypes(Session s)
    {
        Ui.OpenTable(s, 34);
    }
    public static void OpenDocumentTypes(Session s)
    {
        Ui.OpenTable(s, 35);
    }
}
}
