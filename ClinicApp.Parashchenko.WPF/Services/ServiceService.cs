namespace ClinicApp.Parashchenko.WPF.Services;

public static class ServiceService
{
    public static List<Service> GetAll(int? doctor=null)
    {
        using var c=Db.Open();
        return c.Query<Service>("""
            SELECT * FROM services WHERE @doctor::int IS NULL OR id IN
            (SELECT service_id FROM doctor_services WHERE doctor_id=@doctor) ORDER BY name
            """,new {doctor}).ToList();
    }
    public static Service GetById(int id) => GetAll().Single(s=>s.Id==id);

    public static int Insert(Service s)
    {
        App.RequireAdmin();
        using var c=Db.Open();
        return c.ExecuteScalar<int>("""
            INSERT INTO services(name,category,description,price,duration_min,photo_path)
            VALUES (@Name,@Category,@Description,@Price,@DurationMin,@PhotoPath) RETURNING id
            """,s);
    }
    public static void Update(Service s)
    {
        App.RequireAdmin();
        using var c=Db.Open();
        c.Execute("""
            UPDATE services SET name=@Name,category=@Category,description=@Description,
            price=@Price,duration_min=@DurationMin,photo_path=@PhotoPath WHERE id=@Id
            """,s);
    }
    public static void Delete(int id)
    {
        App.RequireAdmin();
        using var c=Db.Open();
        c.Execute("DELETE FROM services WHERE id=@id",new {id});
    }
}
