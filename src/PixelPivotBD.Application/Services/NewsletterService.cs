using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Application.Common;
using PixelPivotBD.Application.DTOs;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Application.Services;

/// <summary>Handles newsletter sign-ups and the admin subscriber list.</summary>
public class NewsletterService : INewsletterService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<NewsletterService> _logger;

    public NewsletterService(IUnitOfWork uow, ILogger<NewsletterService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<Result> SubscribeAsync(NewsletterDto dto, RequestContextDto context, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(dto.Website))
            return Result.Success("Thank you for subscribing!");

        var email = dto.Email.Trim().ToLowerInvariant();

        var existing = await _uow.Subscribers.FirstOrDefaultAsync(s => s.Email == email, ct);
        if (existing is not null)
        {
            // Re-subscribing someone who previously opted out simply clears the opt-out date.
            if (existing.UnsubscribedAtUtc is not null)
            {
                existing.UnsubscribedAtUtc = null;
                existing.IsActive = true;
                await _uow.Subscribers.UpdateAsync(existing, ct);
                await _uow.SaveChangesAsync(ct);
                return Result.Success("Welcome back! Your subscription has been reactivated.");
            }

            return Result.Success("You are already subscribed to our newsletter.");
        }

        await _uow.Subscribers.AddAsync(new NewsletterSubscriber
        {
            Email = email,
            Name = dto.Name?.Trim(),
            SourceSection = dto.SourceSection,
            IpAddress = context.IpAddress
        }, ct);

        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("New newsletter subscriber: {Email}", email);

        return Result.Success("Thank you for subscribing! Watch your inbox for moving tips and exclusive offers.");
    }

    public async Task<PagedResult<NewsletterSubscriber>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct = default)
    {
        var q = _uow.Subscribers.Query().Where(s => !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            q = q.Where(s => s.Email.Contains(t) || (s.Name != null && s.Name.Contains(t)));
        }

        var total = await q.CountAsync(ct);
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 200);

        var items = await q.OrderByDescending(s => s.CreatedAtUtc)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<NewsletterSubscriber>
        {
            Items = items, PageNumber = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        await _uow.Subscribers.SoftDeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Success("Subscriber removed.");
    }

    public async Task<byte[]> ExportCsvAsync(CancellationToken ct = default)
    {
        var all = await _uow.Subscribers.FindAsync(onlyActive: false, ct: ct);

        var sb = new StringBuilder();
        sb.AppendLine("Id,Email,Name,Source,SubscribedOn,Unsubscribed");

        foreach (var s in all.Where(s => !s.IsDeleted).OrderByDescending(s => s.CreatedAtUtc))
            sb.AppendLine($"{s.Id},\"{s.Email}\",\"{s.Name}\",\"{s.SourceSection}\",{s.CreatedAtUtc:u},{(s.UnsubscribedAtUtc is null ? "No" : "Yes")}");

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }
}
