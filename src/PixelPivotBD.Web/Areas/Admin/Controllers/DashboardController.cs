using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Infrastructure.Identity;

namespace PixelPivotBD.Web.Areas.Admin.Controllers;

/// <summary>Admin landing screen: KPIs, trend charts and recent activity.</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.AdminOrEditor)]
[Route("admin")]
public class DashboardController : Controller
{
    private readonly IAnalyticsService _analytics;

    public DashboardController(IAnalyticsService analytics) => _analytics = analytics;

    [HttpGet("")]
    [HttpGet("dashboard")]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await _analytics.GetDashboardAsync(ct));
}
