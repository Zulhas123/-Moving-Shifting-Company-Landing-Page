using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;
using PixelPivotBD.Domain.Entities;

namespace PixelPivotBD.Web.Models;

/// <summary>Small formatting helpers shared by the Razor views.</summary>
public static class ViewHelpers
{
    /// <summary>
    /// Wraps the words listed in <paramref name="highlight"/> in a gradient span so the
    /// admin can choose which part of a headline receives the accent treatment.
    /// </summary>
    public static IHtmlContent HighlightHeadline(string headline, string? highlight)
    {
        if (string.IsNullOrWhiteSpace(headline))
            return HtmlString.Empty;

        var encoded = System.Net.WebUtility.HtmlEncode(headline);

        if (string.IsNullOrWhiteSpace(highlight))
            return new HtmlString(encoded);

        var encodedHighlight = System.Net.WebUtility.HtmlEncode(highlight.Trim());

        var replaced = Regex.Replace(
            encoded,
            Regex.Escape(encodedHighlight),
            m => $"<span class=\"text-gradient\">{m.Value}</span>",
            RegexOptions.IgnoreCase);

        return new HtmlString(replaced);
    }

    /// <summary>Splits a newline-separated admin field into trimmed, non-empty lines.</summary>
    public static IReadOnlyList<string> ToLines(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? Array.Empty<string>()
            : value.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                   .Select(l => l.Trim())
                   .Where(l => l.Length > 0)
                   .ToList();

    /// <summary>
    /// Pricing feature lines prefixed with "-" render as unavailable; everything else is included.
    /// </summary>
    public static (string Text, bool Included) ParseFeature(string line) =>
        line.StartsWith('-') ? (line[1..].Trim(), false) : (line, true);

    /// <summary>Initials fallback used when a person has no photograph on file.</summary>
    public static string Initials(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "?";

        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return parts.Length == 1
            ? parts[0][..1].ToUpperInvariant()
            : (parts[0][..1] + parts[^1][..1]).ToUpperInvariant();
    }

    /// <summary>Formats a whole-taka figure without trailing decimals.</summary>
    public static string Money(decimal amount, string symbol = "৳") =>
        $"{symbol}{amount:#,##0}";

    /// <summary>Converts a hex colour to "r, g, b" for use inside rgba() in inline CSS.</summary>
    public static string HexToRgb(string? hex, string fallback = "27, 58, 107")
    {
        if (string.IsNullOrWhiteSpace(hex)) return fallback;

        hex = hex.TrimStart('#');

        if (hex.Length == 3)
            hex = string.Concat(hex.Select(c => new string(c, 2)));

        if (hex.Length != 6 ||
            !int.TryParse(hex[..2], System.Globalization.NumberStyles.HexNumber, null, out var r) ||
            !int.TryParse(hex[2..4], System.Globalization.NumberStyles.HexNumber, null, out var g) ||
            !int.TryParse(hex[4..6], System.Globalization.NumberStyles.HexNumber, null, out var b))
        {
            return fallback;
        }

        return $"{r}, {g}, {b}";
    }

    /// <summary>Relative "3 days ago" phrasing for blog and lead timestamps.</summary>
    public static string TimeAgo(DateTime utc)
    {
        var span = DateTime.UtcNow - utc;

        return span switch
        {
            { TotalSeconds: < 60 } => "just now",
            { TotalMinutes: < 60 } => $"{(int)span.TotalMinutes} min ago",
            { TotalHours: < 24 } => $"{(int)span.TotalHours} hr ago",
            { TotalDays: < 7 } => $"{(int)span.TotalDays} day{((int)span.TotalDays == 1 ? "" : "s")} ago",
            { TotalDays: < 31 } => $"{(int)(span.TotalDays / 7)} week{((int)(span.TotalDays / 7) == 1 ? "" : "s")} ago",
            { TotalDays: < 365 } => $"{(int)(span.TotalDays / 30)} month{((int)(span.TotalDays / 30) == 1 ? "" : "s")} ago",
            _ => utc.ToString("dd MMM yyyy")
        };
    }

    /// <summary>Digits-only phone number, safe for a tel: href.</summary>
    public static string TelHref(string? phone) =>
        string.IsNullOrWhiteSpace(phone) ? "#" : "tel:" + Regex.Replace(phone, @"[^\d+]", "");

    /// <summary>Today's row in the business-hours card, matched by day name.</summary>
    public static bool IsToday(BusinessHour hour) =>
        string.Equals(hour.DayLabel, DateTime.UtcNow.AddHours(6).DayOfWeek.ToString(), StringComparison.OrdinalIgnoreCase);

    /// <summary>Truncates plain text at a word boundary for card summaries.</summary>
    public static string Excerpt(string? text, int maxLength = 140)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var plain = Regex.Replace(text, "<.*?>", " ").Replace("&nbsp;", " ");
        plain = Regex.Replace(plain, @"\s+", " ").Trim();

        if (plain.Length <= maxLength) return plain;

        var cut = plain[..maxLength];
        var lastSpace = cut.LastIndexOf(' ');

        return (lastSpace > 40 ? cut[..lastSpace] : cut).TrimEnd(',', '.', ';') + "…";
    }
}
