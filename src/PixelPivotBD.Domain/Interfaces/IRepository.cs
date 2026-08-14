using System.Linq.Expressions;
using PixelPivotBD.Domain.Common;

namespace PixelPivotBD.Domain.Interfaces;

/// <summary>
/// Generic persistence abstraction. Declared in the Domain layer so Application code
/// depends only on this contract and never on Entity Framework (Dependency Inversion).
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        int? take = null,
        bool onlyActive = true,
        CancellationToken ct = default);

    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);

    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    Task<T> AddAsync(T entity, CancellationToken ct = default);

    Task UpdateAsync(T entity, CancellationToken ct = default);

    /// <summary>Marks the entity deleted without removing the row, preserving history.</summary>
    Task SoftDeleteAsync(int id, CancellationToken ct = default);

    Task HardDeleteAsync(int id, CancellationToken ct = default);

    /// <summary>Escape hatch for advanced projections. Never returns tracked entities.</summary>
    IQueryable<T> Query(bool includeDeleted = false);
}
