public interface INotificationSenderFactory
{
    INotificationSender GetSender(NotificationType channel);
}

