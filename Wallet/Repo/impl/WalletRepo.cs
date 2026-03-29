using Microsoft.EntityFrameworkCore;

public class WalletRepository : IWalletRepository
{
    private readonly AppDbContext _context;

    public WalletRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Wallet> GetByUserIdAsync(Guid userId)
    {
        var wallet = await _context.Wallets
            .FirstOrDefaultAsync(x => x.UserId == userId);
        if(wallet == null)
        {
            throw new Exception($"Không tim thấy ví người dùng: {userId}");
        }

        return wallet;
    }

    public async Task UpdateAsync(Wallet wallet)
    {
        _context.Wallets.Update(wallet);
        await _context.SaveChangesAsync();
    }
}