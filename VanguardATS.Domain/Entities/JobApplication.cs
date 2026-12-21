using VanguardATS.Domain.Common;
using VanguardATS.Domain.Enums;

namespace VanguardATS.Domain.Entities;

public class JobApplication : BaseEntity
{
    public Guid JobId { get; set; }
    public Guid ApplicantProfileId { get; set; }
    public ApplicationStage Stage { get; set; } = ApplicationStage.Applied;
    public string? CoverLetter { get; set; }
    public string? HrNotes { get; set; }

    public Job Job { get; set; } = null!;
    public ApplicantProfile ApplicantProfile { get; set; } = null!;
    public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
}