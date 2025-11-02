namespace PaginationSample.Models;

public class PaginationParams
{
    private const int MaxPageSize = 50;

    public int PageNumber { get; set; } = 1;

    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
    }

    public string? GetNextPageUrl(int totalCount)
    {
        return (PageNumber * PageSize < totalCount)
            ? $"?pagination.pageNumber={PageNumber + 1}&pagination.pageSize={PageSize}"
            : null;
    }

    public string? GetPrevPageUrl()
    {
        return (PageNumber > 1)
            ? $"?pagination.pageNumber={PageNumber - 1}&pagination.pageSize={PageSize}"
            : null;
    }
}