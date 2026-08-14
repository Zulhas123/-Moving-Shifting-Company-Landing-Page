using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Application.DTOs;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Application.Services;

/// <summary>
/// Loads every content collection the landing page needs and caches the assembled model.
/// Any admin write calls <see cref="InvalidateCache"/>, so editors see changes immediately
/// while anonymous traffic is served from memory.
/// </summary>
public class LandingPageService : ILandingPageService
{
    internal const string CacheKey = "landing-page-model";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    private readonly IUnitOfWork _uow;
    private readonly IMemoryCache _cache;
    private readonly ILogger<LandingPageService> _logger;

    public LandingPageService(IUnitOfWork uow, IMemoryCache cache, ILogger<LandingPageService> logger)
    {
        _uow = uow;
        _cache = cache;
        _logger = logger;
    }

    public async Task<LandingPageViewModel> GetLandingPageAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out LandingPageViewModel? cached) && cached is not null)
            return cached;

        var model = await BuildAsync(ct);

        _cache.Set(CacheKey, model, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheDuration,
            Size = 1
        });

        return model;
    }

    private async Task<LandingPageViewModel> BuildAsync(CancellationToken ct)
    {
        _logger.LogInformation("Building landing page model from the database.");

        // Ordered by DisplayOrder so the admin drag-and-drop reorder screens control layout.
        static Func<IQueryable<T>, IOrderedQueryable<T>> ByOrder<T>() where T : Domain.Common.BaseEntity =>
            q => q.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id);

        var settings = await _uow.SiteSettings.FirstOrDefaultAsync(s => s.Id > 0, ct) ?? new SiteSettings();

        return new LandingPageViewModel
        {
            Settings = settings,
            Seo = await GetSeoAsync("/", ct),
            HeroBanners = await _uow.HeroBanners.FindAsync(orderBy: ByOrder<HeroBanner>(), ct: ct),
            Services = await _uow.Services.FindAsync(orderBy: ByOrder<Service>(), ct: ct),
            WhyChooseUs = await _uow.WhyChooseUs.FindAsync(orderBy: ByOrder<WhyChooseUsItem>(), ct: ct),
            Features = await _uow.Features.FindAsync(orderBy: ByOrder<FeatureItem>(), ct: ct),
            ProcessSteps = await _uow.ProcessSteps.FindAsync(orderBy: ByOrder<ProcessStep>(), ct: ct),
            Statistics = await _uow.Statistics.FindAsync(orderBy: ByOrder<BusinessStatistic>(), ct: ct),
            TrustBadges = await _uow.TrustBadges.FindAsync(orderBy: ByOrder<TrustBadge>(), ct: ct),
            PricingPlans = await _uow.PricingPlans.FindAsync(orderBy: ByOrder<PricingPlan>(), ct: ct),
            Portfolio = await _uow.Portfolio.FindAsync(orderBy: ByOrder<PortfolioItem>(), ct: ct),
            Testimonials = await _uow.Testimonials.FindAsync(orderBy: ByOrder<Testimonial>(), ct: ct),
            TeamMembers = await _uow.TeamMembers.FindAsync(orderBy: ByOrder<TeamMember>(), ct: ct),
            Faqs = await _uow.Faqs.FindAsync(orderBy: ByOrder<Faq>(), ct: ct),
            ClientLogos = await _uow.ClientLogos.FindAsync(orderBy: ByOrder<ClientLogo>(), ct: ct),
            Certifications = await _uow.Certifications.FindAsync(orderBy: ByOrder<Certification>(), ct: ct),
            BusinessHours = await _uow.BusinessHours.FindAsync(orderBy: ByOrder<BusinessHour>(), ct: ct),
            SocialLinks = await _uow.SocialLinks.FindAsync(orderBy: ByOrder<SocialLink>(), ct: ct),
            BlogPosts = await _uow.BlogPosts.FindAsync(
                predicate: b => b.PublishedOnUtc <= DateTime.UtcNow,
                orderBy: q => q.OrderByDescending(b => b.PublishedOnUtc),
                take: 6,
                ct: ct)
        };
    }

    public async Task<SiteSettings> GetSettingsAsync(CancellationToken ct = default) =>
        await _uow.SiteSettings.FirstOrDefaultAsync(s => s.Id > 0, ct) ?? new SiteSettings();

    public async Task<SeoSetting> GetSeoAsync(string pagePath, CancellationToken ct = default)
    {
        var exact = await _uow.SeoSettings.FirstOrDefaultAsync(s => s.PagePath == pagePath, ct);
        if (exact is not null) return exact;

        // Fall back to the site-wide default row so every page still emits complete metadata.
        return await _uow.SeoSettings.FirstOrDefaultAsync(s => s.PagePath == "/", ct) ?? new SeoSetting();
    }

    public void InvalidateCache() => _cache.Remove(CacheKey);
}
