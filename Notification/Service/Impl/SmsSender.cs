public class SmsSender : INotificationSender
{
    private readonly ITemplateService _templateService;

    public SmsSender(ITemplateService templateService)
    {
        _templateService = templateService;
    }

    public async Task SendNotificationAsync(Notifications notification)
    {
        // Simulate sending SMS
        Console.WriteLine($"Sending SMS to User {notification.user_id}: {notification.content}");
        await Task.CompletedTask; // Simulate async work
    }
}