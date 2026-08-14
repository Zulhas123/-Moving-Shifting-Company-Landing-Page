using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>A packaged offer shown in the pricing table.</summary>
public class PricingPlan : BaseEntity
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [Range(0, 99999999)]
    public decimal Price { get; set; }

    /// <summary>Original price used to render the struck-through "was" figure.</summary>
    [Range(0, 99999999)]
    public decimal? OldPrice { get; set; }

    [MaxLength(10)] public string CurrencySymbol { get; set; } = "৳";

    [MaxLength(40)] public string? BillingPeriod { get; set; } = "per move";

    /// <summary>Newline-separated feature list. Prefix a line with "-" to render it disabled.</summary>
    [MaxLength(2000)]
    public string? Features { get; set; }

    public bool IsMostPopular { get; set; }

    [MaxLength(40)] public string? BadgeText { get; set; }

    [MaxLength(60)] public string CtaText { get; set; } = "Choose Plan";
    [MaxLength(300)] public string CtaUrl { get; set; } = "#contact";

    [MaxLength(80)] public string IconClass { get; set; } = "bi-box";
}
