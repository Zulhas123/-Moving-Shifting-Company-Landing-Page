using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Interfaces;
using PixelPivotBD.Infrastructure.Identity;

namespace PixelPivotBD.Web.Areas.Admin.Controllers;

/// <summary>Global site settings: business identity, contact details, theme and feature toggles.</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.Administrator)]
public class SettingsController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly ILandingPageService _landing;

    public SettingsController(IUnitOfWork uow, ILandingPageService landing)
    {
        _uow = uow;
        _landing = landing;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var settings = await _uow.SiteSettings.FirstOrDefaultAsync(s => s.Id > 0, ct) ?? new SiteSettings();
        return View(settings);
    }

    [HttpPost]
    public async Task<IActionResult> Index(SiteSettings model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var existing = await _uow.SiteSettings.FirstOrDefaultAsync(s => s.Id > 0, ct);

        if (existing is null)
        {
            model.Id = 0;
            model.CreatedBy = User.Identity?.Name;
            await _uow.SiteSettings.AddAsync(model, ct);
        }
        else
        {
            model.Id = existing.Id;
            model.CreatedAtUtc = existing.CreatedAtUtc;
            model.CreatedBy = existing.CreatedBy;
            model.UpdatedBy = User.Identity?.Name;
            model.UpdatedAtUtc = DateTime.UtcNow;
            await _uow.SiteSettings.UpdateAsync(model, ct);
        }

        await _uow.SaveChangesAsync(ct);

        // The landing page caches the whole model, so settings edits must clear it.
        _landing.InvalidateCache();

        TempData["Success"] = "Site settings saved. Changes are live immediately.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>Media library: upload, browse and delete reusable assets.</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.AdminOrEditor)]
public class MediaController : Controller
{
    private const long MaxUploadBytes = 10 * 1024 * 1024;

    private readonly IFileStorageService _storage;

    public MediaController(IFileStorageService storage) => _storage = storage;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, string? folder, int page = 1, CancellationToken ct = default)
    {
        ViewData["Query"] = q;
        ViewData["Folder"] = folder;

        return View(await _storage.SearchAsync(q, folder, page, 24, ct));
    }

    [HttpPost]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> Upload(IFormFile? file, string? folder, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            if (IsAjax) return Json(new { success = false, message = "Please choose a file to upload." });

            TempData["Error"] = "Please choose a file to upload.";
            return RedirectToAction(nameof(Index));
        }

        await using var stream = file.OpenReadStream();

        var result = await _storage.SaveAsync(
            stream, file.FileName, file.ContentType, folder, User.Identity?.Name, ct);

        if (IsAjax)
            return Json(new { success = result.Succeeded, message = result.Message, url = result.Data?.Url });

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index), new { folder });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _storage.DeleteAsync(id, ct);

        if (IsAjax) return Json(new { success = result.Succeeded, message = result.Message });

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax =>
        string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
}
