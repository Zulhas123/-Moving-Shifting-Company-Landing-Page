using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PixelPivotBD.Domain.Common;
using PixelPivotBD.Domain.Interfaces;
using PixelPivotBD.Infrastructure.Data;

namespace PixelPivotBD.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IRepository{T}"/>. This is the only place in the
/// solution that knows about DbContext, keeping the persistence choice swappable.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext Context;
    protected readonly DbSet<T> Set;

    public Repository(ApplicationDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await Set.FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().OrderBy(e => e.DisplayOrder).ToListAsync(ct);

    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        int? take = null,
        bool onlyActive = true,
        CancellationToken ct = default)
    {
        IQueryable<T> query = Set.AsNoTracking();

        if (onlyActive) query = query.Where(e => e.IsActive);
        if (predicate is not null) query = query.Where(predicate);

        query = orderBy is not null
            ? orderBy(query)
            : query.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id);

        if (take is > 0) query = query.Take(take.Value);

        return await query.ToListAsync(ct);
    }

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        await Set.FirstOrDefaultAsync(predicate, ct);

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default) =>
        predicate is null ? await Set.CountAsync(ct) : await Set.CountAsync(predicate, ct);

    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        await Set.AnyAsync(predicate, ct);

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        await Set.AddAsync(entity, ct);
        return entity;
    }

    public Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        var tracked = Context.ChangeTracker.Entries<T>().FirstOrDefault(e => e.Entity.Id == entity.Id);

        // A detached instance arriving from model binding must replace whatever the change
        // tracker already holds for that id, otherwise EF throws on duplicate keys.
        if (tracked is not null && !ReferenceEquals(tracked.Entity, entity))
            tracked.State = EntityState.Detached;

        Set.Update(entity);
        return Task.CompletedTask;
    }

    public async Task SoftDeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);
        if (entity is null) return;

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        Set.Update(entity);
    }

    public async Task HardDeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await Set.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is not null) Set.Remove(entity);
    }

    public IQueryable<T> Query(bool includeDeleted = false)
    {
        IQueryable<T> query = Set.AsNoTracking();
        return includeDeleted ? query.IgnoreQueryFilters() : query;
    }
}
