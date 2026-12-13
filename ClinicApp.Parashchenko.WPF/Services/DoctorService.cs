namespace ClinicApp.Parashchenko.WPF.Services;

public static class DoctorService
{
    public static List<Doctor> GetAll(int? service=null)
    {
        using var c=Db.Open();
        return c.Query<Doctor>("""
            SELECT * FROM doctors WHERE @service::int IS NULL OR id IN
            (SELECT doctor_id FROM doctor_services WHERE service_id=@service) ORDER BY last_name
            """,new {service}).ToList();
    }
    public static Doctor GetById(int id) => GetAll().Single(d=>d.Id==id);
    public static void Insert(Doctor d, int[] services) => Save(d,services,true);
    public static void Update(Doctor d, int[] services) => Save(d,services,false);
    static void Save(Doctor d,int[] services,bool insert)
    {
        App.RequireAdmin();
        using var c=Db.Open();
        using var tx=c.BeginTransaction();
        int id=d.Id;
        if(insert)
            id=c.ExecuteScalar<int>("""
                INSERT INTO doctors(last_name,first_name,middle_name,specialty,qualification,experience_years,description,photo_path)
                VALUES (@LastName,@FirstName,@MiddleName,@Specialty,@Qualification,@ExperienceYears,@Description,@PhotoPath)
                RETURNING id
                """,d,tx);
        else
            c.Execute("""
                UPDATE doctors SET last_name=@LastName,first_name=@FirstName,middle_name=@MiddleName,
                specialty=@Specialty,qualification=@Qualification,experience_years=@ExperienceYears,
                description=@Description,photo_path=@PhotoPath WHERE id=@Id
                """,d,tx);
        c.Execute("DELETE FROM doctor_services WHERE doctor_id=@id",new {id},tx);
        foreach(int sid in services)
            c.Execute("INSERT INTO doctor_services VALUES (@id,@sid)",new {id,sid},tx);
        tx.Commit();
        d.Id=id;
    }
    public static void Delete(int id)
    {
        App.RequireAdmin();
        using var c=Db.Open();
        c.Execute("DELETE FROM doctors WHERE id=@id",new {id});
    }
}
