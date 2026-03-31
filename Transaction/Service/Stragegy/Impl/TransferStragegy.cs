public class TransferStrategy : ITransactionStrategy
{
    private readonly IWalletService _walletService;

    public TransferStrategy(IWalletService walletService)
    {
        _walletService = walletService;
    }

    public async Task<TransactionResponse> Process(Transaction transaction)
    {
        var from = transaction.fromWalletId;
        var to = transaction.toWalletId;
        var amount = transaction.amount;

        if (from == null || to == null)
            throw new Exception("Transfer must have both wallets");

        //Đóng băng tiền ví gửi
        await _walletService.Freeze(from.Value, amount);

        try
        {
            //TODO có thể xử lý check FraudDetection
            bool fraudOk = true;

            if (!fraudOk)
            {
                await _walletService.Unfreeze(from.Value, amount);
                transaction.status = TransactionStatus.Failed;
                throw new Exception("Fraud detected, please contact our supporter for the details");
            }

            // Nạp tiền ví đích
            await _walletService.Commit(from.Value, amount);
            
            // trừ tiền ví gửi
            await _walletService.Deposit(to.Value, amount);

            transaction.status = TransactionStatus.Success;

            return new TransferResponse()
            {
                TransactionId = transaction.id.ToString(),
                Status = transaction.status,
                Amount = transaction.amount,
                FromWalletId = (Guid)from,
                ToWalletId = (Guid)to,
            };
        }
        catch
        {
            await _walletService.Unfreeze(from.Value, amount);
            transaction.status = TransactionStatus.Failed;
            throw;
        }
    }
}