namespace Marketplace.Api.Messaging;

public class CheckoutMessage
{
    public CheckoutMessage(long orderId, decimal total, List<CheckoutItemMessage> items)
    {
        OrderId = orderId;
        Total = total;
        Items = items;
    }

    public long OrderId { get; }
    public decimal Total { get; }
    public List<CheckoutItemMessage> Items { get; }
}
