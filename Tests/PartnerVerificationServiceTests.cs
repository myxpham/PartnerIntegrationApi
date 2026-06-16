using System.Net;
using FluentAssertions;
using Infrastructure.PartnerVerification;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;

namespace Tests;

public class PartnerVerificationServiceTests
{
    [Fact]
    public async Task VerifyAsync_Should_Return_True_When_Response_Is_Ok()
    {
        // Arrange

        var handlerMock = new Mock<HttpMessageHandler>();
        var optionMock = new Mock<IOptions<PartnerVerificationOptions>>();
        var baseUri = "https://localhost";
        optionMock
            .Setup(x => x.Value)
            .Returns(
                new PartnerVerificationOptions
                {
                    BaseUrl = baseUri
                });

        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(
                new HttpResponseMessage(HttpStatusCode.OK));

        var client = new HttpClient(handlerMock.Object)
        {
            BaseAddress = new Uri(baseUri)
        };

        var service = new PartnerVerificationService(client, optionMock.Object);

        // Act

        var result =
            await service.VerifyAsync(
                "P-1001",
                CancellationToken.None);

        // Assert

        result.Should().BeTrue();
    }
}