using Microsoft.EntityFrameworkCore;

public class WalletService(AppDbContext context, ILogger logger) : IWalletService
{
    private readonly AppDbContext _context = context;
    private readonly ILogger _logger = logger;

    public async Task Freeze(Guid walletId, decimal amount)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try {
             var wallet = await _context.Wallets.FirstAsync(x => x.Id == walletId);

            if (wallet.AvailableBalance < amount)
                throw new Exception("Insufficient balance");

            wallet.FrozenBalance += amount;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch(Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }        
    }

    public async Task Unfreeze(Guid userId, decimal amount)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var wallet = await _context.Wallets.FirstAsync(x => x.UserId == userId);

            wallet.FrozenBalance -= amount;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task Commit(Guid walletId, decimal amount)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(x => x.Id == walletId);

            if (wallet == null)
                throw new Exception("Wallet not found");

            if (wallet.Balance < amount || wallet.FrozenBalance < amount)
                throw new Exception("Insufficient balance");

            wallet.FrozenBalance -= amount;
            wallet.Balance -= amount;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task Deposit(Guid walletId, decimal amount)
    {
        var wallet = await _context.Wallets.FirstAsync(x => x.Id == walletId);

        wallet.Balance += amount;

        await _context.SaveChangesAsync();
    }

    public async Task<Wallet> CreateWallet(Guid userId)
    {

        var existing =  await _context.Wallets.AnyAsync(u => u.UserId == userId);

        if (existing)
        {
            throw new Exception($"Wallet theo user:{userId}");
        }

        var wallet = new Wallet
        {
            Id = Guid.NewGuid(),
            UserId  = userId,
            Balance = decimal.Zero,
            FrozenBalance = decimal.Zero
        };

        _context.Add(wallet);
        await _context.SaveChangesAsync();

        return wallet;
    }

    public async Task<Wallet> GetWalletById(Guid walletId)
    {

        var wallet = await _context.Wallets
            .FirstOrDefaultAsync(x => x.Id == walletId) ?? throw new Exception("Wallet not found");
        return wallet;
    }

    public async Task<List<Wallet>> GetWalletsByUserId(Guid userId)
    {
        _logger.LogInformation("Fetching wallets for user: {UserId}", userId);
        List<Wallet> wallets = await _context.Wallets.Where(x => x.UserId == userId).ToListAsync();

        if(wallets == null || wallets.Count == 0)
        {
            _logger.LogError("No wallets found for user: {UserId}", userId);
            throw new Exception("Wallet not found");
        }

        return wallets;
    }
}