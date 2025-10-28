using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ReportService.Domain.Entities;
using ReportService.Domain.Events;
using ReportService.Infrastructure.Data;
using System.Text;
using System.Text.Json;

namespace ReportService.Infrastructure.Messaging;

public class ResultConsumer : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _host;
    private const string ExchangeName = "bank.currency.exchanges";
    private const string QueueName = "report.exchange.results";

    public ResultConsumer(IServiceScopeFactory scopeFactory, IConfiguration cfg)
    {
        _scopeFactory = scopeFactory;
        _host = cfg.GetValue<string>("RabbitMQ:HostName") ?? "localhost";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = _host };

        // ✅ Async connection & channel
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        // ✅ Declare exchange & queue asynchronously
        await channel.ExchangeDeclareAsync(
            exchange: ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );


        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );



        const string RoutingKey = "usd.amd.result";

        await channel.QueueBindAsync(
            queue: QueueName,
            exchange: ExchangeName,
            routingKey: RoutingKey,
            arguments: null,
            cancellationToken: stoppingToken
        );

        // ✅ Use async consumer
        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            try
            {
                Console.WriteLine($"[ResultConsumer] Received message with key: {ea.RoutingKey}");


                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var evt = JsonSerializer.Deserialize<CurrencyExchangeCreated>(json);
                if (evt is null)
                    return;

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ReportDbContext>();

                db.ExchangeReports.Add(new ExchangeReport
                {
                    AmountUsd = evt.AmountUsd,
                    RateUsdToAmd = evt.RateUsdToAmd,
                    ResultAmd = evt.ResultAmd,
                    TimestampUtc = evt.TimestampUtc
                });

                await db.SaveChangesAsync(stoppingToken);

                // Acknowledge after successful save
                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ResultConsumer] Error: {ex.Message}");
                await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true, stoppingToken);
            }
        };

        // ✅ Start consuming asynchronously
        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer
        );

        // Keep service alive
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}