using Application.Contracts.Requests;
using Application.Dtos;

namespace Application.Interfaces;

public interface ITransactionService
{
    Task<TransactionDto> ProcessAsync(PartnerTransactionRequest request, CancellationToken cancellationToken);
}