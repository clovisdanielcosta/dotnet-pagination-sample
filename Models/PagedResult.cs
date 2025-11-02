namespace PaginationSample.Models;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public string? NextPageUrl { get; set; }
    public string? PrevPageUrl { get; set; }
}

