using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>FAQ entry. Also emitted as Schema.org FAQPage structured data.</summary>
public class Faq : BaseEntity
{
    [Required, MaxLength(400)]
    public string Question { get; set; } = string.Empty;

    [Required]
    public string Answer { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Category { get; set; } = "General";

    public bool IsOpenByDefault { get; set; }
}
