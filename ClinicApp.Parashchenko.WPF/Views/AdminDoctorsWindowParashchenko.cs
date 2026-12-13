namespace ClinicApp.Parashchenko.WPF.Views;

public class AdminDoctorsWindowParashchenko : AdminTable<Doctor>
{
    public AdminDoctorsWindowParashchenko():base("Управление врачами",()=>DoctorService.GetAll(),
        d=>new DoctorEditWindowParashchenko(d),d=>DoctorService.Delete(d.Id),
        (" № ","Id"),(" ФИО ","Name"),(" Специальность ","Specialty"),(" Стаж ","ExperienceYears")){}
}
