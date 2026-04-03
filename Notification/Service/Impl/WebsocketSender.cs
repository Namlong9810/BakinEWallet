public class WebSocketSender : INotificationSender
{
    public async Task SendNotificationAsync(Notifications notification)
    {
        // SignalR
        Console.WriteLine($"[WS] Sent: {notification.content}");
        await Task.CompletedTask;
    }
}