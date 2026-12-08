using LibraryDomain.Enums;

namespace LibraryApplication.Common;

public class QueryParameters
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = DefaultPageSize;
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public string SortDirection { get; set; } = "asc";
}

public class BookQueryParameters : QueryParameters
{
    public int? CategoryId { get; set; }
    public BookPriority? Priority { get; set; }
}

public class AuthorQueryParameters : QueryParameters
{
}

public class CategoryQueryParameters : QueryParameters
{
}

public class LoanQueryParameters : QueryParameters
{
    public string? Status { get; set; }
}
