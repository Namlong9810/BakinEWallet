public class DepositStrategy : ITransactionStrategy
{
    private readonly IWalletService _walletService;

    public DepositStrategy(IWalletService walletService)
    {
        _walletService = walletService;
    }

    public async Task<TransactionResponse> Process(Transaction transaction)
    {
        //Fake data
        var paymentUrl = "https://pay.fake/qr/" + transaction.id;

        transaction.status = TransactionStatus.Pending;

        return new DepositResponse
        {
            TransactionId = transaction.id.ToString(),
            Status = transaction.status,
            PaymentUrl = paymentUrl
        };
    }
}