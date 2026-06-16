using Application.Contracts.Requests;
using FluentValidation;

namespace Application.Validators;

public sealed class PartnerTransactionValidator : AbstractValidator<PartnerTransactionRequest>
{
    private static readonly string[] SupportedCurrencies =
    [
        "USD",
        "EUR",
        "GBP",
        "VND"
    ];

    public PartnerTransactionValidator()
    {
        RuleFor(x => x.PartnerId)
            .NotEmpty();

        RuleFor(x => x.TransactionReference)
            .NotEmpty();

        RuleFor(x => x.Amount)
            .GreaterThan(0);

        RuleFor(x => x.Currency)
            .Must(x => SupportedCurrencies.Contains(x));

        RuleFor(x => x.Timestamp)
            .NotEmpty();
    }
}