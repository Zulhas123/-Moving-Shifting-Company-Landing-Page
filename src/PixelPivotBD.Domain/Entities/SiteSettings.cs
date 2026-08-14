using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Entities;

/// <summary>
/// Single-row table holding global business identity, contact and theme configuration.
/// Everything here is editable from the admin panel so the landing page can be
/// re-branded for any industry without touching source code.
/// </summary>
public class SiteSettings : BaseEntity
{
    [Required, MaxLength(150)]
    public string CompanyName { get; set; } = "Pixel Pivot BD";

    /// <summary>Long marketing tagline. Used for SEO and the footer, never in the header.</summary>
    [MaxLength(200)]
    public string Tagline { get; set; } = "Premium Moving & Shifting Services";

    /// <summary>
    /// Very short descriptor shown under the logo in the header, where there is only room for
    /// one line. Falls back to <see cref="Tagline"/> when empty. Keep it under ~30 characters.
    /// </summary>
    [MaxLength(60)]
    public string? ShortTagline { get; set; } = "Moving & Shifting Experts";

    [MaxLength(300)]
    public string? LogoUrl { get; set; }

    [MaxLength(300)]
    public string? LogoDarkUrl { get; set; }

    [MaxLength(300)]
    public string? FaviconUrl { get; set; }

    [MaxLength(200)]
    public string? PrimaryEmail { get; set; }

    [MaxLength(200)]
    public string? SupportEmail { get; set; }

    [MaxLength(50)]
    public string? PrimaryPhone { get; set; }

    [MaxLength(50)]
    public string? SecondaryPhone { get; set; }

    [MaxLength(50)]
    public string? WhatsAppNumber { get; set; }

    [MaxLength(500)]
    public string? AddressLine { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    /// <summary>Embed URL for the Google Maps iframe shown in the contact section.</summary>
    [MaxLength(1000)]
    public string? GoogleMapsEmbedUrl { get; set; }

    [MaxLength(50)]
    public string? Latitude { get; set; }

    [MaxLength(50)]
    public string? Longitude { get; set; }

    // ---- Theme / design tokens ----
    [MaxLength(20)] public string PrimaryColor { get; set; } = "#1B3A6B";
    [MaxLength(20)] public string SecondaryColor { get; set; } = "#0E2148";
    [MaxLength(20)] public string AccentColor { get; set; } = "#F5A524";
    [MaxLength(100)] public string HeadingFont { get; set; } = "Sora";
    [MaxLength(100)] public string BodyFont { get; set; } = "Inter";

    // ---- Integrations / marketing ----
    [MaxLength(100)] public string? GoogleAnalyticsId { get; set; }
    [MaxLength(100)] public string? FacebookPixelId { get; set; }
    [MaxLength(300)] public string? LiveChatScriptUrl { get; set; }
    [MaxLength(300)] public string? BrochureFileUrl { get; set; }

    public bool EnableExitIntentPopup { get; set; } = true;
    public bool EnableUrgencyBanner { get; set; } = true;
    public bool EnableLiveChat { get; set; } = true;
    public bool EnableNewsletter { get; set; } = true;
    public bool EnableThreeDEffects { get; set; } = true;

    [MaxLength(300)]
    public string? UrgencyBannerText { get; set; }

    public DateTime? UrgencyBannerExpiresAtUtc { get; set; }

    [MaxLength(2000)]
    public string? FooterAbout { get; set; }

    [MaxLength(200)]
    public string? CopyrightText { get; set; }
}
