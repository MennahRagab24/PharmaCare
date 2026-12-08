namespace PharmaCare.Entities;

public class Doctor
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? ClinicAddress { get; set; }
    public short? Rating { get; set; }

    public Patient Patient { get; set; } = null!;
    public ICollection<DoctorNote> Notes { get; set; } = new List<DoctorNote>();
}