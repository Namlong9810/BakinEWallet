using BCrypt.Net;
using EWalletAPI.Auth.Services;
using Microsoft.EntityFrameworkCore;


public class AuthService : IAuthService
{
    private readonly JwtService _jwtService;

    private static Dictionary<string, Guid> _refreshTokens = new();
    private readonly AppDbContext _context;


    public AuthService(JwtService jwtService, AppDbContext appDbContext)
    {
        _jwtService = jwtService;
        _context = appDbContext;
    }

    public async Task<LoginResponse> RegisterAsync(LoginRequest request)
    {
        var existing = await _context.Users.FirstOrDefaultAsync(x => x.Username == request.Username);
        if (existing != null)
            throw new Exception("User already exists");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return await GenerateAuthResponse(user);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await  _context.Users.FirstOrDefaultAsync(x => x.Username == request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new Exception("Invalid username or password");

        return await GenerateAuthResponse(user);
    }

    public async Task<LoginResponse> RefreshTokenAsync(string refreshToken)
    {
        var token = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == refreshToken);

        if (token == null || token.IsRevoked || token.ExpiryDate < DateTime.UtcNow)
            throw new Exception("Invalid refresh token");

        var user = await _context.Users
        .FirstOrDefaultAsync(x => x.Id == token.UserId) ?? throw new Exception($"User not found in token {refreshToken}");

        token.IsRevoked = true;
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync();

        return await GenerateAuthResponse(user);
    }

    private async Task<LoginResponse> GenerateAuthResponse(User user)
    {
        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = refreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            UserId = user.Id
        };

        _context.RefreshTokens.Add(refreshTokenEntity);
        await _context.SaveChangesAsync();

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}