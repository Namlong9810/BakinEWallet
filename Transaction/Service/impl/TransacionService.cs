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
        // KHởi tạo transaction 
        var transaction = CreateNewObject(request);

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();


        // Lấy phương thức khởi tạo tương ứng
        var strategy = _factory.GetStrategy(transaction.transactionType);

        var result = await strategy.Process(transaction);

        await _context.SaveChangesAsync();

        return result;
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