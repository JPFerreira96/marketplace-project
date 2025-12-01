using Marketplace.Api.Contracts;
using Marketplace.Api.Data;
using Marketplace.Api.Exceptions;
using Marketplace.Api.Repositories;
using Marketplace.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task ShouldRejectNegativePrice()
    {
        var service = BuildService(out var context);
        var request = new ProductRequest { Name = "Mouse", Price = -1m, Stock = 10 };

        await Assert.ThrowsAsync<BusinessException>(() => service.CreateAsync(request));
        Assert.Empty(context.Products);
    }

    [Fact]
    public async Task ShouldCreateProduct()
    {
        var service = BuildService(out var context);
        var request = new ProductRequest { Name = "Keyboard", Price = 100m, Stock = 5 };

        var response = await service.CreateAsync(request);

        Assert.Equal("Keyboard", response.Name);
        Assert.Single(context.Products);
    }

    private static ProductService BuildService(out MarketplaceDbContext context)
    {
        var options = new DbContextOptionsBuilder<MarketplaceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        context = new MarketplaceDbContext(options);
        var repository = new ProductRepository(context);
        return new ProductService(repository);
    }
}
