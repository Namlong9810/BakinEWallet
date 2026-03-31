public class Wallet
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public decimal Balance { get; set; }
    public decimal FrozenBalance { get; set; }

    public decimal AvailableBalance => Balance - FrozenBalance;

    public string Currency { get; set; } = "VND"; //Default


    //TODO: Xử lý sau
    // public byte[] RowVersion { get; set; }  // chống race condition

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}