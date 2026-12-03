using System.Linq.Expressions;
using LibraryDomain.Entities;

namespace LibraryApplication.Sorting;

public static class LoanSort
{
    public static readonly IReadOnlyDictionary<string, Expression<Func<Loan, object>>> Fields =
        new Dictionary<string, Expression<Func<Loan, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["loanDate"] = l => l.LoanDate,
            ["dueDate"] = l => l.DueDate,
            ["returnDate"] = l => l.ReturnDate!,
            ["bookTitle"] = l => l.Book!.Title
        };
}
