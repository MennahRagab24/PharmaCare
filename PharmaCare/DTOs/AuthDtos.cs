namespace PharmaCare.DTOs;

public record RegisterRequest(
    string FullName,
    string Email,
    string Phone,
    string Password,
    string Role = "patient"
);

public record LoginRequest(
    string Email,
    string Password,
    bool RememberMe = false
);

public record ForgotPasswordRequest(
    string Email
);

public record ResetPasswordRequest(
    string Token,
    string NewPassword
);

public record AuthResponse(
    Guid UserId,
    string FullName,
    string Email,
    string Phone,
    string Role,
    string Status
);

public record SessionResponse(
    int ExpiresIn,
    AuthResponse User
);
