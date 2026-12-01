using gc.caja.core.Servicios.Implementacion.Cajas;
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
    private sealed record CabeceraManual(string PuntoVenta, string TcoId, string Tipo, string Letra, string Comprobante, DateOnly Fecha);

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
        contexto.Manual = new(punto, tcoId, tipo.tco_desc, tipo.tco_letra, comprobante, dato.Fecha);
        return null;
    }
}
