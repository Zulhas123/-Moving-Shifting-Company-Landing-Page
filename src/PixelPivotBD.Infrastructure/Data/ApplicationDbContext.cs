using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PixelPivotBD.Domain.Common;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Infrastructure.Identity;

namespace PixelPivotBD.Infrastructure.Data;

/// <summary>
/// EF Core Code First context for the whole application, including ASP.NET Identity tables.
/// Applies a global soft-delete filter and stamps audit columns on every save.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<SiteSettings> SiteSettings => Set<SiteSettings>();
    public DbSet<HeroBanner> HeroBanners => Set<HeroBanner>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<WhyChooseUsItem> WhyChooseUsItems => Set<WhyChooseUsItem>();
    public DbSet<FeatureItem> FeatureItems => Set<FeatureItem>();
    public DbSet<ProcessStep> ProcessSteps => Set<ProcessStep>();
    public DbSet<BusinessStatistic> BusinessStatistics => Set<BusinessStatistic>();
    public DbSet<TrustBadge> TrustBadges => Set<TrustBadge>();
    public DbSet<PricingPlan> PricingPlans => Set<PricingPlan>();
    public DbSet<PortfolioItem> PortfolioItems => Set<PortfolioItem>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<ClientLogo> ClientLogos => Set<ClientLogo>();
    public DbSet<Certification> Certifications => Set<Certification>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<BusinessHour> BusinessHours => Set<BusinessHour>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();
    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();
    public DbSet<PageVisit> PageVisits => Set<PageVisit>();
    public DbSet<ErrorLog> ErrorLogs => Set<ErrorLog>();
    public DbSet<SeoSetting> SeoSettings => Set<SeoSetting>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Shared conventions for every domain entity: money precision, soft-delete filter,
        // and indexes on the columns the landing page and admin grids sort/filter by.
        foreach (var entityType in builder.Model.GetEntityTypes()
                     .Where(t => typeof(BaseEntity).IsAssignableFrom(t.ClrType)))
        {
            var entity = builder.Entity(entityType.ClrType);

            entity.HasQueryFilter(BuildSoftDeleteFilter(entityType.ClrType));
            entity.HasIndex(nameof(BaseEntity.IsDeleted));
            entity.HasIndex(nameof(BaseEntity.IsActive), nameof(BaseEntity.DisplayOrder));

            foreach (var prop in entityType.GetProperties()
                         .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                entity.Property(prop.Name).HasPrecision(18, 2);
            }
        }

        // Slugs and emails must be unique so canonical URLs and subscriber lists stay clean.
        builder.Entity<Service>().HasIndex(s => s.Slug).IsUnique();
        builder.Entity<BlogPost>().HasIndex(b => b.Slug).IsUnique();
        builder.Entity<PortfolioItem>().HasIndex(p => p.Slug).IsUnique();
        builder.Entity<NewsletterSubscriber>().HasIndex(s => s.Email).IsUnique();
        builder.Entity<SeoSetting>().HasIndex(s => s.PagePath).IsUnique();

        builder.Entity<Lead>().HasIndex(l => l.CreatedAtUtc);
        builder.Entity<Lead>().HasIndex(l => new { l.Status, l.IsRead });
        builder.Entity<PageVisit>().HasIndex(v => v.VisitedAtUtc);
        builder.Entity<PageVisit>().HasIndex(v => v.Path);
        builder.Entity<BlogPost>().HasIndex(b => b.PublishedOnUtc);
        builder.Entity<ErrorLog>().HasIndex(e => e.OccurredAtUtc);

        // Shorten Identity table names so the schema reads cleanly next to the domain tables.
        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>().ToTable("Roles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("UserTokens");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("RoleClaims");
    }

    /// <summary>Builds <c>e =&gt; !e.IsDeleted</c> for the given entity type.</summary>
    private static System.Linq.Expressions.LambdaExpression BuildSoftDeleteFilter(Type clrType)
    {
        var parameter = System.Linq.Expressions.Expression.Parameter(clrType, "e");
        var property = System.Linq.Expressions.Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
        var body = System.Linq.Expressions.Expression.Not(property);

        return System.Linq.Expressions.Expression.Lambda(body, parameter);
    }

    public override int SaveChanges()
    {
        StampAuditFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Keeps CreatedAtUtc/UpdatedAtUtc correct without every service remembering to set them.</summary>
    private void StampAuditFields()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreatedAtUtc == default)
                        entry.Entity.CreatedAtUtc = DateTime.UtcNow;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
                    entry.Property(nameof(BaseEntity.CreatedAtUtc)).IsModified = false;
                    break;
            }
        }
    }
}
