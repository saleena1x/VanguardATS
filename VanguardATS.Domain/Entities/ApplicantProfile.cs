using VanguardATS.Domain.Common;

namespace VanguardATS.Domain.Entities;

public class ApplicantProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public string? Headline { get; set; }
    public string? Skills { get; set; }
    public int YearsOfExperience { get; set; }
    public string? CvBlobUrl { get; set; }
    public string? CvFileName { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}