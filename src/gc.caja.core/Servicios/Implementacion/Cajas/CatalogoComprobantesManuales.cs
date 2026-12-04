using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using gc.infraestructura.Dtos.Cajas.Request;
using Newtonsoft.Json.Linq;
using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Cajas;
using gc.infraestructura.Dtos.Gen;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace gc.caja.core.Servicios.Implementacion.Cajas;

public sealed class CatalogoComprobantesManuales(IOptions<AppSettings> options, ILogger<CatalogoComprobantesManuales> logger, HttpClient cliente)
    : Servicio<Dto>(options, logger)
{
    private string Ruta => $"{_appSettings.RutaBase}/api/caja/manuales/puntos";

    public Task<RespuestaGenerica<PuntoVentaManualDto>> Puntos(string token) =>
        GetListaAsync<PuntoVentaManualDto>(Ruta, token, "No se pudieron consultar los PV manuales.");

    public Task<RespuestaGenerica<TipoManualDto>> Tipos(string punto, string token) =>
        GetListaAsync<TipoManualDto>($"{Ruta}/{Uri.EscapeDataString(punto)}/tipos", token, "No se pudieron consultar los tipos del PV manual.");

    public async Task<RespuestaDto> Confirmar(ConfirmarManualDto solicitud, string token)
    {
        using var peticion = new HttpRequestMessage(HttpMethod.Post, $"{_appSettings.RutaBase.TrimEnd('/')}/api/caja/manuales/confirmar");
        peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        peticion.Content = new StringContent(JsonSerializer.Serialize(solicitud), Encoding.UTF8, "application/json");
        using var respuesta = await cliente.SendAsync(peticion);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        if (respuesta.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            var rechazo = JObject.Parse(cuerpo);
            if ((string?)rechazo["codigo"] == "MANUAL_INVALIDO")
                return new() { resultado = -1, resultado_msj = (string?)rechazo["mensaje"] ?? "Revise los datos del comprobante." };
        }
        respuesta.EnsureSuccessStatusCode();
        var datos = JObject.Parse(cuerpo)["data"];
        if (datos?["resultado"]?.Type != JTokenType.Integer)
            throw new InvalidDataException("La API no informó el resultado de la registración manual.");
        return datos.ToObject<RespuestaDto>()!;
    }
}
