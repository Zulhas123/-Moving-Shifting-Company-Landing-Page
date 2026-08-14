using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>Team member card with a 3D flip that reveals bio and social links on the reverse face.</summary>
public class TeamMember : BaseEntity
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Designation { get; set; } = string.Empty;

    [MaxLength(1000)] public string? Bio { get; set; }

    [MaxLength(300)] public string? PhotoUrl { get; set; }

    [MaxLength(200)] public string? Email { get; set; }
    [MaxLength(50)] public string? Phone { get; set; }

    [MaxLength(300)] public string? FacebookUrl { get; set; }
    [MaxLength(300)] public string? LinkedInUrl { get; set; }
    [MaxLength(300)] public string? TwitterUrl { get; set; }
    [MaxLength(300)] public string? InstagramUrl { get; set; }

    public int? YearsOfExperience { get; set; }
}
