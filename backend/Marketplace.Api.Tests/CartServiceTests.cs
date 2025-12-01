using Marketplace.Api.Contracts;
using Marketplace.Api.Data;
using Marketplace.Api.Domain.Entities;
using Marketplace.Api.Exceptions;
using Marketplace.Api.Messaging;
using Marketplace.Api.Repositories;
using Marketplace.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Tests;

public class CartServiceTests
{
    [Fact]
    public async Task ShouldCalculateTotalAndDecreaseStock()
    {
        var service = BuildService(out var context, out var publisher);
        var product = new Product { Id = 1, Name = "Mouse", Price = 10m, Stock = 5 };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var request = new CheckoutRequest
        {
            Items = new List<CartItemRequest> { new() { ProductId = 1, Quantity = 2 } }
        };

        var response = await service.CheckoutAsync(request);

        Assert.Equal(20m, response.Total);
        Assert.Equal(3, (await context.Products.FirstAsync()).Stock);
        Assert.Equal(1, publisher.PublishedCount);
    }

    [Fact]
    public async Task ShouldBlockWhenStockIsInsufficient()
    {
        var service = BuildService(out var context, out var publisher);
        context.Products.Add(new Product { Id = 1, Name = "Monitor", Price = 100m, Stock = 1 });
        await context.SaveChangesAsync();

        var request = new CheckoutRequest
        {
            Items = new List<CartItemRequest> { new() { ProductId = 1, Quantity = 2 } }
        };

        await Assert.ThrowsAsync<BusinessException>(() => service.CheckoutAsync(request));
        Assert.Equal(0, publisher.PublishedCount);
    }

    private static CartService BuildService(out MarketplaceDbContext context, out FakePublisher publisher)
    {
        var options = new DbContextOptionsBuilder<MarketplaceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        context = new MarketplaceDbContext(options);
        var productRepository = new ProductRepository(context);
        var orderRepository = new OrderRepository(context);
        publisher = new FakePublisher();
        return new CartService(productRepository, orderRepository, publisher);
    }

    private class FakePublisher : IMessagePublisher
    {
        public int PublishedCount { get; private set; }

        public Task PublishCheckoutAsync(CheckoutMessage message, CancellationToken cancellationToken = default)
        {
            PublishedCount++;
            return Task.CompletedTask;
        }
    }
}
