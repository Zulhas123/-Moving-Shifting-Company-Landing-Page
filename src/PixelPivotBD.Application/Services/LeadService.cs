using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Application.Common;
using PixelPivotBD.Application.DTOs;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Enums;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Application.Services;

/// <summary>Captures public enquiries and backs the admin lead-management screens.</summary>
public class LeadService : ILeadService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<LeadService> _logger;

    public LeadService(IUnitOfWork uow, ILogger<LeadService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<Result<int>> CaptureAsync(LeadFormDto dto, RequestContextDto context, CancellationToken ct = default)
    {
        // Honeypot: a filled hidden field means an automated submission. Report success so
        // the bot gets no signal, but persist nothing.
        if (!string.IsNullOrWhiteSpace(dto.Website))
        {
            _logger.LogWarning("Honeypot triggered for lead submission from {Ip}.", context.IpAddress);
            return Result<int>.Success(0, "Thank you! We will contact you shortly.");
        }

        // Simple throttle: the same email cannot submit twice inside two minutes.
        var cutoff = DateTime.UtcNow.AddMinutes(-2);
        var isDuplicate = await _uow.Leads.ExistsAsync(
            l => l.Email == dto.Email && l.CreatedAtUtc >= cutoff, ct);

        if (isDuplicate)
            return Result<int>.Failure("We already received your request a moment ago. Our team will call you shortly.");

        var lead = new Lead
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Phone = dto.Phone.Trim(),
            Subject = dto.Subject?.Trim(),
            Message = dto.Message?.Trim(),
            ServiceInterest = dto.ServiceInterest?.Trim(),
            MovingFrom = dto.MovingFrom?.Trim(),
            MovingTo = dto.MovingTo?.Trim(),
            PreferredDate = dto.PreferredDate,
            Budget = dto.Budget?.Trim(),
            Source = dto.Source,
            Status = LeadStatus.New,
            IpAddress = context.IpAddress,
            UserAgent = Truncate(context.UserAgent, 400),
            Referrer = Truncate(context.Referrer, 400),
            LandingPage = Truncate(context.Path, 200)
        };

        await _uow.Leads.AddAsync(lead, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Captured lead {LeadId} from {Source}.", lead.Id, lead.Source);

        return Result<int>.Success(lead.Id,
            "Thank you! Your request has been received. Our moving consultant will contact you within 30 minutes.");
    }

    public async Task<PagedResult<Lead>> SearchAsync(LeadQueryDto query, CancellationToken ct = default)
    {
        var q = _uow.Leads.Query().Where(l => !l.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query.Term))
        {
            var term = query.Term.Trim();
            q = q.Where(l =>
                l.FullName.Contains(term) ||
                l.Email.Contains(term) ||
                l.Phone.Contains(term) ||
                (l.Subject != null && l.Subject.Contains(term)) ||
                (l.Message != null && l.Message.Contains(term)));
        }

        if (query.Status.HasValue) q = q.Where(l => l.Status == query.Status.Value);
        if (query.Source.HasValue) q = q.Where(l => l.Source == query.Source.Value);
        if (query.IsRead.HasValue) q = q.Where(l => l.IsRead == query.IsRead.Value);
        if (query.FromUtc.HasValue) q = q.Where(l => l.CreatedAtUtc >= query.FromUtc.Value);
        if (query.ToUtc.HasValue) q = q.Where(l => l.CreatedAtUtc <= query.ToUtc.Value);

        var total = await q.CountAsync(ct);

        q = (query.SortBy, query.SortDescending) switch
        {
            ("FullName", true) => q.OrderByDescending(l => l.FullName),
            ("FullName", false) => q.OrderBy(l => l.FullName),
            ("Status", true) => q.OrderByDescending(l => l.Status),
            ("Status", false) => q.OrderBy(l => l.Status),
            (_, false) => q.OrderBy(l => l.CreatedAtUtc),
            _ => q.OrderByDescending(l => l.CreatedAtUtc)
        };

        var page = Math.Max(1, query.Page);
        var size = Math.Clamp(query.PageSize, 5, 200);

        var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(ct);

        return new PagedResult<Lead> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public Task<Lead?> GetAsync(int id, CancellationToken ct = default) => _uow.Leads.GetByIdAsync(id, ct);

    public async Task<Result> UpdateStatusAsync(int id, LeadStatus status, string? notes, string? user, CancellationToken ct = default)
    {
        var lead = await _uow.Leads.GetByIdAsync(id, ct);
        if (lead is null) return Result.Failure("Lead not found.");

        lead.Status = status;
        lead.AdminNotes = notes;
        lead.IsRead = true;
        lead.UpdatedBy = user;
        lead.UpdatedAtUtc = DateTime.UtcNow;

        if (status is LeadStatus.Contacted or LeadStatus.Qualified or LeadStatus.Quoted or LeadStatus.Won)
            lead.RespondedAtUtc ??= DateTime.UtcNow;

        await _uow.Leads.UpdateAsync(lead, ct);
        await _uow.SaveChangesAsync(ct);

        return Result.Success("Lead updated successfully.");
    }

    public async Task<Result> MarkReadAsync(int id, CancellationToken ct = default)
    {
        var lead = await _uow.Leads.GetByIdAsync(id, ct);
        if (lead is null) return Result.Failure("Lead not found.");

        if (!lead.IsRead)
        {
            lead.IsRead = true;
            await _uow.Leads.UpdateAsync(lead, ct);
            await _uow.SaveChangesAsync(ct);
        }

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        await _uow.Leads.SoftDeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Success("Lead deleted.");
    }

    public async Task<byte[]> ExportCsvAsync(LeadQueryDto query, CancellationToken ct = default)
    {
        query.PageSize = 100000;
        query.Page = 1;
        var result = await SearchAsync(query, ct);

        var sb = new StringBuilder();
        sb.AppendLine("Id,Date,Name,Email,Phone,Service,MovingFrom,MovingTo,PreferredDate,Budget,Source,Status,Subject,Message");

        foreach (var l in result.Items)
        {
            sb.AppendLine(string.Join(',',
                l.Id,
                Csv(l.CreatedAtUtc.ToString("u", CultureInfo.InvariantCulture)),
                Csv(l.FullName), Csv(l.Email), Csv(l.Phone), Csv(l.ServiceInterest),
                Csv(l.MovingFrom), Csv(l.MovingTo),
                Csv(l.PreferredDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                Csv(l.Budget), Csv(l.Source.ToString()), Csv(l.Status.ToString()),
                Csv(l.Subject), Csv(l.Message)));
        }

        // BOM keeps Excel from mangling non-ASCII names.
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    public Task<int> UnreadCountAsync(CancellationToken ct = default) =>
        _uow.Leads.CountAsync(l => !l.IsRead && !l.IsDeleted, ct);

    /// <summary>Quotes a CSV field and escapes embedded quotes.</summary>
    private static string Csv(string? value) =>
        string.IsNullOrEmpty(value) ? "\"\"" : $"\"{value.Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ")}\"";

    private static string? Truncate(string? value, int max) =>
        string.IsNullOrEmpty(value) || value.Length <= max ? value : value[..max];
}
