
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/webhook")]
[AllowAnonymous]
public class WebhookController
{
    private readonly WebhookService _webhookService;

    public WebhookController(WebhookService webhookService)
    {
        _webhookService = webhookService;
    }

    [HttpPost("")]
    public Task ReceiveWebhook(WebhookTransactionRequest request)
    {
       _webhookService.HandleWebhook(request);
       return Task.CompletedTask;
    }

}    