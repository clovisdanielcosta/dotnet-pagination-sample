using Microsoft.AspNetCore.Mvc;
using PaginationSample.Models;

namespace PaginationSample.Interfaces;

public interface IProductService
{
    Task<PagedResult<Product>> GetAllAsync_Poc_InMemoryDb(GetProductModel model);
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
}