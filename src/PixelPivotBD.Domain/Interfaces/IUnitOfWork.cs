using PixelPivotBD.Domain.Entities;

namespace PixelPivotBD.Domain.Interfaces;

/// <summary>
/// Aggregates every repository behind one transactional boundary so a use case can
/// touch several aggregates and commit once.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<SiteSettings> SiteSettings { get; }
    IRepository<HeroBanner> HeroBanners { get; }
    IRepository<Service> Services { get; }
    IRepository<WhyChooseUsItem> WhyChooseUs { get; }
    IRepository<FeatureItem> Features { get; }
    IRepository<ProcessStep> ProcessSteps { get; }
    IRepository<BusinessStatistic> Statistics { get; }
    IRepository<TrustBadge> TrustBadges { get; }
    IRepository<PricingPlan> PricingPlans { get; }
    IRepository<PortfolioItem> Portfolio { get; }
    IRepository<Testimonial> Testimonials { get; }
    IRepository<TeamMember> TeamMembers { get; }
    IRepository<Faq> Faqs { get; }
    IRepository<ClientLogo> ClientLogos { get; }
    IRepository<Certification> Certifications { get; }
    IRepository<BlogPost> BlogPosts { get; }
    IRepository<BusinessHour> BusinessHours { get; }
    IRepository<SocialLink> SocialLinks { get; }
    IRepository<Lead> Leads { get; }
    IRepository<NewsletterSubscriber> Subscribers { get; }
    IRepository<MediaAsset> Media { get; }
    IRepository<PageVisit> PageVisits { get; }
    IRepository<ErrorLog> ErrorLogs { get; }
    IRepository<SeoSetting> SeoSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
