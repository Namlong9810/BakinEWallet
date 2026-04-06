using System.Text.Json;
using Confluent.Kafka;

public class KafkaConsumer : IKafkaConsumer
{
    private readonly IConfiguration _configuration;
    private readonly IServiceProvider _serviceProvider;

    public KafkaConsumer(IConfiguration configuration, IServiceProvider serviceProvider)
    {
        _configuration = configuration;
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _configuration["Kafka:BootstrapServers"],
            GroupId = _configuration["Kafka:GroupId"],
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(_configuration["Kafka:TransactionTopic"]);

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = consumer.Consume(cancellationToken);
                Console.WriteLine($"Consumed message: {consumeResult.Message.Value}");
                
                var message = JsonSerializer.Deserialize<NotificationEvent>(consumeResult.Message.Value);

                // resolve processor (DI scope)
                using var scope = _serviceProvider.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<NotificationProcessor>();

                await processor.ProcessAsync(message!);

                // commit sau khi xử lý thành công
                consumer.Commit(consumeResult);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                Console.WriteLine($"Error consuming message: {ex.Message}");
            }
        }

        consumer.Close();
    }
}