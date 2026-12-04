using Microsoft.AspNetCore.Mvc;
using Soap_pasda.Models;
using Soap_pasda.Service;

namespace Soap_pasda.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RetiradaCondicionalController : ControllerBase
{
    private readonly RetiradaCondicionalService _retiradaCondicionalService;

    public RetiradaCondicionalController(RetiradaCondicionalService retiradaCondicionalService)
    {
        _retiradaCondicionalService = retiradaCondicionalService;
    }

    [HttpPost]
    [ProducesResponseType<RetiradaCondicionalResultado>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Enviar([FromBody] RetiradaCondicionalRequest request, CancellationToken cancellationToken)
    {
        var response = await _retiradaCondicionalService.Enviar(request, cancellationToken);
        return Ok(response);
    }
}

