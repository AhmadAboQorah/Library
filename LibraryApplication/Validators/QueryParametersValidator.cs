using FluentValidation;
using LibraryApplication.Common;
using LibraryApplication.Sorting;

namespace LibraryApplication.Validators;

public abstract class QueryParametersValidator<T> : AbstractValidator<T> where T : QueryParameters
{
    protected QueryParametersValidator(IEnumerable<string> allowedSortFields)
    {
        var allowed = allowedSortFields.ToList();

        RuleFor(x => x.Page).GreaterThanOrEqualTo(1)
            .WithMessage("Page must be 1 or greater.");

        RuleFor(x => x.PageSize).InclusiveBetween(1, QueryParameters.MaxPageSize)
            .WithMessage($"PageSize must be between 1 and {QueryParameters.MaxPageSize}.");

        RuleFor(x => x.Search).MaximumLength(100)
            .WithMessage("Search text must not exceed 100 characters.");

        RuleFor(x => x.SortDirection)
            .Must(d => d != null &&
                       (d.Equals("asc", StringComparison.OrdinalIgnoreCase) ||
                        d.Equals("desc", StringComparison.OrdinalIgnoreCase)))
            .WithMessage("SortDirection must be 'asc' or 'desc'.");

        RuleFor(x => x.SortBy)
            .Must(f => f is null || allowed.Contains(f, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"SortBy must be one of: {string.Join(", ", allowed)}.");
    }
}

public class BookQueryParametersValidator : QueryParametersValidator<BookQueryParameters>
{
    public BookQueryParametersValidator() : base(BookSort.Fields.Keys)
    {
        RuleFor(x => x.Priority).IsInEnum().When(x => x.Priority.HasValue);
    }
}

public class AuthorQueryParametersValidator : QueryParametersValidator<AuthorQueryParameters>
{
    public AuthorQueryParametersValidator() : base(AuthorSort.Fields.Keys) { }
}

public class CategoryQueryParametersValidator : QueryParametersValidator<CategoryQueryParameters>
{
    public CategoryQueryParametersValidator() : base(CategorySort.Fields.Keys) { }
}

public class LoanQueryParametersValidator : QueryParametersValidator<LoanQueryParameters>
{
    private static readonly string[] Statuses = { "active", "overdue", "returned" };

    public LoanQueryParametersValidator() : base(LoanSort.Fields.Keys)
    {
        RuleFor(x => x.Status)
            .Must(s => s is null || Statuses.Contains(s, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Status must be one of: active, overdue, returned.");
    }
}