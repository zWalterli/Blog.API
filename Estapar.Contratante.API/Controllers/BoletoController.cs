using Estapar.Contratante.Domain.DTOs;
using Estapar.Contratante.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estapar.Contratante.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BoletoController(IBoletoService _boletoService) : ControllerBase
{
    [HttpGet("{chave}")]
    public async Task<IActionResult> CreateAsync([FromRoute] string chave, CancellationToken cancellationToken)
    {
        var request = new BoletoRequest(chave);
        var response = await _boletoService.ObterAsync(request, cancellationToken);
        return File(response.FileContents, response.ContentType);
    }
}