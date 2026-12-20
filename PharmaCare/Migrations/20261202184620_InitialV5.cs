using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaCare.Migrations
{
    /// <inheritdoc />
    public partial class InitialV5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "medicines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name_ar = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    generic_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    form = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strength = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medicines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    full_name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    auth_provider = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    provider_user_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    user_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    normalized_user_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    normalized_email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    email_confirmed = table.Column<bool>(type: "bit", nullable: false),
                    password_hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    security_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    concurrency_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    phone_number_confirmed = table.Column<bool>(type: "bit", nullable: false),
                    two_factor_enabled = table.Column<bool>(type: "bit", nullable: false),
                    lockout_end = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    lockout_enabled = table.Column<bool>(type: "bit", nullable: false),
                    access_failed_count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("CK_users_auth_provider", "auth_provider IN ('local', 'google', 'meta')");
                    table.CheckConstraint("CK_users_role", "role IN ('patient', 'pharmacist', 'admin', 'caregiver')");
                    table.CheckConstraint("CK_users_status", "status IN ('active', 'suspended')");
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sent_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    read_at = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => x.id);
                    table.CheckConstraint("CK_notifications_payload_json", "ISJSON(payload) = 1");
                    table.CheckConstraint("CK_notifications_type", "type IN ('dose_prepare', 'dose_check', 'missed_dose', 'refill', 'offer', 'order')");
                    table.ForeignKey(
                        name: "FK_notifications_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "password_reset_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    token_hash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    expires_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    used_at = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_password_reset_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_password_reset_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "patients",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    language = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    birth_date = table.Column<DateOnly>(type: "date", nullable: true),
                    accessibility_mode = table.Column<bool>(type: "bit", nullable: false),
                    address_line = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    notify_browser = table.Column<bool>(type: "bit", nullable: false),
                    notify_email = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patients", x => x.user_id);
                    table.CheckConstraint("CK_patients_language", "language IN ('ar', 'en')");
                    table.CheckConstraint("CK_patients_latitude_range", "latitude BETWEEN -90 AND 90");
                    table.CheckConstraint("CK_patients_longitude_range", "longitude BETWEEN -180 AND 180");
                    table.ForeignKey(
                        name: "FK_patients_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pharmacies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    owner_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    pharmacist_name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    license_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    syndicate_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    approval_status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    reviewed_at = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    reviewed_by_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    rejection_reason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    availability = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pharmacies", x => x.id);
                    table.CheckConstraint("CK_pharmacies_approval_status", "approval_status IN ('pending', 'active', 'rejected')");
                    table.CheckConstraint("CK_pharmacies_availability", "availability IN ('open', 'closed', 'shift_break')");
                    table.CheckConstraint("CK_pharmacies_latitude_range", "latitude BETWEEN -90 AND 90");
                    table.CheckConstraint("CK_pharmacies_longitude_range", "longitude BETWEEN -180 AND 180");
                    table.ForeignKey(
                        name: "FK_pharmacies_users_owner_user_id",
                        column: x => x.owner_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pharmacies_users_reviewed_by_user_id",
                        column: x => x.reviewed_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "push_subscriptions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    endpoint = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    p256dh_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    auth_key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    user_agent = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_push_subscriptions", x => x.id);
                    table.ForeignKey(
                        name: "FK_push_subscriptions_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    token_hash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    expires_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    browser_info = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ai_conversations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patient_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kind = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_conversations", x => x.id);
                    table.CheckConstraint("CK_ai_conversations_kind", "kind IN ('triage', 'drug_info')");
                    table.ForeignKey(
                        name: "FK_ai_conversations_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "caregiver_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patient_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    caregiver_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    pairing_code = table.Column<string>(type: "char(6)", nullable: false),
                    code_expires_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    failed_attempts = table.Column<short>(type: "smallint", nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_caregiver_links", x => x.id);
                    table.CheckConstraint("CK_caregiver_links_pairing_code_digits", "pairing_code NOT LIKE '%[^0-9]%'");
                    table.CheckConstraint("CK_caregiver_links_status", "status IN ('pending', 'active', 'revoked')");
                    table.ForeignKey(
                        name: "FK_caregiver_links_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_caregiver_links_users_caregiver_user_id",
                        column: x => x.caregiver_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "doctors",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patient_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    specialty = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clinic_address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    rating = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doctors", x => x.id);
                    table.CheckConstraint("CK_doctors_rating_range", "rating BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_doctors_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medicine_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patient_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    source = table.Column<string>(type: "nvarchar(23)", maxLength: 23, nullable: false),
                    prescription_image_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    current_radius_km = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medicine_requests", x => x.id);
                    table.CheckConstraint("CK_medicine_requests_source", "source IN ('text', 'prescription_photo')");
                    table.CheckConstraint("CK_medicine_requests_status", "status IN ('broadcasting', 'offers_ready', 'ordered', 'expired', 'cancelled')");
                    table.ForeignKey(
                        name: "FK_medicine_requests_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "regimens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patient_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    medicine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    medicine_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    instructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    photo_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    voice_note_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    stock_quantity = table.Column<int>(type: "int", nullable: false),
                    refill_threshold = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regimens", x => x.id);
                    table.CheckConstraint("CK_regimens_refill_threshold_range", "refill_threshold >= 0");
                    table.CheckConstraint("CK_regimens_stock_quantity_range", "stock_quantity >= 0");
                    table.ForeignKey(
                        name: "FK_regimens_medicines_medicine_id",
                        column: x => x.medicine_id,
                        principalTable: "medicines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_regimens_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_documents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    doc_type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    file_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pharmacy_documents", x => x.id);
                    table.CheckConstraint("CK_pharmacy_documents_doc_type", "doc_type IN ('license', 'syndicate_card', 'id_card')");
                    table.ForeignKey(
                        name: "FK_pharmacy_documents_pharmacies_pharmacy_id",
                        column: x => x.pharmacy_id,
                        principalTable: "pharmacies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_regular_patients",
                columns: table => new
                {
                    pharmacy_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patient_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    repeat_interval_days = table.Column<int>(type: "int", nullable: false),
                    last_fill_date = table.Column<DateOnly>(type: "date", nullable: true),
                    prep_lead_days = table.Column<int>(type: "int", nullable: false),
                    notes = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pharmacy_regular_patients", x => new { x.pharmacy_id, x.patient_id });
                    table.CheckConstraint("CK_pharmacy_regular_patients_prep_lead_days_range", "prep_lead_days >= 0");
                    table.CheckConstraint("CK_pharmacy_regular_patients_repeat_interval_days_range", "repeat_interval_days > 0");
                    table.ForeignKey(
                        name: "FK_pharmacy_regular_patients_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pharmacy_regular_patients_pharmacies_pharmacy_id",
                        column: x => x.pharmacy_id,
                        principalTable: "pharmacies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_stock",
                columns: table => new
                {
                    pharmacy_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    medicine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pharmacy_stock", x => new { x.pharmacy_id, x.medicine_id });
                    table.CheckConstraint("CK_pharmacy_stock_quantity_range", "quantity >= 0");
                    table.ForeignKey(
                        name: "FK_pharmacy_stock_medicines_medicine_id",
                        column: x => x.medicine_id,
                        principalTable: "medicines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pharmacy_stock_pharmacies_pharmacy_id",
                        column: x => x.pharmacy_id,
                        principalTable: "pharmacies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ai_messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_messages", x => x.id);
                    table.CheckConstraint("CK_ai_messages_sender", "sender IN ('patient', 'assistant')");
                    table.ForeignKey(
                        name: "FK_ai_messages_ai_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "ai_conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "doctor_notes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    doctor_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    visit_date = table.Column<DateOnly>(type: "date", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doctor_notes", x => x.id);
                    table.ForeignKey(
                        name: "FK_doctor_notes_doctors_doctor_id",
                        column: x => x.doctor_id,
                        principalTable: "doctors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_offers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    request_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    completeness_pct = table.Column<int>(type: "int", nullable: false),
                    total_price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    delivery_minutes = table.Column<int>(type: "int", nullable: true),
                    distance_km = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    delivery_option = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    answered_by = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pharmacy_offers", x => x.id);
                    table.CheckConstraint("CK_pharmacy_offers_answered_by", "answered_by IN ('pharmacist', 'ai')");
                    table.CheckConstraint("CK_pharmacy_offers_completeness_pct_range", "completeness_pct BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_pharmacy_offers_delivery_minutes_range", "delivery_minutes >= 0");
                    table.CheckConstraint("CK_pharmacy_offers_delivery_option", "delivery_option IN ('delivery', 'pickup', 'both')");
                    table.CheckConstraint("CK_pharmacy_offers_distance_km_range", "distance_km >= 0");
                    table.CheckConstraint("CK_pharmacy_offers_status", "status IN ('pending', 'accepted', 'rejected', 'expired')");
                    table.CheckConstraint("CK_pharmacy_offers_total_price_range", "total_price >= 0");
                    table.ForeignKey(
                        name: "FK_pharmacy_offers_medicine_requests_request_id",
                        column: x => x.request_id,
                        principalTable: "medicine_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pharmacy_offers_pharmacies_pharmacy_id",
                        column: x => x.pharmacy_id,
                        principalTable: "pharmacies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "request_broadcasts",
                columns: table => new
                {
                    request_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    radius_km = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    sent_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    replied_at = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_request_broadcasts", x => new { x.request_id, x.pharmacy_id });
                    table.CheckConstraint("CK_request_broadcasts_status", "status IN ('sent', 'seen', 'replied', 'unavailable')");
                    table.ForeignKey(
                        name: "FK_request_broadcasts_medicine_requests_request_id",
                        column: x => x.request_id,
                        principalTable: "medicine_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_request_broadcasts_pharmacies_pharmacy_id",
                        column: x => x.pharmacy_id,
                        principalTable: "pharmacies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "request_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    request_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    medicine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    free_text_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    ocr_confidence = table.Column<decimal>(type: "decimal(4,3)", precision: 4, scale: 3, nullable: true),
                    review_status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    reviewed_at = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    reviewed_by_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_request_items", x => x.id);
                    table.CheckConstraint("CK_request_items_ocr_confidence_range", "ocr_confidence BETWEEN 0 AND 1");
                    table.CheckConstraint("CK_request_items_quantity_range", "quantity > 0");
                    table.CheckConstraint("CK_request_items_review_status", "review_status IN ('auto', 'needs_review', 'confirmed')");
                    table.ForeignKey(
                        name: "FK_request_items_medicine_requests_request_id",
                        column: x => x.request_id,
                        principalTable: "medicine_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_request_items_medicines_medicine_id",
                        column: x => x.medicine_id,
                        principalTable: "medicines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_request_items_users_reviewed_by_user_id",
                        column: x => x.reviewed_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dose_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    regimen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    scheduled_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    responded_at = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dose_events", x => x.id);
                    table.CheckConstraint("CK_dose_events_status", "status IN ('pending', 'taken', 'skipped', 'missed')");
                    table.ForeignKey(
                        name: "FK_dose_events_regimens_regimen_id",
                        column: x => x.regimen_id,
                        principalTable: "regimens",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "regimen_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    regimen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    time_of_day = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    days_of_week = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regimen_schedules", x => x.id);
                    table.ForeignKey(
                        name: "FK_regimen_schedules_regimens_regimen_id",
                        column: x => x.regimen_id,
                        principalTable: "regimens",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    offer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    patient_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fulfillment = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    total_price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    delivery_address_snapshot = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.id);
                    table.CheckConstraint("CK_orders_fulfillment", "fulfillment IN ('delivery', 'pickup')");
                    table.CheckConstraint("CK_orders_status", "status IN ('confirmed', 'preparing', 'out_for_delivery', 'ready_for_pickup', 'delivered', 'cancelled')");
                    table.CheckConstraint("CK_orders_total_price_range", "total_price >= 0");
                    table.ForeignKey(
                        name: "FK_orders_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_orders_pharmacies_pharmacy_id",
                        column: x => x.pharmacy_id,
                        principalTable: "pharmacies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_orders_pharmacy_offers_offer_id",
                        column: x => x.offer_id,
                        principalTable: "pharmacy_offers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "offer_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    offer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    request_item_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    available = table.Column<bool>(type: "bit", nullable: false),
                    unit_price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    substitute_medicine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offer_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_offer_items_medicines_substitute_medicine_id",
                        column: x => x.substitute_medicine_id,
                        principalTable: "medicines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offer_items_pharmacy_offers_offer_id",
                        column: x => x.offer_id,
                        principalTable: "pharmacy_offers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_offer_items_request_items_request_item_id",
                        column: x => x.request_item_id,
                        principalTable: "request_items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    order_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sent_at = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_messages", x => x.id);
                    table.CheckConstraint("CK_order_messages_sender", "sender IN ('patient', 'pharmacist')");
                    table.ForeignKey(
                        name: "FK_order_messages_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ai_conversations_patient_id",
                table: "ai_conversations",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "IX_ai_messages_conversation_id",
                table: "ai_messages",
                column: "conversation_id");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_caregiver_links_caregiver_user_id",
                table: "caregiver_links",
                column: "caregiver_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_caregiver_links_pairing_code",
                table: "caregiver_links",
                column: "pairing_code");

            migrationBuilder.CreateIndex(
                name: "IX_caregiver_links_patient_id",
                table: "caregiver_links",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "IX_doctor_notes_doctor_id",
                table: "doctor_notes",
                column: "doctor_id");

            migrationBuilder.CreateIndex(
                name: "IX_doctors_patient_id",
                table: "doctors",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "IX_dose_events_regimen_id",
                table: "dose_events",
                column: "regimen_id");

            migrationBuilder.CreateIndex(
                name: "IX_medicine_requests_patient_id_status",
                table: "medicine_requests",
                columns: new[] { "patient_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_notifications_user_id_read_at",
                table: "notifications",
                columns: new[] { "user_id", "read_at" });

            migrationBuilder.CreateIndex(
                name: "IX_offer_items_offer_id",
                table: "offer_items",
                column: "offer_id");

            migrationBuilder.CreateIndex(
                name: "IX_offer_items_request_item_id",
                table: "offer_items",
                column: "request_item_id");

            migrationBuilder.CreateIndex(
                name: "IX_offer_items_substitute_medicine_id",
                table: "offer_items",
                column: "substitute_medicine_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_messages_order_id",
                table: "order_messages",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_offer_id",
                table: "orders",
                column: "offer_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_orders_patient_id_status",
                table: "orders",
                columns: new[] { "patient_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_orders_pharmacy_id_status",
                table: "orders",
                columns: new[] { "pharmacy_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_password_reset_tokens_token_hash",
                table: "password_reset_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_password_reset_tokens_user_id",
                table: "password_reset_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacies_approval_status",
                table: "pharmacies",
                column: "approval_status");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacies_latitude_longitude",
                table: "pharmacies",
                columns: new[] { "latitude", "longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_pharmacies_owner_user_id",
                table: "pharmacies",
                column: "owner_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacies_reviewed_by_user_id",
                table: "pharmacies",
                column: "reviewed_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacy_documents_pharmacy_id",
                table: "pharmacy_documents",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacy_offers_pharmacy_id",
                table: "pharmacy_offers",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacy_offers_request_id",
                table: "pharmacy_offers",
                column: "request_id");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacy_regular_patients_patient_id",
                table: "pharmacy_regular_patients",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacy_stock_medicine_id",
                table: "pharmacy_stock",
                column: "medicine_id");

            migrationBuilder.CreateIndex(
                name: "IX_push_subscriptions_endpoint",
                table: "push_subscriptions",
                column: "endpoint",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_push_subscriptions_user_id",
                table: "push_subscriptions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_user_id",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_regimen_schedules_regimen_id",
                table: "regimen_schedules",
                column: "regimen_id");

            migrationBuilder.CreateIndex(
                name: "IX_regimens_medicine_id",
                table: "regimens",
                column: "medicine_id");

            migrationBuilder.CreateIndex(
                name: "IX_regimens_patient_id",
                table: "regimens",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "IX_request_broadcasts_pharmacy_id",
                table: "request_broadcasts",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "IX_request_items_medicine_id",
                table: "request_items",
                column: "medicine_id");

            migrationBuilder.CreateIndex(
                name: "IX_request_items_request_id",
                table: "request_items",
                column: "request_id");

            migrationBuilder.CreateIndex(
                name: "IX_request_items_reviewed_by_user_id",
                table: "request_items",
                column: "reviewed_by_user_id");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "users",
                column: "normalized_email");

            migrationBuilder.CreateIndex(
                name: "IX_users_phone",
                table: "users",
                column: "phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "users",
                column: "normalized_user_name",
                unique: true,
                filter: "[normalized_user_name] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ai_messages");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "caregiver_links");

            migrationBuilder.DropTable(
                name: "doctor_notes");

            migrationBuilder.DropTable(
                name: "dose_events");

            migrationBuilder.DropTable(
                name: "notifications");

            migrationBuilder.DropTable(
                name: "offer_items");

            migrationBuilder.DropTable(
                name: "order_messages");

            migrationBuilder.DropTable(
                name: "password_reset_tokens");

            migrationBuilder.DropTable(
                name: "pharmacy_documents");

            migrationBuilder.DropTable(
                name: "pharmacy_regular_patients");

            migrationBuilder.DropTable(
                name: "pharmacy_stock");

            migrationBuilder.DropTable(
                name: "push_subscriptions");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "regimen_schedules");

            migrationBuilder.DropTable(
                name: "request_broadcasts");

            migrationBuilder.DropTable(
                name: "ai_conversations");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "doctors");

            migrationBuilder.DropTable(
                name: "request_items");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "regimens");

            migrationBuilder.DropTable(
                name: "pharmacy_offers");

            migrationBuilder.DropTable(
                name: "medicines");

            migrationBuilder.DropTable(
                name: "medicine_requests");

            migrationBuilder.DropTable(
                name: "pharmacies");

            migrationBuilder.DropTable(
                name: "patients");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
