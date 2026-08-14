using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;

namespace PixelPivotBD.Web.Areas.Admin.Controllers;

// Each controller below inherits the full CRUD surface from AdminContentController<T>
// and supplies only its display metadata. Adding a new manageable content type is a
// four-line controller plus two Razor views.

public class HeroBannersController : AdminContentController<HeroBanner>
{
    public HeroBannersController(IContentService<HeroBanner> service) : base(service) { }
    protected override string DisplayName => "Hero Banners";
    protected override string Icon => "bi-images";
    protected override string Description => "Headlines, background media and call-to-action buttons for the hero slider.";
}

public class ServicesController : AdminContentController<Service>
{
    public ServicesController(IContentService<Service> service) : base(service) { }
    protected override string DisplayName => "Services";
    protected override string Icon => "bi-grid-3x3-gap-fill";
    protected override string Description => "The service cards shown on the landing page and their detail pages.";
}

public class WhyChooseUsController : AdminContentController<WhyChooseUsItem>
{
    public WhyChooseUsController(IContentService<WhyChooseUsItem> service) : base(service) { }
    protected override string DisplayName => "Why Choose Us";
    protected override string Icon => "bi-shield-fill-check";
    protected override string Description => "Reasons customers should pick your business over a competitor.";
}

public class FeaturesController : AdminContentController<FeatureItem>
{
    public FeaturesController(IContentService<FeatureItem> service) : base(service) { }
    protected override string DisplayName => "Features & Benefits";
    protected override string Icon => "bi-stars";
    protected override string Description => "Included benefits highlighted in the features section.";
}

public class ProcessStepsController : AdminContentController<ProcessStep>
{
    public ProcessStepsController(IContentService<ProcessStep> service) : base(service) { }
    protected override string DisplayName => "Work Process";
    protected override string Icon => "bi-diagram-3-fill";
    protected override string Description => "The numbered steps in your 'How We Work' timeline.";
}

public class StatisticsController : AdminContentController<BusinessStatistic>
{
    public StatisticsController(IContentService<BusinessStatistic> service) : base(service) { }
    protected override string DisplayName => "Business Statistics";
    protected override string Icon => "bi-graph-up-arrow";
    protected override string Description => "Animated counters shown in the statistics strip.";
}

public class TrustBadgesController : AdminContentController<TrustBadge>
{
    public TrustBadgesController(IContentService<TrustBadge> service) : base(service) { }
    protected override string DisplayName => "Trust Badges";
    protected override string Icon => "bi-patch-check-fill";
    protected override string Description => "Credibility indicators displayed beneath the hero call-to-action buttons.";
}

public class PricingController : AdminContentController<PricingPlan>
{
    public PricingController(IContentService<PricingPlan> service) : base(service) { }
    protected override string DisplayName => "Pricing Plans";
    protected override string Icon => "bi-tags-fill";
    protected override string Description => "Packages and prices shown in the pricing table.";
}

public class PortfolioController : AdminContentController<PortfolioItem>
{
    public PortfolioController(IContentService<PortfolioItem> service) : base(service) { }
    protected override string DisplayName => "Portfolio & Projects";
    protected override string Icon => "bi-briefcase-fill";
    protected override string Description => "Completed projects, including optional before/after photographs.";
}

public class TestimonialsController : AdminContentController<Testimonial>
{
    public TestimonialsController(IContentService<Testimonial> service) : base(service) { }
    protected override string DisplayName => "Testimonials";
    protected override string Icon => "bi-chat-quote-fill";
    protected override string Description => "Customer reviews shown in the carousel and in Schema.org review markup.";
}

public class TeamController : AdminContentController<TeamMember>
{
    public TeamController(IContentService<TeamMember> service) : base(service) { }
    protected override string DisplayName => "Team Members";
    protected override string Icon => "bi-people-fill";
    protected override string Description => "Staff profiles rendered as 3D flip cards.";
}

public class FaqsController : AdminContentController<Faq>
{
    public FaqsController(IContentService<Faq> service) : base(service) { }
    protected override string DisplayName => "FAQs";
    protected override string Icon => "bi-question-circle-fill";
    protected override string Description => "Questions and answers, also published as FAQPage structured data.";
}

public class ClientsController : AdminContentController<ClientLogo>
{
    public ClientsController(IContentService<ClientLogo> service) : base(service) { }
    protected override string DisplayName => "Client Logos";
    protected override string Icon => "bi-buildings-fill";
    protected override string Description => "Logos shown in the scrolling client strip.";
}

public class CertificationsController : AdminContentController<Certification>
{
    public CertificationsController(IContentService<Certification> service) : base(service) { }
    protected override string DisplayName => "Certifications & Awards";
    protected override string Icon => "bi-award-fill";
    protected override string Description => "Accreditations and industry awards.";
}

public class BlogController : AdminContentController<BlogPost>
{
    public BlogController(IContentService<BlogPost> service) : base(service) { }
    protected override string DisplayName => "Blog Posts";
    protected override string Icon => "bi-newspaper";
    protected override string Description => "Articles, their content and their per-post SEO metadata.";
}

public class BusinessHoursController : AdminContentController<BusinessHour>
{
    public BusinessHoursController(IContentService<BusinessHour> service) : base(service) { }
    protected override string DisplayName => "Business Hours";
    protected override string Icon => "bi-clock-fill";
    protected override string Description => "Opening times shown in the contact section and structured data.";
}

public class SocialLinksController : AdminContentController<SocialLink>
{
    public SocialLinksController(IContentService<SocialLink> service) : base(service) { }
    protected override string DisplayName => "Social Links";
    protected override string Icon => "bi-share-fill";
    protected override string Description => "Social profiles linked from the footer and contact section.";
}

public class SeoController : AdminContentController<SeoSetting>
{
    public SeoController(IContentService<SeoSetting> service) : base(service) { }
    protected override string DisplayName => "SEO Settings";
    protected override string Icon => "bi-search";
    protected override string Description => "Per-route meta tags, Open Graph, Twitter Cards and canonical URLs.";
}
