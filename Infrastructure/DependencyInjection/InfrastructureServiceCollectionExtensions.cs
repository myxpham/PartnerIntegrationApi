using Application.Interfaces;
using Infrastructure.Messaging;
using Infrastructure.PartnerVerification;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

        services.Configure<PartnerVerificationOptions>(configuration.GetSection(PartnerVerificationOptions.SectionName));

        services.AddScoped<IMessagePublisher, RabbitMqPublisher>();

        var options = configuration
                .GetSection(PartnerVerificationOptions.SectionName).Get<PartnerVerificationOptions>();

        services.AddHttpClient<
            IPartnerVerificationService,
            PartnerVerificationService>(client =>
            {
                client.BaseAddress =
                    new Uri(options!.BaseUrl);
            })
        .AddResilienceHandler(
            "partner-verification",
            pipeline =>
            {
                pipeline.AddTimeout(
                    TimeSpan.FromSeconds(3));

                pipeline.AddRetry(
                    new HttpRetryStrategyOptions
                    {
                        MaxRetryAttempts = 3,
                        Delay = TimeSpan.FromMilliseconds(500),
                        BackoffType = DelayBackoffType.Exponential
                    });
            });

        return services;
    }
}