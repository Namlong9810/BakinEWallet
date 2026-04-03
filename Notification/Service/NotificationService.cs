using Microsoft.EntityFrameworkCore;

public class NotificationProcessor
{
    private readonly ITemplateService _templateService;
    private readonly INotificationSenderFactory _factory;
    private readonly AppDbContext _context;

    public NotificationProcessor(
        ITemplateService templateService,
        INotificationSenderFactory factory,
        AppDbContext context)
    {
        _templateService = templateService;
        _factory = factory;
        _context = context;
    }

    public async Task ProcessAsync(NotificationEvent @event)
    {
        // 1. Idempotent check
        if (await _context.Notifications.AnyAsync(n => n.event_id == @event.EventId))
            return;

        // 2. Lấy template (hardcode demo)
        string template = "Bạn đã {{type}} thành công {{amount}}";

        var content = _templateService.GenerateContent(template, @event.Data);

        // 3. Multi-channel
        foreach (var channel in Enum.GetValues<NotificationType>())
        {
            var notification = NotificationBuilder.Build(@event, channel, content);

            await _context.Notifications.AddAsync(notification);

            try
            {
                var sender = _factory.GetSender(channel);

                await sender.SendNotificationAsync(notification);

                notification.MarkSent();
            }
            catch (Exception ex)
            {
                notification.MarkFailed(ex.Message);
            }

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<NotificationEvent> GenerateEvent(EventType eventType, Guid userId, Dictionary<string, object>? data = null)
    {
        return new NotificationEvent
        {
            EventId = Guid.NewGuid().ToString(),
            UserId = userId,
            EventType = eventType,
            Data = data ?? new Dictionary<string, object>()
        };
    }
}