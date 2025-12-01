using Marketplace.Api.Contracts;
using Marketplace.Api.Domain.Entities;
using Marketplace.Api.Exceptions;
using Marketplace.Api.Messaging;
using Marketplace.Api.Repositories;

namespace Marketplace.Api.Services;

public class CartService
{
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IMessagePublisher _messagePublisher;

    public CartService(IProductRepository productRepository, IOrderRepository orderRepository, IMessagePublisher messagePublisher)
    {
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _messagePublisher = messagePublisher;
    }

    public async Task<CheckoutResponse> CheckoutAsync(CheckoutRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            throw new BusinessException("Cart is empty");
        }

        var orderItems = new List<OrderItem>();
        decimal total = 0;

        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                throw new NotFoundException($"Product {item.ProductId} not found");
            }

            if (product.Stock < item.Quantity)
            {
                throw new BusinessException($"Insufficient stock for {product.Name}");
            }

            var subtotal = product.Price * item.Quantity;
            total += subtotal;

            product.Stock -= item.Quantity;
            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                Subtotal = subtotal
            });
        }

        var order = new Order
        {
            Items = orderItems,
            Total = total
        };

        await _orderRepository.AddAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        var response = new CheckoutResponse
        {
            OrderId = order.Id,
            Total = total,
            Items = orderItems.Select(oi => new OrderItemResponse
            {
                ProductId = oi.ProductId,
                ProductName = oi.ProductName,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                Subtotal = oi.Subtotal
            }).ToList()
        };

        await _messagePublisher.PublishCheckoutAsync(ToMessage(order), cancellationToken);
        return response;
    }

    private static CheckoutMessage ToMessage(Order order)
    {
        var items = order.Items.Select(oi => new CheckoutItemMessage(oi.ProductId, oi.Quantity, oi.UnitPrice)).ToList();
        return new CheckoutMessage(order.Id, order.Total, items);
    }
}
