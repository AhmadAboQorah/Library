using System.Linq.Expressions;
using LibraryDomain.Entities;

namespace LibraryApplication.Sorting;

public static class AuthorSort
{
    public static readonly IReadOnlyDictionary<string, Expression<Func<Author, object>>> Fields =
        new Dictionary<string, Expression<Func<Author, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = a => a.Name,
            ["nationality"] = a => a.Nationality!,
            ["birthDate"] = a => a.BirthDate!
        };
}
