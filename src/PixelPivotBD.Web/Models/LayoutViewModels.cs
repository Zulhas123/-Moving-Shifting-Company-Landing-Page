using PixelPivotBD.Domain.Entities;

namespace PixelPivotBD.Web.Models;

/// <summary>Data the shared header partial needs. Services populate the Services dropdown.</summary>
public record HeaderViewModel(
    SiteSettings Settings,
    IReadOnlyList<SocialLink> SocialLinks,
    IReadOnlyList<Service> Services,
    bool Solid = false);

/// <summary>Data the shared footer partial needs.</summary>
public record FooterViewModel(
    SiteSettings Settings,
    IReadOnlyList<SocialLink> SocialLinks,
    IReadOnlyList<Service> Services);

/// <summary>Compact banner shown at the top of inner pages instead of the full hero.</summary>
public record PageHeroViewModel(
    string Title,
    string? Subtitle = null,
    string? Eyebrow = null,
    IReadOnlyList<Breadcrumb>? Breadcrumbs = null)
{
    public IReadOnlyList<Breadcrumb> Breadcrumbs { get; init; } =
        Breadcrumbs ?? new[] { new Breadcrumb("Home", "/"), new Breadcrumb(Title, null) };
}

/// <summary>A single breadcrumb entry; a null <paramref name="Url"/> marks the current page.</summary>
public record Breadcrumb(string Label, string? Url);

/// <summary>Drives the shared admin pager partial.</summary>
public class PagerViewModel
{
    public int Page { get; init; } = 1;
    public int TotalPages { get; init; }
    public int TotalCount { get; init; }
    public int FirstItem { get; init; }
    public int LastItem { get; init; }

    /// <summary>Base path, e.g. "/admin/services".</summary>
    public string BasePath { get; init; } = string.Empty;

    /// <summary>Extra query-string pairs preserved across page links (filters, search terms).</summary>
    public IReadOnlyDictionary<string, string?> Query { get; init; } =
        new Dictionary<string, string?>();

    public string UrlFor(int page)
    {
        var parts = Query
            .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
            .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value!)}")
            .Append($"page={Math.Clamp(page, 1, Math.Max(1, TotalPages))}");

        return $"{BasePath}?{string.Join('&', parts)}";
    }

    /// <summary>Builds a pager from any <see cref="Application.Common.PagedResult{T}"/>.</summary>
    public static PagerViewModel From<T>(
        Application.Common.PagedResult<T> result,
        string basePath,
        IReadOnlyDictionary<string, string?>? query = null) => new()
    {
        Page = result.PageNumber,
        TotalPages = result.TotalPages,
        TotalCount = result.TotalCount,
        FirstItem = result.FirstItemIndex,
        LastItem = result.LastItemIndex,
        BasePath = basePath,
        Query = query ?? new Dictionary<string, string?>()
    };
}

/// <summary>Standard MVC error model retained for the framework's error view contract.</summary>
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
