public class Transaction
{
    public Guid id {get; set;}
    public Guid fromUserID {get; set;}
    public Guid toUserId {get; set;}

    public Decimal amount {get; set;}
    public TransactionStatus status;
    public TransactionType transactionType;

    public DateTime createAt {get; set;} = DateTime.Now;

    public DateOnly updateTime {get; set;}
}