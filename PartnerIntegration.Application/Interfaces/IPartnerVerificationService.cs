namespace Application.Interfaces;

public interface IPartnerVerificationService
{
    Task<bool> VerifyAsync(string partnerId, CancellationToken cancellationToken);
}