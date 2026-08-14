using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.Interfaces;

namespace PixelPivotBD.Web.Controllers;

/// <summary>Serves the generated sitemap.xml and robots.txt.</summary>
public class SeoController : Controller
{
    private readonly ISitemapService _sitemap;

    public SeoController(ISitemapService sitemap) => _sitemap = sitemap;

    [HttpGet("/sitemap.xml")]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Sitemap(CancellationToken ct)
    {
        var xml = await _sitemap.BuildSitemapXmlAsync(BaseUrl, ct);
        return Content(xml, "application/xml; charset=utf-8");
    }

    [HttpGet("/robots.txt")]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Robots(CancellationToken ct)
    {
        var txt = await _sitemap.BuildRobotsTxtAsync(BaseUrl, ct);
        return Content(txt, "text/plain; charset=utf-8");
    }

    private string BaseUrl => $"{Request.Scheme}://{Request.Host}";
}

/// <summary>Friendly error pages that keep the site's branding on 404 and 500 responses.</summary>
public class ErrorController : Controller
{
    private readonly ILandingPageService _landing;

    public ErrorController(ILandingPageService landing) => _landing = landing;

    // Accepts every verb: UseStatusCodePagesWithReExecute replays the *original* method, so a
    // GET-only action here would turn a failed POST into a misleading 405.
    [Route("/error/{code:int?}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(int? code, CancellationToken ct)
    {
        var statusCode = code ?? 500;

        // AJAX form posts expect JSON; handing them an HTML page produces a silent failure.
        if (string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
        {
            Response.StatusCode = statusCode;
            return Json(new
            {
                success = false,
                message = statusCode == 400
                    ? "Your session expired. Please refresh the page and try again."
                    : "Something went wrong. Please try again in a moment."
            });
        }

        ViewBag.StatusCode = statusCode;
        ViewBag.Title = statusCode switch
        {
            404 => "Page Not Found",
            403 => "Access Denied",
            500 => "Something Went Wrong",
            _ => "Unexpected Error"
        };
        ViewBag.Detail = statusCode switch
        {
            404 => "The page you are looking for has moved, or never existed. Let's get you back on track.",
            403 => "You do not have permission to view this page.",
            500 => "Our team has been notified automatically and is looking into it. Please try again shortly.",
            _ => "An unexpected error occurred while processing your request."
        };

        Response.StatusCode = statusCode;

        return View(await _landing.GetSettingsAsync(ct));
    }
}
