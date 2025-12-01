using Marketplace.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Data;

public class MarketplaceDbContext : DbContext
{
    public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(products => products.Name).IsRequired().HasMaxLength(200);
            entity.Property(products => products.Price).HasPrecision(14, 2);
            entity.Property(products => products.Stock).IsRequired();
            entity.Property(products => products.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(orders => orders.Total).HasPrecision(14, 2);
            entity.Property(orders => orders.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(orderItems => orderItems.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(orderItems => orderItems.UnitPrice).HasPrecision(14, 2);
            entity.Property(orderItems => orderItems.Subtotal).HasPrecision(14, 2);

            entity.HasOne(orderItems => orderItems.Order)
                .WithMany(orders => orders.Items)
                .HasForeignKey(orderItems => orderItems.OrderId);
        });
    }
}
