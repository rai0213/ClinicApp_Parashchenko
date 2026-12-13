namespace ClinicApp.Parashchenko.WPF.Views;

public class AdminServicesWindowParashchenko : AdminTable<Service>
{
    public AdminServicesWindowParashchenko():base("Управление услугами",()=>ServiceService.GetAll(),
        s=>new ServiceEditWindowParashchenko(s),s=>ServiceService.Delete(s.Id),
        (" № ","Id"),(" Название ","Name"),(" Категория ","Category"),(" Цена, ₽ ","Price"),(" Минуты ","DurationMin"))
    {
        Add(LabelText("Назначить услугу врачу можно в разделе «Изменить врачей»."));
    }
}
