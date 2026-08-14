using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.DTOs;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Web.Middleware;

namespace PixelPivotBD.Web.Controllers;

/// <summary>Serves the public landing page, its detail pages and the lead-capture endpoints.</summary>
public class HomeController : Controller
{
    private readonly ILandingPageService _landing;
    private readonly ILeadService _leads;
    private readonly INewsletterService _newsletter;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        ILandingPageService landing,
        ILeadService leads,
        INewsletterService newsletter,
        ILogger<HomeController> logger)
    {
        _landing = landing;
        _leads = leads;
        _newsletter = newsletter;
        _logger = logger;
    }

    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = await _landing.GetLandingPageAsync(ct);
        return View(model);
    }

    // ---------------------------------------------------------------- Lead capture

    /// <summary>Handles the contact form. Answers JSON for the AJAX path, a redirect otherwise.</summary>
    [HttpPost("/contact")]
    public async Task<IActionResult> Contact(LeadFormDto form, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            if (IsAjax) return Json(new { success = false, message = "Please correct the highlighted fields.", errors });

            TempData["FormError"] = string.Join(" ", errors);
            return RedirectToAction(nameof(Index), null, "contact");
        }

        var result = await _leads.CaptureAsync(form, HttpContext.ToRequestContext(), ct);

        if (IsAjax)
            return Json(new { success = result.Succeeded, message = result.Message, leadId = result.Data });

        TempData[result.Succeeded ? "FormSuccess" : "FormError"] = result.Message;
        return RedirectToAction(nameof(Index), null, "contact");
    }

    /// <summary>Quote / callback / consultation / exit-intent submissions all land here.</summary>
    [HttpPost("/request-quote")]
    public async Task<IActionResult> RequestQuote(LeadFormDto form, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return Json(new
            {
                success = false,
                message = "Please complete the required fields.",
                errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
            });
        }

        var result = await _leads.CaptureAsync(form, HttpContext.ToRequestContext(), ct);
        return Json(new { success = result.Succeeded, message = result.Message });
    }

    [HttpPost("/subscribe")]
    public async Task<IActionResult> Subscribe(NewsletterDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return Json(new { success = false, message = "Please enter a valid email address." });

        var result = await _newsletter.SubscribeAsync(dto, HttpContext.ToRequestContext(), ct);
        return Json(new { success = result.Succeeded, message = result.Message });
    }

    // ---------------------------------------------------------------- Detail pages

    [HttpGet("/services/{slug}")]
    public async Task<IActionResult> ServiceDetails(string slug, CancellationToken ct)
    {
        var model = await _landing.GetLandingPageAsync(ct);

        var service = model.Services.FirstOrDefault(s =>
            string.Equals(s.Slug, slug, StringComparison.OrdinalIgnoreCase));

        if (service is null) return NotFound();

        ViewData["Landing"] = model;
        return View(service);
    }

    [HttpGet("/portfolio/{slug}")]
    public async Task<IActionResult> PortfolioDetails(string slug, CancellationToken ct)
    {
        var model = await _landing.GetLandingPageAsync(ct);

        var project = model.Portfolio.FirstOrDefault(p =>
            string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));

        if (project is null) return NotFound();

        ViewData["Landing"] = model;
        return View(project);
    }

    // ---------------------------------------------------------------- Static pages

    [HttpGet("/privacy-policy")]
    public async Task<IActionResult> Privacy(CancellationToken ct) =>
        View(await _landing.GetLandingPageAsync(ct));

    [HttpGet("/terms")]
    public async Task<IActionResult> Terms(CancellationToken ct) =>
        View(await _landing.GetLandingPageAsync(ct));

    /// <summary>The in-application user manual required by the project brief.</summary>
    [HttpGet("/documentation")]
    public async Task<IActionResult> Documentation(CancellationToken ct) =>
        View(await _landing.GetLandingPageAsync(ct));

    private bool IsAjax =>
        string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
}
