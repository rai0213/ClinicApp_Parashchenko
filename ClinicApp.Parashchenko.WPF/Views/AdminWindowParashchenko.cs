namespace ClinicApp.Parashchenko.WPF.Views;

public class AdminWindowParashchenko : ClinicWindow
{
    public AdminWindowParashchenko():base("Админ-панель")
    {
        App.RequireAdmin();
        Add(Btn("Управление услугами",()=>Open(new AdminServicesWindowParashchenko()),true),
            Btn("Управление врачами",()=>Open(new AdminDoctorsWindowParashchenko())),
            Btn("Расписание врачей",()=>Open(new ScheduleWindowParashchenko())),
            Btn("Все записи пациентов",()=>Open(new HistoryWindowParashchenko())));
    }
}
