public class TransactionRequest
{
    public Guid? FromWalletID {get; set;} = null;
    public Guid? ToWalletID {get; set;} = null;

    public TransactionType transactionType {get; set;}

    public Decimal Amount {get; set;}

}