using PixelPivotBD.Application.Interfaces;

namespace PixelPivotBD.Web.Middleware;

/// <summary>
/// Records a page view for successful public GET requests. Static files, admin routes and
/// obvious bot traffic are skipped so the dashboard reflects real visitors.
/// </summary>
public class AnalyticsMiddleware
{
    private static readonly string[] IgnoredPrefixes =
    {
        "/admin", "/account", "/lib", "/css", "/js", "/images", "/uploads",
        "/favicon", "/robots.txt", "/sitemap.xml", "/error", "/api/track"
    };

    private static readonly string[] BotMarkers =
    {
        "bot", "crawler", "spider", "slurp", "bingpreview", "lighthouse", "headlesschrome"
    };

    private readonly RequestDelegate _next;

    public AnalyticsMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IAnalyticsService analytics)
    {
        await _next(context);

        if (!ShouldTrack(context)) return;

        // Fire-and-forget would race the scoped DbContext's disposal, so this is awaited;
        // the insert is a single row and the service swallows its own failures.
        await analytics.TrackVisitAsync(context.ToRequestContext(), context.Request.Path);
    }

    private static bool ShouldTrack(HttpContext context)
    {
        if (!HttpMethods.IsGet(context.Request.Method)) return false;
        if (context.Response.StatusCode is < 200 or >= 400) return false;

        var path = context.Request.Path.Value ?? "/";

        if (IgnoredPrefixes.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            return false;

        var userAgent = context.Request.Headers.UserAgent.ToString();

        if (string.IsNullOrWhiteSpace(userAgent)) return false;

        return !BotMarkers.Any(m => userAgent.Contains(m, StringComparison.OrdinalIgnoreCase));
    }
}
