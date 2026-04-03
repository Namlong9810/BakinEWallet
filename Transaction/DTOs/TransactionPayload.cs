public class TransactionPayload
{
    public required string Amount { get; set;}

    public required string InternalWalletId { get; set;}
    public required string Status {get; set;}
    public DateTime Timestamp { get; set; }
}