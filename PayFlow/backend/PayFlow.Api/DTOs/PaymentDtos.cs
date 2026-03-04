namespace PayFlow.Api.DTOs;

public record PaymentCreateRequest(decimal Amount, string Currency, string IdempotencyKey);

public record PaymentResponse(
    int Id,
    decimal Amount,
    string Currency,
    string Status,
    string IdempotencyKey,
    DateTime CreatedUtc
);
