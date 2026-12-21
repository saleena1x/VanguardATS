using VanguardATS.Domain.Common;

namespace VanguardATS.Domain.Entities;

public class Company : BaseEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}