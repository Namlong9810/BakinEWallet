using System.ComponentModel;
using Microsoft.VisualBasic;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;
    private readonly TransactionStrategyFactory _factory;

    public TransactionService(AppDbContext context, TransactionStrategyFactory factory)
    {
        _context = context;
        _factory = factory;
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

            return result;
        }
        catch (Exception)
        {
            await dbTransaction.RollbackAsync();
            throw new Exception("Transaction failed");
        }
    }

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
}