using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;
using PixelPivotBD.Domain.Enums;

namespace PixelPivotBD.Domain.Entities;

/// <summary>Newsletter subscriber captured from the footer or exit-intent popup.</summary>
public class NewsletterSubscriber : BaseEntity
{
    [Required, MaxLength(200), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(150)] public string? Name { get; set; }
    [MaxLength(100)] public string? SourceSection { get; set; }
    [MaxLength(64)] public string? IpAddress { get; set; }

    public bool IsConfirmed { get; set; } = true;
    public DateTime? UnsubscribedAtUtc { get; set; }
}

/// <summary>Asset stored in the admin media library and reusable across every content type.</summary>
public class MediaAsset : BaseEntity
{
    [Required, MaxLength(260)] public string FileName { get; set; } = string.Empty;
    [Required, MaxLength(400)] public string Url { get; set; } = string.Empty;
    [MaxLength(200)] public string? AltText { get; set; }
    [MaxLength(150)] public string? Folder { get; set; }
    [MaxLength(120)] public string? ContentType { get; set; }
    public long SizeInBytes { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public MediaType MediaType { get; set; } = MediaType.Image;
}

/// <summary>
/// One row per page view. Powers the analytics dashboard without any third-party dependency.
/// </summary>
public class PageVisit : BaseEntity
{
    [MaxLength(300)] public string Path { get; set; } = "/";
    [MaxLength(64)] public string? IpAddress { get; set; }
    [MaxLength(400)] public string? UserAgent { get; set; }
    [MaxLength(400)] public string? Referrer { get; set; }
    [MaxLength(100)] public string? DeviceType { get; set; }
    [MaxLength(100)] public string? Browser { get; set; }
    [MaxLength(64)] public string? SessionId { get; set; }
    public DateTime VisitedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Persisted application error, surfaced on the admin "Error Log" screen.</summary>
public class ErrorLog : BaseEntity
{
    [MaxLength(500)] public string? Message { get; set; }
    public string? StackTrace { get; set; }
    [MaxLength(300)] public string? Source { get; set; }
    [MaxLength(300)] public string? Path { get; set; }
    [MaxLength(30)] public string? HttpMethod { get; set; }
    public int? StatusCode { get; set; }
    [MaxLength(200)] public string? UserName { get; set; }
    [MaxLength(64)] public string? IpAddress { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Global SEO defaults plus per-route overrides, all editable from the admin panel.</summary>
public class SeoSetting : BaseEntity
{
    /// <summary>Route this record applies to, e.g. "/" or "/blog". "/" is the site-wide default.</summary>
    [Required, MaxLength(200)]
    public string PagePath { get; set; } = "/";

    [MaxLength(200)] public string? MetaTitle { get; set; }
    [MaxLength(400)] public string? MetaDescription { get; set; }
    [MaxLength(400)] public string? MetaKeywords { get; set; }
    [MaxLength(300)] public string? CanonicalUrl { get; set; }
    [MaxLength(100)] public string RobotsDirective { get; set; } = "index, follow";

    // ---- Open Graph ----
    [MaxLength(200)] public string? OgTitle { get; set; }
    [MaxLength(400)] public string? OgDescription { get; set; }
    [MaxLength(300)] public string? OgImageUrl { get; set; }
    [MaxLength(50)] public string OgType { get; set; } = "website";

    // ---- Twitter Card ----
    [MaxLength(50)] public string TwitterCard { get; set; } = "summary_large_image";
    [MaxLength(100)] public string? TwitterSite { get; set; }
    [MaxLength(200)] public string? TwitterTitle { get; set; }
    [MaxLength(400)] public string? TwitterDescription { get; set; }
    [MaxLength(300)] public string? TwitterImageUrl { get; set; }

    /// <summary>Raw JSON-LD appended to the page head, for advanced structured data.</summary>
    public string? StructuredDataJson { get; set; }
}
