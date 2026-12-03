using Microsoft.AspNetCore.Mvc;
using Soap_pasda.Service;

namespace Soap_pasda.Controllers;

[ApiController]
[Route("[controller]")]
public class FeriadoController : ControllerBase
{
    private readonly FeriadoService _feriadoService;

    public FeriadoController(FeriadoService feriadoService)
    {
        _feriadoService = feriadoService;
    }

    [HttpGet("{ano}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Consult(int ano, CancellationToken cancellationToken)
    {
        var response = await _feriadoService.GetFeriados(
            ano, cancellationToken);
        return Ok(response);
    }
}