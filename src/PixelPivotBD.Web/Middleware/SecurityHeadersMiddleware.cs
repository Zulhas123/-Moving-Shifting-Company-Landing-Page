namespace PixelPivotBD.Web.Middleware;

/// <summary>
/// Adds the browser hardening headers the spec calls for. The CSP is deliberately tight on
/// object/frame sources while still permitting the Google Maps embed and self-hosted fonts.
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "SAMEORIGIN";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["X-XSS-Protection"] = "0"; // Superseded by CSP; the legacy filter itself caused bugs.
        headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(self), payment=()";
        headers["Cross-Origin-Opener-Policy"] = "same-origin";

        headers["Content-Security-Policy"] = string.Join("; ",
            "default-src 'self'",
            // 'unsafe-inline' is required for the theme tokens the admin writes into <style>.
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net",
            "font-src 'self' https://fonts.gstatic.com https://cdn.jsdelivr.net data:",
            "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://www.googletagmanager.com https://connect.facebook.net",
            "img-src 'self' data: blob: https:",
            "media-src 'self' https:",
            "connect-src 'self' https://www.google-analytics.com",
            "frame-src 'self' https://www.google.com https://maps.google.com https://www.youtube.com",
            "object-src 'none'",
            "base-uri 'self'",
            "form-action 'self'",
            "frame-ancestors 'self'");

        return _next(context);
    }
}
