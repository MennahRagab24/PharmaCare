using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PharmaCare.Entities;

namespace PharmaCare.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<CaregiverLink> CaregiverLinks => Set<CaregiverLink>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<PushSubscription> PushSubscriptions => Set<PushSubscription>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorNote> DoctorNotes => Set<DoctorNote>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();
    public DbSet<PharmacyDocument> PharmacyDocuments => Set<PharmacyDocument>();
    public DbSet<PharmacyStock> PharmacyStocks => Set<PharmacyStock>();
    public DbSet<PharmacyRegularPatient> PharmacyRegularPatients => Set<PharmacyRegularPatient>();
    public DbSet<MedicineRequest> MedicineRequests => Set<MedicineRequest>();
    public DbSet<RequestItem> RequestItems => Set<RequestItem>();
    public DbSet<RequestBroadcast> RequestBroadcasts => Set<RequestBroadcast>();
    public DbSet<PharmacyOffer> PharmacyOffers => Set<PharmacyOffer>();
    public DbSet<OfferItem> OfferItems => Set<OfferItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderMessage> OrderMessages => Set<OrderMessage>();
    public DbSet<Regimen> Regimens => Set<Regimen>();
    public DbSet<RegimenSchedule> RegimenSchedules => Set<RegimenSchedule>();
    public DbSet<DoseEvent> DoseEvents => Set<DoseEvent>();
    public DbSet<AiConversation> AiConversations => Set<AiConversation>();
    public DbSet<AiMessage> AiMessages => Set<AiMessage>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("users", t =>
            {
                t.HasCheckConstraint("CK_users_role", AllowedValues.InList("role", AllowedValues.UserRoles));
                t.HasCheckConstraint("CK_users_auth_provider", AllowedValues.InList("auth_provider", AllowedValues.AuthProviders));
                t.HasCheckConstraint("CK_users_status", AllowedValues.InList("status", AllowedValues.UserStatuses));
            });
            entity.Property(x => x.FullName).HasMaxLength(120);
            entity.Property(x => x.Role).HasMaxLength(20);
            entity.Property(x => x.AuthProvider).HasMaxLength(20);
            entity.Property(x => x.Status).HasMaxLength(20);
            entity.Property(x => x.ProviderUserId).HasMaxLength(100);
            entity.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.HasIndex(x => x.PhoneNumber).IsUnique();
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("patients", t =>
            {
                t.HasCheckConstraint("CK_patients_language", AllowedValues.InList("language", AllowedValues.Languages));
                t.HasCheckConstraint("CK_patients_latitude_range", "latitude BETWEEN -90 AND 90");
                t.HasCheckConstraint("CK_patients_longitude_range", "longitude BETWEEN -180 AND 180");
            });
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.Language).HasMaxLength(20);
            entity.Property(x => x.AddressLine).HasMaxLength(255);
            entity.Property(x => x.Latitude).HasPrecision(9, 6);
            entity.Property(x => x.Longitude).HasPrecision(9, 6);

            entity.HasOne(x => x.User)
                  .WithOne(u => u.PatientProfile)
                  .HasForeignKey<Patient>(x => x.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.Property(x => x.TokenHash).HasMaxLength(255);
            entity.Property(x => x.BrowserInfo).HasMaxLength(200);
            entity.HasIndex(x => x.TokenHash).IsUnique();

            entity.HasOne(x => x.User)
                  .WithMany(u => u.RefreshTokens)
                  .HasForeignKey(x => x.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.ToTable("password_reset_tokens");
            entity.Property(x => x.TokenHash).HasMaxLength(255);
            entity.HasIndex(x => x.TokenHash).IsUnique();

            entity.HasOne(x => x.User)
                  .WithMany(u => u.PasswordResetTokens)
                  .HasForeignKey(x => x.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PushSubscription>(entity =>
        {
            entity.ToTable("push_subscriptions");
            entity.Property(x => x.Endpoint).HasMaxLength(500);
            entity.Property(x => x.P256dhKey).HasMaxLength(200);
            entity.Property(x => x.AuthKey).HasMaxLength(100);
            entity.Property(x => x.UserAgent).HasMaxLength(200);
            entity.HasIndex(x => x.Endpoint).IsUnique();

            entity.HasOne(x => x.User)
                  .WithMany(u => u.PushSubscriptions)
                  .HasForeignKey(x => x.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("notifications", t =>
            {
                t.HasCheckConstraint("CK_notifications_type", AllowedValues.InList("type", AllowedValues.NotificationTypes));
                t.HasCheckConstraint("CK_notifications_payload_json", "ISJSON(payload) = 1");
            });
            entity.Property(x => x.Type).HasMaxLength(20);
            entity.Property(x => x.Payload).HasColumnType("nvarchar(max)");
            entity.HasIndex(x => new { x.UserId, x.ReadAt });

            entity.HasOne(x => x.User)
                  .WithMany(u => u.Notifications)
                  .HasForeignKey(x => x.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.ToTable("doctors", t =>
            {
                t.HasCheckConstraint("CK_doctors_rating_range", "rating BETWEEN 1 AND 5");
            });
            entity.Property(x => x.Name).HasMaxLength(120);
            entity.Property(x => x.Specialty).HasMaxLength(80);
            entity.Property(x => x.Phone).HasMaxLength(20);
            entity.Property(x => x.ClinicAddress).HasMaxLength(255);

            entity.HasOne(x => x.Patient)
                  .WithMany(p => p.Doctors)
                  .HasForeignKey(x => x.PatientId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DoctorNote>(entity =>
        {
            entity.ToTable("doctor_notes");
            entity.HasOne(x => x.Doctor)
                  .WithMany(d => d.Notes)
                  .HasForeignKey(x => x.DoctorId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Medicine>(entity =>
        {
            entity.ToTable("medicines");
            entity.Property(x => x.NameAr).HasMaxLength(150);
            entity.Property(x => x.NameEn).HasMaxLength(150);
            entity.Property(x => x.GenericName).HasMaxLength(150);
            entity.Property(x => x.Form).HasMaxLength(50);
            entity.Property(x => x.Strength).HasMaxLength(50);
        });

        modelBuilder.Entity<MedicineRequest>(entity =>
        {
            entity.ToTable("medicine_requests", t =>
            {
                t.HasCheckConstraint("CK_medicine_requests_source", AllowedValues.InList("source", AllowedValues.RequestSources));
                t.HasCheckConstraint("CK_medicine_requests_status", AllowedValues.InList("status", AllowedValues.RequestStatuses));
            });
            entity.Property(x => x.Source).HasMaxLength(23);
            entity.Property(x => x.PrescriptionImageUrl).HasMaxLength(500);
            entity.Property(x => x.Status).HasMaxLength(20);
            entity.Property(x => x.CurrentRadiusKm).HasPrecision(5, 2);
            entity.HasIndex(x => new { x.PatientId, x.Status });

            entity.HasOne(x => x.Patient)
                  .WithMany(p => p.MedicineRequests)
                  .HasForeignKey(x => x.PatientId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RequestItem>(entity =>
        {
            entity.ToTable("request_items", t =>
            {
                t.HasCheckConstraint("CK_request_items_quantity_range", "quantity > 0");
                t.HasCheckConstraint("CK_request_items_ocr_confidence_range", "ocr_confidence BETWEEN 0 AND 1");
                t.HasCheckConstraint("CK_request_items_review_status", AllowedValues.InList("review_status", AllowedValues.ReviewStatuses));
            });
            entity.Property(x => x.FreeTextName).HasMaxLength(150);
            entity.Property(x => x.OcrConfidence).HasPrecision(4, 3);
            entity.Property(x => x.ReviewStatus).HasMaxLength(20);

            entity.HasOne(x => x.Request)
                  .WithMany(r => r.Items)
                  .HasForeignKey(x => x.RequestId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Medicine)
                  .WithMany()
                  .HasForeignKey(x => x.MedicineId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ReviewedByUser)
                  .WithMany()
                  .HasForeignKey(x => x.ReviewedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Pharmacy>(entity =>
        {
            entity.ToTable("pharmacies", t =>
            {
                t.HasCheckConstraint("CK_pharmacies_approval_status", AllowedValues.InList("approval_status", AllowedValues.ApprovalStatuses));
                t.HasCheckConstraint("CK_pharmacies_availability", AllowedValues.InList("availability", AllowedValues.Availabilities));
                t.HasCheckConstraint("CK_pharmacies_latitude_range", "latitude BETWEEN -90 AND 90");
                t.HasCheckConstraint("CK_pharmacies_longitude_range", "longitude BETWEEN -180 AND 180");
            });
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.PharmacistName).HasMaxLength(120);
            entity.Property(x => x.Phone).HasMaxLength(20);
            entity.Property(x => x.LicenseNo).HasMaxLength(50);
            entity.Property(x => x.SyndicateNo).HasMaxLength(50);
            entity.Property(x => x.ApprovalStatus).HasMaxLength(20);
            entity.Property(x => x.RejectionReason).HasMaxLength(255);
            entity.Property(x => x.Availability).HasMaxLength(20);
            entity.Property(x => x.Latitude).HasPrecision(9, 6);
            entity.Property(x => x.Longitude).HasPrecision(9, 6);
            entity.HasIndex(x => x.ApprovalStatus);
            entity.HasIndex(x => new { x.Latitude, x.Longitude });

            entity.HasOne(x => x.OwnerUser)
                  .WithMany(u => u.OwnedPharmacies)
                  .HasForeignKey(x => x.OwnerUserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ReviewedByUser)
                  .WithMany()
                  .HasForeignKey(x => x.ReviewedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PharmacyDocument>(entity =>
        {
            entity.ToTable("pharmacy_documents", t =>
            {
                t.HasCheckConstraint("CK_pharmacy_documents_doc_type", AllowedValues.InList("doc_type", AllowedValues.DocTypes));
            });
            entity.Property(x => x.DocType).HasMaxLength(20);
            entity.Property(x => x.FileUrl).HasMaxLength(500);

            entity.HasOne(x => x.Pharmacy)
                  .WithMany(p => p.Documents)
                  .HasForeignKey(x => x.PharmacyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RequestBroadcast>(entity =>
        {
            entity.ToTable("request_broadcasts", t =>
            {
                t.HasCheckConstraint("CK_request_broadcasts_status", AllowedValues.InList("status", AllowedValues.BroadcastStatuses));
            });
            entity.HasKey(x => new { x.RequestId, x.PharmacyId });
            entity.Property(x => x.RadiusKm).HasPrecision(5, 2);
            entity.Property(x => x.Status).HasMaxLength(20);

            entity.HasOne(x => x.Request)
                  .WithMany(r => r.Broadcasts)
                  .HasForeignKey(x => x.RequestId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Pharmacy)
                  .WithMany()
                  .HasForeignKey(x => x.PharmacyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PharmacyOffer>(entity =>
        {
            entity.ToTable("pharmacy_offers", t =>
            {
                t.HasCheckConstraint("CK_pharmacy_offers_completeness_pct_range", "completeness_pct BETWEEN 0 AND 100");
                t.HasCheckConstraint("CK_pharmacy_offers_total_price_range", "total_price >= 0");
                t.HasCheckConstraint("CK_pharmacy_offers_delivery_minutes_range", "delivery_minutes >= 0");
                t.HasCheckConstraint("CK_pharmacy_offers_distance_km_range", "distance_km >= 0");
                t.HasCheckConstraint("CK_pharmacy_offers_delivery_option", AllowedValues.InList("delivery_option", AllowedValues.DeliveryOptions));
                t.HasCheckConstraint("CK_pharmacy_offers_status", AllowedValues.InList("status", AllowedValues.OfferStatuses));
                t.HasCheckConstraint("CK_pharmacy_offers_answered_by", AllowedValues.InList("answered_by", AllowedValues.AnsweredBy));
            });
            entity.Property(x => x.TotalPrice).HasPrecision(10, 2);
            entity.Property(x => x.DistanceKm).HasPrecision(5, 2);
            entity.Property(x => x.DeliveryOption).HasMaxLength(20);
            entity.Property(x => x.Status).HasMaxLength(20);
            entity.Property(x => x.AnsweredBy).HasMaxLength(20);

            entity.HasOne(x => x.Request)
                  .WithMany(r => r.Offers)
                  .HasForeignKey(x => x.RequestId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Pharmacy)
                  .WithMany()
                  .HasForeignKey(x => x.PharmacyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OfferItem>(entity =>
        {
            entity.ToTable("offer_items");
            entity.Property(x => x.UnitPrice).HasPrecision(10, 2);

            entity.HasOne(x => x.Offer)
                  .WithMany(o => o.Items)
                  .HasForeignKey(x => x.OfferId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.RequestItem)
                  .WithMany(ri => ri.OfferItems)
                  .HasForeignKey(x => x.RequestItemId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SubstituteMedicine)
                  .WithMany()
                  .HasForeignKey(x => x.SubstituteMedicineId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders", t =>
            {
                t.HasCheckConstraint("CK_orders_fulfillment", AllowedValues.InList("fulfillment", AllowedValues.Fulfillments));
                t.HasCheckConstraint("CK_orders_status", AllowedValues.InList("status", AllowedValues.OrderStatuses));
                t.HasCheckConstraint("CK_orders_total_price_range", "total_price >= 0");
            });
            entity.Property(x => x.Fulfillment).HasMaxLength(20);
            entity.Property(x => x.Status).HasMaxLength(21);
            entity.Property(x => x.TotalPrice).HasPrecision(10, 2);
            entity.Property(x => x.DeliveryAddressSnapshot).HasMaxLength(255);
            entity.HasIndex(x => new { x.PatientId, x.Status });
            entity.HasIndex(x => new { x.PharmacyId, x.Status });

            entity.HasOne(x => x.Offer)
                  .WithOne(o => o.Order)
                  .HasForeignKey<Order>(x => x.OfferId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Patient)
                  .WithMany(p => p.Orders)
                  .HasForeignKey(x => x.PatientId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Pharmacy)
                  .WithMany()
                  .HasForeignKey(x => x.PharmacyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderMessage>(entity =>
        {
            entity.ToTable("order_messages", t =>
            {
                t.HasCheckConstraint("CK_order_messages_sender", AllowedValues.InList("sender", AllowedValues.OrderMessageSenders));
            });
            entity.Property(x => x.Sender).HasMaxLength(20);

            entity.HasOne(x => x.Order)
                  .WithMany(o => o.Messages)
                  .HasForeignKey(x => x.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PharmacyStock>(entity =>
        {
            entity.ToTable("pharmacy_stock", t =>
            {
                t.HasCheckConstraint("CK_pharmacy_stock_quantity_range", "quantity >= 0");
            });
            entity.HasKey(x => new { x.PharmacyId, x.MedicineId });

            entity.HasOne(x => x.Pharmacy)
                  .WithMany(p => p.Stocks)
                  .HasForeignKey(x => x.PharmacyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Medicine)
                  .WithMany(m => m.Stocks)
                  .HasForeignKey(x => x.MedicineId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PharmacyRegularPatient>(entity =>
        {
            entity.ToTable("pharmacy_regular_patients", t =>
            {
                t.HasCheckConstraint("CK_pharmacy_regular_patients_repeat_interval_days_range", "repeat_interval_days > 0");
                t.HasCheckConstraint("CK_pharmacy_regular_patients_prep_lead_days_range", "prep_lead_days >= 0");
            });
            entity.HasKey(x => new { x.PharmacyId, x.PatientId });
            entity.Property(x => x.Notes).HasMaxLength(255);

            entity.HasOne(x => x.Pharmacy)
                  .WithMany(p => p.RegularPatients)
                  .HasForeignKey(x => x.PharmacyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Patient)
                  .WithMany(p => p.RegularPharmacies)
                  .HasForeignKey(x => x.PatientId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CaregiverLink>(entity =>
        {
            entity.ToTable("caregiver_links", t =>
            {
                t.HasCheckConstraint("CK_caregiver_links_pairing_code_digits", "pairing_code NOT LIKE '%[^0-9]%'");
                t.HasCheckConstraint("CK_caregiver_links_status", AllowedValues.InList("status", AllowedValues.CaregiverLinkStatuses));
            });
            entity.Property(x => x.PairingCode).HasColumnType("char(6)");
            entity.Property(x => x.Status).HasMaxLength(20);
            entity.HasIndex(x => x.PairingCode);

            entity.HasOne(x => x.Patient)
                  .WithMany(p => p.CaregiverLinks)
                  .HasForeignKey(x => x.PatientId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CaregiverUser)
                  .WithMany(u => u.CaregiverLinks)
                  .HasForeignKey(x => x.CaregiverUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Regimen>(entity =>
        {
            entity.ToTable("regimens", t =>
            {
                t.HasCheckConstraint("CK_regimens_stock_quantity_range", "stock_quantity >= 0");
                t.HasCheckConstraint("CK_regimens_refill_threshold_range", "refill_threshold >= 0");
            });
            entity.Property(x => x.MedicineName).HasMaxLength(150);
            entity.Property(x => x.PhotoUrl).HasMaxLength(500);
            entity.Property(x => x.VoiceNoteUrl).HasMaxLength(500);

            entity.HasOne(x => x.Patient)
                  .WithMany(p => p.Regimens)
                  .HasForeignKey(x => x.PatientId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Medicine)
                  .WithMany()
                  .HasForeignKey(x => x.MedicineId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RegimenSchedule>(entity =>
        {
            entity.ToTable("regimen_schedules");
            entity.Property(x => x.TimeOfDay).HasColumnType("time(0)");
            entity.Property(x => x.DaysOfWeek).HasMaxLength(20);

            entity.HasOne(x => x.Regimen)
                  .WithMany(r => r.Schedules)
                  .HasForeignKey(x => x.RegimenId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DoseEvent>(entity =>
        {
            entity.ToTable("dose_events", t =>
            {
                t.HasCheckConstraint("CK_dose_events_status", AllowedValues.InList("status", AllowedValues.DoseStatuses));
            });
            entity.Property(x => x.Status).HasMaxLength(20);

            entity.HasOne(x => x.Regimen)
                  .WithMany(r => r.DoseEvents)
                  .HasForeignKey(x => x.RegimenId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AiConversation>(entity =>
        {
            entity.ToTable("ai_conversations", t =>
            {
                t.HasCheckConstraint("CK_ai_conversations_kind", AllowedValues.InList("kind", AllowedValues.AiKinds));
            });
            entity.Property(x => x.Kind).HasMaxLength(20);

            entity.HasOne(x => x.Patient)
                  .WithMany(p => p.AiConversations)
                  .HasForeignKey(x => x.PatientId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AiMessage>(entity =>
        {
            entity.ToTable("ai_messages", t =>
            {
                t.HasCheckConstraint("CK_ai_messages_sender", AllowedValues.InList("sender", AllowedValues.AiSenders));
            });
            entity.Property(x => x.Sender).HasMaxLength(20);

            entity.HasOne(x => x.Conversation)
                  .WithMany(c => c.Messages)
                  .HasForeignKey(x => x.ConversationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(e => e.ClrType.Namespace == typeof(Patient).Namespace))
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.Name == nameof(ApplicationUser.PhoneNumber))
                    property.SetColumnName("phone");
                else
                    property.SetColumnName(ToSnakeCase(property.Name));

                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    property.SetColumnType("datetime2(0)");
            }
        }
    }

    private static string ToSnakeCase(string name)
    {
        var chars = new List<char>();
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i > 0 && (char.IsLower(name[i - 1]) || char.IsDigit(name[i - 1])))
                chars.Add('_');
            chars.Add(char.ToLowerInvariant(c));
        }
        return new string(chars.ToArray());
    }
}
