using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Application.Common;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Application.Services;

/// <summary>Writes unhandled exceptions to the database for the admin error-log screen.</summary>
public class ErrorLogService : IErrorLogService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ErrorLogService> _logger;

    public ErrorLogService(IUnitOfWork uow, ILogger<ErrorLogService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task LogAsync(Exception ex, RequestContextDto? context = null, int? statusCode = null, CancellationToken ct = default)
    {
        try
        {
            await _uow.ErrorLogs.AddAsync(new ErrorLog
            {
                Message = Truncate(ex.Message, 500),
                StackTrace = ex.ToString(),
                Source = Truncate(ex.Source, 300),
                Path = Truncate(context?.Path, 300),
                HttpMethod = context?.HttpMethod,
                StatusCode = statusCode,
                UserName = Truncate(context?.UserName, 200),
                IpAddress = context?.IpAddress,
                OccurredAtUtc = DateTime.UtcNow
            }, ct);

            await _uow.SaveChangesAsync(ct);
        }
        catch (Exception logFailure)
        {
            // If the database itself is the problem, fall back to the configured logger only.
            _logger.LogError(logFailure, "Could not persist error log entry. Original error: {Original}", ex.Message);
        }
    }

    public async Task<PagedResult<ErrorLog>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct = default)
    {
        var q = _uow.ErrorLogs.Query().Where(e => !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            q = q.Where(e => (e.Message != null && e.Message.Contains(t)) ||
                             (e.Path != null && e.Path.Contains(t)));
        }

        var total = await q.CountAsync(ct);
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 200);

        var items = await q.OrderByDescending(e => e.OccurredAtUtc)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<ErrorLog> { Items = items, PageNumber = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<Result> ClearAsync(CancellationToken ct = default)
    {
        var all = await _uow.ErrorLogs.Query().Where(e => !e.IsDeleted).ToListAsync(ct);

        foreach (var entry in all)
            entry.IsDeleted = true;

        await _uow.SaveChangesAsync(ct);
        return Result.Success($"Cleared {all.Count} log entries.");
    }

    private static string? Truncate(string? value, int max) =>
        string.IsNullOrEmpty(value) || value.Length <= max ? value : value[..max];
}
