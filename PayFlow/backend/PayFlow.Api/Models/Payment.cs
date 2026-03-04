using System.ComponentModel.DataAnnotations;

namespace PayFlow.Api.Models;

public class Payment
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public AppUser? User { get; set; }

    public decimal Amount { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "USD";

    [MaxLength(30)]
    public string Status { get; set; } = "Pending"; // Pending/Succeeded/Failed/Refunded

    [MaxLength(80)]
    public string IdempotencyKey { get; set; } = "";

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public List<Transaction> Transactions { get; set; } = new();
    public List<Refund> Refunds { get; set; } = new();
}
