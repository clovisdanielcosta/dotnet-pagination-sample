using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaginationSample.Interfaces;
using PaginationSample.Models;

namespace PaginationSample.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // Comment this method to test real db
    public async Task<PagedResult<Product>> GetAllAsync_Poc_InMemoryDb(GetProductModel model)
    {
        // Start query from repository
        var query = (await _repository.GetAllAsync()).AsQueryable();

        // Apply filters in memory
        if (!string.IsNullOrWhiteSpace(model.Description))
            query = query.Where(p => p.Description.Contains(model.Description, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(model.Category))
            query = query.Where(p => p.Category.Contains(model.Category, StringComparison.OrdinalIgnoreCase));

        // Total count before pagination
        var totalCount = query.Count();

        var items = query
            .OrderBy(p => p.Id)
            .Skip((model.Pagination!.PageNumber - 1) * model.Pagination!.PageSize)
            .Take(model.Pagination!.PageSize)
            .ToList();

        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = model.Pagination.PageNumber,
            PageSize = model.Pagination.PageSize,
            NextPageUrl = model.Pagination.GetNextPageUrl(totalCount),
            PrevPageUrl = model.Pagination.GetPrevPageUrl()
        };
    }
    
    // Todo: Comment this method to test In Memory
    public async Task<PagedResult<Product>> GetAllAsync(GetProductModel model)
    {
        // Start query from repository
        var query = _repository.Products.AsQueryable();

        // Apply filters in memory
        if (!string.IsNullOrWhiteSpace(model.Description))
            query = query.Where(p => p.Description.Contains(model.Description, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(model.Category))
            query = query.Where(p => p.Category.Contains(model.Category, StringComparison.OrdinalIgnoreCase));

        // Total count before pagination
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((model.Pagination!.PageNumber - 1) * model.Pagination!.PageSize)
            .Take(model.Pagination!.PageSize)
            .ToListAsync();

        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = model.Pagination.PageNumber,
            PageSize = model.Pagination.PageSize,
            NextPageUrl = model.Pagination.GetNextPageUrl(totalCount),
            PrevPageUrl = model.Pagination.GetPrevPageUrl()
        };
    }


    public async Task<Product?> GetByIdAsync(Guid id) =>
        await _repository.GetByIdAsync(id);

    public async Task<Product> CreateAsync(Product product) =>
        await _repository.AddAsync(product);

    public async Task UpdateAsync(Product product) =>
        await _repository.UpdateAsync(product);

    public async Task DeleteAsync(Guid id) =>
        await _repository.DeleteAsync(id);
}

