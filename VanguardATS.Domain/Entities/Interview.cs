using VanguardATS.Domain.Common;

namespace VanguardATS.Domain.Entities;

public class Interview : BaseEntity
{
    public Guid JobApplicationId { get; set; }
    public DateTime ScheduledAtUtc { get; set; }
    public string MeetingLink { get; set; } = string.Empty;
    public string RoundName { get; set; } = "Technical Round";
    public string? Feedback { get; set; }

    public JobApplication JobApplication { get; set; } = null!;
}