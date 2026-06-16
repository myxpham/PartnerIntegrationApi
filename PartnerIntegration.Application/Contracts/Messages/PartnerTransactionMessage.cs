namespace Application.Contracts.Messages;

public sealed class PartnerTransactionMessage
{
    public Guid TransactionId { get; init; }
    public string PartnerId { get; init; } = string.Empty;

    public string TransactionReference { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public DateTime Timestamp { get; init; }

    public DateTime ProcessedAtUtc { get; init; }
}