public class NotificationSenderFactory : INotificationSenderFactory
{
    private readonly IServiceProvider _serviceProvider;

    public NotificationSenderFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public INotificationSender GetSender(NotificationType channel)
    {
        return channel switch
        {
            NotificationType.EMAIL => _serviceProvider.GetRequiredService<EmailSender>(),
            NotificationType.SMS => _serviceProvider.GetRequiredService<SmsSender>(),
            NotificationType.WEBSOCKET => _serviceProvider.GetRequiredService<WebSocketSender>(),
            _ => throw new NotSupportedException()
        };
    }
}