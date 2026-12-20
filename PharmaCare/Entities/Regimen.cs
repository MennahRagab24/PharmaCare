namespace PharmaCare.Entities;

public class Regimen
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Guid? MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public string? PhotoUrl { get; set; }
    public string? VoiceNoteUrl { get; set; }
    public int StockQuantity { get; set; }
    public int RefillThreshold { get; set; }
    public bool IsActive { get; set; } = true;

    public Patient Patient { get; set; } = null!;
    public Medicine? Medicine { get; set; }
    public ICollection<RegimenSchedule> Schedules { get; set; } = new List<RegimenSchedule>();
    public ICollection<DoseEvent> DoseEvents { get; set; } = new List<DoseEvent>();
}
