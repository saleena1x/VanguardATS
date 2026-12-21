using VanguardATS.Domain.Enums;

namespace VanguardATS.Application.DTOs;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    UserRole Role,
    string? CompanyName = null
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    Guid UserId,
    string FullName,
    string Email,
    string Role
);