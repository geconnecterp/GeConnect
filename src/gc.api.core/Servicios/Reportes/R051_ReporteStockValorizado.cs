using gc.api.core.Contratos.Servicios;
using gc.api.core.Contratos.Servicios.Reportes;
using gc.api.core.Entidades;
using gc.api.core.Interfaces.Datos;
using gc.infraestructura.Core.Exceptions;
using gc.infraestructura.Dtos.Consultas.ConsCertNoRetNoPercep;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Dtos.Mstk;
using gc.infraestructura.Dtos.Mstk.Request;
using gc.infraestructura.EntidadesComunes.Options;
using gc.infraestructura.Helpers;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Globalization;
using static gc.infraestructura.Helpers.GridHelper;

namespace gc.api.core.Servicios.Reportes
{
	public class R051_ReporteStockValorizado : Servicio<EntidadBase>, IGeneradorReporte
	{
		private readonly IConsultaServicio _consultaServicio;

		private readonly EmpresaGeco _empresaGeco;
		private readonly List<string> _titulos;
		private readonly List<string> _campos;
		private readonly ILogger _logger;

		public R051_ReporteStockValorizado(IUnitOfWork uow, IConsultaServicio consulta, IFinancieroServicio financieroServicio,
											IOptions<EmpresaGeco> empresa, ICuentaServicio consultaSv, ILogger logger) : base(uow)
		{
			_consultaServicio = consulta;

			_empresaGeco = empresa.Value;
			_titulos = ["Codigo", "Producto", "Stock", "Precio Costo", "Valorizacion", "% Total"];
			_campos = ["Codigo", "Producto", "Stock", "PrecioCosto", "Valoración", "PorcTotal"];
			_logger = logger;
		}

		public string Generar(ReporteSolicitudDto solicitud)
		{
			float[] anchos;

			PdfWriter? writer = null;
			Document pdf;

			try
			{
				var ms = new MemoryStream();
				#region Obteniendo registros desde la base de datos
				string tit;
				int agrp;
				List<ProductoStkDto> registros = ObtenerDatos(solicitud, out tit, out agrp);

				solicitud.Titulo = tit;
				//solicitud.SubTitulo = ObtenerSubtitulo(registros);
				GenerarStockValorizado(registros);

				//hago el modelo de dato aca ya que necesito los datos de la cuenta
				var regs = registros.Select(x => new
				{

				}).ToList();

				#endregion
				#region Scripts PDF
				#region instanciamos el pdf
				pdf = HelperPdf.GenerarInstanciaAndInit(ref writer, out ms, HojaSize.A4, true);

				// Agregar el evento de pie de página
				writer.PageEvent = new CustomPdfPageEventHelper(solicitud.Observacion);

				var logo = HelperPdf.CargaLogo(solicitud.LogoPath, 20, pdf.PageSize.Height - 10, 20);

				#endregion
				//****=============================****/
				//****  CAMBIAR ANCHOS DE COLUMNAS ****
				//****=============================****/
				anchos = [70f, 30f];

				var chico = HelperPdf.FontChicoPredeterminado();
				var normal = HelperPdf.FontNormalPredeterminado();
				var normalBold = HelperPdf.FontNormalPredeterminado(true);
				var titulo = HelperPdf.FontTituloPredeterminado();
				var tituloBig = HelperPdf.FontTituloBigBoldPredeterminado();
				var subtitulo = HelperPdf.FontSubtituloPredeterminado();

				#region Generación de Cabecera               

				PdfPTable tabla = GeneraCabeceraPDF2_NoFecha(solicitud, chico, titulo, tituloBig, logo, _empresaGeco);

				// Convertir la tabla en un Phrase
				Phrase phrase = [tabla];

				// Crear el HeaderFooter con el Phrase que contiene la tabla
				HeaderFooter header = new(phrase, false)
				{
					Alignment = Element.ALIGN_TOP,
					BorderWidth = 0,
				};

				pdf.Header = header;
				#endregion

				pdf.Open();

				#region Lista 
				HelperPdf.CargarProductosParaRptDeStkValor(pdf, registros, agrp, chico, normalBold);
				#endregion

				pdf.Close();
				#endregion

				return Convert.ToBase64String(ms.ToArray());

			}
			catch (NegocioException)
			{
				throw;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error en R031");
				throw new NegocioException("Se produjo un error al intentar generar el Reporte de Extracto Bancario. Para mayores datos ver el log.");
			}
		}

