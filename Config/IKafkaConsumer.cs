public interface IKafkaConsumer
{
    Task StartAsync(CancellationToken cancellationToken);
}