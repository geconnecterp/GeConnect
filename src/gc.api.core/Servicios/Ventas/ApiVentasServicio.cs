using gc.api.core.Constantes;
using gc.api.core.Contratos.Servicios;
using gc.api.core.Entidades;
using gc.api.core.Interfaces.Datos;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Dtos.Ventas;
using gc.infraestructura.Dtos.Ventas.Request;
using gc.infraestructura.Dtos.Ventas.Request.Sorteo;
using Microsoft.Data.SqlClient;

namespace gc.api.core.Servicios
{
	public class ApiVentasServicio : Servicio<EntidadBase>, IApiVentasServicio
	{
		public ApiVentasServicio(IUnitOfWork uow) : base(uow)
		{
		}

		public List<VtasPVCtlProcesoDto> ObtenerVtasPVCtlProcesosLista(string adm_id)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_PROCESOS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_id", adm_id),
			 };

			var result = _repository.EjecutarLstSpExt<VtasPVCtlProcesoDto>(sp, ps, true);
			return result;
		}

		public List<VtasPVCtlCierresDto> ObtenerVtasPVCtlCierresLista(string caja_nro_proceso)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_CIERRES;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", caja_nro_proceso),
			 };

			var result = _repository.EjecutarLstSpExt<VtasPVCtlCierresDto>(sp, ps, true);
			return result;
		}

		public List<VtasPVCtlRendDto> ObtenerVtasPVCtlRendLista(string caja_nro_proceso, int caja_nro_cierre)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_REND;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", caja_nro_cierre),
			 };

			var result = _repository.EjecutarLstSpExt<VtasPVCtlRendDto>(sp, ps, true);
			return result;
		}

		public List<VtasPVCtlRendDetalleDto> ObtenerVtasPVCtlRendDetalleLista(string caja_nro_proceso, int caja_nro_cierre, int caja_nro_rend, string tcf_id)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_REND_DETALLE;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", caja_nro_cierre),
				new SqlParameter("@caja_nro_rend", caja_nro_rend),
				new SqlParameter("@tcf_id", tcf_id),
			 };

			var result = _repository.EjecutarLstSpExt<VtasPVCtlRendDetalleDto>(sp, ps, true);
			return result;
		}

		public RespuestaDto CargaCtlNuevoItemDetalle(CargaCtlNuevoItemDetalleRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_NUEVO;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
				new SqlParameter("@caja_nro_rend", request.caja_nro_rend),
				new SqlParameter("@tcf_id", request.tcf_id),
				new SqlParameter("@nuevo_tcf", request.nuevo_tcf),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al cargar ctl detalle"
				};
			}
		}

		public RespuestaDto GuardarCtlDetalle(GuardarCtlDetalleRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_GUARDAR;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
				new SqlParameter("@caja_nro_rend", request.caja_nro_rend),
				new SqlParameter("@tcf_id", request.tcf_id),
				new SqlParameter("@json_rend", request.json_rend),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
				new SqlParameter("@app", request.app),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al guardar ctl detalle"
				};
			}
		}

		public RespuestaDto ConfirmarCtlArqueo(ConfirmarCtlArqueoRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_CONFIRMAR;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
				new SqlParameter("@caja_nro_rend", request.caja_nro_rend),
				new SqlParameter("@tcf_id", request.tcf_id),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al guardar ctl detalle"
				};
			}
		}

		public RespuestaDto AnularCtlArqueo(AnularCtlArqueoRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_ANULAR;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
				new SqlParameter("@caja_nro_rend", request.caja_nro_rend),
				new SqlParameter("@tcf_id", request.tcf_id),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al guardar ctl detalle"
				};
			}
		}

		public RespuestaDto AgregarMedioDePago(AgregarMedioDePagoRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_NUEVO;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
				new SqlParameter("@caja_nro_rend", request.caja_nro_rend),
				new SqlParameter("@tcf_id", request.tcf_id),
				new SqlParameter("@nuevo_tcf", request.nuevo_tcf),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al guardar ctl detalle"
				};
			}
		}

		public RespuestaDto ConfirmacionContable(ConfirmacionContableRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_CCB;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al guardar ctl detalle"
				};
			}
		}

		public List<VtasPVCtlEntregaDto> ObtenerVtasPVCtlEntregaLista(string adm_id, char estado)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_ENTREGAS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_id", adm_id),
				new SqlParameter("@estado", estado),
			 };

			var result = _repository.EjecutarLstSpExt<VtasPVCtlEntregaDto>(sp, ps, true);
			return result;
		}

		public List<VtasPVCtlEntregaRendDto> ObtenerVtasPVCtlEntregaRendLista(string ent_compte)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_ENTREGAS_REND;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@ent_compte", ent_compte),
			 };

			var result = _repository.EjecutarLstSpExt<VtasPVCtlEntregaRendDto>(sp, ps, true);
			return result;
		}

		public RespuestaDto ConfirmarCtlEntrega(ConfirmarCtlEntregaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_ENTREGAS_CONFIRMAR;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@ent_compte", request.ent_compte),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al confirmar ctl entrega"
				};
			}
		}

		public RespuestaDto AnularCtlEntrega(AnularCtlEntregaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_ENTREGAS_ANULAR;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@ent_compte", request.ent_compte),
				new SqlParameter("@adm_id", request.adm_id),
				new SqlParameter("@usu_id", request.usu_id),
			};

			var result = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (result != null && result.Count > 0)
			{
				return result[0];
			}
			else
			{
				return new RespuestaDto()
				{
					resultado = -1,
					resultado_msj = "Error al confirmar ctl entrega"
				};
			}
		}

		public List<AnaVtaMesDto> ObtenerAnaVtaMesLista(AnaVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AV_MES;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaVtaMesDto>(sp, ps, true);
			return result;
		}

		public List<ImportFiservFileResultDto> ImportarFiservFile(ImportFiservFileResultRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_FISERV_FILE;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@fecha", request.fecha),
				new SqlParameter("@json_t", request.json_t),
			 };

			var result = _repository.EjecutarLstSpExt<ImportFiservFileResultDto>(sp, ps, true);
			return result;
		}

		public List<ImportMPFileResultDto> ImportarMpFile(ImportMPFileResultRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_PV_CTL_MP_FILE;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@fecha", request.fecha),
				new SqlParameter("@json_t", request.json_t),
			 };

			var result = _repository.EjecutarLstSpExt<ImportMPFileResultDto>(sp, ps, true);
			return result;
		}

		public List<AnaVtaMesDetalleDiarioDto> ObtenerAnaVtaMesDetalleDiaLista(AnaVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AV_DIAS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaVtaMesDetalleDiarioDto>(sp, ps, true);
			return result;
		}

		public List<AnaVtaMesDetalleHoraDto> ObtenerAnaVtaMesDetalleHoraLista(AnaVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AV_DIAS_HORA;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaVtaMesDetalleHoraDto>(sp, ps, true);
			return result;
		}

		public List<AnaVtaMesDetalleSucursalDto> ObtenerAnaVtaMesDetalleSucursalLista(AnaVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AV_ADM;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaVtaMesDetalleSucursalDto>(sp, ps, true);
			return result;
		}

		public List<AnaVtaMesDetalleAnualDto> ObtenerAnaVtaMesDetalleAnualLista(AnaVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AV_ANUAL;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
			 };

			var result = _repository.EjecutarLstSpExt<AnaVtaMesDetalleAnualDto>(sp, ps, true);
			return result;
		}

		public List<AnaVtaMesDetalleCierreDto> ObtenerAnaVtaMesDetalleCierreLista(AnaVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AV_CIERRES;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaVtaMesDetalleCierreDto>(sp, ps, true);
			return result;
		}

		public List<AnaValDeVtaMesDto> ObtenerAnaDeValDeVtaMesLista(AnaDeValDeVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AVALORES_MES;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaValDeVtaMesDto>(sp, ps, true);
			return result;
		}

		public List<AnaValDeVtaDetDiarioDto> ObtenerAnaDeValDeVtaDetDiarioLista(AnaDeValDeVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AVALORES_DIAS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaValDeVtaDetDiarioDto>(sp, ps, true);
			return result;
		}

		public List<AnaValDeVtaDetPVDto> ObtenerAnaDeValDeVtaDetPVLista(AnaDeValDeVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AVALORES_DIAS_PV;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaValDeVtaDetPVDto>(sp, ps, true);
			return result;
		}

		public List<AnaValDeVtaDetCBDto> ObtenerAnaDeValDeVtaDetCBLista(AnaDeValDeVtaMesRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_E_AVALORES_CB;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@adm_list", request.adm_list),
				new SqlParameter("@desde", request.desde),
				new SqlParameter("@hasta", request.hasta),
			 };

			var result = _repository.EjecutarLstSpExt<AnaValDeVtaDetCBDto>(sp, ps, true);
			return result;
		}

		public List<SorteoCargaListaDto> ObtenerSorteoLista(SorteoCargaListaRequest req)
		{
			var sp = Constantes.ConstantesGC.StoredProcedures.SP_SORTEOS_LISTA;

			var ps = new List<SqlParameter>();

			if (req.Desde != default && req.Hasta != default)
			{
				ps.Add(new SqlParameter("@desde", req.Desde));
				ps.Add(new SqlParameter("@hasta", req.Hasta));
			}
			else
			{
				ps.Add(new SqlParameter("@f", false));
			}

			ps.Add(new SqlParameter("@registros", req.Registros));
			ps.Add(new SqlParameter("@pagina", req.Pagina));

			foreach (var p in ps)
			{
				Console.WriteLine($"{p.ParameterName} = {p.Value}");
			}

			var pedidos = _repository.EjecutarLstSpExt<SorteoCargaListaDto>(sp, ps, true);

			return pedidos;
		}

		public List<SorteoCargaDatosDto> ObtenerSorteoCargaDatos(string so_sorteo)
		{
			var sp = ConstantesGC.StoredProcedures.SP_SORTEOS_DATOS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@so_sorteo", so_sorteo),
			 };

			var result = _repository.EjecutarLstSpExt<SorteoCargaDatosDto>(sp, ps, true);
			return result;
		}

		public List<SorteoCargaAdmDto> ObtenerSorteoCargaAdm(string so_sorteo)
		{
			var sp = ConstantesGC.StoredProcedures.SP_SORTEOS_ADM;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@so_sorteo", so_sorteo),
			 };

			var result = _repository.EjecutarLstSpExt<SorteoCargaAdmDto>(sp, ps, true);
			return result;
		}
		public List<SorteoCargaProdDto> ObtenerSorteoCargaProd(string so_sorteo)
		{
			var sp = ConstantesGC.StoredProcedures.SP_SORTEOS_PROD;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@so_sorteo", so_sorteo),
			 };

			var result = _repository.EjecutarLstSpExt<SorteoCargaProdDto>(sp, ps, true);
			return result;
		}

		public RespuestaDto ConfirmarSorteo(ConfirmarSorteoRequest req)
		{
			var sp = Constantes.ConstantesGC.StoredProcedures.SP_SORTEOS_CONFIRMA;

			var ps = new List<SqlParameter>() {
				new("@abm", req.abm),
				new("@so_sorteo", req.so_sorteo),
				new("@so_desc", req.so_desc),
				new("@so_desde", req.so_desde),
				new("@so_hasta", req.so_hasta),
				new("@cta_id", req.cta_id),
				new("@so_participan", req.so_participan),
				new("@so_inclusion_acumula", req.so_inclusion_acumula),
				new("@so_inclusion_tipo", req.so_inclusion_tipo),
				new("@so_inclusion_valor", req.so_inclusion_valor),
				new("@json_p", req.json_p),
				new("@json_a", req.json_a),
				new("@usu_id", req.usu_id),
				new("@adm_id", req.adm_id),
				};


			var respuesta = _repository.EjecutarLstSpExt<RespuestaDto>(sp, ps, true);
			if (respuesta.Count == 0)
			{
				return new RespuestaDto() { resultado = -1, resultado_msj = "No se Recepcionó respuesta del proceso." };
			}
			return respuesta[0];
		}

		public List<SorteoComptesDto> ObtenerSorteoComptesLista(SorteoCompteRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_SORTEOS_COMPTES;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@so_sorteo", request.so_sorteo),
			 };

			var result = _repository.EjecutarLstSpExt<SorteoComptesDto>(sp, ps, true);
			return result;
		}

		public List<SorteoAnalisisProdDto> ObtenerSorteoAnalisisProdLista(SorteoAnalisisProdRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_SORTEOS_ANALISIS_PROD;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@so_sorteo", request.so_sorteo),
				new SqlParameter("@adm_id", request.adm_id),
			 };

			var result = _repository.EjecutarLstSpExt<SorteoAnalisisProdDto>(sp, ps, true);
			return result;
		}

		public List<CajaProcesoListaDto> ObtenerCajaProcesoLista(CajaProcesoListaRequest req)
		{
			var sp = Constantes.ConstantesGC.StoredProcedures.SP_VTAS_REPO_PROCESOS;

			var ps = new List<SqlParameter>();

			if (req.Desde != default && req.Hasta != default)
			{
				ps.Add(new SqlParameter("@desde", req.Desde));
				ps.Add(new SqlParameter("@hasta", req.Hasta));
			}
			else
			{
				ps.Add(new SqlParameter("@f", false));
			}

			if (req.adm_list != null && req.adm_list != "")
			{
				ps.Add(new SqlParameter("@adm_list", req.adm_list));
			}
			else
			{
				ps.Add(new SqlParameter("@adm_list", string.Empty));
			}

			ps.Add(new SqlParameter("@registros", req.Registros));
			ps.Add(new SqlParameter("@pagina", req.Pagina));

			foreach (var p in ps)
			{
				Console.WriteLine($"{p.ParameterName} = {p.Value}");
			}

			var procesos = _repository.EjecutarLstSpExt<CajaProcesoListaDto>(sp, ps, true);

			return procesos;
		}

		public List<CajaProcesoCierresListaDto> ObtenerCajaProcesoCierresLista(string caja_nro_proceso)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_PROCESOS_CIERRES;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", caja_nro_proceso),
			};

			var result = _repository.EjecutarLstSpExt<CajaProcesoCierresListaDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaResumenDto> ObtenerRepoVtaResumen(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_RESUMEN;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaResumenDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaRendicionDto> ObtenerRepoVtaRendicion(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_RENDICION;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaRendicionDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaRendicionDetalleDto> ObtenerRepoVtaRendicionDetalle(RepoVtaDetRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_RENDICION_DETALLE;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
				new SqlParameter("@tcf_id", request.tcf_id),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaRendicionDetalleDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaCtaCteDto> ObtenerRepoVtaCtaCte(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_CTACTE;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaCtaCteDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaCobranzaDto> ObtenerRepoVtaCobranza(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_COBRANZAS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaCobranzaDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaAnticipoDto> ObtenerRepoVtaAnticipo(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_ANTICIPOS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaAnticipoDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaCreditoUsadoDto> ObtenerRepoVtaCreditoUsado(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_CREDITOS_USADOS;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaCreditoUsadoDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaNCDto> ObtenerRepoVtaNC(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_NC;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaNCDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaNDDto> ObtenerRepoVtaND(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_ND;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaNDDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaCambioValoresDto> ObtenerRepoVtaCambioValores(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_CAMBIO_VALORES;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaCambioValoresDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaZDto> ObtenerRepoVtaZ(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_Z;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaZDto>(sp, ps, true);
			return result;
		}

		public List<RepoVtaAnaliticoOperacionesDto> ObtenerRepoVtaAnaliticoOperaciones(RepoVtaRequest request)
		{
			var sp = ConstantesGC.StoredProcedures.SP_VTAS_REPO_Analitico_Operaciones;

			var ps = new List<SqlParameter>()
			{
				new SqlParameter("@caja_nro_proceso", request.caja_nro_proceso),
				new SqlParameter("@caja_nro_cierre", request.caja_nro_cierre),
			};

			var result = _repository.EjecutarLstSpExt<RepoVtaAnaliticoOperacionesDto>(sp, ps, true);
			return result;
		}
	}
}
