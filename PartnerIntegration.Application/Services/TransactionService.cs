using Application.Contracts.Messages;
using Application.Contracts.Requests;
using Application.Dtos;
using Application.Exceptions;
using Application.Interfaces;
using FluentValidation;

namespace Application.Services;

public sealed class TransactionService(
    IPartnerVerificationService verificationService,
    IValidator<PartnerTransactionRequest> validator,
    IMessagePublisher messagePublisher) : ITransactionService
{
    private readonly IPartnerVerificationService _verificationService = verificationService;

    private readonly IMessagePublisher _messagePublisher = messagePublisher;
    private readonly IValidator<PartnerTransactionRequest> _validator = validator;

    public async Task<TransactionDto> ProcessAsync(
        PartnerTransactionRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var verified = await _verificationService.VerifyAsync(request.PartnerId, cancellationToken);

        if (!verified)
        {
            throw new BadRequestException("PARTNER_VERIFY_FAILED");
        }

        var dto = new TransactionDto()
        {
            // Fake Id after create entity
            Id = Guid.NewGuid(),
            PartnerId = request.PartnerId,
            Reference = request.TransactionReference,
            Amount = request.Amount,
            Currency = request.Currency,
            Timestamp = request.Timestamp,
        };

        try
        {
            // should be use background job
            await _messagePublisher.PublishAsync(dto, cancellationToken);
        }
        catch
        {
            // bypass & logging
        }

        return dto;
    }

    public async Task SendMessageAsync(TransactionDto transaction, CancellationToken cancellationToken)
    {
        var message = new PartnerTransactionMessage
        {
            PartnerId = transaction.PartnerId,
            TransactionReference = transaction.Reference,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            Timestamp = transaction.Timestamp,
            ProcessedAtUtc = DateTime.UtcNow
        };

        await _messagePublisher.PublishAsync(message, cancellationToken);
    }
}