using Microsoft.Extensions.DependencyInjection;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Application.Services;

namespace PixelPivotBD.Application;

/// <summary>Registers every Application-layer service so the host wires the layer with one call.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<ILandingPageService, LandingPageService>();
        services.AddScoped<ILeadService, LeadService>();
        services.AddScoped<INewsletterService, NewsletterService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<IErrorLogService, ErrorLogService>();
        services.AddScoped<ISitemapService, SitemapService>();

        // Open generic: one registration covers admin CRUD for every content entity.
        services.AddScoped(typeof(IContentService<>), typeof(ContentService<>));

        return services;
    }
}
