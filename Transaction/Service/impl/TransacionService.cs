using System.ComponentModel;
using Microsoft.VisualBasic;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;
    private readonly TransactionStrategyFactory _factory;

    private readonly NotificationProcessor _notificationProcessor;
    private readonly IKafkaProducer _kafkaProducer;

    public TransactionService(AppDbContext context, TransactionStrategyFactory factory, IKafkaProducer kafkaProducer, NotificationProcessor notificationProcessor)
    {
        _context = context;
        _factory = factory;
        _kafkaProducer = kafkaProducer;
        _notificationProcessor = notificationProcessor;
    }

    public async Task<TransactionResponse> InitTransaction(TransactionRequest request)
    {
        using var dbTransaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Tạo transaction (chưa commit DB)
            var transaction = CreateNewObject(request);
            _context.Transactions.Add(transaction);

            var strategy = _factory.GetStrategy(transaction.transactionType);

            var result = await strategy.Process(transaction);

            await _context.SaveChangesAsync();

            await dbTransaction.CommitAsync();


            // Lấy thông tin ví người gửi và người nhận
            var fromWallet = await _context.Wallets.FindAsync(transaction.fromWalletId);
            var toWallet = await _context.Wallets.FindAsync(transaction.toWalletId);

            if(fromWallet == null || toWallet == null)
            {
                throw new Exception("Wallet not found");
            }

            // 2. Gửi message Kafka (sau khi commit DB)
            if(transaction.status == TransactionStatus.Failed)
            {   
                // Người gửi nhận notification thất bại 
                var payLoad = await GeneratePayload(transaction);
                var notificationEvent = await _notificationProcessor.GenerateEvent(EventType.TRANSFER_FAILED, fromWallet.UserId, payLoad);
                await _kafkaProducer.ProduceAsync("transaction-events", notificationEvent);
            }
            else {

                // Người gửi
                var payload = await GeneratePayload(transaction);
                var senderNotification = await _notificationProcessor.GenerateEvent(EventType.TRANSFER_SENDER_SUCCESS, fromWallet.UserId, payload);
                await _kafkaProducer.ProduceAsync("transaction-events", senderNotification);

                // Người nhận
                var receiverNotification = await _notificationProcessor.GenerateEvent(EventType.TRANSFER_RECEIVER_SUCCESS, toWallet.UserId, payload);
                await _kafkaProducer.ProduceAsync("transaction-events", receiverNotification);
            }
            return result;
        }
        catch (Exception ex)
        {
            await dbTransaction.RollbackAsync();
            throw new Exception($"Transaction failed: {ex.Message}", ex);
        }
    }

    // Tạo object Transaction mới từ TransactionRequest
    private Transaction CreateNewObject(TransactionRequest request)
    {
        return new Transaction()
        {
            fromWalletId = request.FromWalletID,
            toWalletId = request.ToWalletID,
            amount = request.Amount,
            status = TransactionStatus.Pending,
            transactionType = request.transactionType
        };
    }

    // Tao payload cho notification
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