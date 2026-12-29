using gc.api.core.Entidades;
using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Almacen.Request;
using gc.infraestructura.Dtos.Financieros;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Helpers;
using gc.sitio.Areas.Compras.Models.LiqValPuestosAlCobro;
using gc.sitio.Areas.Financieros.Models;
using gc.sitio.core.Servicios.Contratos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;

namespace gc.sitio.Areas.Financieros.Controllers.LiqValPuestosAlCobro
{
	[Area("Financieros")]
	public class LiqValPuestosAlCobroController : LiqValPuestosAlCobroControladorBase
	{

		private readonly AppSettings _setting;
		private readonly ITipoCuentaFinServicio _tipoCuentaFinServicio;
		private readonly IFinancieroServicio _financieroServicio;
		private readonly ITipoComprobanteServicio _tipoComprobanteServicio;
		private readonly ITipoOrdenDePagoServicio _tipoOrdenDePagoServicio;
		private readonly ICondicionAfipServicio _condicionAfipServicio;
		private readonly IProducto2Servicio _producto2Servicio;
		private readonly ITipoTributoServicio _tipoTributoServicio;
		private const string param_tipo_medio_pago = "TEPR";

		public LiqValPuestosAlCobroController(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger<LiqValPuestosAlCobroController> logger,
											  ITipoCuentaFinServicio tipoCuentaFinServicio, IFinancieroServicio financieroServicio, ITipoComprobanteServicio tipoComprobanteServicio, 
											  ITipoOrdenDePagoServicio tipoOrdenDePagoServicio, ICondicionAfipServicio condicionAfipServicio, 
											  IProducto2Servicio producto2Servicio, ITipoTributoServicio tipoTributoServicio) : base(options, contexto, logger)
		{
			_setting = options.Value;
			_tipoCuentaFinServicio = tipoCuentaFinServicio;
			_financieroServicio = financieroServicio;
			_tipoComprobanteServicio = tipoComprobanteServicio;
			_tipoOrdenDePagoServicio = tipoOrdenDePagoServicio;
			_condicionAfipServicio = condicionAfipServicio;
			_producto2Servicio = producto2Servicio;
			_tipoTributoServicio = tipoTributoServicio;
		}

