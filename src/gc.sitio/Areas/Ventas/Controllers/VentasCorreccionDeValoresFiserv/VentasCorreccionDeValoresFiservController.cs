using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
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
using gc.sitio.Areas.Ventas.Models.VentasCorreccionDeValoresFiserv;
using gc.sitio.core.Servicios.Contratos;
using gc.sitio.core.Servicios.Contratos.ABM;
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
		private readonly IABMMedioDePagoServicio _iABMMedioDePagoServicio;
		private readonly IBancoServicio _bancoServicio;
		public VentasCorreccionDeValoresFiservController(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger<VentasCorreccionDeValoresFiservController> logger,
														 ICajaServicio cajaServicio, IAdministracionServicio administracionServicio, ICuentaServicio cuentaServicio,
														 IApiVentasServicio apiVentasServicio, IABMMedioDePagoServicio abmMedioDePagoServicio, IBancoServicio bancoServicio) : base(options, contexto, logger)
		{
			_setting = options.Value;
			_iCajaSrv = cajaServicio;
			_administracionServicio = administracionServicio;
			_cuentaServicio = cuentaServicio;
			_apiVentasServicio = apiVentasServicio;
			_iABMMedioDePagoServicio = abmMedioDePagoServicio;
			_bancoServicio = bancoServicio;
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

				ListaTransaccionesCierres = JsonConvert.DeserializeObject<List<CierreFiservModel>>(importFiservFile.First().json_cierres) ?? [];
				ListaTransaccionesCupones = JsonConvert.DeserializeObject<List<CuponFiservModel>>(importFiservFile.First().json_cupones) ?? [];
				ListaTransaccionesFile = JsonConvert.DeserializeObject<List<CuponNoEncontradoModel>>(importFiservFile.First().json_file) ?? [];
				return Json(new { Ok = true, error = false });
			}
			catch (Exception ex)
			{
				return Json(new { error = true, warn = false, msg = $"Se ha producido un error al intentar obtener los datos." });
			}
		}

		[HttpPost]
		public JsonResult ActualizarDatosPostEdit(string fecha)
		{
			try
			{
				if (!VerificarAutenticacion(out IActionResult redirectResult))
					return Json(new { error = true, ok = false, mensaje = "No autorizado" });

				if (!DateTime.TryParseExact(fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaSalida))
					return Json(new { error = true, ok = false, mensaje = "Se ha producido un error al intentar obtener la fecha." });

				var importFiservFile = _apiVentasServicio.ImportarFiservFile(new ImportFiservFileResultRequest() { json_t = "[]", fecha = fechaSalida }, TokenCookie);
				if (importFiservFile == null || importFiservFile.Count <= 0)
					return Json(new { Ok = false, error = true, msg = "Se ha producido un error al intentar procesar el archivo." });

				ListaTransaccionesCierres = JsonConvert.DeserializeObject<List<CierreFiservModel>>(importFiservFile.First().json_cierres) ?? [];
				ListaTransaccionesCupones = JsonConvert.DeserializeObject<List<CuponFiservModel>>(importFiservFile.First().json_cupones) ?? [];
				ListaTransaccionesFile = JsonConvert.DeserializeObject<List<CuponNoEncontradoModel>>(importFiservFile.First().json_file) ?? [];
				return Json(new { Ok = true, error = false });
			}
			catch (Exception ex)
			{
				return Json(new { error = true, warn = false, msg = $"Se ha producido un error al intentar obtener los datos." });
			}
		}

		public IActionResult CargarTablaCierresGeco()
		{
			var model = new CierresGecoModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var lista = new List<CierreGecoDto>();
				foreach (var item in ListaTransaccionesCierres)
				{
					var newItem = new CierreGecoDto() 
					{
						adm_id = item.adm_id,
						adm_nombre = item.adm_nombre,
						caja_nro_cierre = item.caja_nro_cierre,
						caja_nro_proceso = item.caja_nro_proceso,
						caja_nro_rend = item.caja_nro_rend,
						cupones_encontrados = item.cupones_encontrados,
						cupones_totales = item.cupones_totales,
						usu_id = item.usu_id
					};
					lista.Add(newItem);
				}
				model.GrillaCierreGeco = ObtenerGridCoreSmart<CierreGecoDto>(lista);
				return PartialView("_tbCierresGeco", model);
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

		public IActionResult CargarTablaCuponesEnGeco(string nro_proceso, int nro_cierre, int caja_nro_rend)
		{
			var model = new CuponesEnGecoModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var listaFiltrada = ListaTransaccionesCupones.Where(x => x.caja_nro_proceso == nro_proceso && x.caja_nro_cierre == nro_cierre && x.caja_nro_rend == caja_nro_rend).ToList();
				var lista = new List<CuponEnGecoDto>();
				if (listaFiltrada != null && listaFiltrada.Count() > 0)
				{
					foreach (var item in listaFiltrada)
					{
						var newItem = new CuponEnGecoDto()
						{
							caja_nro_cierre = item.caja_nro_cierre,
							caja_nro_proceso = item.caja_nro_proceso,
							caja_nro_rend = item.caja_nro_rend,
							estado = item.estado,
							ins_desc = item.ins_desc,
							ins_id = item.ins_id,
							rend_dato1_valor = item.rend_dato1_valor,
							rend_dato2_valor = item.rend_dato2_valor,
							rend_dato3_valor = item.rend_dato3_valor,
							rend_fecha_valor = item.rend_fecha_valor,
							rend_importe_ok = item.rend_importe_ok,
							rend_item = item.rend_item,
							rend_opcion_cuota = item.rend_opcion_cuota
						};
						lista.Add(newItem);
					}
				}
				
				model.GrillaCuponEnGeco = ObtenerGridCoreSmart<CuponEnGecoDto>(lista);
				return PartialView("_tbCuponesEnGeco", model);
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

		public IActionResult CargarTablaCuponesNoEncontrados()
		{
			var model = new CuponesNoEncontradosModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var lista = new List<CuponesNoEncontradosDto>();
				foreach (var item in ListaTransaccionesFile)
				{
					var newItem = new CuponesNoEncontradosDto()
					{
						estado = item.estado,
						fecha = item.fecha,
						id = item.id,
						ins_id = item.ins_id,
						n_term = item.n_term,
						n_tran = item.n_tran,
						parte = item.parte,
						//parte = "00-06742(07)",
						producto = item.producto,
						rb_dato1_valor = item.rb_dato1_valor, 
						rb_dato2_valor = item.rb_dato2_valor,
						rb_dato3_valor = item.rb_dato3_valor,
						rb_importe = item.rb_importe,
						rb_opcion_cuota = item.rb_opcion_cuota
					};
					lista.Add(newItem);
				}
				model.GrillaCuponesNoEncontrados = ObtenerGridCoreSmart<CuponesNoEncontradosDto>(lista);
				return PartialView("_tbCuponesNoEncontrados", model);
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
		public IActionResult ObtenerPartialDeValores(string ins_id, int rend_item, string caja_nro_proceso, int caja_nro_cierre, int caja_nro_rend)
		{
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				if (string.IsNullOrWhiteSpace(ins_id))
					throw new NegocioException("Faltan datos obligatorios: ins_id");

				var item = new CuponFiservModel();
				if (!string.IsNullOrWhiteSpace(caja_nro_proceso) && !string.IsNullOrEmpty(ins_id))
					item = ListaTransaccionesCupones.Where(x => x.ins_id == ins_id && x.caja_nro_proceso == caja_nro_proceso && x.caja_nro_cierre == caja_nro_cierre && x.caja_nro_rend == caja_nro_rend && x.rend_item == rend_item).FirstOrDefault();

				//string partialName = $"_partial_modal_{ins_id}_{rend_item}_{caja_nro_proceso}_{caja_nro_cierre}_{caja_nro_rend}";
				string partialName = $"_partial_modal_TC";
				var model = ObtenerModelDesdeTcf_id("TC");
				var itemMapped = new VtasPVCtlRendDetalleFiservDto();
				if (item != null)
				{
					itemMapped.caja_nro_cierre = item.caja_nro_cierre;
					itemMapped.caja_nro_proceso = item.caja_nro_proceso;
					itemMapped.caja_nro_rend = item.caja_nro_rend;
					itemMapped.estado = item.estado;
					itemMapped.ins_desc = item.ins_desc;
					itemMapped.ins_id = item.ins_id;
					itemMapped.rend_dato1_valor = item.rend_dato1_valor;
					itemMapped.rend_dato2_valor = item.rend_dato2_valor;
					itemMapped.rend_dato3_valor = item.rend_dato3_valor;
					itemMapped.ins_dato1_desc = "Tarjeta";
					itemMapped.ins_dato2_desc = "Lote";
					itemMapped.ins_dato3_desc = "Cupón";
					itemMapped.rend_fecha_valor = item.rend_fecha_valor;
					itemMapped.rend_importe_ok = item.rend_importe_ok;
					itemMapped.rend_item = item.rend_item;
					itemMapped.rend_opcion_cuota = item.rend_opcion_cuota;
				}
				model.Item = itemMapped;
				return PartialView(partialName, model);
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
		public JsonResult AgregarCupon(string id, string n_term, string n_tran, string nro_proceso, int nro_cierre, int nro_rend)
		{
			var msg = string.Empty;
			try
			{
				if (!VerificarAutenticacion(out IActionResult redirectResult))
				{
					return Json(new
					{
						Ok = false,
						error = true,
						msg = "No autorizado"
					});
				}

				if (string.IsNullOrEmpty(id))
				{
					msg = "Faltan datos obligatorios: id";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (!int.TryParse(id, out int parsed_int))
				{
					msg = "El valor del siguiente parámetro es incorrecto: id";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (string.IsNullOrEmpty(n_term))
				{
					msg = "Faltan datos obligatorios: n_term";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (string.IsNullOrEmpty(n_tran))
				{
					msg = "Faltan datos obligatorios: n_term";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (string.IsNullOrEmpty(nro_proceso))
				{
					msg = "Faltan datos obligatorios: nro_proceso";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (nro_cierre <= 0)
				{
					msg = "Faltan datos obligatorios: nro_cierre";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (nro_rend <= 0)
				{
					msg = "Faltan datos obligatorios: nro_rend";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}

				var lista = ListaTransaccionesFile;

				var item = lista
					.Where(x => x.id == parsed_int &&
								x.n_term == n_term &&
								x.n_tran == n_tran)
					.FirstOrDefault();

				if (item == null)
				{
					msg = "No se encontró el item para cargar.";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}

				var itemMapped = new VtasPVCtlRendDetalleFiservDto();
				if (item != null)
				{
					itemMapped.caja_nro_cierre = nro_cierre;
					itemMapped.caja_nro_proceso = nro_proceso;
					itemMapped.caja_nro_rend = nro_rend;
					itemMapped.estado = item.estado;
					itemMapped.ins_desc = item.producto;
					itemMapped.ins_id = item.ins_id;
					itemMapped.rend_dato1_valor = item.rb_dato1_valor;
					itemMapped.rend_dato2_valor = item.rb_dato2_valor;
					itemMapped.rend_dato3_valor = item.rb_dato3_valor;
					itemMapped.ins_dato1_desc = "Tarjeta";
					itemMapped.ins_dato2_desc = "Lote";
					itemMapped.ins_dato3_desc = "Cupón";
					itemMapped.rend_fecha_valor = item.fecha;
					itemMapped.rend_importe_ok = item.rb_importe;
					itemMapped.rend_item = 0;
					itemMapped.rend_opcion_cuota = Convert.ToInt32(item.rb_opcion_cuota);
				}
				var detalle = new ConceptoValorDesdeCorreccionVtaPVDto()
				{
					cta_id = string.Empty,
					ins_id = item.ins_id,
					op_dato1_desc = "Tarjeta",
					op_dato1_valor = item.rb_dato1_valor,
					op_dato2_desc = "Lote",
					op_dato2_valor = item.rb_dato2_valor,
					op_dato3_desc = "Cupón",
					op_dato3_valor = item.rb_dato3_valor,
					op_fecha_valor = item.fecha,
					op_importe = item.rb_importe,
					tcf_id = "TC"
				};
				ObtenerConceptoValor(itemMapped, detalle, item.ins_id, item.producto);

				var request = new GuardarCtlDetalleRequest()
				{
					caja_nro_proceso = nro_proceso,
					caja_nro_cierre = nro_cierre,
					caja_nro_rend = nro_rend,
					tcf_id = "TC",
					adm_id = AdministracionId,
					usu_id = UserName,
					json_rend = ArmarJsonDetalle(itemMapped),
					app = "CTL"
				};
				PrintProperties(request);
				var resultado = _apiVentasServicio.GuardarCtlDetalle(request, TokenCookie).Result;

				return Json(new { Ok = true, error = false, msg = "", concepto = itemMapped.concepto_valor });
			}
			catch (Exception ex)
			{
				return Json(new { Ok = false, error = true, msg = ex.Message });
			}
		}

		[HttpPost]
		public JsonResult ActualizarItemConceptoValorEnDetalleRend(ConceptoValorDesdeCorreccionVtaPVDto detalle, string caja_nro_proceso, int caja_nro_cierre, int caja_nro_rend, string tcf_id, string ins_id, string ins_des, string ins_detalle, int rend_item)
		{
			var msg = string.Empty;
			try
			{
				if (!VerificarAutenticacion(out IActionResult redirectResult))
				{
					return Json(new
					{
						Ok = false,
						error = true,
						msg = "No autorizado"
					});
				}

				if (string.IsNullOrEmpty(caja_nro_proceso))
				{
					msg = "Faltan datos obligatorios: nro_proceso";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (caja_nro_cierre <= 0)
				{
					msg = "Faltan datos obligatorios: nro_cierre";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}
				if (caja_nro_rend <= 0)
				{
					msg = "Faltan datos obligatorios: caja_nro_rend";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}

				var lista = ListaTransaccionesCupones;

				var item = lista
					.Where(x => x.caja_nro_proceso == caja_nro_proceso &&
								x.caja_nro_cierre == caja_nro_cierre &&
								x.caja_nro_rend == caja_nro_rend)
					.FirstOrDefault(x => rend_item == 0 || x.rend_item == rend_item);

				if (item == null)
				{
					msg = "No se encontró el item para actualizar.";
					return Json(new { Ok = false, error = true, msg, concepto = string.Empty });
				}

				var itemMapped = new VtasPVCtlRendDetalleFiservDto();
				if (item != null)
				{
					itemMapped.caja_nro_cierre = item.caja_nro_cierre;
					itemMapped.caja_nro_proceso = item.caja_nro_proceso;
					itemMapped.caja_nro_rend = item.caja_nro_rend;
					itemMapped.estado = item.estado;
					itemMapped.ins_desc = item.ins_desc;
					itemMapped.ins_id = item.ins_id;
					itemMapped.rend_dato1_valor = detalle.op_dato1_valor;
					itemMapped.rend_dato2_valor = detalle.op_dato2_valor;
					itemMapped.rend_dato3_valor = detalle.op_dato3_valor;
					itemMapped.ins_dato1_desc = "Tarjeta";
					itemMapped.ins_dato2_desc = "Lote";
					itemMapped.ins_dato3_desc = "Cupón";
					itemMapped.rend_fecha_valor = detalle.op_fecha_valor;
					itemMapped.rend_importe_ok = detalle.op_importe;
					itemMapped.rend_item = item.rend_item;
					itemMapped.rend_opcion_cuota = item.rend_opcion_cuota;
				}
				ObtenerConceptoValor(itemMapped, detalle, ins_id, ins_des);

				var request = new GuardarCtlDetalleRequest()
				{
					caja_nro_proceso = caja_nro_proceso,
					caja_nro_cierre = caja_nro_cierre,
					caja_nro_rend = caja_nro_rend,
					tcf_id = tcf_id,
					adm_id = AdministracionId,
					usu_id = UserName,
					json_rend = ArmarJsonDetalle(itemMapped),
					app = "CTL"
				};
				PrintProperties(request);
				var resultado = _apiVentasServicio.GuardarCtlDetalle(request, TokenCookie).Result;

				return Json(new { Ok = true, error = false, msg = "", concepto = itemMapped.concepto_valor });
			}
			catch (Exception ex)
			{
				return Json(new { Ok = false, error = true, msg = ex.Message });
			}
		}

		[HttpPost]
		public JsonResult ConfirmarCtlArqueo(ConfirmarCtlArqueoRequest request)
		{
			try
			{
				if (!VerificarAutenticacion(out IActionResult redirectResult))
				{
					return Json(new
					{
						Ok = false,
						error = true,
						msg = "No autorizado"
					});
				}

				if (request == null)
				{
					return Json(new
					{
						Ok = false,
						error = true,
						msg = "No se ha recepcionado un request válido."
					});
				}
				request.adm_id = AdministracionId;
				request.usu_id = UserName;
				var resultado = _apiVentasServicio.ConfirmarCtlArqueo(request, TokenCookie).Result;
				if (resultado != null && !resultado.Ok)
				{
					return Json(new
					{
						Ok = false,
						error = true,
						caja_nro_proceso = request.caja_nro_proceso,
						caja_nro_cierre = request.caja_nro_cierre,
						caja_nro_rend = request.caja_nro_rend,
						msg = $"Error al procesar Proceso {request.caja_nro_proceso} - Cierre {request.caja_nro_cierre} - Rend {request.caja_nro_rend} - {resultado.Mensaje}",
						timestamp = DateTime.Now.ToString("HH:mm:ss")
					});
				}
				// SIMULACIÓN TEMPORAL
				//Task.Delay(500).Wait();

				return Json(new
				{
					Ok = true,
					error = false,
					caja_nro_proceso = request.caja_nro_proceso,
					caja_nro_cierre = request.caja_nro_cierre,
					caja_nro_rend = request.caja_nro_rend,
					msg = $"Procesado correctamente.",
					timestamp = DateTime.Now.ToString("HH:mm:ss")
				});
			}
			catch (Exception ex)
			{
				return Json(new
				{
					Ok = false,
					error = true,
					caja_nro_proceso = request?.caja_nro_proceso,
					caja_nro_cierre = request?.caja_nro_cierre,
					caja_nro_rend = request?.caja_nro_rend,
					msg = ex.Message,
					timestamp = DateTime.Now.ToString("HH:mm:ss")
				});
			}
		}

		#region Metodos Privados
		void ObtenerConceptoValor(VtasPVCtlRendDetalleFiservDto source, ConceptoValorDesdeCorreccionVtaPVDto detalle, string ins_id, string ins_des)
		{
			var dato1_valor = string.IsNullOrWhiteSpace(detalle.op_dato1_valor) && string.IsNullOrWhiteSpace(detalle.op_dato1_desc) ? string.Empty : detalle.op_dato1_valor;
			var dato2_valor = string.IsNullOrWhiteSpace(detalle.op_dato2_valor) && string.IsNullOrWhiteSpace(detalle.op_dato2_desc) ? string.Empty : $"{detalle.op_dato2_desc}:{detalle.op_dato2_valor}";
			var dato3_valor = string.IsNullOrWhiteSpace(detalle.op_dato3_valor) && string.IsNullOrWhiteSpace(detalle.op_dato3_desc) ? string.Empty : $"{detalle.op_dato3_desc}:{detalle.op_dato3_valor}";
			var dato_fecha = detalle.op_fecha_valor != null ? $"Fecha Val.:{detalle.op_fecha_valor.Value:dd/MM/yyyy}" : string.Empty;
			source.rend_dato1_valor = detalle.op_dato1_valor;
			source.rend_dato2_valor = detalle.op_dato2_valor;
			source.rend_dato3_valor = detalle.op_dato3_valor;
			source.rend_fecha = detalle.op_fecha_valor.Value;
			source.concepto_valor = $"{dato1_valor} {dato2_valor} {dato3_valor} {dato_fecha}";
			source.rend_importe_ok = detalle.op_importe;
			source.ins_id = ins_id;
			source.ins_desc = ins_des;
		}
		private string ArmarJsonDetalle(VtasPVCtlRendDetalleFiservDto item)
		{
			try
			{
				var propsAExcluir = new[] { "concepto_valor", "ins_detalle_bool", "pendiente" };
				var settings = new JsonSerializerSettings
				{
					ContractResolver = new IgnoreAndTrimResolver(propsAExcluir),
					Formatting = Formatting.None
				};
				var lista = new List<VtasPVCtlRendDetalleFiservDto>();
				lista.Add(item);
				string json = JsonConvert.SerializeObject(lista, settings);
				return json;
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
		private IMedioDePago ObtenerModelDesdeTcf_id(string tcf_id)
		{
			switch (tcf_id)
			{
				case "EF":
					var modelEF = new MedioDePagoFiservEFModel();
					return modelEF;
				case "TC":
					var modelTC = new MedioDePagoFiservTCModel
					{
						ListaMediosDePago = ObtenerMediosDePago(tcf_id)
					};
					return modelTC;
				case "TD":
					var modelTD = new MedioDePagoFiservTDModel
					{
						ListaMediosDePago = ObtenerMediosDePago(tcf_id)
					};
					return modelTD;
				case "MU":
					var modelMU = new MedioDePagoFiservMUModel()
					{
						ListaMediosDePago = ObtenerMediosDePago(tcf_id)
					};
					return modelMU;
				case "CH":
					var modelCH = new MedioDePagoFiservCHModel()
					{
						ListaBcoCheqs = ObtenerChequeLista(),
						FechaVto = DateTime.Now.Date
					};
					var Rel01List = new List<ComboGenDto>();
					ViewBag.Rel01List = HelperMvc<ComboGenDto>.ListaGenerica(Rel01List);
					return modelCH;
				case "BA":
					var modelBA = new MedioDePagoFiservBAModel()
					{
						ListaMediosDePago = ObtenerMediosDePago(tcf_id)
					};
					return modelBA;
				case "CI":
					var modelCI = new MedioDePagoFiservCIModel();
					return modelCI;
				default:
					var modelNI = new MedioDePagoFiservNIModel();
					return modelNI;
			}
		}
		private SelectList ObtenerChequeLista()
		{
			var cheques = _bancoServicio.GetBancoChequeLista(TokenCookie);
			if (cheques != null && cheques.Count > 0)
			{
				ChequesLista = cheques;
				return HelperMvc<ComboGenDto>.ListaGenerica(cheques.Select(x => new ComboGenDto { Id = x.bc_id, Descripcion = x.bc_denominacion }));
			}
			else
			{
				ChequesLista = [];
				return HelperMvc<ComboGenDto>.ListaGenerica([]);
			}
		}
		private SelectList ObtenerMediosDePago(string tcf_id)
		{
			var medios = _iABMMedioDePagoServicio.ObtenerMediosDePagoLista(tcf_id, TokenCookie).Result;
			if (medios != null && medios.ListaEntidad != null && medios.ListaEntidad.Count > 0)
				return HelperMvc<ComboGenDto>.ListaGenerica(medios.ListaEntidad.Select(x => new ComboGenDto { Id = x.ins_id, Descripcion = x.ins_lista }));
			else
				return HelperMvc<ComboGenDto>.ListaGenerica([]);
		}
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
		public class CuponNoEncontradoModel
		{
			public int id { get; set; }
			public DateTime fecha { get; set; }
			public string ins_id { get; set; } = string.Empty;
			public string rb_dato1_valor { get; set; } = string.Empty;
			public string rb_dato2_valor { get; set; } = string.Empty;
			public string rb_dato3_valor { get; set; } = string.Empty;
			public string rb_opcion_cuota { get; set; } = string.Empty;
			public decimal rb_importe { get; set; }
			public string estado { get; set; } = string.Empty;
			public string n_tran { get; set; } = string.Empty;
			public string n_term { get; set; } = string.Empty;
			public string producto { get; set; } = string.Empty;
			public string parte { get; set; } = string.Empty;
		}
		
		public class CuponFiservModel
		{
			public string caja_nro_proceso { get; set; } = string.Empty;

			public int caja_nro_cierre { get; set; }

			public int caja_nro_rend { get; set; }

			public int rend_item { get; set; }

			public string rend_dato1_valor { get; set; } = string.Empty;

			public string rend_dato2_valor { get; set; } = string.Empty;

			public string rend_dato3_valor { get; set; } = string.Empty;

			public DateTime rend_fecha_valor { get; set; }

			public int rend_opcion_cuota { get; set; }

			public decimal rend_importe_ok { get; set; }

			public string ins_id { get; set; } = string.Empty;

			public string ins_desc { get; set; } = string.Empty;

			public string estado { get; set; } = string.Empty;
		}

		public class CierreFiservModel
		{
			public string adm_id { get; set; } = string.Empty;
			public string adm_nombre { get; set; } = string.Empty;
			public string usu_id { get; set; } = string.Empty;
			public string caja_nro_proceso { get; set; } = string.Empty;
			public int caja_nro_cierre { get; set; }
			public int caja_nro_rend { get; set; }
			public int cupones_totales { get; set; }
			public int cupones_encontrados { get; set; }
		}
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
