namespace PharmaCare.Entities;

public static class AllowedValues
{
    public static readonly string[] UserRoles = { "patient", "pharmacist", "admin", "caregiver" };
    public static readonly string[] AuthProviders = { "local", "google", "meta" };
    public static readonly string[] UserStatuses = { "active", "suspended" };
    public static readonly string[] Languages = { "ar", "en" };
    public static readonly string[] NotificationTypes = { "dose_prepare", "dose_check", "missed_dose", "refill", "offer", "order" };
    public static readonly string[] RequestSources = { "text", "prescription_photo" };
    public static readonly string[] RequestStatuses = { "broadcasting", "offers_ready", "ordered", "expired", "cancelled" };
    public static readonly string[] ReviewStatuses = { "auto", "needs_review", "confirmed" };
    public static readonly string[] ApprovalStatuses = { "pending", "active", "rejected" };
    public static readonly string[] Availabilities = { "open", "closed", "shift_break" };
    public static readonly string[] DocTypes = { "license", "syndicate_card", "id_card" };
    public static readonly string[] BroadcastStatuses = { "sent", "seen", "replied", "unavailable" };
    public static readonly string[] DeliveryOptions = { "delivery", "pickup", "both" };
    public static readonly string[] OfferStatuses = { "pending", "accepted", "rejected", "expired" };
    public static readonly string[] AnsweredBy = { "pharmacist", "ai" };
    public static readonly string[] Fulfillments = { "delivery", "pickup" };
    public static readonly string[] OrderStatuses = { "confirmed", "preparing", "out_for_delivery", "ready_for_pickup", "delivered", "cancelled" };
    public static readonly string[] OrderMessageSenders = { "patient", "pharmacist" };
    public static readonly string[] CaregiverLinkStatuses = { "pending", "active", "revoked" };
    public static readonly string[] DoseStatuses = { "pending", "taken", "skipped", "missed" };
    public static readonly string[] AiKinds = { "triage", "drug_info" };
    public static readonly string[] AiSenders = { "patient", "assistant" };

    public static string InList(string column, string[] values) =>
        $"{column} IN ({string.Join(", ", values.Select(v => $"'{v}'"))})";
}
