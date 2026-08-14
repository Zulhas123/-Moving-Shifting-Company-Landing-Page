using PixelPivotBD.Application.Common;
using PixelPivotBD.Application.DTOs;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Enums;

namespace PixelPivotBD.Application.Interfaces;

/// <summary>Assembles the full landing page payload.</summary>
public interface ILandingPageService
{
    Task<LandingPageViewModel> GetLandingPageAsync(CancellationToken ct = default);
    Task<SiteSettings> GetSettingsAsync(CancellationToken ct = default);
    Task<SeoSetting> GetSeoAsync(string pagePath, CancellationToken ct = default);
    void InvalidateCache();
}

/// <summary>Lead capture, triage and export.</summary>
public interface ILeadService
{
    Task<Result<int>> CaptureAsync(LeadFormDto dto, RequestContextDto context, CancellationToken ct = default);
    Task<PagedResult<Lead>> SearchAsync(LeadQueryDto query, CancellationToken ct = default);
    Task<Lead?> GetAsync(int id, CancellationToken ct = default);
    Task<Result> UpdateStatusAsync(int id, LeadStatus status, string? notes, string? user, CancellationToken ct = default);
    Task<Result> MarkReadAsync(int id, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<byte[]> ExportCsvAsync(LeadQueryDto query, CancellationToken ct = default);
    Task<int> UnreadCountAsync(CancellationToken ct = default);
}

/// <summary>Newsletter subscription handling.</summary>
public interface INewsletterService
{
    Task<Result> SubscribeAsync(NewsletterDto dto, RequestContextDto context, CancellationToken ct = default);
    Task<PagedResult<NewsletterSubscriber>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<byte[]> ExportCsvAsync(CancellationToken ct = default);
}

/// <summary>First-party page-view analytics.</summary>
public interface IAnalyticsService
{
    Task TrackVisitAsync(RequestContextDto context, string path, CancellationToken ct = default);
    Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default);
}

/// <summary>Generic admin CRUD over any <see cref="Domain.Common.BaseEntity"/>.</summary>
public interface IContentService<T> where T : Domain.Common.BaseEntity
{
    Task<PagedResult<T>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default);
    Task<T?> GetAsync(int id, CancellationToken ct = default);
    Task<Result<int>> CreateAsync(T entity, string? user, CancellationToken ct = default);
    Task<Result> UpdateAsync(T entity, string? user, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result> ToggleActiveAsync(int id, CancellationToken ct = default);
    Task<Result> ReorderAsync(IEnumerable<int> orderedIds, CancellationToken ct = default);
}

/// <summary>Saves uploaded files to the media library.</summary>
public interface IFileStorageService
{
    Task<Result<MediaAsset>> SaveAsync(Stream stream, string fileName, string contentType, string? folder, string? user, CancellationToken ct = default);
    Task<Result> DeleteAsync(int mediaId, CancellationToken ct = default);
    Task<PagedResult<MediaAsset>> SearchAsync(string? term, string? folder, int page, int pageSize, CancellationToken ct = default);
}

/// <summary>Persists unhandled errors for the admin error-log screen.</summary>
public interface IErrorLogService
{
    Task LogAsync(Exception ex, RequestContextDto? context = null, int? statusCode = null, CancellationToken ct = default);
    Task<PagedResult<ErrorLog>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct = default);
    Task<Result> ClearAsync(CancellationToken ct = default);
}

/// <summary>Builds sitemap.xml and robots.txt from live content.</summary>
public interface ISitemapService
{
    Task<string> BuildSitemapXmlAsync(string baseUrl, CancellationToken ct = default);
    Task<string> BuildRobotsTxtAsync(string baseUrl, CancellationToken ct = default);
}

/// <summary>Ambient details of the current HTTP request, passed into the Application layer.</summary>
public record RequestContextDto(
    string? IpAddress = null,
    string? UserAgent = null,
    string? Referrer = null,
    string? Path = null,
    string? SessionId = null,
    string? UserName = null,
    string? HttpMethod = null);

/// <summary>Filter/sort/paging criteria for the admin leads grid.</summary>
public class LeadQueryDto
{
    public string? Term { get; set; }
    public LeadStatus? Status { get; set; }
    public LeadSource? Source { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
    public bool? IsRead { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "CreatedAtUtc";
    public bool SortDescending { get; set; } = true;
}
