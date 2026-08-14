using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>"Why Choose Us" reason card.</summary>
public class WhyChooseUsItem : BaseEntity
{
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [MaxLength(600)] public string? Description { get; set; }
    [MaxLength(80)] public string IconClass { get; set; } = "bi-check2-circle";
    [MaxLength(300)] public string? ImageUrl { get; set; }
}

/// <summary>Feature / benefit entry shown in the Features &amp; Benefits section.</summary>
public class FeatureItem : BaseEntity
{
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [MaxLength(600)] public string? Description { get; set; }
    [MaxLength(80)] public string IconClass { get; set; } = "bi-stars";
    [MaxLength(300)] public string? ImageUrl { get; set; }
}

/// <summary>A numbered step in the "How We Work" process timeline.</summary>
public class ProcessStep : BaseEntity
{
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [MaxLength(600)] public string? Description { get; set; }
    [MaxLength(80)] public string IconClass { get; set; } = "bi-1-circle";
    [MaxLength(300)] public string? ImageUrl { get; set; }
    [MaxLength(10)] public string StepLabel { get; set; } = "01";
}

/// <summary>Animated counter shown in the hero and statistics strip.</summary>
public class BusinessStatistic : BaseEntity
{
    [Required, MaxLength(100)] public string Label { get; set; } = string.Empty;
    public int Value { get; set; }
    [MaxLength(10)] public string? Suffix { get; set; }
    [MaxLength(10)] public string? Prefix { get; set; }
    [MaxLength(80)] public string IconClass { get; set; } = "bi-graph-up-arrow";
}

/// <summary>Trust badge / security indicator rendered under the hero CTAs.</summary>
public class TrustBadge : BaseEntity
{
    [Required, MaxLength(120)] public string Title { get; set; } = string.Empty;
    [MaxLength(300)] public string? Subtitle { get; set; }
    [MaxLength(80)] public string IconClass { get; set; } = "bi-shield-check";
    [MaxLength(300)] public string? ImageUrl { get; set; }
}

/// <summary>Client logo strip entry.</summary>
public class ClientLogo : BaseEntity
{
    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(300)] public string LogoUrl { get; set; } = string.Empty;
    [MaxLength(300)] public string? WebsiteUrl { get; set; }
}

/// <summary>Certification or award earned by the business.</summary>
public class Certification : BaseEntity
{
    [Required, MaxLength(180)] public string Title { get; set; } = string.Empty;
    [MaxLength(500)] public string? Description { get; set; }
    [MaxLength(300)] public string? ImageUrl { get; set; }
    [MaxLength(120)] public string? IssuedBy { get; set; }
    public int? IssuedYear { get; set; }
    /// <summary>"Certification" or "Award" &mdash; drives which tab the item appears under.</summary>
    [MaxLength(30)] public string Kind { get; set; } = "Certification";
}

/// <summary>Opening hours row for the business-hours card.</summary>
public class BusinessHour : BaseEntity
{
    [Required, MaxLength(30)] public string DayLabel { get; set; } = string.Empty;
    [MaxLength(60)] public string OpenTime { get; set; } = "09:00 AM";
    [MaxLength(60)] public string CloseTime { get; set; } = "09:00 PM";
    public bool IsClosed { get; set; }
    public bool IsToday { get; set; }
}

/// <summary>Social profile link rendered in the header, footer and contact card.</summary>
public class SocialLink : BaseEntity
{
    [Required, MaxLength(60)] public string Platform { get; set; } = string.Empty;
    [Required, MaxLength(300)] public string Url { get; set; } = string.Empty;
    [MaxLength(80)] public string IconClass { get; set; } = "bi-link-45deg";
    [MaxLength(20)] public string? BrandColor { get; set; }
}
