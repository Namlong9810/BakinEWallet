public class WithdrawStrategy : ITransactionStrategy
{
    private readonly IWalletService _walletService;

    public WithdrawStrategy(IWalletService walletService)
    {
        _walletService = walletService;
    }

    public async Task<TransactionResponse> Process(Transaction transaction)
    {
        //Thực hiện khởi tạo giao dịch gửi tiền bên thứ 3(Ngân hàng, momo, v.v.)

        // Trả thông tin giao dịch cho client
        return new WithdrawResponse()
        {
            TransactionId = transaction.id.ToString(),
            Status = transaction.status,
            CreateTime = transaction.createAt
        };
    }
}