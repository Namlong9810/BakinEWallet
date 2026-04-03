public class EmailSender : INotificationSender
{
    public async Task SendNotificationAsync(Notifications notification)
    {
        // TODO: integrate SMTP / SendGrid
        Console.WriteLine($"[EMAIL] Sent: {notification.content}");
        await Task.CompletedTask;
    }
}