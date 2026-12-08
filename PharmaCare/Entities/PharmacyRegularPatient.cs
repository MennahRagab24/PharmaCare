namespace PharmaCare.Entities;

public class PharmacyRegularPatient
{
    public Guid PharmacyId { get; set; }
    public Guid PatientId { get; set; }
    public int RepeatIntervalDays { get; set; }
    public DateOnly? LastFillDate { get; set; }
    public int PrepLeadDays { get; set; }
    public string? Notes { get; set; }

    public Pharmacy Pharmacy { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
}