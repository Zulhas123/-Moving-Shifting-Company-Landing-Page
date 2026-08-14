using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>A core service offered by the business (Home Shifting, Office Relocation, ...).</summary>
public class Service : BaseEntity
{
    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? ShortDescription { get; set; }

    public string? FullDescription { get; set; }

    /// <summary>Bootstrap Icons class name, e.g. "bi-truck".</summary>
    [MaxLength(80)]
    public string IconClass { get; set; } = "bi-box-seam";

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    [MaxLength(100)]
    public string? StartingPrice { get; set; }

    /// <summary>Newline-separated bullet points rendered under the service card.</summary>
    [MaxLength(1500)]
    public string? Highlights { get; set; }

    public bool IsFeatured { get; set; }
}
