namespace PaginationSample.Models;

public class GetProductModel
{
    public string? Description { get; set; }
    public string? Category { get; set; }    
    public PaginationParams? Pagination { get; set; } = new PaginationParams();
}

