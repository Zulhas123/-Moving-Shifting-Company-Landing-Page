using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Application.Common;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Domain.Common;
using PixelPivotBD.Domain.Interfaces;

namespace PixelPivotBD.Application.Services;

/// <summary>
/// One reusable CRUD implementation for every admin-managed content type. Registered as an
/// open generic, which keeps ~20 near-identical services from existing at all.
/// Every write invalidates the landing-page cache so edits appear on the site immediately.
/// </summary>
public class ContentService<T> : IContentService<T> where T : BaseEntity
{
    private readonly IUnitOfWork _uow;
    private readonly ILandingPageService _landing;
    private readonly ILogger<ContentService<T>> _logger;

    /// <summary>
    /// String properties that free-text search scans, discovered once per closed generic type.
    /// </summary>
    private static readonly PropertyInfo[] SearchableProperties = typeof(T)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.PropertyType == typeof(string) && p.CanRead)
        .Take(6)
        .ToArray();

    public ContentService(IUnitOfWork uow, ILandingPageService landing, ILogger<ContentService<T>> logger)
    {
        _uow = uow;
        _landing = landing;
        _logger = logger;
    }

    private IRepository<T> Repo => ResolveRepository();

    public async Task<PagedResult<T>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct = default)
    {
        var q = Repo.Query();

        if (!string.IsNullOrWhiteSpace(term) && SearchableProperties.Length > 0)
            q = q.Where(BuildSearchPredicate(term.Trim()));

        var total = await q.CountAsync(ct);
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 200);

        var items = await q.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<T> { Items = items, PageNumber = page, PageSize = pageSize, TotalCount = total };
    }

    public Task<IReadOnlyList<T>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default) =>
        Repo.FindAsync(orderBy: q => q.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id),
                       onlyActive: onlyActive, ct: ct);

    public Task<T?> GetAsync(int id, CancellationToken ct = default) => Repo.GetByIdAsync(id, ct);

    public async Task<Result<int>> CreateAsync(T entity, string? user, CancellationToken ct = default)
    {
        entity.CreatedBy = user;
        entity.CreatedAtUtc = DateTime.UtcNow;

        // Append to the end of the list when the editor left the order blank.
        if (entity.DisplayOrder == 0)
            entity.DisplayOrder = await Repo.Query().CountAsync(ct) + 1;

        await Repo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        _landing.InvalidateCache();

        _logger.LogInformation("Created {Entity} #{Id}.", typeof(T).Name, entity.Id);
        return Result<int>.Success(entity.Id, $"{Friendly()} created successfully.");
    }

    public async Task<Result> UpdateAsync(T entity, string? user, CancellationToken ct = default)
    {
        var existing = await Repo.GetByIdAsync(entity.Id, ct);
        if (existing is null) return Result.Failure($"{Friendly()} not found.");

        entity.CreatedAtUtc = existing.CreatedAtUtc;
        entity.CreatedBy = existing.CreatedBy;
        entity.UpdatedBy = user;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await Repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        _landing.InvalidateCache();

        return Result.Success($"{Friendly()} updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await Repo.GetByIdAsync(id, ct);
        if (existing is null) return Result.Failure($"{Friendly()} not found.");

        await Repo.SoftDeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
        _landing.InvalidateCache();

        return Result.Success($"{Friendly()} deleted successfully.");
    }

    public async Task<Result> ToggleActiveAsync(int id, CancellationToken ct = default)
    {
        var existing = await Repo.GetByIdAsync(id, ct);
        if (existing is null) return Result.Failure($"{Friendly()} not found.");

        existing.IsActive = !existing.IsActive;
        await Repo.UpdateAsync(existing, ct);
        await _uow.SaveChangesAsync(ct);
        _landing.InvalidateCache();

        return Result.Success(existing.IsActive ? $"{Friendly()} is now visible." : $"{Friendly()} is now hidden.");
    }

    public async Task<Result> ReorderAsync(IEnumerable<int> orderedIds, CancellationToken ct = default)
    {
        var order = 1;
        foreach (var id in orderedIds)
        {
            var entity = await Repo.GetByIdAsync(id, ct);
            if (entity is null) continue;

            entity.DisplayOrder = order++;
            await Repo.UpdateAsync(entity, ct);
        }

        await _uow.SaveChangesAsync(ct);
        _landing.InvalidateCache();

        return Result.Success("Display order saved.");
    }

    /// <summary>
    /// Builds <c>e =&gt; e.P1.Contains(term) || e.P2.Contains(term) || ...</c> over the
    /// entity's string properties, with a null guard on each so nullable columns are safe.
    /// </summary>
    private static Expression<Func<T, bool>> BuildSearchPredicate(string term)
    {
        var param = Expression.Parameter(typeof(T), "e");
        var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
        var constant = Expression.Constant(term, typeof(string));

        Expression? body = null;

        foreach (var prop in SearchableProperties)
        {
            var access = Expression.Property(param, prop);
            Expression clause = Expression.AndAlso(
                Expression.NotEqual(access, Expression.Constant(null, typeof(string))),
                Expression.Call(access, containsMethod, constant));

            body = body is null ? clause : Expression.OrElse(body, clause);
        }

        return Expression.Lambda<Func<T, bool>>(body ?? Expression.Constant(true), param);
    }

    /// <summary>Maps the closed generic argument onto the matching repository on the unit of work.</summary>
    private IRepository<T> ResolveRepository()
    {
        var property = typeof(IUnitOfWork)
            .GetProperties()
            .FirstOrDefault(p => p.PropertyType == typeof(IRepository<T>));

        if (property is null)
            throw new InvalidOperationException(
                $"No repository is registered on IUnitOfWork for entity type '{typeof(T).Name}'.");

        return (IRepository<T>)property.GetValue(_uow)!;
    }

    /// <summary>Turns "WhyChooseUsItem" into "Why Choose Us Item" for user-facing messages.</summary>
    private static string Friendly() =>
        System.Text.RegularExpressions.Regex.Replace(typeof(T).Name, "(?<!^)([A-Z])", " $1");
}
