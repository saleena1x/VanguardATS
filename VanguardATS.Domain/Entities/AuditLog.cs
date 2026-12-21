using VanguardATS.Domain.Common;

namespace VanguardATS.Domain.Entities;

public class AuditLog : BaseEntity
{
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // e.g., "StageChanged", "JobPublished"
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public Guid? PerformedByUserId { get; set; }
}