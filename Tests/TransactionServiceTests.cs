using Application.Contracts.Requests;
using Application.Exceptions;
using Application.Interfaces;
using Application.Services;
using FluentAssertions;
using FluentValidation;
using Moq;

namespace Tests;

public class TransactionServiceTests
{
    private readonly Mock<IValidator<PartnerTransactionRequest>>
        _validatorMock = new();

    private readonly Mock<IPartnerVerificationService>
        _verificationMock = new();

    private readonly Mock<IMessagePublisher>
        _publisherMock = new();

    private TransactionService CreateService()
    {
        return new TransactionService(
            _verificationMock.Object,
            _validatorMock.Object,
            _publisherMock.Object);
    }

    [Fact]
    public async Task ProcessAsync_Should_Publish_Message_When_Request_Is_Valid()
    {
        // Arrange
        var request = new PartnerTransactionRequest
        {
            PartnerId = "P-1001",
            TransactionReference = "TXN-001",
            Amount = 100,
            Currency = "USD",
            Timestamp = DateTime.UtcNow
        };

        _verificationMock
            .Setup(x => x.VerifyAsync(request.PartnerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = CreateService();

        // Act
        var result = await service.ProcessAsync(request, CancellationToken.None);

        // Assert
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ProcessAsync_Should_Throw_When_Partner_Not_Verified()
    {
        // Arrange

        var request = new PartnerTransactionRequest
        {
            PartnerId = "P-1001",
            TransactionReference = "TXN-001",
            Amount = 100,
            Currency = "USD",
            Timestamp = DateTime.UtcNow
        };

        _verificationMock
            .Setup(x => x.VerifyAsync(request.PartnerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = CreateService();

        // Act

        Func<Task> action = async () =>
            await service.ProcessAsync(
                request,
                CancellationToken.None);

        // Assert

        await action.Should().ThrowAsync<Exception>();
    }

    [Fact]
    public async Task ProcessAsync_Should_Throw_When_Validation_Fails()
    {
        // Arrange
        var request = new PartnerTransactionRequest();

        var service = CreateService();

        // Act

        Func<Task> action = async () =>
            await service.ProcessAsync(
                request,
                CancellationToken.None);

        // Assert

        await action.Should().ThrowAsync<BadRequestException>("PARTNER_VERIFY_FAILED");
    }
}