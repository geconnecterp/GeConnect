using gc.api.core.Entidades;
using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Core.Exceptions;
using gc.infraestructura.Dtos.Administracion;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Dtos.Ventas;
using gc.infraestructura.Dtos.Ventas.Request;
using gc.infraestructura.Helpers;
using gc.sitio.Areas.Ventas.Models.VentasCajasCorreccionValores;
using gc.sitio.Areas.Ventas.Models.VentasCorreccionDeValoresMP;
using gc.sitio.core.Servicios.Contratos;
using gc.sitio.core.Servicios.Contratos.ABM;
using gc.sitio.core.Servicios.Contratos.Cajas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Globalization;
using static gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresFiserv.VentasCorreccionDeValoresFiservController;

namespace gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresMP
{
	[Area("Ventas")]
	public class VentasCorreccionDeValoresMPController : VentasCorreccionDeValoresMPControladorBase
	{
		private readonly AppSettings _setting;
		private readonly ICajaServicio _iCajaSrv;
		private readonly IAdministracionServicio _administracionServicio;
		private readonly IApiVentasServicio _apiVentasServicio;
		private readonly ICuentaServicio _cuentaServicio;
		private readonly IABMMedioDePagoServicio _iABMMedioDePagoServicio;
		private readonly IBancoServicio _bancoServicio;
		public VentasCorreccionDeValoresMPController(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger<VentasCorreccionDeValoresMPController> logger,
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
			var model = new FiltroCorreccionValoresMPModel();
			try
			{
				var auth = EstaAutenticado;
				if (!auth.Item1 || auth.Item2 < DateTime.Now)
					return RedirectToAction("Login", "Token", new { area = "seguridad" });

				var titulo = "CORRECCIÓN DE VALORES - MERCADO PAGO";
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
			var model = new PantallaPrincipalMPModel();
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

				return PartialView("_modal_importar_trans_mp");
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

				var transacciones = JsonConvert.DeserializeObject<List<TransaccionMPModel>>(json);
				if (transacciones == null || transacciones.Count <= 0)
					return Json(new { error = true, ok = false, mensaje = "No existen registros en el archivo importado" });
				if (!DateTime.TryParseExact(fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaSalida))
					return Json(new { error = true, ok = false, mensaje = "Se ha producido un error al intentar obtener la fecha." });

				JsonTransaccionesMPSource = transacciones;

				var importFiservFile = _apiVentasServicio.ImportarMpFile(new ImportMPFileResultRequest() { json_t = json, fecha = fechaSalida }, TokenCookie);
				if (importFiservFile == null || importFiservFile.Count <= 0)
					return Json(new { Ok = false, error = true, msg = "Se ha producido un error al intentar procesar el archivo." });

				ListaTransaccionesCierresMP = JsonConvert.DeserializeObject<List<CierreMPModel>>(NormalizarJsonArray(importFiservFile.FirstOrDefault().json_cierres)) ?? [];
				ListaTransaccionesCuponesMP = JsonConvert.DeserializeObject<List<CuponMPModel>>(NormalizarJsonArray(importFiservFile.FirstOrDefault().json_cupones)) ?? [];
				ListaTransaccionesFileMP = JsonConvert.DeserializeObject<List<CuponNoEncontradoMPModel>>(NormalizarJsonArray(importFiservFile.FirstOrDefault().json_file)) ?? [];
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
				foreach (var item in ListaTransaccionesCierresMP)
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

				var listaFiltrada = ListaTransaccionesCuponesMP.Where(x => x.caja_nro_proceso == nro_proceso && x.caja_nro_cierre == nro_cierre && x.caja_nro_rend == caja_nro_rend).ToList();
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
				foreach (var item in ListaTransaccionesFileMP)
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

				var item = new CuponMPModel();
				if (!string.IsNullOrWhiteSpace(caja_nro_proceso) && !string.IsNullOrEmpty(ins_id))
					item = ListaTransaccionesCuponesMP.Where(x => x.ins_id == ins_id && x.caja_nro_proceso == caja_nro_proceso && x.caja_nro_cierre == caja_nro_cierre && x.caja_nro_rend == caja_nro_rend && x.rend_item == rend_item).FirstOrDefault();

				//string partialName = $"_partial_modal_{ins_id}_{rend_item}_{caja_nro_proceso}_{caja_nro_cierre}_{caja_nro_rend}";
				string partialName = $"_partial_modal_BA";
				var model = ObtenerModelDesdeTcf_id("BA");
				var itemMapped = new VtasPVCtlRendDetalleMpDto();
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

				var lista = ListaTransaccionesCuponesMP;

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

				var itemMapped = new VtasPVCtlRendDetalleMpDto();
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
				if (resultado.Ok)
					return Json(new	{ Ok = true, error = false, msg = "", concepto = itemMapped.concepto_valor });
				else if (resultado.EsError)
					return Json(new { Ok = false, error = true, warn = false, msg = resultado.Mensaje, concepto = string.Empty });
				else
					return Json(new { Ok = false, error = false, warn = true, msg = resultado.Mensaje, concepto = string.Empty });
			}
			catch (Exception ex)
			{
				return Json(new { Ok = false, error = true, msg = ex.Message });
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

				ListaTransaccionesCierresMP = JsonConvert.DeserializeObject<List<CierreMPModel>>(importFiservFile.First().json_cierres) ?? [];
				ListaTransaccionesCuponesMP = JsonConvert.DeserializeObject<List<CuponMPModel>>(importFiservFile.First().json_cupones) ?? [];
				ListaTransaccionesFileMP = JsonConvert.DeserializeObject<List<CuponNoEncontradoMPModel>>(importFiservFile.First().json_file) ?? [];
				return Json(new { Ok = true, error = false });
			}
			catch (Exception ex)
			{
				return Json(new { error = true, warn = false, msg = $"Se ha producido un error al intentar obtener los datos." });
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
		private string ArmarJsonDetalle(VtasPVCtlRendDetalleMpDto item)
		{
			try
			{
				var propsAExcluir = new[] { "concepto_valor", "ins_detalle_bool", "pendiente" };
				var settings = new JsonSerializerSettings
				{
					ContractResolver = new IgnoreAndTrimResolver(propsAExcluir),
					Formatting = Formatting.None
				};
				var lista = new List<VtasPVCtlRendDetalleMpDto>
				{
					item
				};
				string json = JsonConvert.SerializeObject(lista, settings);
				return json;
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
		void ObtenerConceptoValor(VtasPVCtlRendDetalleMpDto source, ConceptoValorDesdeCorreccionVtaPVDto detalle, string ins_id, string ins_des)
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
					var modelBA = new MedioDePagoMpBAModel()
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
		private void CargarDatosIniciales(FiltroCorreccionValoresMPModel model)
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
		private string NormalizarJsonArray(string json)
		{
			return string.IsNullOrWhiteSpace(json) || json.Trim() == "{}"
				? "[]"
				: json;
		}
		#endregion

		#region Clases
		public class CuponNoEncontradoMPModel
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

		public class CuponMPModel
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

		public class CierreMPModel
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
		public class TransaccionMPModel
		{
			[JsonProperty("caja_ca")]
			public string caja_ca { get; set; } = string.Empty;

			[JsonProperty("caja_ca_nom")]
			public string caja_ca_nom { get; set; } = string.Empty;

			[JsonProperty("caja_mp")]
			public decimal caja_mp { get; set; }

			[JsonProperty("comision")]
			public decimal comision { get; set; }

			[JsonProperty("comision_cuotas")]
			public decimal comision_cuotas { get; set; }

			[JsonProperty("comision_sin_iva")]
			public decimal comision_sin_iva { get; set; }

			[JsonProperty("cuota")]
			public int cuota { get; set; }

			[JsonProperty("dto")]
			public decimal dto { get; set; }

			[JsonProperty("emisor")]
			public string emisor { get; set; } = string.Empty;

			[JsonProperty("fecha")]
			public string fecha { get; set; } = string.Empty;

			[JsonProperty("fecha_acre")]
			public string fecha_acre { get; set; } = string.Empty;

			[JsonProperty("importe")]
			public decimal? importe { get; set; }

			[JsonProperty("local_ca")]
			public string local_ca { get; set; } = string.Empty;

			[JsonProperty("local_mp")]
			public string local_mp { get; set; } = string.Empty;

			[JsonProperty("local_mp_nom")]
			public string local_mp_nom { get; set; } = string.Empty;

			[JsonProperty("n_ident")]
			public string n_ident { get; set; } = string.Empty;

			[JsonProperty("neto")]
			public decimal? neto { get; set; }

			[JsonProperty("neto_ok")]
			public decimal? neto_ok { get; set; }

			[JsonProperty("ope")]
			public string ope { get; set; } = string.Empty;

			[JsonProperty("ope_medio")]
			public string ope_medio { get; set; } = string.Empty;

			[JsonProperty("ope_medio_tipo")]
			public string ope_medio_tipo { get; set; } = string.Empty;

			[JsonProperty("ope_tipo")]
			public string ope_tipo { get; set; } = string.Empty;

			[JsonProperty("pagador")]
			public string pagador { get; set; } = string.Empty;

			[JsonProperty("plataforma")]
			public string plataforma { get; set; } = string.Empty;

			[JsonProperty("tags")]
			public string tags { get; set; } = string.Empty;

			[JsonProperty("terminal")]
			public string terminal { get; set; } = string.Empty;

		}
		#endregion
	}
}
