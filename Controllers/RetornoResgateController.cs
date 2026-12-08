using Microsoft.AspNetCore.Mvc;
using Soap_pasda.Models;
using Soap_pasda.Service;

namespace Soap_pasda.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RetornoResgateController : ControllerBase
{

    private readonly RetornoResgateService _retornoService;

    public RetornoResgateController(RetornoResgateService retornoService)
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
