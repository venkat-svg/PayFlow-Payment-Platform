using System.ComponentModel.DataAnnotations;

namespace PayFlow.Api.Models;

public class Refund
{
    public int Id { get; set; }

    public int PaymentId { get; set; }
    public Payment? Payment { get; set; }

    public decimal Amount { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Requested"; // Requested/Completed/Rejected

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
