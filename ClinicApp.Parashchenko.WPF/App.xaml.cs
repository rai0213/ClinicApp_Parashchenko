namespace ClinicApp.Parashchenko.WPF;

public partial class App : Application
{
    public static User? CurrentUser { get; internal set; }
    public static int PatientId => CurrentUser is { Role: "patient" } u ? u.Id :
        throw new InvalidOperationException("Войдите как пациент.");
    public static void RequireAdmin()
    {
        if (CurrentUser?.Role != "admin") throw new InvalidOperationException("Доступ только для администратора.");
    }
    public App() => DefaultTypeMap.MatchNamesWithUnderscores = true;
}
