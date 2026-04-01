public class WithdrawStrategy : ITransactionStrategy
{
    private readonly IWalletService _walletService;

    public WithdrawStrategy(IWalletService walletService)
    {
        _walletService = walletService;
    }

    public async Task<TransactionResponse> Process(Transaction transaction)
    {   
        var walletId = transaction.fromWalletId;
        if (walletId == null)
        {
            throw new ArgumentException("fromWalletId is required for withdraw transactions");
        }
        //Validate thông tin ví
        var wallet  = await _walletService.GetWalletById((Guid)walletId);
        if(wallet == null)        {
            throw new ArgumentException("Wallet not found");
        }

        //Validate số dư ví 
        if(wallet.AvailableBalance < transaction.amount)
        {
            throw new ArgumentException("Insufficient balance");
        }

        //Đóng băng số dư ví của người dùng trong quá trình thực hiện giao dịch rút tiền
        await _walletService.Freeze(wallet.Id, transaction.amount);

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