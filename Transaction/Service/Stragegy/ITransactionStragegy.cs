public interface ITransactionStrategy
{
    Task<TransactionResponse> Process(Transaction transaction);
}