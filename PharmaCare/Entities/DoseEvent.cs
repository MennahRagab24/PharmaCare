namespace PharmaCare.Entities;

public class DoseEvent
{
    public Guid Id { get; set; }
    public Guid RegimenId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Status { get; set; } = "pending";
    public DateTime? RespondedAt { get; set; }

    public Regimen Regimen { get; set; } = null!;
}
