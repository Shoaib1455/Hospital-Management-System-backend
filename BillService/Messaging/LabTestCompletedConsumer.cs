using System.Text;
using System.Text.Json;
using BillService.Data;
using BillService.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BillService.Messaging;

public sealed class LabTestCompletedConsumer(IConfiguration config, ILogger<LabTestCompletedConsumer> logger,
    IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = config["RabbitMQ:Host"] ?? "localhost",
            UserName = config["RabbitMQ:Username"] ?? "guest", Password = config["RabbitMQ:Password"] ?? "guest",
            AutomaticRecoveryEnabled = true };
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await channel.ExchangeDeclareAsync("hospital.exchange", ExchangeType.Direct, durable: true, cancellationToken: stoppingToken);
                await channel.QueueDeclareAsync("bill.lab.completed", durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
                await channel.QueueBindAsync("bill.lab.completed", "hospital.exchange", "lab.test.completed", cancellationToken: stoppingToken);
                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += async (_, ea) =>
                {
                    try
                    {
                        var evt = JsonSerializer.Deserialize<LabTestCompletedEvent>(Encoding.UTF8.GetString(ea.Body.ToArray()));
                        if (evt is not null && evt.Amount >= 0)
                        {
                            using var scope = scopes.CreateScope();
                            var saved = await scope.ServiceProvider.GetRequiredService<BillStore>()
                                .AddLabChargeAsync(evt.AppointmentId, evt.TestId, evt.TestName, evt.Amount);
                            if (!saved)
                            {
                                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                                await channel.BasicNackAsync(ea.DeliveryTag, false, true);
                                return;
                            }
                        }
                        await channel.BasicAckAsync(ea.DeliveryTag, false);
                    }
                    catch (Exception ex) { logger.LogError(ex, "Failed to add lab charge"); await channel.BasicNackAsync(ea.DeliveryTag, false, true); }
                };
                await channel.BasicConsumeAsync("bill.lab.completed", autoAck: false, consumer, stoppingToken);
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex) { logger.LogError(ex, "BillService lab consumer unavailable; retrying"); await Task.Delay(5000, stoppingToken); }
        }
    }
}
