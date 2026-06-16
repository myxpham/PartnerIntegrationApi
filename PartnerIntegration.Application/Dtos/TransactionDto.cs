namespace Application.Dtos;

public class TransactionDto
{
    public Guid Id { get; set; }

    public string PartnerId { get; set; } = string.Empty;

    public string Reference { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}
