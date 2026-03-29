using Microsoft.EntityFrameworkCore;

public class WalletService : IWalletService
{
    private readonly AppDbContext _context;

    public async Task Freeze(Guid userId, decimal amount)
    {
        var wallet = await _context.Wallets.FirstAsync(x => x.UserId == userId);

        if (wallet.AvailableBalance < amount)
            throw new Exception("Insufficient balance");

        wallet.FrozenBalance += amount;

        await _context.SaveChangesAsync();
    }

    public async Task Unfreeze(Guid userId, decimal amount)
    {
        var wallet = await _context.Wallets.FirstAsync(x => x.UserId == userId);

        wallet.FrozenBalance -= amount;

        await _context.SaveChangesAsync();
    }

    public async Task Commit(Guid userId, decimal amount)
    {
        var wallet = await _context.Wallets.FirstAsync(x => x.UserId == userId);

        wallet.FrozenBalance -= amount;
        wallet.Balance -= amount;

        await _context.SaveChangesAsync();
    }

    public async Task Deposit(Guid userId, decimal amount)
    {
        var wallet = await _context.Wallets.FirstAsync(x => x.UserId == userId);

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
}