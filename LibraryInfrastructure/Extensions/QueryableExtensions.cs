using System.Linq.Expressions;
using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace LibraryInfrastructure.Extensions;

public static class QueryableExtensions
{
    /// يطبّق الترتيب. حقول الترتيب تأتي من قائمة مسموحة فقط، ولا يصل نص المستخدم إلى SQL.
    public static IQueryable<T> ApplySort<T>(
        this IQueryable<T> query, string? sortBy, string direction,
        IReadOnlyDictionary<string, Expression<Func<T, object>>> fields,
        Expression<Func<T, object>> defaultSort, bool defaultDescending = false)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            return defaultDescending ? query.OrderByDescending(defaultSort) : query.OrderBy(defaultSort);

        // خط دفاع ثانٍ: حتى لو تجاوز الطلب الـ Validator
        if (!fields.TryGetValue(sortBy, out var selector))
            throw new BusinessRuleException($"Cannot sort by '{sortBy}'.");

        return direction.Equals("desc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderByDescending(selector)
            : query.OrderBy(selector);
    }

    /// التقسيم داخل SQL (OFFSET/FETCH). يجب أن يكون الترتيب مطبّقاً قبل استدعائها.
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, int page, int pageSize, CancellationToken ct = default)
    {
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<T> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }
}
