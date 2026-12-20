namespace PharmaCare.DTOs;

public record RegimenScheduleDto(
    string TimeOfDay,
    int[]? DaysOfWeek
);

public record RegimenRequest(
    Guid? MedicineId,
    string MedicineName,
    string? InstructionsText,
    string? PhotoUrl,
    string? VoiceNoteUrl,
    int StockQuantity,
    int RefillThreshold,
    List<RegimenScheduleDto> Schedule
);

public record RegimenResponse(
    Guid Id,
    Guid? MedicineId,
    string MedicineName,
    string? InstructionsText,
    string? PhotoUrl,
    string? VoiceNoteUrl,
    int StockQuantity,
    int RefillThreshold,
    bool IsActive,
    List<RegimenScheduleDto> Schedule
);

public record DoseEventResponse(
    Guid Id,
    Guid RegimenId,
    string MedicineName,
    DateTime ScheduledAt,
    string Status,
    DateTime? RespondedAt
);

public record AnswerDoseEventRequest(
    string Status
);

public record AdherenceResponse(
    string Period,
    int Taken,
    int Skipped,
    int Missed,
    int Total,
    decimal RatePct
);
