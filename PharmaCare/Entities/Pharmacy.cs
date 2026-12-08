namespace PharmaCare.Entities;

public class Pharmacy
{
    public Guid Id { get; set; }
    public Guid OwnerUserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PharmacistName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string LicenseNo { get; set; } = string.Empty;
    public string SyndicateNo { get; set; } = string.Empty;
    public string ApprovalStatus { get; set; } = "pending";
    public DateTime? ReviewedAt { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public string? RejectionReason { get; set; }
    public string Availability { get; set; } = "closed";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public ApplicationUser OwnerUser { get; set; } = null!;
    public ApplicationUser? ReviewedByUser { get; set; }
    public ICollection<PharmacyDocument> Documents { get; set; } = new List<PharmacyDocument>();
    public ICollection<PharmacyStock> Stocks { get; set; } = new List<PharmacyStock>();
    public ICollection<PharmacyRegularPatient> RegularPatients { get; set; } = new List<PharmacyRegularPatient>();
}