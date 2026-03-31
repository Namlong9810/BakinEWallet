public class WebhookService
{
    private readonly AppDbContext _context;
    private readonly IWalletService _walletService;

    public WebhookService(AppDbContext context, IWalletService walletService)
    {
        _context = context;
        _walletService = walletService;
    }

    public Task HandleWebhook(WebhookTransactionRequest request)
    {
        // Xử lý webhook từ bên thứ 3 (Ngân hàng, Momo, v.v.)
        // Cập nhật trạng thái giao dịch tương ứng trong hệ thống
        if(request == null)
        {
            throw new ArgumentException("Invalid request");
        }

        switch (request.TransactionType)
        {
            case TransactionType.Withdraw:
                HandleWithdraw(request);
                break;
            case TransactionType.Deposit:
                HandleDeposit(request);
                break;
            default:
                throw new ArgumentException("Unsupported transaction type");
        }

        return Task.CompletedTask;
    }

    private void HandleDeposit(WebhookTransactionRequest request)
    {

        if (request.InternalTransactionId == null)
        {
            throw new ArgumentException("InternalTransactionId is required for deposit transactions");
        }

        Guid transactionId = Guid.Parse(request.InternalTransactionId);

        //Check transaction 
        var transaction = _context.Transactions.FirstOrDefault(t => t.id == transactionId);
        if(transaction == null)
        {
            throw new ArgumentException("Transaction not found");
        }
        
        //Check status giao dịch bên thứ 3 trả về
        if(TransactionStatus.Success.Equals(request.Status))
        {
            transaction.status = TransactionStatus.Success;

            var walletId = transaction.toWalletId;
            if(walletId == null)
            {
                throw new ArgumentException("toWalletId is required for deposit transactions");
            }

            // Cập nhật số dư ví của người dùng
            _walletService.Deposit((Guid)walletId, request.Amount);


            // Lưu thông tin giao dịch vào database
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
            
            // Gửi notification cho người dùng về giao dịch thành công 
        }
        else if(TransactionStatus.Failed.Equals(request.Status))    
        {
            transaction.status = TransactionStatus.Failed;
            // Gửi notification cho người dùng về giao dịch thất bại            
        }
        else
        {
            return;
        }
    }


    private void HandleWithdraw(WebhookTransactionRequest request)
    {

        if (request.InternalTransactionId == null)
        {
            throw new ArgumentException("InternalTransactionId is required for withdraw transactions");
        }

        Guid transactionId = Guid.Parse(request.InternalTransactionId);

        var transaction = _context.Transactions.FirstOrDefault(t => t.id == transactionId);
        if(transaction == null)
        {
            throw new ArgumentException("Transaction not found");
        }
        
        var walletId = transaction.fromWalletId;

        if (walletId == null)
        {
            throw new ArgumentException("fromWalletId is required for withdraw transactions");
        }
        //Check status giao dịch bên thứ 3 trả về
        if(TransactionStatus.Success.Equals(request.Status))
        {
            transaction.status = TransactionStatus.Success;
            // Cập nhật số dư ví của người dùng
            _walletService.Commit((Guid)walletId, request.Amount);

            // Lưu thông tin giao dịch vào database
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
            
            //TODO Gửi notification cho người dùng về giao dịch thành công 
        }
        else if(TransactionStatus.Failed.Equals(request.Status))    
        {
            transaction.status = TransactionStatus.Failed;

            //Rollback số dư ví của người dùng về trạng thái trước khi thực hiện giao dịch rút tiền
            _walletService.Unfreeze((Guid)walletId, request.Amount);


            _context.Transactions.Add(transaction);
            _context.SaveChanges();


            //TODO Gửi notification cho người dùng về giao dịch thất bại            
        }
        else
        {
            return;
        }
    }
}