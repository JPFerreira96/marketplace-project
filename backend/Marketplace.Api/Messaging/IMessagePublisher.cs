namespace Marketplace.Api.Messaging;

public interface IMessagePublisher
{
    Task PublishCheckoutAsync(CheckoutMessage message, CancellationToken cancellationToken = default);
}
