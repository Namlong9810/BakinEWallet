public interface INotificationSender
{
    Task SendNotificationAsync(Notifications notification);
}