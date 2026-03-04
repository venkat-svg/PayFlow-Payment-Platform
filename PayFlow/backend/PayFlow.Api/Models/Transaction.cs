using System.ComponentModel.DataAnnotations;

namespace PayFlow.Api.Models;

public class Transaction
{
    public int Id { get; set; }

    public int PaymentId { get; set; }
    public Payment? Payment { get; set; }

    [MaxLength(30)]
    public string Type { get; set; } = "Charge"; // Charge/Refund

    [MaxLength(30)]
    public string Status { get; set; } = "Succeeded";

    [MaxLength(200)]
    public string? Notes { get; set; }

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
