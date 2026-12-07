using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Soap_pasda.Models;
using Soap_pasda.Service;

namespace Soap_pasda.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RetornoController : ControllerBase
{
    private readonly RetornoService _retornoService;

    public RetornoController(RetornoService retornoService)
    {
        _retornoService = retornoService;
    }

    [HttpPost]
    [ProducesResponseType<RetornoResultado>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Consultar([FromBody] RetornoRequest request, CancellationToken cancellationToken)
    {
        var response = await _retornoService.Consultar(request, cancellationToken);
        return Ok(response);
    }
}

