public class TransactionStrategyFactory
{
    private readonly IServiceProvider _serviceProvider;

    public TransactionStrategyFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ITransactionStrategy GetStrategy(TransactionType type)
    {
        return type switch
        {
            TransactionType.Transfer => _serviceProvider.GetRequiredService<TransferStrategy>(),
            TransactionType.Deposit => _serviceProvider.GetRequiredService<DepositStrategy>(),
            TransactionType.Withdraw => _serviceProvider.GetRequiredService<WithdrawStrategy>(),
            _ => throw new NotImplementedException()
        };
    }
}