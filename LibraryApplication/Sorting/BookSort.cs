using System.Linq.Expressions;
using LibraryDomain.Entities;

namespace LibraryApplication.Sorting;

public static class BookSort
{
    public static readonly IReadOnlyDictionary<string, Expression<Func<Book, object>>> Fields =
        new Dictionary<string, Expression<Func<Book, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["title"] = b => b.Title,
            ["year"] = b => b.PublishYear,
            ["isbn"] = b => b.ISBN,
            ["availableCopies"] = b => b.AvailableCopies
        };
}
