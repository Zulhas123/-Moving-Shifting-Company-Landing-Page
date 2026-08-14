using PixelPivotBD.Domain.Entities;

namespace PixelPivotBD.Application.DTOs;

/// <summary>
/// Everything the landing page renders, assembled by a single service call so the view
/// performs no data access and the whole page can be cached as one unit.
/// </summary>
public class LandingPageViewModel
{
    public SiteSettings Settings { get; set; } = new();
    public SeoSetting Seo { get; set; } = new();

    public IReadOnlyList<HeroBanner> HeroBanners { get; set; } = Array.Empty<HeroBanner>();
    public IReadOnlyList<Service> Services { get; set; } = Array.Empty<Service>();
    public IReadOnlyList<WhyChooseUsItem> WhyChooseUs { get; set; } = Array.Empty<WhyChooseUsItem>();
    public IReadOnlyList<FeatureItem> Features { get; set; } = Array.Empty<FeatureItem>();
    public IReadOnlyList<ProcessStep> ProcessSteps { get; set; } = Array.Empty<ProcessStep>();
    public IReadOnlyList<BusinessStatistic> Statistics { get; set; } = Array.Empty<BusinessStatistic>();
    public IReadOnlyList<TrustBadge> TrustBadges { get; set; } = Array.Empty<TrustBadge>();
    public IReadOnlyList<PricingPlan> PricingPlans { get; set; } = Array.Empty<PricingPlan>();
    public IReadOnlyList<PortfolioItem> Portfolio { get; set; } = Array.Empty<PortfolioItem>();
    public IReadOnlyList<Testimonial> Testimonials { get; set; } = Array.Empty<Testimonial>();
    public IReadOnlyList<TeamMember> TeamMembers { get; set; } = Array.Empty<TeamMember>();
    public IReadOnlyList<Faq> Faqs { get; set; } = Array.Empty<Faq>();
    public IReadOnlyList<ClientLogo> ClientLogos { get; set; } = Array.Empty<ClientLogo>();
    public IReadOnlyList<Certification> Certifications { get; set; } = Array.Empty<Certification>();
    public IReadOnlyList<BlogPost> BlogPosts { get; set; } = Array.Empty<BlogPost>();
    public IReadOnlyList<BusinessHour> BusinessHours { get; set; } = Array.Empty<BusinessHour>();
    public IReadOnlyList<SocialLink> SocialLinks { get; set; } = Array.Empty<SocialLink>();

    public LeadFormDto ContactForm { get; set; } = new();

    /// <summary>Distinct portfolio categories, used to build the gallery filter buttons.</summary>
    public IReadOnlyList<string> PortfolioCategories => Portfolio
        .Select(p => p.Category)
        .Where(c => !string.IsNullOrWhiteSpace(c))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(c => c)
        .ToList();

    /// <summary>Average customer rating, rendered as the AggregateRating in structured data.</summary>
    public double AverageRating => Testimonials.Count == 0
        ? 5.0
        : Math.Round(Testimonials.Average(t => t.Rating), 1);

    public bool HasBeforeAfter => Portfolio.Any(p =>
        !string.IsNullOrWhiteSpace(p.BeforeImageUrl) && !string.IsNullOrWhiteSpace(p.AfterImageUrl));
}
