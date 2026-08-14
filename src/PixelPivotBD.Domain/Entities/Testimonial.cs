using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>Customer review rendered in the testimonial carousel and in Schema.org review markup.</summary>
public class Testimonial : BaseEntity
{
    [Required, MaxLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    [MaxLength(150)] public string? Designation { get; set; }
    [MaxLength(150)] public string? Company { get; set; }
    [MaxLength(150)] public string? Location { get; set; }

    [Required, MaxLength(1500)]
    public string Message { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [MaxLength(300)] public string? PhotoUrl { get; set; }

    /// <summary>Which service the review refers to; shown as a chip on the card.</summary>
    [MaxLength(120)] public string? ServiceUsed { get; set; }

    public DateTime? ReviewedOn { get; set; }

    public bool IsFeatured { get; set; }
}
