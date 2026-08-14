using PixelPivotBD.Application.Interfaces;

namespace PixelPivotBD.Web.Middleware;

/// <summary>
/// Records unhandled exceptions in the database so administrators can review them in the
/// admin panel, then re-throws so the configured exception handler still produces the response.
/// </summary>
public class ErrorLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorLoggingMiddleware> _logger;

    public ErrorLoggingMiddleware(RequestDelegate next, ILogger<ErrorLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IErrorLogService errorLog)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}.",
                context.Request.Method, context.Request.Path);

            await errorLog.LogAsync(ex, context.ToRequestContext(), StatusCodes.Status500InternalServerError);

            throw;
        }
    }
}

/// <summary>Maps an <see cref="HttpContext"/> onto the Application layer's request context DTO.</summary>
public static class HttpContextExtensions
{
    public static RequestContextDto ToRequestContext(this HttpContext context) => new(
        IpAddress: context.Connection.RemoteIpAddress?.ToString(),
        UserAgent: context.Request.Headers.UserAgent.ToString(),
        Referrer: context.Request.Headers.Referer.ToString(),
        Path: context.Request.Path + context.Request.QueryString,
        SessionId: context.Session.IsAvailable ? context.Session.Id : null,
        UserName: context.User?.Identity?.IsAuthenticated == true ? context.User.Identity.Name : null,
        HttpMethod: context.Request.Method);
}
