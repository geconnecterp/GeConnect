using gc.caja.core.Servicios.Implementacion.Cajas;
using gc.infraestructura.Dtos.Cajas.Request;
using gc.infraestructura.Dtos.Gen;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gc.caja.Areas.Facturacion.Controllers;

public partial class NotaDebitoCreditoController
{
    private const string SessionManual = "COMPROBANTE_MANUAL";
    public sealed record IdentificacionManual(string PuntoVenta, string TcoId, string Numero, DateOnly Fecha, string CuentaId);
    private sealed record CabeceraManual(string PuntoVenta, string TcoId, string Tipo, string Letra, string Comprobante, DateOnly Fecha, string CajaOperativa, string Proceso, int Cierre);

    [Authorize, HttpGet]
    public IActionResult Manuales() => AbrirVista(true);

    [Authorize, HttpGet]
    public async Task<IActionResult> PuntosManuales([FromServices] CatalogoComprobantesManuales catalogo)
    {
        if (!VerificarAutenticacion(out _) || CajaActual?.Caja == null) return Unauthorized();
        var res = await catalogo.Puntos(TokenCookie);
        return Json(new { ok = res.Ok, mensaje = res.Mensaje, puntos = res.ListaEntidad?.Where(p => p.caja_id != CajaActual.CajaId) });
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> TiposManuales(string punto, [FromServices] CatalogoComprobantesManuales catalogo)
    {
        if (!VerificarAutenticacion(out _) || CajaActual?.Caja == null) return Unauthorized();
        if (string.IsNullOrEmpty(punto) || punto == CajaActual.CajaId)
            return Json(new { ok = false, mensaje = "Seleccione un PV manual." });
        var res = await catalogo.Tipos(punto, TokenCookie);
        return Json(new { ok = res.Ok, mensaje = res.Mensaje, tipos = res.ListaEntidad });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public JsonResult RegistrarCuentaManual(string cuentaId) => RegistrarCuenta(true, cuentaId);

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult CancelarManual()
    {
        LimpiarContexto(true);
        return Json(new { ok = true });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public Task<JsonResult> CalcularManual([FromBody] NotaDebitoCreditoCalcularRequest request,
        [FromServices] CatalogoComprobantesManuales catalogo) => Calcular(request, catalogo);

    private static decimal TotalManualCalculado(string jsonProductos, string jsonSubtotal)
    {
        using var lector = new JsonTextReader(new StringReader(jsonSubtotal)) { FloatParseHandling = FloatParseHandling.Decimal };
        var filas = JArray.Load(lector);
        if (JArray.Parse(jsonProductos).Count == 0 || filas.Count == 0 ||
            filas.Any(f => f.Type != JTokenType.Object || f["importe"]?.Type is not (JTokenType.Integer or JTokenType.Float)))
            throw new JsonException("El cálculo manual no contiene detalle o importes válidos.");
        return filas.Sum(f => (decimal)f["importe"]!);
    }

    private async Task<string?> ValidarManual(NotaDebitoCreditoCalcularRequest request,
        NotaDebitoCreditoContextoSesion contexto, CatalogoComprobantesManuales catalogo)
    {
        var dato = request.Manual;
        if (!ModelState.IsValid || dato == null) return "Complete la identificación del comprobante.";
        var caja = CajaActual;
        if (caja?.Caja == null) return "La sesión perdió la identificación de la caja.";
        var (valida, mensaje) = _cajaInitServicio.ValidarDatosIniciales(caja);
        if (!valida) return mensaje;
        if (dato.CuentaId != contexto.Cuenta.cta_id?.Trim()) return "La cuenta cambió. Vuelva a seleccionarla.";
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        if (dato.Fecha > hoy || dato.Fecha < hoy.AddDays(-21))
            return "La fecha debe estar entre hoy y los 21 días anteriores, inclusive.";
        var punto = dato.PuntoVenta?.Trim() ?? "";
        var tcoId = dato.TcoId?.Trim();
        var numero = dato.Numero?.Trim() ?? "";
        if (!Regex.IsMatch(punto, @"\A[0-9]{4}\z") || string.IsNullOrEmpty(tcoId))
            return "Seleccione el PV manual y el tipo de comprobante.";
        if (!Regex.IsMatch(numero, @"\A[0-9]{1,8}\z") || numero.All(c => c == '0'))
            return "Ingrese el número del comprobante emitido, de uno a ocho dígitos.";
        var comprobante = $"{punto}-{numero.PadLeft(8, '0')}";
        if (punto == caja.CajaId) return "Seleccione el PV del talonario manual.";
        if (request.Conceptos.Any(c => c.PercepcionIb != 0 || c.PercepcionIva != 0))
            return "Las percepciones se calculan según la cuenta.";
        var disponibles = await catalogo.Tipos(punto, TokenCookie);
        if (!disponibles.Ok) return disponibles.Mensaje ?? "No se pudo validar el catálogo de tipos.";
        var tipo = disponibles.ListaEntidad?.SingleOrDefault(t => t.tco_id == tcoId && t.caja_id == punto);
        if (tipo == null) return "El tipo de comprobante no está habilitado para ese PV.";
        var alicuotas = await _productoFactServicio.ObtenerIvaAlicuotas(TokenCookie);
        if (!alicuotas.Ok || alicuotas.ListaEntidad == null)
            return "No se pudieron validar las alícuotas de IVA.";
        var permitidas = alicuotas.ListaEntidad.Select(a => a.IVA_Alicuota).ToHashSet();
        if (request.Conceptos.Any(c => !permitidas.Contains(c.AlicuotaIva)))
            return "Hay conceptos con una alícuota de IVA que no pertenece al catálogo.";
        if (!int.TryParse(caja.Caja.caja_nro_cierre, out var cierre) || string.IsNullOrWhiteSpace(caja.Caja.caja_nro_proceso))
            return "No se pudo identificar el proceso y el cierre de la caja.";
        contexto.Manual = new(punto, tcoId, tipo.tco_desc, tipo.tco_letra, comprobante, dato.Fecha,
            caja.CajaId, caja.Caja.caja_nro_proceso.Trim(), cierre);
        return null;
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarManual(Guid revision, [FromServices] CatalogoComprobantesManuales servicio)
    {
        if (!VerificarAutenticacion(out _) || string.IsNullOrWhiteSpace(TokenCookie)) return Unauthorized();
        var contexto = ObtenerContexto(true);
        if (revision == Guid.Empty || contexto?.RevisionManual != revision || contexto.Manual is not { } manual ||
            contexto.CoTipo != "MA" || contexto.FechaUltimoCalculoUtc == null || contexto.Total <= 0)
            return Json(new { ok = false, mensaje = "El resumen manual ya no está vigente. Vuelva a calcularlo." });

        var caja = CajaActual;
        if (caja?.Caja == null || caja.CajaId != manual.CajaOperativa ||
            caja.Caja.caja_nro_proceso?.Trim() != manual.Proceso ||
            !int.TryParse(caja.Caja.caja_nro_cierre, out var cierre) || cierre != manual.Cierre)
            return Json(new { ok = false, mensaje = "Cambió el puesto o el cierre de Caja. Vuelva a iniciar la carga manual." });

        var cuenta = contexto.Cuenta;
        var solicitud = new ConfirmarManualDto {
            caja_id = manual.CajaOperativa, caja_nro_proceso = manual.Proceso, caja_nro_cierre = cierre,
            pv_manual = manual.PuntoVenta, numero_manual = manual.Comprobante[(manual.PuntoVenta.Length + 1)..],
            tco_id = manual.TcoId, tco_letra = manual.Letra, fecha_emision = manual.Fecha,
            cta_id = cuenta.cta_id.Trim(), afip_id = cuenta.afip_id?.Trim() ?? "", tdoc_id = cuenta.tdoc_id?.Trim() ?? "",
            cta_documento = cuenta.cta_documento?.Trim() ?? "", cta_denominacion = cuenta.cta_denominacion?.Trim() ?? "",
            cta_domicilio = cuenta.cta_domicilio?.Trim() ?? "", json_p = contexto.JsonProductosCalculado, json_subtotal = contexto.JsonSubtotal
        };
        RespuestaDto respuesta;
        try { respuesta = await servicio.Confirmar(solicitud, TokenCookie); }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "[MANUALES] Resultado sin verificar. Tipo={Tipo} Comprobante={Comprobante}", manual.TcoId, manual.Comprobante);
            contexto.RevisionManual = null;
            GuardarContexto(contexto, true);
            return Json(new { ok = false, resultado_incierto = true, mensaje = $"No se pudo verificar la registración de {manual.Comprobante}. Consulte el comprobante antes de intentar otra carga." });
        }
        if (respuesta.resultado != 0)
            return Json(new { ok = false, mensaje = respuesta.resultado_msj });
        LimpiarContexto(true);
        RegistrarOperacionConfirmada();
        if (!TryParsearComprobanteJson(respuesta.resultado_id, out var registrado) || registrado == null ||
            registrado.cm_compte != manual.Comprobante || registrado.tco_id != manual.TcoId || registrado.tco_letra != manual.Letra || registrado.cm_repetido != "0")
            return Json(new { ok = false, operacion_confirmada = true, mensaje = "El SP confirmó la registración, pero no se pudo verificar su identificación. No vuelva a cargar el comprobante." });

        return Json(new { ok = true, operacion_confirmada = true, mensaje = "Comprobante manual registrado en cuenta corriente.",
            debe_imprimir = false, data = new[] { registrado } });
    }
}
