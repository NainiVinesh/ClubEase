using System.Linq.Expressions;
using ClubEase.Domain.Common;

namespace ClubEase.Application.Common.Interfaces;

/// <summary>
/// Generic repository abstraction over an aggregate/entity.
/// Exposes composable queries plus explicit mutation methods.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>Composable query. Soft-deleted rows are excluded by a global filter.</summary>
    IQueryable<T> Query(bool asNoTracking = true);

    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    Task AddAsync(T entity, CancellationToken ct = default);

    void Update(T entity);

    void Remove(T entity);
}
