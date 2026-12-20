namespace PharmaCare.Entities;

public class CaregiverLink
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Guid? CaregiverUserId { get; set; }
    public string PairingCode { get; set; } = string.Empty;
    public DateTime CodeExpiresAt { get; set; }
    public short FailedAttempts { get; set; }
    public string Status { get; set; } = "pending";

    public Patient Patient { get; set; } = null!;
    public ApplicationUser? CaregiverUser { get; set; }
}
