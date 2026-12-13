namespace ClinicApp.Parashchenko.WPF.Views;

public class ProfileWindowParashchenko : ClinicWindow
{
    public ProfileWindowParashchenko() : base("Мой профиль")
    {
        var user=App.CurrentUser!;
        Add(LabelText(user.Name,true),LabelText($"Логин: {user.Login}"),LabelText(user.Email),
            Btn("История приёмов",()=>Open(new HistoryWindowParashchenko()),true));
    }
}
