public interface IWalletService
{
    public Task Freeze(Guid userId, decimal amount);

    public Task Unfreeze(Guid userId, decimal amount);

    public Task Commit(Guid userId, decimal amount);

    public Task Deposit(Guid userId, decimal amount);

    public Task<Wallet> CreateWallet(Guid userId);
}