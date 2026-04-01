using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/wallet")]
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
    [Authorize]
    public async Task<ApiResponse<Object>> CreateNewWallet()
    {
        var userId = _currentUserService.UserId;

        var wallet = await _walletService.CreateWallet(userId);

        return  ApiResponse<Object>.Success(wallet);
    }
    

    // Xem danh danh sách ví người dùng
    [HttpGet("list/")]
    [Authorize]
    public async Task<ApiResponse<Object>> GetWalletList()
    {
        //TODO Lấy danh sách ví của người dùng từ database và trả về cho client
        var userId = _currentUserService.UserId;
        var wallets = await _walletService.GetWalletsByUserId(userId);
        return ApiResponse<Object>.Success(wallets);
    }


    //Xem thông tin ví người dùng
    [HttpGet("{walletId:guid}")]
    [Authorize]
    public async Task<ApiResponse<Object>> GetWalletDetails(Guid walletId)
    {
        //TODO Lấy thông tin ví từ database và trả về cho client

        var wallet = await _walletService.GetWalletById(walletId);
        return ApiResponse<Object>.Success(wallet);
    }
}