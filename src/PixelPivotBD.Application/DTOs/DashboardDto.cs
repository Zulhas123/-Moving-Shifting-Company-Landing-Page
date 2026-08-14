using PixelPivotBD.Domain.Entities;

namespace PixelPivotBD.Application.DTOs;

/// <summary>Aggregated figures for the admin dashboard landing screen.</summary>
public class DashboardDto
{
    public int TotalLeads { get; set; }
    public int NewLeads { get; set; }
    public int LeadsToday { get; set; }
    public int LeadsThisMonth { get; set; }
    public int WonLeads { get; set; }
    public int Subscribers { get; set; }
    public int TotalVisits { get; set; }
    public int VisitsToday { get; set; }
    public int UniqueVisitorsToday { get; set; }
    public int PublishedPosts { get; set; }
    public int ActiveServices { get; set; }
    public int PortfolioCount { get; set; }
    public int TestimonialCount { get; set; }
    public int UnresolvedErrors { get; set; }

    public double ConversionRate => TotalVisits == 0
        ? 0
        : Math.Round(TotalLeads * 100.0 / TotalVisits, 2);

    public IReadOnlyList<Lead> RecentLeads { get; set; } = Array.Empty<Lead>();
    public IReadOnlyList<PageVisit> RecentVisits { get; set; } = Array.Empty<PageVisit>();

    /// <summary>Leads per day for the last 30 days, oldest first.</summary>
    public IReadOnlyList<TimeSeriesPoint> LeadTrend { get; set; } = Array.Empty<TimeSeriesPoint>();

    /// <summary>Visits per day for the last 30 days, oldest first.</summary>
    public IReadOnlyList<TimeSeriesPoint> VisitTrend { get; set; } = Array.Empty<TimeSeriesPoint>();

    public IReadOnlyList<LabelValue> LeadsBySource { get; set; } = Array.Empty<LabelValue>();
    public IReadOnlyList<LabelValue> LeadsByStatus { get; set; } = Array.Empty<LabelValue>();
    public IReadOnlyList<LabelValue> TopPages { get; set; } = Array.Empty<LabelValue>();
    public IReadOnlyList<LabelValue> DeviceBreakdown { get; set; } = Array.Empty<LabelValue>();
}

public record TimeSeriesPoint(string Label, int Value);

public record LabelValue(string Label, int Value);
