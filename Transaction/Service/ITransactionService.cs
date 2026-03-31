public interface ITransactionService
{
    public Task<TransactionResponse> InitTransaction(TransactionRequest transactionRequest);
}