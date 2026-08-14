using System.Text;
using System.Xml.Linq;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Application.Services;

/// <summary>Generates sitemap.xml and robots.txt from live content, so SEO assets never go stale.</summary>
public class SitemapService : ISitemapService
{
    private static readonly XNamespace Ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

    private readonly IUnitOfWork _uow;

    public SitemapService(IUnitOfWork uow) => _uow = uow;

    public async Task<string> BuildSitemapXmlAsync(string baseUrl, CancellationToken ct = default)
    {
        baseUrl = baseUrl.TrimEnd('/');

        var urlset = new XElement(Ns + "urlset",
            Url(baseUrl + "/", DateTime.UtcNow, "daily", "1.0"),
            Url(baseUrl + "/blog", DateTime.UtcNow, "daily", "0.8"),
            Url(baseUrl + "/privacy-policy", DateTime.UtcNow, "yearly", "0.3"),
            Url(baseUrl + "/terms", DateTime.UtcNow, "yearly", "0.3"),
            Url(baseUrl + "/documentation", DateTime.UtcNow, "monthly", "0.4"));

        foreach (var post in await _uow.BlogPosts.FindAsync(ct: ct))
            urlset.Add(Url($"{baseUrl}/blog/{post.Slug}", post.UpdatedAtUtc ?? post.PublishedOnUtc, "weekly", "0.7"));

        foreach (var service in await _uow.Services.FindAsync(ct: ct))
            urlset.Add(Url($"{baseUrl}/services/{service.Slug}", service.UpdatedAtUtc ?? service.CreatedAtUtc, "monthly", "0.7"));

        foreach (var project in await _uow.Portfolio.FindAsync(ct: ct))
            urlset.Add(Url($"{baseUrl}/portfolio/{project.Slug}", project.UpdatedAtUtc ?? project.CreatedAtUtc, "monthly", "0.6"));

        return new XDeclaration("1.0", "utf-8", null) + Environment.NewLine + urlset;
    }

    public Task<string> BuildRobotsTxtAsync(string baseUrl, CancellationToken ct = default)
    {
        baseUrl = baseUrl.TrimEnd('/');

        var sb = new StringBuilder()
            .AppendLine("User-agent: *")
            .AppendLine("Allow: /")
            .AppendLine("Disallow: /admin")
            .AppendLine("Disallow: /account")
            .AppendLine("Disallow: /error")
            .AppendLine()
            .AppendLine("# Block resource-only paths from wasting crawl budget")
            .AppendLine("Disallow: /lib/")
            .AppendLine()
            .AppendLine($"Sitemap: {baseUrl}/sitemap.xml");

        return Task.FromResult(sb.ToString());
    }

    private static XElement Url(string loc, DateTime lastMod, string changeFreq, string priority) =>
        new(Ns + "url",
            new XElement(Ns + "loc", loc),
            new XElement(Ns + "lastmod", lastMod.ToString("yyyy-MM-dd")),
            new XElement(Ns + "changefreq", changeFreq),
            new XElement(Ns + "priority", priority));
}
