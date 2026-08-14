using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>Hero slide: headline, sub-headline, media and up to two call-to-action buttons.</summary>
public class HeroBanner : BaseEntity
{
    [Required, MaxLength(60)]
    public string Eyebrow { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Headline { get; set; } = string.Empty;

    /// <summary>Words inside the headline that receive the gradient highlight treatment.</summary>
    [MaxLength(120)]
    public string? HighlightedWords { get; set; }

    [MaxLength(600)]
    public string? SubHeadline { get; set; }

    [MaxLength(300)]
    public string? BackgroundImageUrl { get; set; }

    [MaxLength(300)]
    public string? BackgroundVideoUrl { get; set; }

    /// <summary>Foreground image that receives the parallax 3D tilt treatment.</summary>
    [MaxLength(300)]
    public string? ForegroundImageUrl { get; set; }

    [MaxLength(60)] public string? PrimaryCtaText { get; set; }
    [MaxLength(300)] public string? PrimaryCtaUrl { get; set; }
    [MaxLength(60)] public string? SecondaryCtaText { get; set; }
    [MaxLength(300)] public string? SecondaryCtaUrl { get; set; }
}