		public static bool GetBoolParam(IDictionary<string, string> parametros, string clave, bool valorPorDefecto = false)
		{
			if (parametros == null || !parametros.TryGetValue(clave, out var valor) || string.IsNullOrWhiteSpace(valor))
				return valorPorDefecto;

			return bool.TryParse(valor, out var resultado) ? resultado : valorPorDefecto;
		}

		private List<ProductoStkDto> ObtenerDatos(ReporteSolicitudDto solicitud, out string titulo, out int agrupador)
		{
			var lSuc_str = solicitud.Parametros.GetValueOrDefault("lSuc", "")?.ToString() ?? "";
			var lDep_str = solicitud.Parametros.GetValueOrDefault("lDep", "")?.ToString() ?? "";
			var lProv_str = solicitud.Parametros.GetValueOrDefault("lProv", "")?.ToString() ?? "";
			var lFam_str = solicitud.Parametros.GetValueOrDefault("lFam", "")?.ToString() ?? "";
			var lRub_str = solicitud.Parametros.GetValueOrDefault("lRub", "")?.ToString() ?? "";

			var lSuc_lst = lSuc_str.Trim().Length == 0 ? [] : lSuc_str.Split(',').ToList();
			var lDep_lst = lDep_str.Trim().Length == 0 ? [] : lDep_str.Split(',').ToList();
			var lProv_lst = lProv_str.Trim().Length == 0 ? [] : lProv_str.Split(',').ToList();
			var lFam_lst = lFam_str.Trim().Length == 0 ? [] : lFam_str.Split(',').ToList();
			var lRub_lst = lRub_str.Trim().Length == 0 ? [] : lRub_str.Split(',').ToList();

			cant_Dep = lDep_lst.Count;
			cant_Suc = lSuc_lst.Count;
			cant_Fam = lFam_lst.Count;
			cant_Rub = lRub_lst.Count;
			cant_Prov = lProv_lst.Count;

			var chkStkPos = GetBoolParam(solicitud.Parametros, "chkStkPos");
			var chkStkCero = GetBoolParam(solicitud.Parametros, "chkStkCero");
			var chkStkNeg = GetBoolParam(solicitud.Parametros, "chkStkNeg");
			var chkEstAct = GetBoolParam(solicitud.Parametros, "chkEstAct");
			var chkEstDisc = GetBoolParam(solicitud.Parametros, "chkEstDisc");
			var chkCostoRepo = GetBoolParam(solicitud.Parametros, "chkCostoRepo");

			var agrp = solicitud.Parametros.GetValueOrDefault("agrupador", "")?.ToString() ?? null;

			agrupador = Convert.ToInt32(agrp);
			titulo = ObtenerTitulo(agrupador);

			return _consultaServicio.ConsultarProductoStkValor(new ConsultarStockValorizadoRequest()
			{
				lSuc = lSuc_lst,
				lDep = lDep_lst,
				lProv = lProv_lst,
				lFam = lFam_lst,
				lRub = lRub_lst,
				chkStkPos = chkStkPos,
				chkStkCero = chkStkCero,
				chkStkNeg = chkStkNeg,
				chkEstAct = chkEstAct,
				chkEstDisc = chkEstDisc,
				chkCostoRepo = chkCostoRepo,
				agrupador = Convert.ToInt32(agrp),
				Registros = 999999999,
				Pagina = 1
			});
		}

		private static int cant_Suc = 0;
		private static int cant_Dep = 0;
		private static int cant_Prov = 0;
		private static int cant_Fam = 0;
		private static int cant_Rub = 0;

