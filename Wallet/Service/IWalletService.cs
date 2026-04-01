public interface IWalletService
{
    public Task Freeze(Guid userId, decimal amount);

    public Task Unfreeze(Guid userId, decimal amount);

    public Task Commit(Guid WalletId, decimal amount);

    public Task Deposit(Guid walletId, decimal amount);

    public Task<Wallet> CreateWallet(Guid userId);

    public Task<List<Wallet>> GetWalletsByUserId(Guid userId);

    public Task<Wallet> GetWalletById(Guid walletId);
}