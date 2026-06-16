using Application.Contracts.Requests;
using FluentAssertions;

namespace Tests;

public class PartnerTransactionValidatorTests
{
    private readonly Application.Validators.PartnerTransactionValidator _validator = new();

    [Fact]
    public async Task Should_Pass_When_Request_Is_Valid()
    {
        var request = new PartnerTransactionRequest
        {
            PartnerId = "P-1001",
            TransactionReference = "TXN-001",
            Amount = 100,
            Currency = "USD",
            Timestamp = DateTime.UtcNow
        };

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_When_Amount_Is_Zero()
    {
        var request = new PartnerTransactionRequest
        {
            PartnerId = "P-1001",
            TransactionReference = "TXN-001",
            Amount = 0,
            Currency = "USD",
            Timestamp = DateTime.UtcNow
        };

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Should_Fail_When_Currency_Invalid()
    {
        var request = new PartnerTransactionRequest
        {
            PartnerId = "P-1001",
            TransactionReference = "TXN-001",
            Amount = 100,
            Currency = "ABC",
            Timestamp = DateTime.UtcNow
        };

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeFalse();
    }
}