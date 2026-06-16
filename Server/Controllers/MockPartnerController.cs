using Microsoft.AspNetCore.Mvc;

namespace Server.Controllers;

[ApiController]
[Route("mock/partner")]
public sealed class MockPartnerController : ControllerBase
{
    [HttpGet("{partnerId}")]
    public async Task<IActionResult> Verify(string partnerId, CancellationToken cancellationToken)
    {
        await Task.Delay(200, cancellationToken);

        var random = Random.Shared.Next(1, 101);

        if (random <= 30)
        {
            throw new TimeoutException("Partner verification timeout.");
        }

        return Ok(new
        {
            partnerId,
            isValid = true
        });
    }
}