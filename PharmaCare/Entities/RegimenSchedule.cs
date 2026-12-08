namespace PharmaCare.Entities;

public class RegimenSchedule
{
    public Guid Id { get; set; }
    public Guid RegimenId { get; set; }
    public TimeOnly TimeOfDay { get; set; }
    public string DaysOfWeek { get; set; } = string.Empty;

    public Regimen Regimen { get; set; } = null!;
}
