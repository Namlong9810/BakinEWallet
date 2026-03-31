using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ApiResponse<Object>> Register(LoginRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return ApiResponse<Object>.Success(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResponse<Object>> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return ApiResponse<Object>.Success(result);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ApiResponse<Object>> Refresh([FromBody] string refreshToken)
    {
        var result = await _authService.RefreshTokenAsync(refreshToken);
        return ApiResponse<Object>.Success(result);
    }
}