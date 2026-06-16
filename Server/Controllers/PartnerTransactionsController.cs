using Application.Contracts.Requests;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Server.Controllers;

[ApiController]
[Route("api/v1/partner/transactions")]
public class PartnerTransactionsController(
    ITransactionService service) : ControllerBase
{
    private readonly ITransactionService _service = service;

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(
        PartnerTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.ProcessAsync(request, cancellationToken);

        return Ok(result);
    }
}
