using Microsoft.EntityFrameworkCore;

public class WebhookService
{
    private readonly AppDbContext _context;
    private readonly IWalletService _walletService;

    private readonly NotificationProcessor _notificationProcessor;

    private readonly IKafkaProducer _kafkaProducer;

    public WebhookService(AppDbContext context, IWalletService walletService, NotificationProcessor notificationProcessor, IKafkaProducer kafkaProducer)
    {
        _context = context;
        _walletService = walletService;
        _notificationProcessor = notificationProcessor;
        _kafkaProducer = kafkaProducer;
    }

    public async Task HandleWebhook(WebhookTransactionRequest request)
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
                await HandleWithdraw(request);
                break;
            case TransactionType.Deposit:
                await HandleDeposit(request);
                break;
            default:
                throw new ArgumentException("Unsupported transaction type");
        }
    }

    private async Task HandleDeposit(WebhookTransactionRequest request)
    {
        if (request.InternalTransactionId == null)
            throw new ArgumentException("InternalTransactionId is required");

        var transactionId = Guid.Parse(request.InternalTransactionId);

        using var dbTransaction = _context.Database.BeginTransaction();

        var transaction = _context.Transactions
            .FirstOrDefault(t => t.id == transactionId);

        if (transaction == null)
            throw new ArgumentException("Transaction not found");

        if (transaction.status == TransactionStatus.Success)
        {
            dbTransaction.Commit();
            return;
        }

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.Id == transaction.toWalletId);
        if (wallet == null)
            throw new ArgumentException("Wallet not found");

        if (request.Status == TransactionStatus.Success)
        {
            
            transaction.status = TransactionStatus.Success;

            if (transaction.toWalletId == null)
                throw new ArgumentException("toWalletId is required");

            await _walletService.Deposit((Guid)transaction.toWalletId, request.Amount);

            _context.SaveChanges();
            dbTransaction.Commit();

            // TODO: send notification success
            var payLoad = await GeneratePayload(transaction);
            var notificationEvent = await _notificationProcessor.GenerateEvent(EventType.DEPOSIT_SUCCESS, wallet.UserId, payLoad);
            await _kafkaProducer.ProduceAsync("transaction-events", notificationEvent);
        }
        else if (request.Status == TransactionStatus.Failed)
        {
            if (transaction.status != TransactionStatus.Success)
            {
                transaction.status = TransactionStatus.Failed;
                _context.SaveChanges();
            }

            dbTransaction.Commit();

            // TODO: send notification failed
            var payLoad = await GeneratePayload(transaction);
            var notificationEvent = await _notificationProcessor.GenerateEvent(EventType.DEPOSIT_FAILED, wallet.UserId, payLoad);
            await _kafkaProducer.ProduceAsync("transaction-events", notificationEvent);
        }
        else
        {
            dbTransaction.Commit();
            return;
        }
    }


    private async Task HandleWithdraw(WebhookTransactionRequest request)
    {

        if (request.InternalTransactionId == null)
        {
            throw new ArgumentException("InternalTransactionId is required for withdraw transactions");
        }

        Guid transactionId = Guid.Parse(request.InternalTransactionId);
        using var dbTransaction = _context.Database.BeginTransaction();
        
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

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.Id == walletId);
        if (wallet == null)
        {
            throw new ArgumentException("Wallet not found");
        }

        //Check status giao dịch bên thứ 3 trả về
        if(TransactionStatus.Success.Equals(request.Status))
        {
            transaction.status = TransactionStatus.Success;

            await _walletService.Commit((Guid)walletId, transaction.amount);

            // Lưu thông tin giao dịch vào database
            _context.SaveChanges();
            dbTransaction.Commit();
            
            //TODO Gửi notification cho người dùng về giao dịch thành công 

            var payLoad = await GeneratePayload(transaction);     
            var notificationEvent = await _notificationProcessor.GenerateEvent(EventType.WITHDRAW_SUCCESS, wallet.UserId, payLoad);
            await _kafkaProducer.ProduceAsync("transaction-events", notificationEvent);
        }
        else if(TransactionStatus.Failed.Equals(request.Status))    
        {
             if (transaction.status != TransactionStatus.Success)
            {
                transaction.status = TransactionStatus.Failed;
                await _walletService.Unfreeze((Guid)walletId, transaction.amount);
                _context.SaveChanges();
            }

            _context.SaveChanges();
            dbTransaction.Commit();

            //TODO Gửi notification cho người dùng về giao dịch thất bại       
            var payLoad = await GeneratePayload(transaction);     
            var notificationEvent = await _notificationProcessor.GenerateEvent(EventType.WITHDRAW_FAILED, wallet.UserId, payLoad);
            await _kafkaProducer.ProduceAsync("transaction-events", notificationEvent);
        }
        else
        {             
            dbTransaction.Commit();
            return;
        }
    }

    private async Task<Dictionary<string, Object>> GeneratePayload(Transaction transaction)
    {
        var payload = new Dictionary<string, Object>
        {
            { "amount", transaction.amount.ToString() },
            { "type", transaction.transactionType.ToString() },
            { "status", transaction.status.ToString()},
            { "timestamp", DateTime.UtcNow }
        };

        return payload;
    }
}