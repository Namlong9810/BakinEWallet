public class Templates
{
    public Guid id { get; set; }
    public required string event_type { get; set; }
    public NotificationType channel { get; set; }

    public required string title {get; set;}
    public required string content { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
}