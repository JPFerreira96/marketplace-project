using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Marketplace.Api.Messaging;

public class RabbitMqPublisher : IMessagePublisher
{
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqPublisher> _logger;

    public RabbitMqPublisher(IOptions<RabbitMqOptions> options, ILogger<RabbitMqPublisher> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task PublishCheckoutAsync(CheckoutMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _options.HostName,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            channel.QueueDeclare(queue: _options.QueueName, durable: true, exclusive: false, autoDelete: false);

            var body = JsonSerializer.SerializeToUtf8Bytes(message);
            channel.BasicPublish(exchange: string.Empty, routingKey: _options.QueueName, basicProperties: null, body: body);
        }
        catch (Exception ex)
        {
            // Do not block checkout if broker is unavailable; log and continue
            _logger.LogWarning(ex, "Failed to publish checkout event to RabbitMQ");
        }

        return Task.CompletedTask;
    }
}
