using System.Text;
using System.Text.Json;
using PatientService.Events;
using RabbitMQ.Client;

namespace PatientService.Messaging;

public sealed class LabBillingPublisher(IConfiguration config, ILogger<LabBillingPublisher> logger)
{
    public async Task PublishAsync(LabTestCompletedEvent message, CancellationToken cancellationToken = default)
    {
        var factory = new ConnectionFactory { HostName = config["RabbitMQ:Host"] ?? "localhost",
            UserName = config["RabbitMQ:Username"] ?? "guest", Password = config["RabbitMQ:Password"] ?? "guest" };
        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);
        await channel.ExchangeDeclareAsync("hospital.exchange", ExchangeType.Direct, durable: true, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync("bill.lab.completed", durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueBindAsync("bill.lab.completed", "hospital.exchange", "lab.test.completed", cancellationToken: cancellationToken);
        var props = new BasicProperties { ContentType = "application/json", DeliveryMode = DeliveryModes.Persistent };
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        await channel.BasicPublishAsync("hospital.exchange", "lab.test.completed", false, props, body, cancellationToken);
        logger.LogInformation("Published completed lab test {TestId} for appointment {AppointmentId}", message.TestId, message.AppointmentId);
    }
}
