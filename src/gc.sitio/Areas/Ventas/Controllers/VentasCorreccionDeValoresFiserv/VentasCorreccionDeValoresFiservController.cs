using gc.api.core.Entidades;
using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Core.Exceptions;
using gc.infraestructura.Dtos.Administracion;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Dtos.Ventas;
using gc.infraestructura.Dtos.Ventas.Request;
using gc.infraestructura.EntidadesComunes.Options;
using gc.infraestructura.Helpers;
using gc.sitio.Areas.Ventas.Models.VentasCajasCorreccionValores;
using gc.sitio.core.Servicios.Contratos;
using gc.sitio.core.Servicios.Contratos.Cajas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.Json.Serialization;
using static gc.sitio.Areas.Financieros.Controllers.CargarExtractoBancarioController;

namespace gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresFiserv
{
	[Area("Ventas")]
	public class VentasCorreccionDeValoresFiservController : VentasCorreccionDeValoresFiservControladorBase
	{
		private readonly AppSettings _setting;
		private readonly ICajaServicio _iCajaSrv;
		private readonly IAdministracionServicio _administracionServicio;
		private readonly IApiVentasServicio _apiVentasServicio;
		private readonly ICuentaServicio _cuentaServicio;
		public VentasCorreccionDeValoresFiservController(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger<VentasCorreccionDeValoresFiservController> logger,
														 ICajaServicio cajaServicio, IAdministracionServicio administracionServicio, ICuentaServicio cuentaServicio,
														 IApiVentasServicio apiVentasServicio) : base(options, contexto, logger)
		{
			_setting = options.Value;
			_iCajaSrv = cajaServicio;
			_administracionServicio = administracionServicio;
			_cuentaServicio = cuentaServicio;
			_apiVentasServicio = apiVentasServicio;
		}

		public IActionResult Index()
		{
			var model = new FiltroCorreccionValoresFiservModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var titulo = "CORRECCIÓN DE VALORES - FISERV";
				ViewData["Titulo"] = titulo;

				CargarDatosIniciales(model);

				return View(model);
			}
			catch (Exception ex)
			{
				RespuestaGenerica<EntidadBase> response = new()
				{
					Ok = false,
					EsError = true,
					EsWarn = false,
					Mensaje = ex.Message
				};
				return PartialView("_gridMensaje", response);
			}
		}

