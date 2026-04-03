public class NotificationEvent
{
    public string EventId { get; set; } = default!;

    public Guid UserId { get; set; }

    public EventType EventType { get; set; }

    public Dictionary<string, object> Data { get; set; } = new();

    public DateTime Timestamp { get; set; }
}