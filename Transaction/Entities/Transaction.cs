public class Transaction
{
    public Guid id {get; set;}
    public Guid? fromWalletId {get; set;} = null;
    public Guid? toWalletId {get; set;} = null;

    public Decimal amount {get; set;}
    public TransactionStatus status {get; set;}
    public TransactionType transactionType{get; set;}

    public DateTime createAt {get; set;} = DateTime.Now;

    public DateOnly updateTime {get; set;}
}