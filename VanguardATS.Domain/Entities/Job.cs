using VanguardATS.Domain.Common;
using VanguardATS.Domain.Enums;

namespace VanguardATS.Domain.Entities;

public class Job : BaseEntity
{
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public JobType JobType { get; set; }
    public WorkMode WorkMode { get; set; }
    public DateTime DeadlineUtc { get; set; }
    public bool IsPublished { get; set; } = true;

    public Company Company { get; set; } = null!;
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}