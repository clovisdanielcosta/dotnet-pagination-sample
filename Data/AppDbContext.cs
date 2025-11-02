using Microsoft.EntityFrameworkCore;
using PaginationSample.Models;

namespace PaginationSample.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}