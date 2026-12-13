namespace ClinicApp.Parashchenko.WPF.Services;

public class Visit
{
    public int Id { get; set; }
    public string Patient { get; set; } = "";
    public string Doctor { get; set; } = "";
    public string Service { get; set; } = "";
    public DateTime Starts { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsPaid { get; set; }
    public string Status { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string Conclusion { get; set; } = "";
    public string Recommendations { get; set; } = "";
}
public static class HistoryService
{
    public static List<Visit> GetHistory()
    {
        int? patient = App.CurrentUser?.Role=="admin" ? null : App.PatientId;
        using var c=Db.Open();
        return c.Query<Visit>("""
            SELECT a.id, a.appointment_date AS starts, a.total_amount,a.status,a.is_paid,
              concat_ws(' ',u.last_name,u.first_name,u.middle_name) AS patient,
              concat_ws(' ',d.last_name,d.first_name,d.middle_name,'•',d.specialty) AS doctor,
              s.name AS service,m.diagnosis,m.conclusion,m.recommendations
            FROM appointments a JOIN users u ON u.id=a.patient_id
            JOIN doctors d ON d.id=a.doctor_id JOIN services s ON s.id=a.service_id
            LEFT JOIN medical_records m ON m.appointment_id=a.id
            WHERE @patient::int IS NULL OR a.patient_id=@patient ORDER BY starts DESC
            """,new {patient}).ToList();
    }
}
