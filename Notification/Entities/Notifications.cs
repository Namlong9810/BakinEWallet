public class Notifications
{
    public Guid id{get; set;}
    public Guid user_id{get; set;}
    public required string event_id { get; set; }
    public EventType event_type {get; set;}
    public NotificationType channel {get; set;}
    public NotificationStatus status {get;set;} = NotificationStatus.PENDING;
    public required string content {get; set;}
    public int retry_count {get; set;} = 0;

    public string? error_message { get; set; }

    public DateTime created_at {get; set;}
    public DateTime? updated_at {get; set;}



    public void MarkSent()
    {
        status = NotificationStatus.SUCCESS;
        updated_at = DateTime.UtcNow;
    }

    public void MarkFailed(string error)
    {
        
        status = NotificationStatus.FAILED;
        error_message = error;
        retry_count++;
        updated_at = DateTime.UtcNow;
    }
}