		public IActionResult Index()
		{
			var model = new PresDeLiqValAlCobroModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var titulo = "LIQUIDACIONES";
				ViewData["Titulo"] = titulo;

				#region Gestor Impresion - Inicializacion de variables
				//Inicializa el objeto MODAL del GESTOR DE IMPRESIÓN
				//DocumentManager = _docMSv.InicializaObjeto(titulo, _modulo);
				// en este mismo acto se cargan los posibles documentos
				//que se pueden imprimir, exportar, enviar por email o whatsapp
				//ArchivosCargadosModulo = _docMSv.GeneraArbolArchivos(_modulo);

				#endregion

				TcfIdSelected = string.Empty;
				CargarDatosIniciales(true);
				var lista = _tipoCuentaFinServicio.GetTipoCuentaFinParaSeleccionDeValores(param_tipo_medio_pago, TokenCookie);
				model.ListaTipoMedioDePago = ComboTipoMediosDePago(lista);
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

		public IActionResult CargarLiquidaciones(string tcf_id)
		{
			var model = new CargarLiquidacionesModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				TcfIdSelected = tcf_id;
				var lista = _financieroServicio.GetFinancieroDesdeTipoParaSeleccionDeValores(tcf_id, AdministracionId, param_tipo_medio_pago, TokenCookie);
				ListaFinancieroDesdeSeleccionDeTipo = lista;
				ListaLiquidaciones = new List<LiquidacionesDto>();
				model.GrillaLiquidaciones = ObtenerGridCoreSmart<LiquidacionesDto>([]);
				var origenes = _financieroServicio.ObtenerOrigenFileLiquidacion(TokenCookie);
				model.ListaOrigenFileLiquidacion = ComboOrigenFileLiquidacion(origenes);
				return PartialView("_cargar_liquidaciones", model);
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

		public IActionResult Paso1()
		{
			var model = new PresDeLiqValAlCobroModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var lista = _tipoCuentaFinServicio.GetTipoCuentaFinParaSeleccionDeValores(param_tipo_medio_pago, TokenCookie);
				model.ListaTipoMedioDePago = ComboTipoMediosDePago(lista);
				return PartialView("_paso1", model);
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

		public IActionResult CargarListaDeLiquidaciones()
		{
			var model = new GridCoreSmart<LiquidacionesDto>();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				model = ObtenerGridCoreSmart<LiquidacionesDto>(ListaLiquidaciones);
				return PartialView("_gridLiquidaciones", model);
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
		public IActionResult InicializarSeccionDatosDeObligacion()
		{
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var model = new ComprobanteLiqModel
				{
					listaCondAfip = ComboAfip(),
					listaTiposComptes = ComboTipoComprobante(string.Empty, "%"),
					listaCuentaFinOrigen = ComboCuentaFinanciera(_financieroServicio.GetFinancieroDesdeTipoParaSeleccionDeValores(TcfIdSelected, AdministracionId, param_tipo_medio_pago, TokenCookie)),
					itemLiq = new AgregarCompLiqRequest()
					{
						afip_id = string.Empty,
						ctag_id = string.Empty,
						cm_cuit = string.Empty,
						cm_fecha = DateTime.Now,
						cm_compte = string.Empty,
						cm_nombre = string.Empty,
						tco_id = string.Empty,
						ctag_motivo = string.Empty,
						cm_compte_pto_vta = string.Empty,
						cm_compte_pto_nro = string.Empty,
						cm_domicilio = string.Empty,
					},
				};
				ListaConceptoFacturado = [];
				ListaOtrosTributos = [];
				ListaTotales = [];
				return PartialView("_datosComprobante", model);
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
		public IActionResult BuscarTiposComptes(string condAfip)
		{
			var lista = ComboTipoComprobante(condAfip, "%");
			var model = new SelectTipoComprobanteModel()
			{
				listaTiposComptes = lista
			};
			return PartialView("_listaTipoComprobante", model);
		}

		#region Métodos privados
		private void CargarDatosIniciales(bool actualizar)
		{
			if (TipoOrdenDePagoLista.Count == 0 || actualizar)
				ObtenerTiposDeOrdenDePago(_tipoOrdenDePagoServicio);

			if (CondicionesAfipLista.Count == 0 || actualizar)
				ObtenerCondicionesAfip(_condicionAfipServicio);

			if (IvaAlicuotasLista.Count == 0 || actualizar)
				ObtenerIvaAlicuotasLista(_producto2Servicio);

			if (IvaSituacionLista.Count == 0 || actualizar)
				ObtenerIvaSituacionLista(_producto2Servicio);

			if (TiposTributoLista.Count == 0 || actualizar)
				ObtenerTiposTributoLista(_tipoTributoServicio);

			if (TiposComprobanteLista.Count == 0 || actualizar)
				ObtenerTiposComprobanteLista(_tipoComprobanteServicio);
		}
		protected SelectList ComboTipoMediosDePago(List<TipoCuentaFinDto> listaTemp)
		{
			var lista = listaTemp.Select(x => new ComboGenDto { Id = x.tcf_id, Descripcion = x.tcf_desc });
			return HelperMvc<ComboGenDto>.ListaGenerica(lista);
		}

		protected SelectList ComboOrigenFileLiquidacion(List<OrigenFileLiquidacionDto> listaTemp)
		{
			var lista = listaTemp.Select(x => new ComboGenDto { Id = x.origen, Descripcion = x.origen_desc});
			return HelperMvc<ComboGenDto>.ListaGenerica(lista);
		}
		protected SelectList ComboTipoComprobante(string afip_id, string opt_id)
		{
			var listaTemp = _tipoComprobanteServicio.BuscarTipoComprobanteListaPorTipoAfip(afip_id, opt_id, Token).Result;
			TiposComprobante = listaTemp;
			var lista = listaTemp.Select(x => new ComboGenDto { Id = x.tco_id, Descripcion = x.tco_desc });
			return HelperMvc<ComboGenDto>.ListaGenerica(lista);
		}
		protected SelectList ComboCuentaFinanciera(List<FinancieroDesdeSeleccionDeTipoDto> listaTemp)
		{
			var lista = listaTemp.Select(x => new ComboGenDto { Id = x.ctaf_id, Descripcion = x.ctaf_denominacion });
			return HelperMvc<ComboGenDto>.ListaGenerica(lista);
		}
		#endregion
	}
}
