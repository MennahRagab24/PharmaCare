namespace PharmaCare.DTOs;

public record CreateAiConversationRequest(
    string Kind
);

public record AiConversationResponse(
    Guid Id,
    Guid PatientId,
    string Kind,
    DateTime CreatedAt
);

public record CreateAiMessageRequest(
    string Content
);

public record AiMessageResponse(
    Guid Id,
    Guid ConversationId,
    string Sender,
    string Content,
    DateTime CreatedAt
);
