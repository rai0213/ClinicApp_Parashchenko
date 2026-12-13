namespace ClinicApp.Parashchenko.WPF.Views;

public class DoctorDetailsWindowParashchenko : ClinicWindow
{
    public DoctorDetailsWindowParashchenko(Doctor d,Service? s):base(d.Name)
    {
        Add(Picture(d.PhotoPath,true),LabelText($"{d.Specialty} • Стаж: {d.ExperienceYears} г.",true),
            LabelText(d.Qualification),LabelText(d.Description),LabelText("Услуги",true));
        foreach(var item in ServiceService.GetAll(d.Id))Add(LabelText(item.ToString()));
        if(App.CurrentUser?.Role=="patient")Add(Btn("Записаться",()=>Open(new BookingWindowParashchenko(d,s)),true));
    }
}
