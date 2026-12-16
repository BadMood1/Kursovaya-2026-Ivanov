using Agency;
namespace Agency.Modules
{
/// <summary>Компонент Entries информационной системы рекламного агентства.</summary>
public static class Entries
{
    public static void OpenSettings(Session s)
    {
        Support.Settings(s);
    }
    public static void ChangePassword(Session s)
    {
        new PasswordForm(s).ShowDialog();
    }
}
}
