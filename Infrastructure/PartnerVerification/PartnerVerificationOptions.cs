namespace Infrastructure.PartnerVerification;

public sealed class PartnerVerificationOptions
{
    public const string SectionName = "PartnerVerification";

    public string BaseUrl { get; set; } = string.Empty;
}
