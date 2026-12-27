namespace LibraryApplication.Common;

public static class CacheKeys
{
    public static string ForPaged(string prefix, QueryParameters p) =>
        $"{prefix}:p{p.Page}:s{p.PageSize}:q{Uri.EscapeDataString(p.Search ?? "")}:sort{p.SortBy}:{p.SortDirection}";
}