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
using System.Text;
using ClosedXML.Excel;

namespace gc.api.core.Servicios.Reportes
{
	public class R050_ReporteStock : Servicio<EntidadBase>, IGeneradorReporte
	{
		private readonly IConsultaServicio _consultaServicio;

		private readonly EmpresaGeco _empresaGeco;
		private readonly List<string> _titulos;
		private readonly List<string> _campos;
		private readonly ILogger _logger;

		public R050_ReporteStock(IUnitOfWork uow, IConsultaServicio consulta, IFinancieroServicio financieroServicio,
											IOptions<EmpresaGeco> empresa, ICuentaServicio consultaSv, ILogger logger) : base(uow)
		{
			_consultaServicio = consulta;

			_empresaGeco = empresa.Value;
			_titulos = ["Código", "Cód. Barra", "Descripción", "Cod. Prov.", "Ult. Mov.", "Ult. Recep.", "Ref. P", "Unid. Pres.", "Conteo", "Stock", "Diferencia"];
			_campos = ["Codigo", "Barra", "Descripcion", "Prov", "UltMov", "UltRec", "RefP", "UnidPres", "Conteo", "Stock", "Dif"];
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
				solicitud.SubTitulo = ObtenerSubtitulo(registros);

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
				HelperPdf.CargarProductosParaRptDeStk(pdf, registros, agrp, chico, normalBold);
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

			var agrp = solicitud.Parametros.GetValueOrDefault("agrupador", "")?.ToString() ?? null;

			titulo = $"Listado de Stock de Productos";
			agrupador = Convert.ToInt32(agrp);

			return _consultaServicio.ConsultarProductoStk(new ConsultarStockRequest()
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
			string tit;
			int agrp;
			List<ProductoStkDto> registros = ObtenerDatos(solicitud, out tit, out agrp);

			if (registros == null || registros.Count == 0)
			{
				throw new NegocioException("No se encontraron registros.");
			}

			var cultura = CultureInfo.GetCultureInfo("en-US");
			var contenido = new StringBuilder();

			Func<ProductoStkDto, string>? selectorClave = null;
			Func<ProductoStkDto, string>? selectorDescripcion = null;
			string? tituloAgrupador = null;

			switch (agrp)
			{
				case 1:
					selectorClave = x => x.sec_id ?? string.Empty;
					selectorDescripcion = x => x.sec_desc ?? string.Empty;
					tituloAgrupador = "Sector";
					break;

				case 2:
					selectorClave = x => x.rubg_id ?? string.Empty;
					selectorDescripcion = x => x.rubg_desc ?? string.Empty;
					tituloAgrupador = "Grupo de Rubros";
					break;

				case 3:
					selectorClave = x => x.rub_id ?? string.Empty;
					selectorDescripcion = x => x.rub_desc ?? string.Empty;
					tituloAgrupador = "Rubro";
					break;

				case 4:
					selectorClave = x => x.cta_id ?? string.Empty;
					selectorDescripcion = x => x.cta_denominacion ?? string.Empty;
					tituloAgrupador = "Proveedor";
					break;
			}

			if (selectorClave == null || selectorDescripcion == null || string.IsNullOrWhiteSpace(tituloAgrupador))
			{
				AgregarRegistrosTxt(contenido, registros, null, null, cultura);
			}
			else
			{
				var grupos = registros
					.GroupBy(selectorClave)
					.OrderBy(x => x.Key);

				foreach (var grupo in grupos)
				{
					var primerRegistro = grupo.First();

					AgregarRegistrosTxt(
						contenido,
						grupo,
						tituloAgrupador,
						selectorDescripcion(primerRegistro),
						cultura);
				}
			}

			return ConvertirTXT2B64(contenido);
		}

		public string GenerarXls(ReporteSolicitudDto solicitud)
		{
			#region Obteniendo registros desde la base de datos
			string tit;
			int agrp;
			List<ProductoStkDto> registros = ObtenerDatos(solicitud, out tit, out agrp);

			if (registros == null || registros.Count == 0)
			{
				throw new NegocioException("No se encontraron registros.");
			}

			#endregion

			return GenerarXlsAgrupado(registros, agrp);
		}

		private string GenerarXlsAgrupado(List<ProductoStkDto> registros, int agrupador)
		{
			using var workbook = new XLWorkbook();

			var worksheet = workbook.Worksheets.Add("Stock");

			Func<ProductoStkDto, string>? selectorClave = null;
			Func<ProductoStkDto, string>? selectorDescripcion = null;
			string? tituloAgrupador = null;

			switch (agrupador)
			{
				case 1:
					selectorClave = x => x.sec_id ?? string.Empty;
					selectorDescripcion = x => x.sec_desc ?? string.Empty;
					tituloAgrupador = "Sector";
					break;

				case 2:
					selectorClave = x => x.rubg_id ?? string.Empty;
					selectorDescripcion = x => x.rubg_desc ?? string.Empty;
					tituloAgrupador = "Grupo de Rubros";
					break;

				case 3:
					selectorClave = x => x.rub_id ?? string.Empty;
					selectorDescripcion = x => x.rub_desc ?? string.Empty;
					tituloAgrupador = "Rubro";
					break;

				case 4:
					selectorClave = x => x.cta_id ?? string.Empty;
					selectorDescripcion = x => x.cta_denominacion ?? string.Empty;
					tituloAgrupador = "Proveedor";
					break;
			}

			var fila = 1;

			if (selectorClave == null || selectorDescripcion == null || string.IsNullOrWhiteSpace(tituloAgrupador))
			{
				AgregarGrupoXls(
					worksheet,
					ref fila,
					registros,
					null,
					null);
			}
			else
			{
				var grupos = registros
					.GroupBy(selectorClave)
					.OrderBy(x => x.Key);

				foreach (var grupo in grupos)
				{
					var primerRegistro = grupo.First();

					AgregarGrupoXls(
						worksheet,
						ref fila,
						grupo,
						tituloAgrupador,
						selectorDescripcion(primerRegistro));
				}
			}

			worksheet.Columns().AdjustToContents();

			return ConvertirWorkBook2B64(workbook);
		}

		private void AgregarGrupoXls(IXLWorksheet worksheet, ref int fila, IEnumerable<ProductoStkDto> registros, string? tituloAgrupador, string? descripcionAgrupador)
		{
			const int cantidadColumnas = 11;

			if (!string.IsNullOrWhiteSpace(tituloAgrupador))
			{
				var celdaGrupo = worksheet.Range(fila, 1, fila, cantidadColumnas).Merge();

				celdaGrupo.Value = $"{tituloAgrupador}: {descripcionAgrupador}";
				celdaGrupo.Style.Font.Bold = true;
				celdaGrupo.Style.Fill.BackgroundColor = XLColor.Yellow;
				celdaGrupo.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
				celdaGrupo.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
				celdaGrupo.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

				fila++;
			}

			for (var columna = 0; columna < _titulos.Count; columna++)
			{
				var celda = worksheet.Cell(fila, columna + 1);

				celda.Value = _titulos[columna];
				celda.Style.Font.Bold = true;
				celda.Style.Fill.BackgroundColor = XLColor.LightGray;
				celda.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
				celda.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
				celda.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
			}

			fila++;

			foreach (var producto in registros)
			{
				var valores = new object?[]
				{
					producto.p_id,
					producto.p_id_barrado,
					producto.p_desc,
					producto.p_id_prov,
					producto.stk_ult_mov,
					producto.rp_fecha,
					producto.rp_dias,
					producto.p_unidad_pres,
					string.Empty,
					producto.stk,
					string.Empty
				};

				for (var columna = 0; columna < valores.Length; columna++)
				{
					var celda = worksheet.Cell(fila, columna + 1);
					var valor = valores[columna];

					if (valor == null)
					{
						celda.Value = "-";
					}
					else if (valor is DateTime fecha)
					{
						celda.Value = fecha;
						celda.Style.DateFormat.Format = "dd/MM/yyyy";
					}
					else if (valor is decimal importe)
					{
						celda.Value = importe;

						if (columna == 9)
						{
							celda.Style.NumberFormat.Format = producto.PermiteDecimales
								? "#,##0.00"
								: "#,##0";
						}
						else
						{
							celda.Style.NumberFormat.Format = "#,##0.00";
						}
					}
					else if (valor is int or long or short or byte)
					{
						celda.Value = Convert.ToInt64(valor);
					}
					else
					{
						celda.Value = valor.ToString();
					}

					celda.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
				}

				if ((fila % 2) == 0)
				{
					worksheet.Row(fila).Style.Fill.BackgroundColor = XLColor.AliceBlue;
				}

				fila++;
			}

			fila++;
		}

		//public string GenerarXls(ReporteSolicitudDto solicitud)
		//{
		//	#region Obteniendo registros desde la base de datos
		//	string tit;
		//	int agrp;
		//	List<ProductoStkDto> registros = ObtenerDatos(solicitud, out tit, out agrp);

		//	if (registros == null || registros.Count == 0)
		//	{
		//		throw new NegocioException($"No se encontraron registros.");
		//	}

		//	//hago el modelo de dato aca ya que necesito los datos de la cuenta
		//	var regs = registros.Select(x => new
		//	{
		//		Codigo = x.p_id,
		//		Barra = x.p_id_barrado,
		//		Descripcion = x.p_desc,
		//		Prov = x.p_id_prov,
		//		UltMov = x.stk_ult_mov?.ToString("dd/MM/yyyy"),
		//		UltRec = x.rp_fecha?.ToString("dd/MM/yyyy"),
		//		RefP = x.rp_dias,
		//		UnidPres = x.p_unidad_pres,
		//		Conteo = string.Empty,
		//		Stock = x.PermiteDecimales ? x.stk.ToString("0.00") : x.stk.ToString("0"),
		//		Dif = string.Empty
		//	}).ToList();

		//	#endregion

		//	return GeneraFileXLS(regs, _titulos, _campos, formatoFecha: "dd/MM/yyyy");
		//}

		private static void AgregarRegistrosTxt(StringBuilder contenido, IEnumerable<ProductoStkDto> registros, string? tituloAgrupador, string? descripcionAgrupador, CultureInfo cultura)
		{
			if (!string.IsNullOrWhiteSpace(tituloAgrupador))
			{
				contenido.AppendLine($"{tituloAgrupador}: {descripcionAgrupador}");
			}

			foreach (var producto in registros)
			{
				var valores = new[]
				{
					producto.p_id ?? string.Empty,
					producto.p_id_barrado ?? string.Empty,
					producto.p_desc ?? string.Empty,
					producto.p_id_prov ?? string.Empty,
					producto.stk_ult_mov?.ToString("dd/MM/yyyy", cultura) ?? string.Empty,
					producto.rp_fecha?.ToString("dd/MM/yyyy", cultura) ?? string.Empty,
					producto.rp_dias?.ToString() ?? string.Empty,
					producto.p_unidad_pres.ToString(cultura),
					string.Empty,
					producto.PermiteDecimales
						? producto.stk.ToString("0.00", cultura)
						: producto.stk.ToString("0", cultura),
					string.Empty
				};

				contenido.AppendLine(string.Join("\t|", valores));
			}
		}
	}
}
