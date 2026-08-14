using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Enums;
using PixelPivotBD.Infrastructure.Identity;

namespace PixelPivotBD.Web.Areas.Admin.Controllers;

/// <summary>Lead inbox: filter, triage, annotate and export customer enquiries.</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.AdminOrEditor)]
public class LeadsController : Controller
{
    private readonly ILeadService _leads;

    public LeadsController(ILeadService leads) => _leads = leads;

    [HttpGet]
    public async Task<IActionResult> Index(LeadQueryDto query, CancellationToken ct)
    {
        ViewData["Query"] = query;
        return View(await _leads.SearchAsync(query, ct));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var lead = await _leads.GetAsync(id, ct);
        if (lead is null) return NotFound();

        // Opening a lead marks it read, which clears the sidebar badge.
        await _leads.MarkReadAsync(id, ct);

        return View(lead);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, LeadStatus status, string? notes, CancellationToken ct)
    {
        var result = await _leads.UpdateStatusAsync(id, status, notes, User.Identity?.Name, ct);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _leads.DeleteAsync(id, ct);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export(LeadQueryDto query, CancellationToken ct)
    {
        var csv = await _leads.ExportCsvAsync(query, ct);
        return File(csv, "text/csv", $"leads-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv");
    }
}

/// <summary>Newsletter subscriber list and CSV export.</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.AdminOrEditor)]
public class SubscribersController : Controller
{
    private readonly INewsletterService _newsletter;

    public SubscribersController(INewsletterService newsletter) => _newsletter = newsletter;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken ct = default)
    {
        ViewData["Query"] = q;
        return View(await _newsletter.SearchAsync(q, page, 25, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _newsletter.DeleteAsync(id, ct);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        var csv = await _newsletter.ExportCsvAsync(ct);
        return File(csv, "text/csv", $"subscribers-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv");
    }
}

/// <summary>Persisted application errors, for diagnosing production issues without server access.</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.Administrator)]
public class ErrorLogsController : Controller
{
    private readonly IErrorLogService _errors;

    public ErrorLogsController(IErrorLogService errors) => _errors = errors;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken ct = default)
    {
        ViewData["Query"] = q;
        return View(await _errors.SearchAsync(q, page, 25, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Clear(CancellationToken ct)
    {
        var result = await _errors.ClearAsync(ct);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
