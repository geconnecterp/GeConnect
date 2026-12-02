using gc.api.core.Servicios.LineaCaja;
using gc.infraestructura.Core.Responses;
using gc.infraestructura.Dtos.Cajas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gc.api.Controllers.Caja;

[Authorize, ApiController, Route("api/caja/manuales")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ApiComprobantesManualesController(PuntosVentaManualesServicio catalogo) : ControllerBase
{
    private string? Sucursal => User.FindFirst("AdmId")?.Value.Split('#')[0].Trim();

    [HttpGet("puntos")]
    public IActionResult Puntos() => string.IsNullOrEmpty(Sucursal)
        ? Forbid() : Ok(new ApiResponse<List<PuntoVentaManualDto>>(catalogo.Puntos(Sucursal)));

    [HttpGet("puntos/{punto}/tipos")]
    public IActionResult Tipos(string punto)
    {
        if (string.IsNullOrEmpty(Sucursal)) return Forbid();
        try { return Ok(new ApiResponse<List<TipoManualDto>>(catalogo.Tipos(Sucursal, punto))); }
        catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }
}
