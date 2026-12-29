using gc.api.core.Entidades;
using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Financieros;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Helpers;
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
		private const string param_tipo_medio_pago = "TEPR";

		public LiqValPuestosAlCobroController(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger<LiqValPuestosAlCobroController> logger,
											  ITipoCuentaFinServicio tipoCuentaFinServicio, IFinancieroServicio financieroServicio) : base(options, contexto, logger)
		{
			_setting = options.Value;
			_tipoCuentaFinServicio = tipoCuentaFinServicio;
			_financieroServicio = financieroServicio;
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

				CtafIdSelected = string.Empty;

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

		#region Métodos privados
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
		#endregion
	}
}