		private void GenerarStockValorizado(List<ProductoStkDto> lista)
		{
			if (lista == null || lista.Count == 0)
				return;
			var stkValorizado = lista.Sum(x => x.stk_val) ?? 0;
			if (stkValorizado == 0)
				return;
			foreach (var item in lista)
			{
				item.stk_val_calculado = item.stk_val / stkValorizado;
			}
		}

		private static string ObtenerTitulo(int agrpr)
		{
			switch (agrpr)
			{
				case 0:
					return "Listado de Stock de Valorizado Sin Agrupar";
				case 1:
					return "Listado de Stock de Valorizado Por Sector";
				case 2:
					return "Listado de Stock de Valorizado Por Rubros x Grupo";
				case 3:
					return "Listado de Stock de Valorizado Por Rubro";
				case 4:
					return "Listado de Stock de Valorizado Por Proveedor";
				default:
					return "Listado de Stock de Valorizado Sin Agrupar";
			}
		}

		private static string ObtenerSubtitulo(List<ProductoStkDto> registros)
		{
			var subTit = string.Empty;
			if (registros == null || registros.Count == 0)
				return subTit;
			var proveedores = cant_Prov > 0
				? string.Join(",", registros.GroupBy(x => x.cta_id).Select(g => g.First().cta_denominacion).ToList())
				: "Todos";
			var rubros = cant_Rub > 0
				? string.Join(",", registros.GroupBy(x => x.rub_id).Select(g => g.First().rub_desc).ToList())
				: "Todos";
			var depositos = registros.First().titulo_repo;
			subTit = $"Depósitos: {depositos}\nProveedor: {proveedores}\nRubros: {rubros}";
			return subTit;
		}

