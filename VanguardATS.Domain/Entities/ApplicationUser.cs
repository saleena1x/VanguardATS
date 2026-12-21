using VanguardATS.Domain.Common;
using VanguardATS.Domain.Enums;

namespace VanguardATS.Domain.Entities;

public class ApplicationUser : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Company? Company { get; set; }
    public ApplicantProfile? ApplicantProfile { get; set; }
}