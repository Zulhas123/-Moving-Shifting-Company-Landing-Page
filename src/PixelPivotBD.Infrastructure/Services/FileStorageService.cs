using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Application.Common;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Enums;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Infrastructure.Services;

/// <summary>
/// Stores admin uploads under wwwroot/uploads and indexes them in the media library.
/// Extensions are allow-listed and file names are regenerated, so a hostile upload cannot
/// choose its own path or land as an executable script.
/// </summary>
public class FileStorageService : IFileStorageService
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg", ".avif", ".ico",
        ".mp4", ".webm",
        ".pdf", ".doc", ".docx", ".xls", ".xlsx"
    };

    private static readonly HashSet<string> AllowedFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        "general", "hero", "services", "portfolio", "team", "testimonials",
        "blog", "logos", "certifications", "documents", "branding"
    };

    private readonly IWebHostEnvironment _env;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<FileStorageService> _logger;

    public FileStorageService(IWebHostEnvironment env, IUnitOfWork uow, ILogger<FileStorageService> logger)
    {
        _env = env;
        _uow = uow;
        _logger = logger;
    }

    public async Task<Result<MediaAsset>> SaveAsync(
        Stream stream, string fileName, string contentType, string? folder, string? user, CancellationToken ct = default)
    {
        if (stream is null || stream.Length == 0)
            return Result<MediaAsset>.Failure("The selected file is empty.");

        if (stream.Length > MaxFileSizeBytes)
            return Result<MediaAsset>.Failure("File exceeds the 10 MB upload limit.");

        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            return Result<MediaAsset>.Failure($"File type '{extension}' is not allowed.");

        // Reject anything not on the folder allow-list rather than trying to sanitise it.
        var safeFolder = !string.IsNullOrWhiteSpace(folder) && AllowedFolders.Contains(folder)
            ? folder.ToLowerInvariant()
            : "general";

        var storedName = $"{Path.GetFileNameWithoutExtension(fileName).ToSlug()}-{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var targetDirectory = Path.Combine(webRoot, "uploads", safeFolder);
        Directory.CreateDirectory(targetDirectory);

        var physicalPath = Path.Combine(targetDirectory, storedName);

        try
        {
            await using (var output = File.Create(physicalPath))
            {
                stream.Position = 0;
                await stream.CopyToAsync(output, ct);
            }

            var asset = new MediaAsset
            {
                FileName = storedName,
                Url = $"/uploads/{safeFolder}/{storedName}",
                AltText = Path.GetFileNameWithoutExtension(fileName),
                Folder = safeFolder,
                ContentType = contentType,
                SizeInBytes = stream.Length,
                MediaType = ClassifyMedia(extension),
                CreatedBy = user
            };

            await _uow.Media.AddAsync(asset, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Stored upload {File} ({Size} bytes).", asset.Url, asset.SizeInBytes);
            return Result<MediaAsset>.Success(asset, "File uploaded successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload failed for {FileName}.", fileName);
            return Result<MediaAsset>.Failure("The file could not be saved. Please try again.");
        }
    }

    public async Task<Result> DeleteAsync(int mediaId, CancellationToken ct = default)
    {
        var asset = await _uow.Media.GetByIdAsync(mediaId, ct);
        if (asset is null) return Result.Failure("File not found.");

        try
        {
            var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var physicalPath = Path.Combine(webRoot, asset.Url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(physicalPath)) File.Delete(physicalPath);
        }
        catch (Exception ex)
        {
            // A missing file on disk should not block removing the library record.
            _logger.LogWarning(ex, "Could not delete physical file for media {MediaId}.", mediaId);
        }

        await _uow.Media.SoftDeleteAsync(mediaId, ct);
        await _uow.SaveChangesAsync(ct);

        return Result.Success("File deleted.");
    }

    public async Task<PagedResult<MediaAsset>> SearchAsync(
        string? term, string? folder, int page, int pageSize, CancellationToken ct = default)
    {
        var q = _uow.Media.Query();

        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            q = q.Where(m => m.FileName.Contains(t) || (m.AltText != null && m.AltText.Contains(t)));
        }

        if (!string.IsNullOrWhiteSpace(folder))
            q = q.Where(m => m.Folder == folder);

        var total = await q.CountAsync(ct);
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 6, 120);

        var items = await q.OrderByDescending(m => m.CreatedAtUtc)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<MediaAsset> { Items = items, PageNumber = page, PageSize = pageSize, TotalCount = total };
    }

    private static MediaType ClassifyMedia(string extension) => extension.ToLowerInvariant() switch
    {
        ".mp4" or ".webm" => MediaType.Video,
        ".pdf" or ".doc" or ".docx" or ".xls" or ".xlsx" => MediaType.Document,
        _ => MediaType.Image
    };
}

/// <summary>Slug helper shared by uploads and content seeding.</summary>
public static class SlugExtensions
{
    public static string ToSlug(this string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "file";

        var slug = System.Text.RegularExpressions.Regex
            .Replace(value.ToLowerInvariant(), @"[^a-z0-9]+", "-")
            .Trim('-');

        return string.IsNullOrEmpty(slug) ? "file" : slug[..Math.Min(slug.Length, 60)];
    }
}
