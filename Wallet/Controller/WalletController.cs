using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("transaction/v1")]
[Authorize]
public class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;
    private readonly ICurrentUserService _currentUserService;

    public WalletController(IWalletService walletService, ICurrentUserService currentUserService)
    {
        _walletService = walletService;
        _currentUserService = currentUserService;
    }

    [HttpPost("create/")]
    public async Task<ApiResponse<Object>> CreateNewWallet()
    {
        var userId = _currentUserService.UserId;

        var wallet = await _walletService.CreateWallet(userId);

        return  ApiResponse<Object>.Success(wallet);
    }

}