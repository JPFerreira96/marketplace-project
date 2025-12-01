using Marketplace.Api.Data;
using Marketplace.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly MarketplaceDbContext _context;

    public ProductRepository(MarketplaceDbContext context)
    {
        _context = context;
    }

    public Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _context.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(product, cancellationToken);
    }

    public Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(long id, CancellationToken cancellationToken = default) =>
        _context.Products.AnyAsync(p => p.Id == id, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
