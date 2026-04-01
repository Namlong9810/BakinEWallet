using Azure.Core;
using BCrypt.Net;
using EWalletAPI.Auth.Services;
using Microsoft.EntityFrameworkCore;


public class AuthService : IAuthService
{
    private readonly JwtService _jwtService;

    private static Dictionary<string, Guid> _refreshTokens = new();
    private readonly AppDbContext _context;
    private readonly ILogger _logger;


    public AuthService(JwtService jwtService, AppDbContext appDbContext, ILogger logger)
    {
        _jwtService = jwtService;
        _context = appDbContext;
        _logger = logger;
    }

    public async Task<LoginResponse> RegisterAsync(LoginRequest request)
    {
        _logger.LogInformation("Attempting to register user: {Request}", request);
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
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

            await CreateNewWallet(user.Id);

            return await GenerateAuthResponse(user);
        } catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
        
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

    private async Task CreateNewWallet(Guid userId)
    {
        var wallet = new Wallet
        {
            Id = Guid.NewGuid(),
            UserId  = userId,
            Balance = decimal.Zero,
            FrozenBalance = decimal.Zero
        };

        _context.Add(wallet);
        await _context.SaveChangesAsync();
    }
}