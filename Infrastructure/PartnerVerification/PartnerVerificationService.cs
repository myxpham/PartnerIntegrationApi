using Application.Interfaces;
using Microsoft.Extensions.Options;

namespace Infrastructure.PartnerVerification;

public sealed class PartnerVerificationService(
    HttpClient httpClient,
    IOptions<PartnerVerificationOptions> options) : IPartnerVerificationService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly PartnerVerificationOptions _setting = options.Value;

    public async Task<bool> VerifyAsync(
        string partnerId,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync($"{_setting.BaseUrl}/mock/partner/{partnerId}", cancellationToken);

        response.EnsureSuccessStatusCode();

        return true;
    }
}