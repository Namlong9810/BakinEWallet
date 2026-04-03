public static class NotificationBuilder
{
    public static Notifications Build(
        NotificationEvent @event,
        NotificationType channel,
        string content)
    {
        return new Notifications
        {
            event_id = @event.EventId,
            user_id = @event.UserId,
            event_type = @event.EventType,
            channel = channel,
            content = content
        };
    }
}