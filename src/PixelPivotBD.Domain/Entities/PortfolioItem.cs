using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>Completed project shown in the filterable portfolio gallery.</summary>
public class PortfolioItem : BaseEntity
{
    [Required, MaxLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(190)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Category { get; set; } = "Residential";

    [MaxLength(600)]
    public string? ShortDescription { get; set; }

    public string? FullDescription { get; set; }

    [Required, MaxLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Optional "before" photo. When present the card renders a drag-to-compare slider.</summary>
    [MaxLength(300)]
    public string? BeforeImageUrl { get; set; }

    [MaxLength(300)]
    public string? AfterImageUrl { get; set; }

    [MaxLength(150)] public string? ClientName { get; set; }
    [MaxLength(150)] public string? Location { get; set; }
    public DateTime? CompletedOn { get; set; }

    public bool IsFeatured { get; set; }
}
