using Agency;
namespace Agency.Modules
{
/// <summary>Компонент Entries информационной системы рекламного агентства.</summary>
public static class Entries
{
    /// <summary>Открывает настройку прав существующих пользователей.</summary>
    public static void OpenPermissions(Session s)
    {
        using (var form = new PermissionsForm(s)) form.ShowDialog();
    }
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
