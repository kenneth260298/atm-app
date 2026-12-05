using Atm.Api.Contracts;
using Atm.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Atm.Api.Controllers;

[ApiController]
[Route("api/transfers")]
[Produces("application/json")]
public class TransfersController : ControllerBase
{
    private readonly IAccountService _accountService;

    public TransfersController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    [ProducesResponseType<TransferResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransferResponse>> Transfer(
        TransferRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _accountService.TransferAsync(request, cancellationToken));
    }
}
