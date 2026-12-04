using gc.infraestructura.Dtos.Cajas.Request;
using gc.infraestructura.Dtos.Gen;
using System.Security.Claims;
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

    [HttpPost("confirmar"), Consumes(typeof(ConfirmarManualDto), "application/json")]
    public async Task<IActionResult> Confirmar()
    {
        var sucursal = Sucursal;
        var usuario = (User.FindFirst("user")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value)?.Trim();
        if (string.IsNullOrEmpty(sucursal) || string.IsNullOrEmpty(usuario) || sucursal.Length > 10 || usuario.Length > 10)
            return Forbid();

        // El resto de la API usa Newtonsoft. Aquí se conserva el texto de los dos arrays del cálculo.
        ConfirmarManualDto? solicitud;
        try { solicitud = await Request.ReadFromJsonAsync<ConfirmarManualDto>(); }
        catch (System.Text.Json.JsonException) { return BadRequest(new { codigo = "MANUAL_INVALIDO", mensaje = "Solicitud manual inválida." }); }
        if (solicitud == null || !TryValidateModel(solicitud)) return BadRequest(new { codigo = "MANUAL_INVALIDO", mensaje = "Revise los datos del comprobante manual y sus longitudes." });
        return Ok(new ApiResponse<RespuestaDto>(catalogo.Confirmar(solicitud, sucursal, usuario)));
    }
}
