using PixelPivotBD.Domain.Common;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Interfaces;
using PixelPivotBD.Infrastructure.Data;

namespace PixelPivotBD.Infrastructure.Repositories;

/// <summary>
/// Hands out repositories over one shared DbContext and commits them together.
/// Repositories are created lazily and cached per entity type for the request's lifetime.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();
    private bool _disposed;

    public UnitOfWork(ApplicationDbContext context) => _context = context;

    private IRepository<T> Repo<T>() where T : BaseEntity
    {
        if (_repositories.TryGetValue(typeof(T), out var existing))
            return (IRepository<T>)existing;

        var repository = new Repository<T>(_context);
        _repositories[typeof(T)] = repository;
        return repository;
    }

    public IRepository<SiteSettings> SiteSettings => Repo<SiteSettings>();
    public IRepository<HeroBanner> HeroBanners => Repo<HeroBanner>();
    public IRepository<Service> Services => Repo<Service>();
    public IRepository<WhyChooseUsItem> WhyChooseUs => Repo<WhyChooseUsItem>();
    public IRepository<FeatureItem> Features => Repo<FeatureItem>();
    public IRepository<ProcessStep> ProcessSteps => Repo<ProcessStep>();
    public IRepository<BusinessStatistic> Statistics => Repo<BusinessStatistic>();
    public IRepository<TrustBadge> TrustBadges => Repo<TrustBadge>();
    public IRepository<PricingPlan> PricingPlans => Repo<PricingPlan>();
    public IRepository<PortfolioItem> Portfolio => Repo<PortfolioItem>();
    public IRepository<Testimonial> Testimonials => Repo<Testimonial>();
    public IRepository<TeamMember> TeamMembers => Repo<TeamMember>();
    public IRepository<Faq> Faqs => Repo<Faq>();
    public IRepository<ClientLogo> ClientLogos => Repo<ClientLogo>();
    public IRepository<Certification> Certifications => Repo<Certification>();
    public IRepository<BlogPost> BlogPosts => Repo<BlogPost>();
    public IRepository<BusinessHour> BusinessHours => Repo<BusinessHour>();
    public IRepository<SocialLink> SocialLinks => Repo<SocialLink>();
    public IRepository<Lead> Leads => Repo<Lead>();
    public IRepository<NewsletterSubscriber> Subscribers => Repo<NewsletterSubscriber>();
    public IRepository<MediaAsset> Media => Repo<MediaAsset>();
    public IRepository<PageVisit> PageVisits => Repo<PageVisit>();
    public IRepository<ErrorLog> ErrorLogs => Repo<ErrorLog>();
    public IRepository<SeoSetting> SeoSettings => Repo<SeoSetting>();

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;

        // The DbContext is owned by the DI container's scope, so it is not disposed here.
        if (disposing) _repositories.Clear();

        _disposed = true;
    }
}
