public abstract class TransactionResponse
{
    public required String TransactionId {get; set;}

    public required TransactionStatus Status{get; set;}

}