using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Application.DTOs;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Enums;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Application.Services;

/// <summary>
/// First-party analytics. Records page views and aggregates them for the admin dashboard,
/// so the site reports traffic without depending on an external provider.
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<AnalyticsService> _logger;

    public AnalyticsService(IUnitOfWork uow, ILogger<AnalyticsService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task TrackVisitAsync(RequestContextDto context, string path, CancellationToken ct = default)
    {
        try
        {
            await _uow.PageVisits.AddAsync(new PageVisit
            {
                Path = Truncate(path, 300) ?? "/",
                IpAddress = context.IpAddress,
                UserAgent = Truncate(context.UserAgent, 400),
                Referrer = Truncate(context.Referrer, 400),
                SessionId = context.SessionId,
                DeviceType = DetectDevice(context.UserAgent),
                Browser = DetectBrowser(context.UserAgent),
                VisitedAtUtc = DateTime.UtcNow
            }, ct);

            await _uow.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            // Analytics must never break a page render.
            _logger.LogWarning(ex, "Failed to record page visit for {Path}.", path);
        }
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var trendStart = today.AddDays(-29);

        var leads = _uow.Leads.Query().Where(l => !l.IsDeleted);
        var visits = _uow.PageVisits.Query().Where(v => !v.IsDeleted);

        var dto = new DashboardDto
        {
            TotalLeads = await leads.CountAsync(ct),
            NewLeads = await leads.CountAsync(l => l.Status == LeadStatus.New, ct),
            LeadsToday = await leads.CountAsync(l => l.CreatedAtUtc >= today, ct),
            LeadsThisMonth = await leads.CountAsync(l => l.CreatedAtUtc >= monthStart, ct),
            WonLeads = await leads.CountAsync(l => l.Status == LeadStatus.Won, ct),
            Subscribers = await _uow.Subscribers.Query().CountAsync(s => !s.IsDeleted && s.UnsubscribedAtUtc == null, ct),
            TotalVisits = await visits.CountAsync(ct),
            VisitsToday = await visits.CountAsync(v => v.VisitedAtUtc >= today, ct),
            UniqueVisitorsToday = await visits.Where(v => v.VisitedAtUtc >= today)
                                              .Select(v => v.IpAddress).Distinct().CountAsync(ct),
            PublishedPosts = await _uow.BlogPosts.Query().CountAsync(b => !b.IsDeleted && b.IsActive, ct),
            ActiveServices = await _uow.Services.Query().CountAsync(s => !s.IsDeleted && s.IsActive, ct),
            PortfolioCount = await _uow.Portfolio.Query().CountAsync(p => !p.IsDeleted, ct),
            TestimonialCount = await _uow.Testimonials.Query().CountAsync(t => !t.IsDeleted, ct),
            UnresolvedErrors = await _uow.ErrorLogs.Query().CountAsync(e => !e.IsDeleted, ct),

            RecentLeads = await leads.OrderByDescending(l => l.CreatedAtUtc).Take(8).ToListAsync(ct),
            RecentVisits = await visits.OrderByDescending(v => v.VisitedAtUtc).Take(10).ToListAsync(ct)
        };

        // ---- 30-day trends. Grouped in SQL, then zero-filled in memory so gaps render flat. ----
        var leadBuckets = await leads.Where(l => l.CreatedAtUtc >= trendStart)
            .GroupBy(l => l.CreatedAtUtc.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var visitBuckets = await visits.Where(v => v.VisitedAtUtc >= trendStart)
            .GroupBy(v => v.VisitedAtUtc.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        dto.LeadTrend = ZeroFill(trendStart, leadBuckets.ToDictionary(b => b.Day, b => b.Count));
        dto.VisitTrend = ZeroFill(trendStart, visitBuckets.ToDictionary(b => b.Day, b => b.Count));

        dto.LeadsBySource = (await leads.GroupBy(l => l.Source)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .Select(g => new LabelValue(g.Key.ToString(), g.Count))
            .OrderByDescending(x => x.Value).ToList();

        dto.LeadsByStatus = (await leads.GroupBy(l => l.Status)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .Select(g => new LabelValue(g.Key.ToString(), g.Count))
            .OrderByDescending(x => x.Value).ToList();

        dto.TopPages = (await visits.GroupBy(v => v.Path)
                .Select(g => new { g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count).Take(8).ToListAsync(ct))
            .Select(g => new LabelValue(g.Key, g.Count)).ToList();

        dto.DeviceBreakdown = (await visits.GroupBy(v => v.DeviceType)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .Select(g => new LabelValue(g.Key ?? "Unknown", g.Count))
            .OrderByDescending(x => x.Value).ToList();

        return dto;
    }

    private static List<TimeSeriesPoint> ZeroFill(DateTime start, Dictionary<DateTime, int> buckets)
    {
        var points = new List<TimeSeriesPoint>(30);
        for (var i = 0; i < 30; i++)
        {
            var day = start.AddDays(i).Date;
            points.Add(new TimeSeriesPoint(day.ToString("MMM dd"), buckets.GetValueOrDefault(day)));
        }
        return points;
    }

    private static string DetectDevice(string? ua)
    {
        if (string.IsNullOrWhiteSpace(ua)) return "Unknown";
        var s = ua.ToLowerInvariant();
        if (s.Contains("ipad") || s.Contains("tablet")) return "Tablet";
        if (s.Contains("mobi") || s.Contains("android") || s.Contains("iphone")) return "Mobile";
        return "Desktop";
    }

    private static string DetectBrowser(string? ua)
    {
        if (string.IsNullOrWhiteSpace(ua)) return "Unknown";
        var s = ua.ToLowerInvariant();
        // Order matters: Edge and Opera both advertise "chrome" in their UA string.
        if (s.Contains("edg/")) return "Edge";
        if (s.Contains("opr/") || s.Contains("opera")) return "Opera";
        if (s.Contains("firefox")) return "Firefox";
        if (s.Contains("chrome")) return "Chrome";
        if (s.Contains("safari")) return "Safari";
        return "Other";
    }

    private static string? Truncate(string? value, int max) =>
        string.IsNullOrEmpty(value) || value.Length <= max ? value : value[..max];
}
