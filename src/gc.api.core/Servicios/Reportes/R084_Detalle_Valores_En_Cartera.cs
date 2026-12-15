using gc.api.core.Contratos.Servicios;
using gc.api.core.Contratos.Servicios.Reportes;
using gc.api.core.Entidades;
using gc.api.core.Interfaces.Datos;
using gc.infraestructura.Core.Exceptions;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Almacen.Tr.Transferencia;
using gc.infraestructura.Dtos.Consultas.ConsCertNoRetNoPercep;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.Dtos.Inventario.Request;
using gc.infraestructura.Dtos.Productos.OrdenDeReparto;
using gc.infraestructura.Dtos.Productos.Pedidos;
using gc.infraestructura.Dtos.Ventas;
using gc.infraestructura.Dtos.Ventas.Request;
using gc.infraestructura.EntidadesComunes.Options;
using gc.infraestructura.Helpers;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace gc.api.core.Servicios.Reportes
{
	public class R084_Detalle_Valores_En_Cartera : Servicio<EntidadBase>, IGeneradorReporte
	{
		private readonly IFinancieroServicio _finSrv;
		private readonly EmpresaGeco _empresaGeco;
		private readonly List<string> _titulos;
		private readonly List<string> _campos;
		private readonly ILogger _logger;
		private readonly string _ReporteCliente = "ReporteCliente";
		private readonly string _ReporteCC = "ReporteCC";

		public R084_Detalle_Valores_En_Cartera(IUnitOfWork uow, IFinancieroServicio finSrv,
											IOptions<EmpresaGeco> empresa, ICuentaServicio consultaSv, ILogger logger) : base(uow)
		{
			_empresaGeco = empresa.Value;
			_titulos = ["N° OP", "Tipo", "Fecha", "Proveedor", "Anulada", "Usuario", "Importe"];
			_campos = ["op_compte", "opt_desc", "op_fecha", "cta_denominacion", "op_anulada_desc", "usu_apellidoynombre", "op_importe"];
			_logger = logger;
			_finSrv = finSrv;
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
				string subtit;
				string tipoDetalle;
				List<FinancieroCarteraDto> registros = ObtenerDatos(solicitud, out tit, out subtit, out tipoDetalle);

				solicitud.Titulo = tit;
				solicitud.SubTitulo = subtit;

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
				var chicoBold = HelperPdf.FontChicoPredeterminado(true);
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

				#region Armado de Reporte
				if (tipoDetalle == _ReporteCC)
					CargarRepoDetalleValoresEnCartera(pdf, registros, chico, normal, normalBold, titulo, tituloBig);
				else
					CargarRepoDetalleValoresEnCarteraCliente(pdf, registros, chico, normal, normalBold, titulo, tituloBig);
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
				throw new NegocioException("Se produjo un error al intentar generar el Reporte Analítico de Operaciones. Para mayores datos ver el log.");
			}
		}

		#region Funciones de generacion de secciones de reportes
		public static void CargarRepoDetalleValoresEnCarteraCliente(Document pdf, List<FinancieroCarteraDto> registros, Font chico, Font normal, Font normalBold, Font titulo, Font tituloBig)
		{
			if (registros == null || registros.Count == 0)
				return;

			decimal totalGeneral = registros.Sum(x => x.fc_importe);

			PdfPTable tbl = new(6)
			{
				WidthPercentage = 100
			};

			tbl.SetWidths(new float[] { 10f, 23f, 12f, 10f, 12f, 15f });

			// ENCABEZADOS
			AgregarHeader(tbl, "Fecha", normalBold, Element.ALIGN_CENTER);
			AgregarHeader(tbl, "Banco", normalBold, Element.ALIGN_LEFT);
			AgregarHeader(tbl, "N° Cheque", normalBold, Element.ALIGN_CENTER);
			AgregarHeader(tbl, "Plaza", normalBold, Element.ALIGN_CENTER);
			AgregarHeader(tbl, "Grupo", normalBold, Element.ALIGN_CENTER);
			AgregarHeader(tbl, "Importe", normalBold, Element.ALIGN_RIGHT);

			foreach (var r in registros.OrderBy(x => x.fc_fecha_valor))
			{
				AgregarCelda(
					tbl,
					r.fc_fecha?.ToString("dd/MM/yyyy") ?? "",
					chico,
					Element.ALIGN_CENTER,
					Rectangle.NO_BORDER);

				AgregarCelda(
					tbl,
					r.fc_dato1_valor ?? "",
					chico,
					Element.ALIGN_LEFT,
					Rectangle.NO_BORDER);

				AgregarCelda(
					tbl,
					r.fc_dato2_valor ?? "",
					chico,
					Element.ALIGN_CENTER,
					Rectangle.NO_BORDER);

				AgregarCelda(
					tbl,
					r.fc_dato3_valor ?? "",
					chico,
					Element.ALIGN_CENTER,
					Rectangle.NO_BORDER);

				AgregarCelda(
					tbl,
					r.fc_fecha_valor?.ToString("dd/MM/yyyy") ?? "",
					chico,
					Element.ALIGN_CENTER,
					Rectangle.NO_BORDER);

				AgregarCelda(
					tbl,
					r.fc_importe.ToString("#,##0.00", new CultureInfo("es-AR")),
					chico,
					Element.ALIGN_RIGHT,
					Rectangle.NO_BORDER);
			}

			// Línea separadora sobre el total
			PdfPCell separador = new PdfPCell(new Phrase(""))
			{
				Border = Rectangle.BOTTOM_BORDER,
				BorderWidthBottom = 2f,
				Colspan = 6,
				PaddingTop = 4f,
				PaddingBottom = 2f
			};

			tbl.AddCell(separador);

			// TOTAL
			PdfPCell lblTotal = new PdfPCell(new Phrase("TOTAL", normalBold))
			{
				Colspan = 5,
				HorizontalAlignment = Element.ALIGN_RIGHT,
				VerticalAlignment = Element.ALIGN_MIDDLE,
				BackgroundColor = new BaseColor(230, 230, 230),
				BorderWidthTop = 1f,
				BorderWidthBottom = 1f,
				PaddingTop = 4f,
				PaddingBottom = 4f
			};

			tbl.AddCell(lblTotal);

			PdfPCell impTotal = new PdfPCell(
				new Phrase(
					totalGeneral.ToString("#,##0.00", new CultureInfo("es-AR")),
					normalBold))
			{
				HorizontalAlignment = Element.ALIGN_RIGHT,
				VerticalAlignment = Element.ALIGN_MIDDLE,
				BackgroundColor = new BaseColor(230, 230, 230),
				BorderWidthTop = 1f,
				BorderWidthBottom = 1f,
				PaddingTop = 4f,
				PaddingBottom = 4f
			};

			tbl.AddCell(impTotal);

			pdf.Add(tbl);
		}
		public static void CargarRepoDetalleValoresEnCartera(Document pdf, List<FinancieroCarteraDto> registros, Font chico, Font normal, Font normalBold, Font titulo, Font tituloBig)
		{
			var grupos = registros
				.GroupBy(r => r.fc_fecha_valor?.Date)
				.OrderBy(g => g.Key);

			foreach (var grupo in grupos)
			{
				DateTime? fechaVto = grupo.Key;
				string vtoTexto = fechaVto?.ToString("dd/MM/yyyy") ?? "";

				decimal totalGrupo = grupo.Sum(x => x.fc_importe);
				string totalGrupoTexto = totalGrupo.ToString("#,##0.00", new CultureInfo("es-AR"));

				PdfPTable tbl = new(8)
				{
					WidthPercentage = 100
				};
				//tbl.SetWidths(new float[] { 10f, 12f, 12f, 20f, 12f, 10f, 24f, 12f });
				tbl.SetWidths(new float[] { 9f, 13f, 9f, 20f, 10f, 8f, 31f, 12f });

				// ENCABEZADOS
				AgregarHeader(tbl, "Vto", normalBold, Element.ALIGN_CENTER);
				AgregarHeader(tbl, "Tot. Vto.", normalBold, Element.ALIGN_RIGHT);
				AgregarHeader(tbl, "Fec. Sis.", normalBold, Element.ALIGN_CENTER);
				AgregarHeader(tbl, "Banco", normalBold, Element.ALIGN_LEFT);
				AgregarHeader(tbl, "N° Cheq.", normalBold, Element.ALIGN_CENTER);
				AgregarHeader(tbl, "Plaza", normalBold, Element.ALIGN_CENTER);
				AgregarHeader(tbl, "Cliente", normalBold, Element.ALIGN_LEFT);
				AgregarHeader(tbl, "Importe", normalBold, Element.ALIGN_RIGHT);

				bool primeraFila = true;

				foreach (var r in grupo)
				{
					int borde = primeraFila ? Rectangle.NO_BORDER : Rectangle.NO_BORDER;

					// Vto
					AgregarCelda(tbl, primeraFila ? vtoTexto : "", chico, Element.ALIGN_CENTER, borde);

					// Tot. Vto
					AgregarCelda(tbl, primeraFila ? totalGrupoTexto : "", normalBold, Element.ALIGN_RIGHT, borde);

					// Fecha Sis
					AgregarCelda(tbl, r.fc_fecha?.ToString("dd/MM/yyyy") ?? "", chico, Element.ALIGN_CENTER, borde);

					// Banco
					AgregarCelda(tbl, r.fc_dato1_valor ?? "", chico, Element.ALIGN_LEFT, borde);

					// N° Cheque
					AgregarCelda(tbl, r.fc_dato2_valor ?? "", chico, Element.ALIGN_CENTER, borde);

					// Plaza
					AgregarCelda(tbl, r.fc_dato3_valor ?? "", chico, Element.ALIGN_CENTER, borde);

					// Cliente
					string cliente = $"({r.cta_id}) {r.cta_denominacion}";
					cliente = TruncarTexto(cliente, normal, 190f);
					AgregarCelda(tbl, cliente, chico, Element.ALIGN_LEFT, borde);

					// Importe
					AgregarCelda(tbl,
						r.fc_importe.ToString("#,##0.00", new CultureInfo("es-AR")),
						chico, Element.ALIGN_RIGHT, borde);

					primeraFila = false;
				}

				// 🔥 SEPARADOR FINAL DEL GRUPO (línea gruesa transversal)
				PdfPCell separador = new PdfPCell(new Phrase(""))
				{
					Border = Rectangle.BOTTOM_BORDER,
					BorderWidthBottom = 2f,
					Colspan = 8,
					PaddingTop = 4f,
					PaddingBottom = 4f
				};
				tbl.AddCell(separador);

				pdf.Add(tbl);

				// Espacio entre grupos
				pdf.Add(new Paragraph(" ", chico));
			}
		}

		#endregion
		private static string TruncarTexto(string texto, Font font, float anchoMaximo)
		{
			if (string.IsNullOrEmpty(texto))
				return string.Empty;

			BaseFont bf = font.GetCalculatedBaseFont(false);

			if (bf.GetWidthPoint(texto, font.Size) <= anchoMaximo)
				return texto;

			string sufijo = "...";

			for (int i = texto.Length - 1; i > 0; i--)
			{
				string candidato = texto.Substring(0, i) + sufijo;

				if (bf.GetWidthPoint(candidato, font.Size) <= anchoMaximo)
					return candidato;
			}

			return sufijo;
		}

		private static void AgregarHeader(PdfPTable tbl, string texto, Font font, int align)
		{
			PdfPCell cel = new PdfPCell(new Phrase(texto, font));
			cel.HorizontalAlignment = align;
			cel.VerticalAlignment = Element.ALIGN_MIDDLE;
			cel.BackgroundColor = new BaseColor(230, 230, 230);
			cel.BorderWidth = 0.75f;
			tbl.AddCell(cel);
		}

		private static void AgregarCelda(PdfPTable tbl, string texto, Font font, int align, int border)
		{
			PdfPCell cel = new PdfPCell(new Phrase(texto, font));
			cel.HorizontalAlignment = align;
			cel.VerticalAlignment = Element.ALIGN_MIDDLE;
			cel.Border = border; // permite NO_BORDER en filas internas
			tbl.AddCell(cel);
		}

		private List<FinancieroCarteraDto> ObtenerDatos(ReporteSolicitudDto solicitud, out string titulo, out string subtit, out string tipoDetalle)
		{
			try
			{
				var ret = new List<FinancieroCarteraDto>();
				var ctaf_id = solicitud.Parametros.GetValueOrDefault("ctaf_id", "")?.ToString() ?? null;
				var tmp_cta_id = solicitud.Parametros.GetValueOrDefault("cta_id", "")?.ToString() ?? null;
				var cta_id = "";
				if (string.IsNullOrEmpty(tmp_cta_id))
					cta_id = "%";
				else
					cta_id = tmp_cta_id;
				var ctaf_desc = solicitud.Parametros.GetValueOrDefault("ctaf_desc", "")?.ToString() ?? null;
				var chkVenc = GetBoolParam(solicitud.Parametros, "relVencidos");
				titulo = $"Detalle de Valores en Cartera";
				ret = _finSrv.GetFinancieroCarteraParaSeleccionDeValores(ctaf_id, cta_id);
				if (ret != null && ret.Count > 0 && chkVenc)
					ret = ret.Where(x => x.fc_fecha < DateTime.Today).ToList();
				subtit = $"Cuenta: {ctaf_desc}";
				if (cta_id == "%")
					tipoDetalle = _ReporteCC;
				else
					tipoDetalle = _ReporteCliente;
				return ret;
			}
			catch (Exception)
			{
				titulo = "";
				subtit = "";
				tipoDetalle = string.Empty;
				return [];
			}

		}

		public static bool GetBoolParam(IDictionary<string, string> parametros, string clave, bool valorPorDefecto = false)
		{
			if (parametros == null || !parametros.TryGetValue(clave, out var valor) || string.IsNullOrWhiteSpace(valor))
				return valorPorDefecto;

			return bool.TryParse(valor, out var resultado) ? resultado : valorPorDefecto;
		}

		public string GenerarTxt(ReporteSolicitudDto solicitud)
		{
			#region Obteniendo registros desde la base de datos
			string tit;
			string subtit;
			string tipoDetalle;
			List<FinancieroCarteraDto> registros = ObtenerDatos(solicitud, out tit, out subtit, out tipoDetalle);

			if (registros == null || registros.Count == 0)
			{
				throw new NegocioException($"No se encontraron registros.");
			}

			//hago el modelo de dato aca ya que necesito los datos de la cuenta
			var regs = registros.Select(x => new
			{

			}).ToList();


			#endregion

			return GeneraTXT(regs, _campos);
		}

		public string GenerarXls(ReporteSolicitudDto solicitud)
		{
			#region Obteniendo registros desde la base de datos
			string tit;
			string subtit;
			string tipoDetalle;
			List<FinancieroCarteraDto> registros = ObtenerDatos(solicitud, out tit, out subtit, out tipoDetalle);

			if (registros == null || registros.Count == 0)
			{
				throw new NegocioException($"No se encontraron registros.");
			}

			//hago el modelo de dato aca ya que necesito los datos de la cuenta
			var regs = registros.Select(x => new
			{

			}).ToList();

			#endregion

			return GeneraFileXLS(regs, _titulos, _campos);
		}
	}
}
