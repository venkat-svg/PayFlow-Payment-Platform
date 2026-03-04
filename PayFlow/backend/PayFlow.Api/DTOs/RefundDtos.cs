namespace PayFlow.Api.DTOs;

public record RefundRequest(int PaymentId, decimal Amount);
public record RefundResponse(int Id, int PaymentId, decimal Amount, string Status, DateTime CreatedUtc);
