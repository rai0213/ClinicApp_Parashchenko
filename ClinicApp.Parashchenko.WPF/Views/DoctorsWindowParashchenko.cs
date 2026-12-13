namespace ClinicApp.Parashchenko.WPF.Views;

public class DoctorsWindowParashchenko : ClinicWindow
{
    public DoctorsWindowParashchenko():base("Врачи клиники")
    {
        foreach(var d in DoctorService.GetAll())Add(DoctorCard(this,d,null));
    }
    public static Border DoctorCard(Window parent,Doctor d,Service? s)
    {
        var actions=Row(Btn("О враче",()=>new DoctorDetailsWindowParashchenko(d,s){Owner=parent}.ShowDialog()));
        if(App.CurrentUser?.Role=="patient")actions.Children.Add(Btn("Записаться",()=>
            new BookingWindowParashchenko(d,s){Owner=parent}.ShowDialog(),true));
        var panel=Stack(Picture(d.PhotoPath,true),LabelText(d.Name,true),
            LabelText($"{d.Specialty} • Стаж: {d.ExperienceYears} г."),actions);
        if(App.CurrentUser==null) panel.Children.Add(LabelText("Для записи войдите как пациент."));
        return Card(panel);
    }
}
