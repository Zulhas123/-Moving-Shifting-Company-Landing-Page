using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>News / blog article with its own SEO metadata and canonical detail page.</summary>
public class BlogPost : BaseEntity
{
    [Required, MaxLength(220)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(230)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(600)]
    public string? Summary { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    [MaxLength(300)] public string? CoverImageUrl { get; set; }

    [MaxLength(120)] public string Category { get; set; } = "News";

    /// <summary>Comma-separated tags.</summary>
    [MaxLength(400)] public string? Tags { get; set; }

    [MaxLength(150)] public string AuthorName { get; set; } = "Editorial Team";
    [MaxLength(300)] public string? AuthorPhotoUrl { get; set; }

    public DateTime PublishedOnUtc { get; set; } = DateTime.UtcNow;

    public int ReadTimeMinutes { get; set; } = 4;

    public int ViewCount { get; set; }

    public bool IsFeatured { get; set; }

    // ---- Per-post SEO overrides ----
    [MaxLength(200)] public string? MetaTitle { get; set; }
    [MaxLength(400)] public string? MetaDescription { get; set; }
    [MaxLength(400)] public string? MetaKeywords { get; set; }
}
