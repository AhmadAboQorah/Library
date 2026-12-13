using System.Linq.Expressions;
using LibraryDomain.Entities;

namespace LibraryApplication.Sorting;

public static class CategorySort
{
    public static readonly IReadOnlyDictionary<string, Expression<Func<Category, object>>> Fields =
        new Dictionary<string, Expression<Func<Category, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = c => c.Name
        };
}
