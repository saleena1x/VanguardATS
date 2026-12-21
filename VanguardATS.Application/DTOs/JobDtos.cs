using VanguardATS.Domain.Enums;

namespace VanguardATS.Application.DTOs;

public record CreateJobRequest(
    string Title,
    string Description,
    string Location,
    decimal? MinSalary,
    decimal? MaxSalary,
    JobType JobType,
    WorkMode WorkMode,
    DateTime DeadlineUtc
);

public record JobResponse(
    Guid Id,
    Guid CompanyId,
    string CompanyName,
    string Title,
    string Description,
    string Location,
    decimal? MinSalary,
    decimal? MaxSalary,
    string JobType,
    string WorkMode,
    DateTime DeadlineUtc,
    DateTime CreatedAtUtc
);