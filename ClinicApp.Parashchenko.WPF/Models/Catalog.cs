namespace ClinicApp.Parashchenko.WPF.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int DurationMin { get; set; }
    public string PhotoPath { get; set; } = "";
    public override string ToString() => $"{Name} • {Price:N2} ₽";
}

public class Doctor
{
    public int Id { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string Name => $"{LastName} {FirstName} {MiddleName}".Trim();
    public string Specialty { get; set; } = "";
    public string Qualification { get; set; } = "";
    public int ExperienceYears { get; set; }
    public string Description { get; set; } = "";
    public string PhotoPath { get; set; } = "";
    public override string ToString() => Name;
}

public class Slot
{
    public int Id { get; set; }
    public DateTime Starts { get; set; }
    public override string ToString() => Starts.ToString("dd.MM.yyyy   HH:mm");
}
