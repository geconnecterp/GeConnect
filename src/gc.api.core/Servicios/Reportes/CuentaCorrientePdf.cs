using System.Globalization;
using gc.infraestructura.Core.Exceptions;
using gc.infraestructura.Dtos.Almacen;
using gc.infraestructura.Dtos.Consultas;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.EntidadesComunes.Options;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace gc.api.core.Servicios.Reportes;

// Familia PDF de Consulta de Cuenta Corriente (R001–R004), independiente de TXT/XLS.
internal static class CuentaCorrientePdf
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-AR");
    private static readonly BaseColor Borde = new(210, 210, 210);
    private static readonly BaseColor Fondo = new(242, 242, 242);

    internal static byte[] Generar(ReporteSolicitudDto solicitud, EmpresaGeco empresa,
        CuentaDto cuenta, IReadOnlyList<ConsCtaCteDto> registros)
        => Documento(solicitud, empresa, cuenta, solicitud.Titulo, CrearDetalle(registros),
            etiqueta: "SALDO DE LA CONSULTA", monto: registros[^1].Cc_saldo);

    internal static byte[] Vencimientos(ReporteSolicitudDto solicitud, EmpresaGeco empresa,
        CuentaDto cuenta, IReadOnlyList<ConsVtoDto> registros)
    {
        var total = registros.Sum(r => r.Cv_importe);
        var columnas = new Columna[] { new("Descripción", 38), new("Cuota", 8), new("Estado", 8),
            new("Fecha comp.", 14), new("Vencimiento", 14), new("Importe", 18, true) };
        var tabla = Listado(columnas, registros.Select(r => new[] { $"{r.Tco_desc}-{r.Cm_compte}",
            r.Cm_compte_cuota, r.Cv_estado, Fecha(r.Cv_fecha_carga), Fecha(r.Cv_fecha_vto), Monto(r.Cv_importe) }));
        AgregarTotal(tabla, "Total vencimientos", 5, Monto(total));
        return Documento(solicitud, empresa, cuenta, string.IsNullOrWhiteSpace(solicitud.Titulo)
            ? "Vencimientos de comprobantes" : solicitud.Titulo, tabla, etiqueta: "TOTAL VENCIMIENTOS", monto: total);
    }

    internal static byte[] Comprobantes(ReporteSolicitudDto solicitud, EmpresaGeco empresa,
        CuentaDto cuenta, IReadOnlyList<ConsCompTotDto> registros, string titulo)
    {
        var columnas = new Columna[] { new("Mes", 23), new("Neto", 24, true), new("Total facturado", 25, true),
            new("Dif. mes anterior", 28, true) };
        var tabla = Listado(columnas, registros.Select(r => new[] { r.Periodo, Monto(r.Cm_neto),
            Monto(r.Cm_total), Monto(r.Dif_m_ant) }));
        // Son acumulados por tipo de comprobante, no sumas de las columnas Neto y Diferencia.
        AgregarTotal(tabla, "Total facturas y notas de débito", 3, Monto(registros.Sum(r => r.Cm_total)));
        AgregarTotal(tabla, "Total notas de crédito", 3, Monto(registros.Sum(r => r.Nc_cm_total)));
        return Documento(solicitud, empresa, cuenta, titulo, tabla, soloIdentificacion: true);
    }

    internal static byte[] DetalleComprobantes(ReporteSolicitudDto solicitud, EmpresaGeco empresa,
        CuentaDto cuenta, IReadOnlyList<ConsCompDetDto> registros, string titulo)
    {
        bool proveedor = cuenta.Tipo == 'P';
        var columnas = new Columna[] { new("Fecha", 9), new("Comprobante", 19), new("Neto", 13, true),
            new("IVA", 13, true), new("Total", 14, true), new(proveedor ? "N.º orden de pago" : "N.º documento", 14),
            new("Cargado", 9), new("Usuario", 9) };
        var tabla = Listado(columnas, registros.Select(r => new[] { Fecha(r.Cm_fecha), $"({r.Tco_id}) {r.Cm_compte}",
            Monto(r.Cm_neto), Monto(r.Cm_iva), Monto(r.Cm_total), proveedor ? r.Op_compte : r.Doc_compte,
            Fecha(r.Cm_fecha_carga), r.Usu_id }));
        AgregarTotal(tabla, "Totales", 2, Monto(registros.Sum(r => r.Cm_neto)),
            Monto(registros.Sum(r => r.Cm_iva)), Monto(registros.Sum(r => r.Cm_total)), "", "", "");
        return Documento(solicitud, empresa, cuenta, titulo, tabla, soloIdentificacion: true, detalleFiscal: true);
    }

    private static string Fecha(DateTime fecha) => fecha.ToString("dd/MM/yyyy", Cultura);
    private static string Monto(decimal monto) => monto.ToString("N2", Cultura);

    private static byte[] Documento(ReporteSolicitudDto solicitud, EmpresaGeco empresa, CuentaDto cuenta,
        string titulo, PdfPTable detalle, string? etiqueta = null, decimal? monto = null,
        bool soloIdentificacion = false, bool detalleFiscal = false)
    {
        using var salida = new MemoryStream();
        using var pdf = new Document(detalleFiscal ? PageSize.A4.Rotate() : PageSize.A4, 24f, 24f, 24f, 36f);
        var writer = PdfWriter.GetInstance(pdf, salida);
        writer.CloseStream = false;
        var ancho = pdf.PageSize.Width - pdf.LeftMargin - pdf.RightMargin;
        var cabecera = CrearCabecera(solicitud, empresa, cuenta, titulo, etiqueta, monto, ancho, soloIdentificacion, detalleFiscal);
        var evento = new Pagina(cabecera, solicitud.Observacion, ancho);
        pdf.SetMargins(24f, 24f, 24f + cabecera.TotalHeight + 10f, evento.AltoPie + 30f);
        if (pdf.PageSize.Height - pdf.TopMargin - pdf.BottomMargin < 100f)
            throw new NegocioException("Los datos de cabecera u observaciones son demasiado extensos para el informe de Cuenta Corriente.");
        writer.PageEvent = evento;
        pdf.AddTitle(titulo);
        pdf.Open();
        pdf.Add(detalle);
        pdf.Close();
        return salida.ToArray();
    }

    private static PdfPTable CrearCabecera(ReporteSolicitudDto solicitud, EmpresaGeco empresa,
        CuentaDto cuenta, string tituloInforme, string? etiqueta, decimal? saldo, float ancho,
        bool soloIdentificacion, bool detalleFiscal)
    {
        var cabecera = Tabla([13f, 49f, 38f]);
        cabecera.TotalWidth = ancho;
        cabecera.LockedWidth = true;

        var logo = new PdfPCell { Border = Rectangle.NO_BORDER, Padding = 0f, PaddingRight = 10f };
        if (!string.IsNullOrWhiteSpace(solicitud.LogoPath))
        {
            var imagen = Image.GetInstance(solicitud.LogoPath);
            // Tamaño en puntos, no porcentaje del archivo. La imagen participa del flujo de la celda.
            imagen.ScaleToFit(ancho * .13f - 10f, 50f);
            logo.AddElement(imagen);
        }
        cabecera.AddCell(logo);

        var emisor = Tabla([100f]);
        emisor.AddCell(Celda(empresa.Nombre, 9, true));
        emisor.AddCell(Celda($"CUIT: {empresa.CUIT}    IIBB: {empresa.IngresosBrutos}", 7));
        var direccion = detalleFiscal
            ? string.Join(", ", new[] { empresa.Direccion, empresa.Localidad }.Where(s => !string.IsNullOrWhiteSpace(s)))
            : empresa.Direccion;
        emisor.AddCell(Celda($"Dirección: {direccion}", 7));
        if (detalleFiscal)
            emisor.AddCell(Celda($"{empresa.Responsabilidad}    Inicio de actividades: {Fecha(empresa.InicioActividades)}", 7));
        emisor.AddCell(Celda($"Administración: {solicitud.Administracion}", 7));
        cabecera.AddCell(Contenedor(emisor));

        var titulo = Tabla([100f]);
        titulo.AddCell(Celda(string.IsNullOrWhiteSpace(tituloInforme)
            ? "Consulta de Cuenta Corriente" : tituloInforme, 13, true, Element.ALIGN_RIGHT));
        if (!string.IsNullOrWhiteSpace(solicitud.SubTitulo))
            titulo.AddCell(Celda(solicitud.SubTitulo, 8, false, Element.ALIGN_RIGHT));
        cabecera.AddCell(Contenedor(titulo));

        cabecera.AddCell(new PdfPCell(new Phrase(" ", FacturaBase.CrearFuente(6)))
        {
            Colspan = 3, Border = Rectangle.BOTTOM_BORDER, BorderColor = Borde,
            Padding = 0f, PaddingBottom = 5f
        });

        var datos = Tabla([100f]);
        datos.AddCell(Celda(soloIdentificacion ? $"Cta. Comercial: {cuenta.Cta_Id}"
            : $"Cta. Comercial: {cuenta.Cta_Id}    CUIT: {cuenta.Cta_Documento}", 7));
        datos.AddCell(Celda(cuenta.Cta_Denominacion, 8, true));
        if (!soloIdentificacion)
        {
            datos.AddCell(Celda($"Domicilio: {cuenta.Cta_Domicilio} {cuenta.Cta_Localidad} CP: {cuenta.Cta_Cpostal}".Trim(), 7));
            datos.AddCell(Celda($"Contacto: {cuenta.Cta_Te}", 7));
        }
        var datosCelda = Contenedor(datos);
        datosCelda.Colspan = saldo.HasValue ? 2 : 3;
        datosCelda.PaddingTop = 7f;
        cabecera.AddCell(datosCelda);

        if (saldo.HasValue)
        {
            var resumen = Tabla([100f]);
            resumen.AddCell(Celda(etiqueta, 7, true, Element.ALIGN_RIGHT));
            var importe = Celda(saldo.Value.ToString("+#,##0.00;-#,##0.00;0.00", Cultura), 12, true, Element.ALIGN_RIGHT);
            if (saldo < 0) importe.Phrase.Font.Color = new BaseColor(160, 35, 35);
            resumen.AddCell(importe);
            var saldoCelda = Contenedor(resumen);
            saldoCelda.PaddingTop = 7f;
            saldoCelda.VerticalAlignment = Element.ALIGN_MIDDLE;
            cabecera.AddCell(saldoCelda);
        }
        cabecera.CalculateHeights(true);
        return cabecera;
    }

    private static PdfPTable CrearDetalle(IReadOnlyList<ConsCtaCteDto> registros)
    {
        var columnas = new Columna[] { new("N° Mov.", 14), new("Fecha", 11), new("Descripción", 33),
            new("Debe", 14, true), new("Haber", 14, true), new("Saldo", 14, true) };
        return Listado(columnas, registros.Select(r => new[] {
            string.IsNullOrEmpty(r.Dia_movi) ? "0000-00000000" : r.Dia_movi, Fecha(r.Cc_fecha),
            $"{r.Tco_desc} {r.Cm_compte} {r.Cc_concepto}".Trim(), Monto(r.Cc_debe), Monto(r.Cc_haber), Monto(r.Cc_saldo) }));
    }

    private sealed record Columna(string Titulo, float Ancho, bool Numerica = false)
    {
        internal int Alineacion => Numerica ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT;
    }

    private static void AgregarTotal(PdfPTable tabla, string rotulo, int span, params string[] valores)
    {
        var etiqueta = Celda(rotulo, 7, true);
        etiqueta.Colspan = span;
        etiqueta.BackgroundColor = Fondo;
        etiqueta.Padding = 4f;
        tabla.AddCell(etiqueta);
        foreach (var valor in valores)
        {
            var celda = Celda(valor, 7, true, Element.ALIGN_RIGHT);
            celda.BackgroundColor = Fondo;
            celda.Padding = 4f;
            tabla.AddCell(celda);
        }
    }

    private static PdfPTable Listado(Columna[] columnas, IEnumerable<string[]> filas)
    {
        var tabla = Tabla(columnas.Select(c => c.Ancho).ToArray());
        tabla.HeaderRows = 1;
        tabla.SplitLate = true;
        tabla.SplitRows = true;
        foreach (var columna in columnas)
        {
            var celda = Celda(columna.Titulo, 7, true, columna.Alineacion);
            celda.BackgroundColor = new BaseColor(225, 225, 225);
            celda.Padding = 5f;
            tabla.AddCell(celda);
        }
        var i = 0;
        foreach (var textos in filas)
        {
            for (var col = 0; col < columnas.Length; col++)
            {
                var celda = Celda(textos[col], 7, false, columnas[col].Alineacion);
                celda.Border = Rectangle.BOTTOM_BORDER;
                celda.BorderWidth = .3f;
                celda.BorderColor = Borde;
                celda.Padding = 4f;
                if (i % 2 == 1) celda.BackgroundColor = Fondo;
                tabla.AddCell(celda);
            }
            i++;
        }
        return tabla;
    }

    private static PdfPTable Tabla(float[] anchos)
    {
        var tabla = new PdfPTable(anchos.Length) { WidthPercentage = 100f };
        tabla.SetWidths(anchos);
        return tabla;
    }

    private static PdfPCell Celda(string? texto, int tamano, bool negrita = false, int alineacion = Element.ALIGN_LEFT) =>
        new(new Phrase(texto ?? string.Empty, FacturaBase.CrearFuente(tamano, negrita)))
        {
            Border = Rectangle.NO_BORDER, Padding = 1.5f,
            HorizontalAlignment = alineacion, VerticalAlignment = Element.ALIGN_TOP
        };

    private static PdfPCell Contenedor(PdfPTable tabla) => new(tabla)
    {
        Border = Rectangle.NO_BORDER, Padding = 0f, PaddingRight = 6f
    };

    private sealed class Pagina : PdfPageEventHelper
    {
        private readonly PdfPTable _cabecera;
        private readonly string _observacion;
        private readonly string _fecha;
        private readonly float _ancho;
        private readonly Font _fuente = FacturaBase.CrearFuente(6);
        private PdfTemplate _total = null!;
        public float AltoPie { get; }

        public Pagina(PdfPTable cabecera, string observacion, float ancho)
        {
            _cabecera = cabecera;
            _observacion = observacion;
            _fecha = $"Fecha de impresión: {DateTime.Now:dd/MM/yyyy HH:mm}";
            _ancho = ancho;
            AltoPie = CrearPie(new Phrase("Página 9999 de 9999", _fuente)).TotalHeight;
        }

        private PdfPTable CrearPie(Phrase numero)
        {
            var pie = Tabla([37f, 43f, 20f]);
            pie.TotalWidth = _ancho;
            pie.LockedWidth = true;
            pie.AddCell(Celda(_fecha, 6));
            pie.AddCell(Celda(_observacion, 6));
            pie.AddCell(new PdfPCell(numero)
            {
                Border = Rectangle.NO_BORDER, Padding = 1.5f,
                HorizontalAlignment = Element.ALIGN_RIGHT
            });
            pie.CalculateHeights(true);
            return pie;
        }

        public override void OnOpenDocument(PdfWriter writer, Document document) =>
            _total = writer.DirectContent.CreateTemplate(24f, 9f);

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            // iText consume tablas anidadas al dibujarlas: copiar en cada página.
            new PdfPTable(_cabecera).WriteSelectedRows(0, -1, document.LeftMargin,
                document.PageSize.Height - 24f, writer.DirectContent);
            var numero = new Phrase($"Página {writer.PageNumber} de ", _fuente);
            numero.Add(new Chunk(Image.GetInstance(_total), 0f, 0f, true));
            var y = document.BottomMargin - 12f;
            var contenido = writer.DirectContent;
            contenido.SaveState();
            contenido.SetColorStroke(Borde);
            contenido.SetLineWidth(.5f);
            contenido.MoveTo(document.LeftMargin, y + 5f);
            contenido.LineTo(document.PageSize.Width - document.RightMargin, y + 5f);
            contenido.Stroke();
            contenido.RestoreState();
            CrearPie(numero).WriteSelectedRows(0, -1, document.LeftMargin, y, contenido);
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            _total.BeginText();
            _total.SetFontAndSize(_fuente.GetCalculatedBaseFont(false), 6f);
            _total.SetTextMatrix(0f, 2f);
            _total.ShowText((writer.PageNumber - 1).ToString(Cultura));
            _total.EndText();
        }
    }
}
