public class WebhookTransactionRequest
{
    public string ExternalTransactionId { get; set; } = default!;

    public string InternalTransactionId {get; set;} = default!;

    public TransactionType TransactionType { get; set; }

    public decimal Amount { get; set; }

    public string? FromWalletID { get; set; }
    public string? ToWalletID { get; set; }

    public TransactionStatus Status { get; set; } = default!; // success / failed / pending

    public string? Provider { get; set; } // momo, vnpay,...

    public long Timestamp { get; set; }

    public string? Signature { get; set; }
}