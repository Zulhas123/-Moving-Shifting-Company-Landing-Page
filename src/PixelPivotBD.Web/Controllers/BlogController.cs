using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Web.Controllers;

/// <summary>Public blog index and article pages.</summary>
public class BlogController : Controller
{
    private const int PageSize = 9;

    private readonly IUnitOfWork _uow;
    private readonly ILandingPageService _landing;

    public BlogController(IUnitOfWork uow, ILandingPageService landing)
    {
        _uow = uow;
        _landing = landing;
    }

    [HttpGet("/blog")]
    public async Task<IActionResult> Index(string? category, string? q, int page = 1, CancellationToken ct = default)
    {
        var posts = await _uow.BlogPosts.FindAsync(
            predicate: b => b.PublishedOnUtc <= DateTime.UtcNow,
            orderBy: x => x.OrderByDescending(b => b.PublishedOnUtc),
            ct: ct);

        if (!string.IsNullOrWhiteSpace(category))
            posts = posts.Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(q))
        {
            posts = posts.Where(p =>
                p.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                (p.Summary?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Tags?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        }

        page = Math.Max(1, page);

        ViewBag.Landing = await _landing.GetLandingPageAsync(ct);
        ViewBag.Seo = await _landing.GetSeoAsync("/blog", ct);
        ViewBag.Category = category;
        ViewBag.Query = q;
        ViewBag.Page = page;
        ViewBag.TotalPages = (int)Math.Ceiling(posts.Count / (double)PageSize);
        ViewBag.Categories = posts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();

        return View(posts.Skip((page - 1) * PageSize).Take(PageSize).ToList());
    }

    [HttpGet("/blog/{slug}")]
    public async Task<IActionResult> Details(string slug, CancellationToken ct)
    {
        var post = await _uow.BlogPosts.FirstOrDefaultAsync(
            b => b.Slug == slug && b.IsActive, ct);

        if (post is null) return NotFound();

        // View counts are advisory, so a failed increment must not break the article page.
        try
        {
            post.ViewCount++;
            await _uow.BlogPosts.UpdateAsync(post, ct);
            await _uow.SaveChangesAsync(ct);
        }
        catch
        {
            // Intentionally ignored.
        }

        var related = (await _uow.BlogPosts.FindAsync(
                predicate: b => b.Category == post.Category && b.Id != post.Id,
                orderBy: x => x.OrderByDescending(b => b.PublishedOnUtc),
                take: 3, ct: ct))
            .ToList();

        ViewBag.Landing = await _landing.GetLandingPageAsync(ct);
        ViewBag.Related = related;

        return View(post);
    }
}
