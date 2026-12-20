namespace PharmaCare.Entities;

public class DoctorNote
{
    public Guid Id { get; set; }
    public Guid DoctorId { get; set; }
    public DateOnly VisitDate { get; set; }
    public string Note { get; set; } = string.Empty;

    public Doctor Doctor { get; set; } = null!;
}