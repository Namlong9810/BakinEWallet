public class KafkaBackgroundService : BackgroundService
{
    private readonly IKafkaConsumer _kafkaConsumer;

    public KafkaBackgroundService(IKafkaConsumer kafkaConsumer)
    {
        _kafkaConsumer = kafkaConsumer;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _kafkaConsumer.StartAsync(stoppingToken);
    }
}