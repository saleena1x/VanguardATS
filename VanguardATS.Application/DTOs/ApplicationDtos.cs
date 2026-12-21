using VanguardATS.Domain.Enums;

namespace VanguardATS.Application.DTOs;

public record ApplyJobRequest(
    Guid JobId,
    string? CoverLetter
);

public record UpdateApplicationStageRequest(
    ApplicationStage Stage,
    string? Notes
);

public record ApplicationResponse(
    Guid Id,
    Guid JobId,
    string JobTitle,
    Guid ApplicantProfileId,
    string ApplicantName,
    string ApplicantEmail,
    string Stage,
    string? CoverLetter,
    DateTime CreatedAtUtc
);