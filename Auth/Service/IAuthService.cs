public interface IAuthService
{
    Task<LoginResponse> RegisterAsync(LoginRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<LoginResponse> RefreshTokenAsync(string refreshToken);
}