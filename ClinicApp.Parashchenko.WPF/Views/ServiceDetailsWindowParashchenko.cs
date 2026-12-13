namespace ClinicApp.Parashchenko.WPF.Views;

public class ServiceDetailsWindowParashchenko : ClinicWindow
{
    public ServiceDetailsWindowParashchenko(Service service):base(service.Name)
    {
        Add(Picture(service.PhotoPath),LabelText(service.Description),
            LabelText($"{service.Price:N2} ₽  •  {service.DurationMin} мин",true),LabelText("Специалисты",true));
        var doctors=DoctorService.GetAll(service.Id);
        if(doctors.Count==0)Add(LabelText("Врачи пока не назначены."));
        foreach(var d in doctors)Add(DoctorsWindowParashchenko.DoctorCard(this,d,service));
    }
}
