using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq.Expressions;

namespace LibraryInfrastructure.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplySort<T>(
        this IQueryable<T> query, string? sortBy, string direction,
        IReadOnlyDictionary<string, Expression<Func<T, object>>> fields,
        Expression<Func<T, object>> defaultSort, bool defaultDescending = false)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            return defaultDescending ? query.OrderByDescending(defaultSort) : query.OrderBy(defaultSort);

        if (!fields.TryGetValue(sortBy, out var selector))
            throw new BusinessRuleException($"Cannot sort by '{sortBy}'.");

        return direction.Equals("desc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderByDescending(selector)
            : query.OrderBy(selector);
    }

    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
    this IQueryable<T> query,
    int page,
    int pageSize,
    CancellationToken ct = default)
    {
        var countStopwatch = Stopwatch.StartNew();

        var total = await query.CountAsync(ct);

        countStopwatch.Stop();

        Debug.WriteLine($"CountAsync Time: {countStopwatch.ElapsedMilliseconds} ms");

        var dataStopwatch = Stopwatch.StartNew();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        dataStopwatch.Stop();

        Debug.WriteLine($"ToListAsync Time: {dataStopwatch.ElapsedMilliseconds} ms");

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }
}
