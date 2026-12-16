using Agency;
namespace Agency.Modules
{
/// <summary>Компонент Entries информационной системы рекламного агентства.</summary>
public static class Entries
{
    public static void ShowContents(Session s)
    {
        Support.Help(s);
    }
    public static void ShowAbout(Session s)
    {
        Support.About(s);
    }
}
}
