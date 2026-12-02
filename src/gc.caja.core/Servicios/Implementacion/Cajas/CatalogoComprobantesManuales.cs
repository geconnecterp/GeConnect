using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Cajas;
using gc.infraestructura.Dtos.Gen;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace gc.caja.core.Servicios.Implementacion.Cajas;

public sealed class CatalogoComprobantesManuales(IOptions<AppSettings> options, ILogger<CatalogoComprobantesManuales> logger)
    : Servicio<Dto>(options, logger)
{
    private string Ruta => $"{_appSettings.RutaBase}/api/caja/manuales/puntos";

    public Task<RespuestaGenerica<PuntoVentaManualDto>> Puntos(string token) =>
        GetListaAsync<PuntoVentaManualDto>(Ruta, token, "No se pudieron consultar los PV manuales.");

    public Task<RespuestaGenerica<TipoManualDto>> Tipos(string punto, string token) =>
        GetListaAsync<TipoManualDto>($"{Ruta}/{Uri.EscapeDataString(punto)}/tipos", token, "No se pudieron consultar los tipos del PV manual.");
}
