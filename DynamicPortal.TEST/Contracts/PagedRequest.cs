namespace DynamicPortal.TEST.Contracts;

public sealed class PagedRequest
{
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }

    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }

    public Dictionary<string, string?> Filters { get; set; } = new();
}
