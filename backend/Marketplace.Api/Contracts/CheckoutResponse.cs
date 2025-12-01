namespace Marketplace.Api.Contracts;

public class CheckoutResponse
{
    public long OrderId { get; set; }
    public decimal Total { get; set; }
    public List<OrderItemResponse> Items { get; set; } = new();
}
