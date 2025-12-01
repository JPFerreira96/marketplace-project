using Marketplace.Api.Data;
using Marketplace.Api.Domain.Entities;

namespace Marketplace.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly MarketplaceDbContext _context;

    public OrderRepository(MarketplaceDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
