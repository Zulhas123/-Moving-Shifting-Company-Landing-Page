using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;
using PixelPivotBD.Domain.Enums;

namespace PixelPivotBD.Domain.Entities;

/// <summary>
/// A captured enquiry. Covers the contact form, quote request, callback request and
/// exit-intent offer &mdash; the <see cref="Source"/> discriminates between them.
/// </summary>
public class Lead : BaseEntity
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(200), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(50), Phone]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(200)] public string? Subject { get; set; }

    [MaxLength(4000)] public string? Message { get; set; }

    [MaxLength(150)] public string? ServiceInterest { get; set; }

    [MaxLength(250)] public string? MovingFrom { get; set; }
    [MaxLength(250)] public string? MovingTo { get; set; }
    public DateTime? PreferredDate { get; set; }

    [MaxLength(100)] public string? Budget { get; set; }

    public LeadSource Source { get; set; } = LeadSource.ContactForm;

    public LeadStatus Status { get; set; } = LeadStatus.New;

    [MaxLength(2000)] public string? AdminNotes { get; set; }

    // ---- Request diagnostics, useful for attribution ----
    [MaxLength(64)] public string? IpAddress { get; set; }
    [MaxLength(400)] public string? UserAgent { get; set; }
    [MaxLength(400)] public string? Referrer { get; set; }
    [MaxLength(200)] public string? LandingPage { get; set; }

    public bool IsRead { get; set; }
    public DateTime? RespondedAtUtc { get; set; }
}
