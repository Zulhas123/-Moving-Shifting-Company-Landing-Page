using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Common;
using PixelPivotBD.Infrastructure.Identity;

namespace PixelPivotBD.Web.Areas.Admin.Controllers;

/// <summary>
/// Base controller giving every content type a complete admin CRUD surface — list, create,
/// edit, delete, visibility toggle and drag-to-reorder — from a single implementation.
/// Concrete controllers only declare their entity type and display metadata.
/// </summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.AdminOrEditor)]
public abstract class AdminContentController<T> : Controller where T : BaseEntity, new()
{
    protected readonly IContentService<T> Service;

    protected AdminContentController(IContentService<T> service) => Service = service;

    /// <summary>Plural, human-readable label used in headings and messages.</summary>
    protected abstract string DisplayName { get; }

    /// <summary>Bootstrap icon shown beside the page heading.</summary>
    protected abstract string Icon { get; }

    /// <summary>One-line explanation shown under the heading.</summary>
    protected virtual string Description => $"Create, edit and reorder {DisplayName.ToLowerInvariant()}.";

    /// <summary>Route segment, derived from the controller name unless overridden.</summary>
    protected virtual string RouteName => ControllerContext.ActionDescriptor.ControllerName.ToLowerInvariant();

    [HttpGet]
    public virtual async Task<IActionResult> Index(string? q, int page = 1, CancellationToken ct = default)
    {
        PopulateViewData();
        ViewData["Query"] = q;

        var result = await Service.SearchAsync(q, page, 20, ct);
        return View($"~/Areas/Admin/Views/{ControllerContext.ActionDescriptor.ControllerName}/Index.cshtml", result);
    }

    [HttpGet]
    public virtual IActionResult Create()
    {
        PopulateViewData();
        ViewData["FormMode"] = "Create";

        return View($"~/Areas/Admin/Views/{ControllerContext.ActionDescriptor.ControllerName}/Form.cshtml", new T());
    }

    [HttpPost]
    public virtual async Task<IActionResult> Create(T model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            PopulateViewData();
            ViewData["FormMode"] = "Create";
            return View($"~/Areas/Admin/Views/{ControllerContext.ActionDescriptor.ControllerName}/Form.cshtml", model);
        }

        var result = await Service.CreateAsync(model, User.Identity?.Name, ct);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public virtual async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await Service.GetAsync(id, ct);
        if (entity is null) return NotFound();

        PopulateViewData();
        ViewData["FormMode"] = "Edit";

        return View($"~/Areas/Admin/Views/{ControllerContext.ActionDescriptor.ControllerName}/Form.cshtml", entity);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Edit(T model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            PopulateViewData();
            ViewData["FormMode"] = "Edit";
            return View($"~/Areas/Admin/Views/{ControllerContext.ActionDescriptor.ControllerName}/Form.cshtml", model);
        }

        var result = await Service.UpdateAsync(model, User.Identity?.Name, ct);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public virtual async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await Service.DeleteAsync(id, ct);

        if (IsAjax) return Json(new { success = result.Succeeded, message = result.Message });

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public virtual async Task<IActionResult> ToggleActive(int id, CancellationToken ct)
    {
        var result = await Service.ToggleActiveAsync(id, ct);

        if (IsAjax) return Json(new { success = result.Succeeded, message = result.Message });

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public virtual async Task<IActionResult> Reorder([FromForm] int[] ids, CancellationToken ct)
    {
        var result = await Service.ReorderAsync(ids, ct);
        return Json(new { success = result.Succeeded, message = result.Message });
    }

    /// <summary>Shared heading metadata consumed by the admin list and form layouts.</summary>
    protected void PopulateViewData()
    {
        ViewData["DisplayName"] = DisplayName;
        ViewData["Icon"] = Icon;
        ViewData["Description"] = Description;
        ViewData["RouteName"] = RouteName;
    }

    protected bool IsAjax =>
        string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
}