		public string GenerarTxt(ReporteSolicitudDto solicitud)
		{
			#region Obteniendo registros desde la base de datos
			string tit;
			int agrp;
			List<ProductoStkDto> registros = ObtenerDatos(solicitud, out tit, out agrp);

			if (registros == null || registros.Count == 0)
			{
				throw new NegocioException($"No se encontraron registros.");
			}
			var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
			nfi.NumberDecimalSeparator = ".";
			nfi.NumberGroupSeparator = ",";

			switch (agrp)
			{
				case 0:
					var regs = registros.Select(x => new
					{
						Codigo = x.p_id,
						Producto = x.p_desc,
						Stock = !x.PermiteDecimales ? x.stk.ToString("N0", nfi) : x.stk.ToString("N2", nfi),
						PrecioCosto = GridHelper.FormatearPrecio(x.p_pcosto, TipoPrecio.Costo),
						Valoración = x.stk_val,
						PorcTotal = x.porc_rub.HasValue ? x.porc_rub.Value.ToString("N2") : ""
					}).ToList();
					return GeneraTXT(regs, _campos, "en-US", "dd/MM/yyyy");
				case 1:
					var regs1 = registros.Select(x => new
					{
						Id = x.sec_id,
						GrupoSec = x.sec_desc,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraTXT(regs1, ["Id", "GrupoSec", "Valorizacion", "PorcTotal"] , "en-US", "dd/MM/yyyy");
				case 2:
					var regs2 = registros.Select(x => new
					{
						Id = x.rubg_id,
						GrupoRubro = x.rubg_desc,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraTXT(regs2, ["Id", "GrupoRubro", "Valorizacion", "PorcTotal"], "en-US", "dd/MM/yyyy");
				case 3:
					var regs3 = registros.Select(x => new
					{
						Id = x.rub_id,
						Rubro = x.rub_desc,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraTXT(regs3, ["Id", "Rubro", "Valorizacion", "PorcTotal"], "en-US", "dd/MM/yyyy");
				case 4:
					var regs4 = registros.Select(x => new
					{
						Id = x.cta_id,
						Prov = x.cta_denominacion,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraTXT(regs4, ["Id", "Prov", "Valorizacion", "PorcTotal"], "en-US", "dd/MM/yyyy");
				default:
					throw new NegocioException($"Agrupación no soportada: {agrp}");
			}
			#endregion
		}

		public string GenerarXls(ReporteSolicitudDto solicitud)
		{
			#region Obteniendo registros desde la base de datos
			string tit;
			int agrp;
			List<ProductoStkDto> registros = ObtenerDatos(solicitud, out tit, out agrp);

			if (registros == null || registros.Count == 0)
			{
				throw new NegocioException($"No se encontraron registros.");
			}
			var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
			nfi.NumberDecimalSeparator = ".";
			nfi.NumberGroupSeparator = ",";

			switch (agrp)
			{
				case 0:
					var regs = registros.Select(x => new
					{
						Codigo = x.p_id,
						Producto = x.p_desc,
						Stock = !x.PermiteDecimales ? x.stk.ToString("N0", nfi) : x.stk.ToString("N2", nfi),
						PrecioCosto = GridHelper.FormatearPrecio(x.p_pcosto, TipoPrecio.Costo),
						Valoración = x.stk_val,
						PorcTotal = x.porc_rub.HasValue ? x.porc_rub.Value.ToString("N2") : ""
					}).ToList();
					return GeneraFileXLS(regs, _titulos, _campos, formatoFecha: "dd/MM/yyyy");
					//return GeneraTXT(regs, _campos, "en-US", "dd/MM/yyyy");
				case 1:
					var regs1 = registros.Select(x => new
					{
						Id = x.sec_id,
						GrupoSec = x.sec_desc,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraFileXLS(regs1, ["Id", "Sector", "Valorizacion", "PorcTotal"], ["Id", "GrupoSec", "Valorizacion", "PorcTotal"], formatoFecha: "dd/MM/yyyy");
				case 2:
					var regs2 = registros.Select(x => new
					{
						Id = x.rubg_id,
						GrupoRubro = x.rubg_desc,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraFileXLS(regs2, ["Id", "GrupoRubro", "Valorizacion", "PorcTotal"], ["Id", "GrupoRubro", "Valorizacion", "PorcTotal"], formatoFecha: "dd/MM/yyyy");
				case 3:
					var regs3 = registros.Select(x => new
					{
						Id = x.rub_id,
						Rubro = x.rub_desc,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraFileXLS(regs3, ["Id", "Rubro", "Valorizacion", "PorcTotal"], ["Id", "Rubro", "Valorizacion", "PorcTotal"], formatoFecha: "dd/MM/yyyy");
				case 4:
					var regs4 = registros.Select(x => new
					{
						Id = x.cta_id,
						Prov = x.cta_denominacion,
						Valorizacion = !x.stk_val.HasValue ? "0" : x.stk_val.Value.ToString("N2", nfi),
						PorcTotal = x.porc_total.HasValue ? x.porc_total.Value.ToString("N2") : ""
					}).ToList();
					return GeneraFileXLS(regs4, ["Id", "Prov", "Valorizacion", "PorcTotal"], ["Id", "Prov", "Valorizacion", "PorcTotal"], formatoFecha: "dd/MM/yyyy");
				default:
					throw new NegocioException($"Agrupación no soportada: {agrp}");
			}

			//hago el modelo de dato aca ya que necesito los datos de la cuenta
			//var regs = registros.Select(x => new
			//{
			//	Codigo = x.p_id,
			//	Producto = x.p_desc,
			//	Stock = !x.PermiteDecimales ? x.stk.ToString("N0", nfi) : x.stk.ToString("N2", nfi),
			//	PrecioCosto = GridHelper.FormatearPrecio(x.p_pcosto, TipoPrecio.Costo),
			//	Valoración = x.stk_val,
			//	PorcTotal = x.porc_rub.HasValue ? x.porc_rub.Value.ToString("N2") : ""
			//}).ToList();

			#endregion

			//return GeneraFileXLS(regs, _titulos, _campos, formatoFecha: "dd/MM/yyyy");
		}


	}
}
