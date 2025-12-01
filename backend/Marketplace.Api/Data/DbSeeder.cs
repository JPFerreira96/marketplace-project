using Marketplace.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(MarketplaceDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var products = new List<Product>
        {
            new() { Name = "Mouse sem fio", Price = 120m, Stock = 15 },
            new() { Name = "Teclado mecanico", Price = 350m, Stock = 10 },
            new() { Name = "Monitor 27\"", Price = 1750m, Stock = 6 }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync(cancellationToken);
    }
}
