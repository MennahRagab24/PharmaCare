using Microsoft.AspNetCore.Identity;

namespace PharmaCare.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "patient";
    public string AuthProvider { get; set; } = "local";
    public string? ProviderUserId { get; set; }
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Patient? PatientProfile { get; set; }
    public ICollection<CaregiverLink> CaregiverLinks { get; set; } = new List<CaregiverLink>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();
    public ICollection<Pharmacy> OwnedPharmacies { get; set; } = new List<Pharmacy>();
    public ICollection<PushSubscription> PushSubscriptions { get; set; } = new List<PushSubscription>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}