		[HttpPost]
		public async Task<IActionResult> ObtenerDiasPorSucursal(string suc_id)
		{
			var model = new DiasPorSucursalModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var resultado = await _apiVentasServicio.ObtenerVtasPVCtlProcesosLista(suc_id, TokenCookie);
				if (resultado == null)
					throw new NegocioException("Error al obtener días por sucursal");

				if (!resultado.Ok)
					throw new NegocioException(resultado.Mensaje ?? "Error al obtener días por sucursal");

				if (resultado.ListaEntidad == null || resultado.ListaEntidad.Count == 0)
					model.ListaDias = HelperMvc<ComboGenDto>.ListaGenerica([]);
				else
					model.ListaDias = HelperMvc<ComboGenDto>.ListaGenerica(resultado.ListaEntidad.Select(x => new ComboGenDto { Id = x.caja_nro_proceso, Descripcion = $"{x.caja_habilitacion.ToString("dd/MM/yy")} ({x.caja_nro_proceso})" }));
				VtasPVCtlProcesoLista = resultado.ListaEntidad ?? [];
				return PartialView("_dias_por_suc", model);
			}
			catch (Exception ex)
			{
				RespuestaGenerica<EntidadBase> response = new()
				{
					Ok = false,
					EsError = true,
					EsWarn = false,
					Mensaje = ex.Message
				};
				return PartialView("_gridMensaje", response);
			}
		}

		[HttpPost]
		public IActionResult InicializarVista(string admDesc, string admId, string nroProceso)
		{
			var model = new PantallaPrincipalFiservModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });
				if (string.IsNullOrEmpty(nroProceso))
					throw new NegocioException("Faltan datos obligatorios: dia");

				model.Sucursal = admDesc;
				model.Fecha = VtasPVCtlProcesoLista.FirstOrDefault(x => x.caja_nro_proceso == nroProceso)?.caja_habilitacion.ToString("dd/MM/yyyy") ?? string.Empty;
				model.NroProceso = nroProceso;
				return PartialView("_pantallaPrincipal", model);
			}
			catch (Exception ex)
			{
				RespuestaGenerica<EntidadBase> response = new()
				{
					Ok = false,
					EsError = true,
					EsWarn = false,
					Mensaje = ex.Message
				};
				return PartialView("_gridMensaje", response);
			}
		}

		[HttpPost]
		public IActionResult AbrirModalImportar()
		{
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				return PartialView("_modal_importar_trans_fiserv");
			}
			catch (Exception ex)
			{
				RespuestaGenerica<EntidadBase> response = new()
				{
					Ok = false,
					EsError = true,
					EsWarn = false,
					Mensaje = ex.Message
				};
				return PartialView("_gridMensaje", response);
			}
		}

		[HttpPost]
		public JsonResult ImportarArchivo(string json, string fecha)
		{
			try
			{
				if (!VerificarAutenticacion(out IActionResult redirectResult))
					return Json(new { error = true, ok = false, mensaje = "No autorizado" });

				var transacciones = JsonConvert.DeserializeObject<List<TransaccionFiservModel>>(json);
				if (transacciones == null || transacciones.Count<=0)
					return Json(new { error = true, ok = false, mensaje = "No existen registros en el archivo importado" });
				if (!DateTime.TryParseExact(fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaSalida))
					return Json(new { error = true, ok = false, mensaje = "Se ha producido un error al intentar obtener la fecha." });

				JsonTransaccionesSource = transacciones;

				var importFiservFile = _apiVentasServicio.ImportarFiservFile(new ImportFiservFileResultRequest() { json_t = json, fecha = fechaSalida }, TokenCookie);
				if (importFiservFile == null || importFiservFile.Count <= 0)
					return Json(new { Ok = false, error = true, msg = "Se ha producido un error al intentar procesar el archivo." });

				JsonTransaccionesCierres = importFiservFile.First().json_cierres;
				JsonTransaccionesCupones = importFiservFile.First().json_cupones;
				JsonTransaccionesFile = importFiservFile.First().json_file;
				return Json(new { Ok = true, error = false });
			}
			catch (Exception ex)
			{
				return Json(new { error = true, warn = false, msg = $"Se ha producido un error al intentar obtener los datos." });
			}
		}

		#region Metodos Privados
		private void CargarDatosIniciales(FiltroCorreccionValoresFiservModel model)
		{
			var sucursales = _administracionServicio.ObtenerAdministraciones("S", TokenCookie);
			if (sucursales != null && sucursales.Count > 0)
				model.ListaSucursales = ObtenerLista(sucursales);
			else
				model.ListaSucursales = HelperMvc<ComboGenDto>.ListaGenerica([]);
			model.ListaDias = HelperMvc<ComboGenDto>.ListaGenerica([]);
			if (ClientesLista.Count == 0)
			{
				var lista = _cuentaServicio.ObtenerListaCuentaComercial("%", 'C', TokenCookie).Result;
				ClientesLista = lista;
			}
		}

		private SelectList ObtenerLista(List<AdministracionDto> adms)
		{
			var lista = adms.Select(x => new ComboGenDto { Id = x.Adm_id, Descripcion = x.Adm_nombre });
			return HelperMvc<ComboGenDto>.ListaGenerica(lista);
		}
		#endregion

		#region clases locales
		public class TransaccionFiservModel
		{
			[JsonProperty("n_tran")]
			public string N_Tran { get; set; } = string.Empty;

			[JsonProperty("fecha")]
			public string Fecha { get; set; } = string.Empty;

			[JsonProperty("n_term")]
			public string N_Term { get; set; } = string.Empty;

			[JsonProperty("operacion")]
			public string Operacion { get; set; } = string.Empty;

			[JsonProperty("estado")]
			public string Estado { get; set; } = string.Empty;

			[JsonProperty("adquiriente")]
			public string Adquiriente { get; set; } = string.Empty;

			[JsonProperty("billetera")]
			public string Billetera { get; set; } = string.Empty;

			[JsonProperty("producto")]
			public string Producto { get; set; } = string.Empty;

			[JsonProperty("respuesta")]
			public string Respuesta { get; set; } = string.Empty;

			[JsonProperty("autorizacion")]
			public string Autorizacion { get; set; } = string.Empty;

			[JsonProperty("moneda")]
			public string Moneda { get; set; } = string.Empty;

			[JsonProperty("importe")]
			public decimal? Importe { get; set; }

			[JsonProperty("importe_con_dto")]
			public decimal? Importe_Con_Dto { get; set; }

			[JsonProperty("comercio")]
			public string Comercio { get; set; } = string.Empty;

			[JsonProperty("n_term_sello")]
			public string N_Term_Sello { get; set; } = string.Empty;

			[JsonProperty("propina")]
			public decimal? Propina { get; set; }

			[JsonProperty("cashback")]
			public decimal? Cashback { get; set; }

			[JsonProperty("impuesto_dev")]
			public decimal? Impuesto_Dev { get; set; }

			[JsonProperty("mes_dife")]
			public string Mes_Dife { get; set; } = string.Empty;

			[JsonProperty("cuota")]
			public int? Cuota { get; set; }

			[JsonProperty("factura")]
			public string Factura { get; set; } = string.Empty;

			[JsonProperty("branch")]
			public string Branch { get; set; } = string.Empty;

			[JsonProperty("impuesto_cod")]
			public string Impuesto_Cod { get; set; } = string.Empty;

			[JsonProperty("cupon")]
			public string Cupon { get; set; } = string.Empty;

			[JsonProperty("lote")]
			public string Lote { get; set; } = string.Empty;

			[JsonProperty("adi")]
			public string Adi { get; set; } = string.Empty;

			[JsonProperty("tarjeta_n")]
			public string Tarjeta_N { get; set; } = string.Empty;

			[JsonProperty("tarjeta_v")]
			public string Tarjeta_V { get; set; } = string.Empty;

			[JsonProperty("tarjeta_mod")]
			public string Tarjeta_Mod { get; set; } = string.Empty;
		}
		#endregion
	}
}
