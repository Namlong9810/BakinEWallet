public interface IWalletRepository
{
    Task<Wallet> GetByUserIdAsync(Guid userId);
    Task UpdateAsync(Wallet wallet);
}