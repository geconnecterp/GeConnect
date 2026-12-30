using gc.api.core.Entidades;
using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Almacen;
using gc.infraestructura.Dtos.Almacen.ComprobanteDeCompra;
using gc.infraestructura.Dtos.Almacen.Request;
using gc.infraestructura.Dtos.Financieros;
using gc.infraestructura.Dtos.Financieros.Dto.LiqDeValAlCobro;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Dtos.Productos;
using gc.infraestructura.Helpers;
using gc.sitio.Areas.Compras.Models;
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

		[HttpPost]
		public IActionResult CargarGrillaTotales(string tco_id, string cm_compte, bool inicializa)
		{
			var model = new GridCoreSmart<LiqItemEnTotalesDto>();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				if (inicializa)
				{
					InicializarGrillaTotales();
					model = ObtenerGridCoreSmart<LiqItemEnTotalesDto>(ListaTotales ?? []);
					return PartialView("_tabCompte_Totales", model);
				}

				if (ListaTotales != null && ListaTotales.Count > 0)
					model = ObtenerGridCoreSmart<LiqItemEnTotalesDto>(ListaTotales);
				else
				{
					InicializarGrillaTotales();
					if (ListaOtrosTributos != null && ListaOtrosTributos.Count > 0)
						ActualizarItemEnGrillaTotales("OtrosTributos", ListaOtrosTributos.Sum(x => x.importe));
					model = ObtenerGridCoreSmart<LiqItemEnTotalesDto>(ListaTotales ?? []);
				}
				return PartialView("_tabCompte_Totales", model);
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
		public IActionResult CargarOtrosTributos(string tco_id)
		{
			var model = new GridCoreSmart<LiqItemOtroTributoDto>();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				if (string.IsNullOrEmpty(tco_id)) //Inicializo la grilla cuando viene vacío el parámetro
					return PartialView("_tabCompte_OtrosTrib", ObtenerGridCoreSmart<LiqItemOtroTributoDto>([]));

				if (ListaOtrosTributos != null && ListaOtrosTributos.Count >= 0)
					model = ObtenerGridCoreSmart<LiqItemOtroTributoDto>(ListaOtrosTributos);
				else
					model = ObtenerGridCoreSmart<LiqItemOtroTributoDto>([]);
				return PartialView("_tabCompte_OtrosTrib", model);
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
		public IActionResult CargarConceptosFacturados(bool reinicia)
		{
			var model = new GridCoreSmart<LiqItemConceptoFactDto>();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });
				if (reinicia)
					ListaConceptoFacturado = [];

				if (ListaConceptoFacturado != null && ListaConceptoFacturado.Count >= 0)
					model = ObtenerGridCoreSmart<LiqItemConceptoFactDto>(ListaConceptoFacturado);
				else
					model = ObtenerGridCoreSmart<LiqItemConceptoFactDto>([]);
				return PartialView("_tabCompte_ConFactu", model);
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
		public IActionResult ObtenerDatosModalConceptoFacturado(string tco_id)
		{
			var model = new ModalIvaModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				if (string.IsNullOrEmpty(tco_id))
					return PartialView("_empty_view");

				if (TiposComprobante == null || TiposComprobante.Count <= 0)
				{
					RespuestaGenerica<EntidadBase> response = new()
					{
						Ok = false,
						EsError = true,
						EsWarn = false,
						Mensaje = $"Debe seleccionar un tipo de comprobante"
					};
					return PartialView("_gridMensaje", response);
				}

				var tco = TiposComprobante.Where(x => x.tco_id.Equals(tco_id)).First();
				if (tco == null)
				{
					RespuestaGenerica<EntidadBase> response = new()
					{
						Ok = false,
						EsError = true,
						EsWarn = false,
						Mensaje = $"No se ha encontrado el tipo de comprobante {tco_id}"
					};
					return PartialView("_gridMensaje", response);
				}
				if (tco.tco_iva_discriminado == "S")
				{
					model.ConceptoFacturado = new ConceptoFacturadoDto();
					model.EsGravado = true;
					model.IvaSituacionLista = ComboIvaSituacionLista();
					model.IvaAlicuotaLista = ComboIvaAlicuotaLista();
					if (model.IvaAlicuotaLista.SelectedValue != null)
					{
						model.ConceptoFacturado.iva_alicuota = ((IVAAlicuotaDto)model.IvaAlicuotaLista.SelectedValue).IVA_Alicuota;
						model.ConceptoFacturado.iva_situacion = "G";
					}
				}
				else
				{
					var lista = new List<ComboGenDto>
					{
						new() { Id = "0", Descripcion = "<Sin opciones>" }
					};

					model.EsGravado = false;
					model.IvaSituacionLista = HelperMvc<ComboGenDto>.ListaGenerica(lista);
					model.IvaAlicuotaLista = HelperMvc<ComboGenDto>.ListaGenerica(lista);
				}
				return PartialView("_tabCompte_modal_iva", model);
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

		public JsonResult AgregarConceptoFacturado(string concepto, string sit, decimal ali, decimal subt, decimal iva, decimal tot)
		{
			try
			{
				ListaConceptoFacturado ??= [];

				//sit contiene si es gravado, no gravado y exento
				var maxId = 0;
				if (ListaConceptoFacturado.Count != 0)
					maxId = ListaConceptoFacturado.Max(x => x.id);
				maxId++;
				var newItem = new LiqItemConceptoFactDto()
				{
					id = maxId,
					concepto = concepto,
					cantidad = 1,
					iva = Math.Round(iva, 2),
					iva_alicuota = Math.Round(ali, 2),
					iva_situacion = sit ?? "N",
					subtotal = Math.Round(subt, 2),
					total = Math.Round(tot, 2)
				};
				var listaTemp = new List<LiqItemConceptoFactDto>();
				listaTemp = ListaConceptoFacturado;
				listaTemp.Add(newItem);
				ListaConceptoFacturado = listaTemp;

				ActualizarGrillaTotales_ConceptosFacturados(null);

				return Json(new { error = false, warn = false, msg = string.Empty });
			}
			catch (Exception)
			{
				return Json(new { error = true, warn = false, msg = $"Se prudujo un error al intentar cargar el concepto facturado." });
			}
		}

		public IActionResult ObtenerDatosModalOtrosTributos(string tco_id)
		{
			var model = new ModalOtroConceptoModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				if (TiposTributoLista.Count == 0)
					return PartialView("_empty_view");

				if (string.IsNullOrEmpty(tco_id))
				{
					RespuestaGenerica<EntidadBase> response = new()
					{
						Ok = false,
						EsError = true,
						EsWarn = false,
						Mensaje = $"Se debe especificar un tipo de comprobante"
					};
					return PartialView("_gridMensaje", response);
				}

				var tco = TiposComprobante.Where(x => x.tco_id.Equals(tco_id)).First();
				if (tco == null)
				{
					RespuestaGenerica<EntidadBase> response = new()
					{
						Ok = false,
						EsError = true,
						EsWarn = false,
						Mensaje = $"No se ha encontrado el tipo de comprobante {tco_id}"
					};
					return PartialView("_gridMensaje", response);
				}

				if (tco.tco_iva_discriminado == "S")
					model.OtrasPercepcionesLista = ComboTiposTributosParaModalOtrosTributos();
				else
					model.OtrasPercepcionesLista = ComboTiposTributosParaModalOtrosTributosNoDiscrimina();

				return PartialView("_tabCompte_modal_otro_concepto", model);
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

		public JsonResult AgregarOtroTributo(string insId, decimal baseImp, decimal alicuota, decimal importe)
		{
			try
			{
				ListaOtrosTributos ??= [];
				if (string.IsNullOrWhiteSpace(insId))
					return Json(new { error = true, warn = true, msg = $"El concepto es obligatorio." });
				if (ListaOtrosTributos.Exists(x => x.ins_id.Equals(insId)))
					return Json(new { error = true, warn = true, msg = $"El concepto '{insId}' ya se encuentra en la lista." });
				var newItem = new LiqItemOtroTributoDto() { ins_id = insId, base_imp = baseImp, alicuota = alicuota, importe = importe, imp = TiposTributoLista.Where(x => x.ins_id.Equals(insId)).First().ins_id };
				var listaTemp = new List<LiqItemOtroTributoDto>();
				listaTemp = ListaOtrosTributos;
				listaTemp.Add(newItem);
				ListaOtrosTributos = listaTemp;

				ActualizarGrillaTotales_OtrosTributos(null);

				return Json(new { error = false, warn = false, msg = string.Empty });
			}
			catch (Exception)
			{
				return Json(new { error = true, warn = false, msg = $"Se prudujo un error al intentar cargar el tributo." });
			}
		}

		#region Métodos 
		private void ActualizarGrillaTotales_OtrosTributos(CargarComprobanteOPDRequest request, bool actualizaDesdeSeleccion = false)
		{
			if (ListaTotales == null || ListaTotales.Count <= 0)
				InicializarGrillaTotales();

			//Descomentar esto cuando este armada la lista de la grilla de Obligaciones, con sus colecciones internas (Conceptos, Otros Trib. , etc)
			//if (actualizaDesdeSeleccion)
			//	ActualizarOtrosTributosDesdeSeleccion(request);

			var listaTotalesTemp = ListaTotales;
			listaTotalesTemp ??= [];
			var importeTotalParaLista = ListaOtrosTributos.Sum(x => x.importe);
			var item = listaTotalesTemp.Where(x => x.id.Equals("OtrosTributos")).First();
			item.Importe = importeTotalParaLista;
			var item_Total = listaTotalesTemp.Where(x => x.id.Contains("total")).First();
			item_Total.Importe = listaTotalesTemp.Where(y => y.id != null && !y.id.Equals("total")).Sum(x => x.Importe);
			ListaTotales = listaTotalesTemp;
		}
		protected SelectList ComboTiposTributosParaModalOtrosTributos()
		{
			var lista = TiposTributoLista.Where(x => !x.carga_aut_discriminado).Select(x => new ComboGenDto { Id = x.ins_id.ToString(), Descripcion = x.ins_desc.ToString() });
			return HelperMvc<ComboGenDto>.ListaGenerica(lista);
		}

		protected SelectList ComboTiposTributosParaModalOtrosTributosNoDiscrimina()
		{
			var lista = TiposTributoLista.Where(x => x.carga_aut_no_discriminado).Select(x => new ComboGenDto { Id = x.ins_id.ToString(), Descripcion = x.ins_desc.ToString() });
			return HelperMvc<ComboGenDto>.ListaGenerica(lista);
		}
		//Descomentar esto cuando este armada la lista de la grilla de Obligaciones, con sus colecciones internas (Conceptos, Otros Trib. , etc)
		//private void ActualizarOtrosTributosDesdeSeleccion(CargarComprobanteOPDRequest request)
		//{
		//	var listaAux = ListaOrdenDePagoDirecta.Where(x => x.opd.afip_id.Equals(request.afip_id) && x.opd.cm_cuit.Equals(request.cm_cuit) && x.opd.cm_compte.Equals(request.cm_compte) && x.opd.tco_id.Equals(request.tco_id)).First();
		//	ListaOtrosTributos = listaAux.listaOtrosTributos;
		//}
		//private void ActualizarConceptosFacturadosDesdeSeleccion(CargarComprobanteOPDRequest request)
		//{
		//	var listaAux = ListaOrdenDePagoDirecta.Where(x => x.opd.afip_id.Equals(request.afip_id) && x.opd.cm_cuit.Equals(request.cm_cuit) && x.opd.cm_compte.Equals(request.cm_compte) && x.opd.tco_id.Equals(request.tco_id)).First();
		//	ListaConceptoFacturado = listaAux.listaConceptoFacturado;
		//}
		private void ActualizarGrillaTotales_ConceptosFacturados(CargarComprobanteOPDRequest request, bool actualizaDesdeSeleccion = false)
		{
			if (ListaTotales == null || ListaTotales.Count <= 0)
				InicializarGrillaTotales();

			//Descomentar esto cuando este armada la lista de la grilla de Obligaciones, con sus colecciones internas (Conceptos, Otros Trib. , etc)
			//if (actualizaDesdeSeleccion)
			//	ActualizarConceptosFacturadosDesdeSeleccion(request);

			var listaTotalesTemp = ListaTotales;
			var listaConcFactuTemp = ListaConceptoFacturado;
			//Sumar conceptos Gravados
			if (listaConcFactuTemp.Where(y => y.iva_situacion != null).ToList().Exists(x => x.iva_situacion.Equals("G")))
			{
				if (listaTotalesTemp != null)
				{
					var items_Sum = listaConcFactuTemp.Where(y => y.iva_situacion != null).ToList().Where(x => x.iva_situacion.Equals("G")).ToList().Sum(x => x.subtotal);
					var itemListaTotalGravado = listaTotalesTemp.Where(x => x.id.Equals("NetoGravado")).First(); //Obtengo el item que corresponde a Neto Gravado
					itemListaTotalGravado.Importe = items_Sum;
				}
			}
			else
			{
				if (listaTotalesTemp != null)
				{
					var itemListaTotalGravado = listaTotalesTemp.Where(x => x.id.Equals("NetoGravado")).First(); //Obtengo el item que corresponde a Neto Gravado
					itemListaTotalGravado.Importe = 0;
				}
			}

			//Sumas conceptos No Gravados
			if (listaConcFactuTemp.Where(y => y.iva_situacion != null).ToList().Exists(x => x.iva_situacion.Equals("N")))
			{
				if (listaTotalesTemp != null)
				{
					var items_Sum = listaConcFactuTemp.Where(y => y.iva_situacion != null).ToList().Where(x => x.iva_situacion.Equals("N")).ToList().Sum(x => x.subtotal);
					var itemListaTotalGravado = listaTotalesTemp.Where(x => x.id.Equals("NetoNoGravado")).First(); //Obtengo el item que corresponde a Neto No Gravado
					itemListaTotalGravado.Importe = items_Sum;
				}
			}
			else
			{
				if (listaTotalesTemp != null)
				{
					var itemListaTotalGravado = listaTotalesTemp.Where(x => x.id.Equals("NetoNoGravado")).First(); //Obtengo el item que corresponde a Neto Gravado
					itemListaTotalGravado.Importe = 0;
				}
			}

			//Sumas conceptos Exentos
			if (listaConcFactuTemp.Where(y => y.iva_situacion != null).ToList().Exists(x => x.iva_situacion.Equals("E")))
			{
				if (listaTotalesTemp != null)
				{
					var items_Sum = listaConcFactuTemp.Where(y => y.iva_situacion != null).ToList().Where(x => x.iva_situacion.Equals("E")).ToList().Sum(x => x.subtotal);
					var itemListaTotalGravado = listaTotalesTemp.Where(x => x.id.Equals("NetoExento")).First(); //Obtengo el item que corresponde a Neto No Gravado
					itemListaTotalGravado.Importe = items_Sum;
				}
			}
			else
			{
				if (listaTotalesTemp != null)
				{
					var itemListaTotalGravado = listaTotalesTemp.Where(x => x.id.Equals("NetoExento")).First(); //Obtengo el item que corresponde a Neto Gravado
					itemListaTotalGravado.Importe = 0;
				}
			}

			if (listaConcFactuTemp.Exists(x => x.iva_situacion == null))
			{
				if (listaTotalesTemp != null)
				{
					var items_Sum = listaConcFactuTemp.Where(x => x.iva_situacion == null).ToList().Sum(y => y.subtotal);
					var itemLista = listaTotalesTemp.Where(x => x.id.Equals("NetoNoGravado")).First(); //Obtengo el item que corresponde a Neto No Gravado
					itemLista.Importe += items_Sum;
				}
			}
			listaTotalesTemp ??= [];
			//Sumar por Alicuota de IVA
			//Con esas sumas actualizar la grilla de totales, la unida diferencia es que hay que discriminar por Alicuotas, es decir, si tengo un concepto por 21% y otro por 27%, van a haber dos registros (uno para cada uno)
			//Si hay dos registros que aplica 21%, agrego un solo registro para esa alicuota pero sumarizado
			//Excluyo de los totales el iva 0.0
			var _index = 2;
			var listaTempAgrupados = listaConcFactuTemp.Where(x => x.iva_alicuota != 0.0M).GroupBy(x => x.iva_alicuota).Select(y => new { alicuota = y.Key, sumaImporte = y.Sum(z => z.iva) }).ToList();
			if (listaTempAgrupados != null && listaTempAgrupados.Count > 0)
			{
				foreach (var item in listaTempAgrupados)
				{
					if (listaTotalesTemp.Exists(x => x.id.Contains(item.alicuota.ToString())))
					{
						var itemListaTotal = listaTotalesTemp.Where(x => x.Concepto.Contains(item.alicuota.ToString())).First();
						itemListaTotal.Importe = item.sumaImporte;
					}
					else
					{
						_index++;
						listaTotalesTemp.Add(new LiqItemEnTotalesDto()
						{
							Concepto = $"IVA {item.alicuota}%",
							Importe = item.sumaImporte,
							Orden = _index++,
							id = $"IVA{item.alicuota}"
						});
					}
				}
				var item_Total = listaTotalesTemp.Where(x => x.id.Contains("total")).First();
				item_Total.Importe = listaTotalesTemp.Where(y => y.id.Equals("NetoNoGravado") || y.id.Equals("NetoExento") || y.id.Equals("NetoGravado") || y.id.Equals("OtrosTributos") || y.id.Contains("IVA")).Sum(x => x.Importe);
			}
			else
			{
				var item_Total = listaTotalesTemp.Where(x => x.id.Contains("total")).First();
				item_Total.Importe = listaTotalesTemp.Where(y => y.id.Equals("NetoNoGravado") || y.id.Equals("NetoExento") || y.id.Equals("NetoGravado") || y.id.Equals("OtrosTributos") || y.id.Contains("IVA")).Sum(x => x.Importe);
			}
			ListaTotales = [.. listaTotalesTemp.OrderBy(x => x.Orden)];
		}

		private void ActualizarItemEnGrillaTotales(string id, decimal val)
		{
			var listaTemp = ListaTotales;
			var item = listaTemp.Where(x => x.id.Equals(id)).First();
			item.Importe = val;
			ListaTotales = listaTemp;
		}
		private void InicializarGrillaTotales()
		{
			var listaTemp = new List<LiqItemEnTotalesDto>
			{
				new() { Concepto = "Neto No Gravado", id = "NetoNoGravado", Orden = 0, Importe = 0 },
				new() { Concepto = "Neto Exento", id = "NetoExento", Orden = 1, Importe = 0 },
				new() { Concepto = "Neto Gravado", id = "NetoGravado", Orden = 2, Importe = 0 },
				new() { Concepto = "Otros Tributos", id = "OtrosTributos", Orden = 998, Importe = 0 },
				new() { Concepto = "Total", id = "total", Orden = 999, Importe = 0 }
			};
			ListaTotales = [.. listaTemp.OrderBy(x => x.Orden)];
		}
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
