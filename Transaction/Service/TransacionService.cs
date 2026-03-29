public class TransactionService
{
    private readonly AppDbContext _context;
    private readonly WalletService _walletService;

    public TransactionService(AppDbContext context, WalletService walletService)
    {
        _context = context;
        _walletService = walletService;
    }

    public async Task Transfer(Guid fromUserId, Guid toUserId, decimal amount, string requestId)
    {
        // 1. Idempotency check
        // var existing = await _context.Transactions
        //     .FirstOrDefaultAsync(x => x.RequestId == requestId);

        // if (existing != null)
        //     return;

        var transaction = new Transaction
        {
            id = Guid.NewGuid(),
            fromUserID = fromUserId,
            toUserId = toUserId,
            amount = amount,
            status = TransactionStatus.Pending,
            transactionType = TransactionType.Transfer
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        try
        {
            // 2. Freeze
            await _walletService.Freeze(fromUserId, amount);

            // 3. Fraud check (mock)
            bool fraudOk = true;

            if (!fraudOk)
            {
                await _walletService.Unfreeze(fromUserId, amount);
                transaction.status = TransactionStatus.Failed;

                await _context.SaveChangesAsync();
                return;
            }

            // 4. Commit sender
            await _walletService.Commit(fromUserId, amount);

            // 5. Deposit receiver
            await _walletService.Deposit(toUserId, amount);

            transaction.status = TransactionStatus.Success;
            await _context.SaveChangesAsync();
        }
        catch
        {
            await _walletService.Unfreeze(fromUserId, amount);

            transaction.status = TransactionStatus.Failed;
            await _context.SaveChangesAsync();

            throw;
        }
    }
}