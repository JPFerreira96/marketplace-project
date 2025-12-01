namespace Marketplace.Api.Messaging;

public class CheckoutItemMessage
{
    public CheckoutItemMessage(long productId, int quantity, decimal unitPrice)
    {
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public long ProductId { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
}
