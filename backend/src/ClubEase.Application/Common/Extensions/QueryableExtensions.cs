using ClubEase.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Application.Common.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Materializes a queryable into a single page of results with total-count metadata.
    /// </summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<T>(items, totalCount, page, pageSize);
    }
}
