namespace ClinicApp.Parashchenko.WPF.Services;

public static class BookingService
{
    public static List<Slot> Slots(int doctor)
    {
        using var c=Db.Open();
        return c.Query<Slot>("""
            SELECT id,work_date+work_time AS starts FROM schedules
            WHERE doctor_id=@doctor AND is_available AND work_date+work_time>localtimestamp ORDER BY starts
            """,new {doctor}).ToList();
    }
    public static void AddSlot(int doctor, DateTime starts)
    {
        App.RequireAdmin();
        if(starts<=DateTime.Now) throw new InvalidOperationException("Выберите будущее время.");
        using var c=Db.Open();
        c.Execute("INSERT INTO schedules(doctor_id,work_date,work_time) VALUES (@doctor,CAST(@starts AS date),CAST(@starts AS time))",
            new {doctor,starts=DateTime.SpecifyKind(starts,DateTimeKind.Unspecified)});
    }
    public static void RemoveSlot(int id)
    {
        App.RequireAdmin();
        using var c=Db.Open();
        c.Execute("DELETE FROM schedules WHERE id=@id AND is_available",new {id});
    }

    public static int Book(int doctor, Service service, int slot)
    {
        using var c=Db.Open();
        var id=c.QuerySingleOrDefault<int>("""
            WITH reserved AS (
                UPDATE schedules t SET is_available=false
                FROM doctor_services ds JOIN services s ON s.id=ds.service_id
                WHERE t.id=@slot AND t.is_available AND t.doctor_id=@doctor
                  AND t.work_date+t.work_time>localtimestamp AND ds.doctor_id=t.doctor_id
                  AND s.id=@sid AND s.price=@price
                RETURNING t.work_date+t.work_time AS starts,s.price
            )
            INSERT INTO appointments(patient_id,doctor_id,service_id,appointment_date,total_amount)
            SELECT @patient,@doctor,@sid,starts,price FROM reserved RETURNING id
            """, new {doctor,slot,sid=service.Id,price=service.Price,patient=App.PatientId});
        if(id==0) throw new InvalidOperationException("Время занято или услуга изменилась. Обновите список.");
        return id;
    }
    public static void Pay(int id,bool success)
    {
        using var c=Db.Open();
        using var tx=c.BeginTransaction();
        var amount=c.QuerySingleOrDefault<decimal?>("""
            SELECT total_amount FROM appointments WHERE id=@id AND patient_id=@patient
            AND NOT is_paid AND status='planned' FOR UPDATE
            """,new {id,patient=App.PatientId},tx);
        if(amount==null) throw new InvalidOperationException("Запись недоступна для оплаты.");
        c.Execute("""
            INSERT INTO payments(appointment_id,amount,status,transaction_id)
            VALUES (@id,@amount,@status,@reference)
            """,new {id,amount,status=success?"success":"failed",reference=Guid.NewGuid().ToString()},tx);
        if(success)
        {
            c.Execute("UPDATE appointments SET is_paid=true,status='paid' WHERE id=@id",new {id},tx);
            // Учебный пример из методички, реальные медицинские данные не используются.
            c.Execute("""
                INSERT INTO medical_records(appointment_id,diagnosis,conclusion,recommendations)
                VALUES (@id,'Здоров (учебный пример)','Осмотрен. Жалоб нет.','Плановое наблюдение.')
                """,new {id},tx);
        }
        tx.Commit();
    }
}
