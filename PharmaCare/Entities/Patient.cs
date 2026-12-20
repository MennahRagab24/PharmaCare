namespace PharmaCare.Entities;

public class Patient
{
    public Guid UserId { get; set; }
    public string Language { get; set; } = "ar";
    public DateOnly? BirthDate { get; set; }
    public bool AccessibilityMode { get; set; }
    public string? AddressLine { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool NotifyBrowser { get; set; } = true;
    public bool NotifyEmail { get; set; } = true;

    public ApplicationUser User { get; set; } = null!;
    public ICollection<CaregiverLink> CaregiverLinks { get; set; } = new List<CaregiverLink>();
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public ICollection<PharmacyRegularPatient> RegularPharmacies { get; set; } = new List<PharmacyRegularPatient>();
    public ICollection<MedicineRequest> MedicineRequests { get; set; } = new List<MedicineRequest>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<AiConversation> AiConversations { get; set; } = new List<AiConversation>();
    public ICollection<Regimen> Regimens { get; set; } = new List<Regimen>();
}