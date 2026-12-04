using gc.api.core.Contratos.Servicios;
using gc.api.core.Contratos.Servicios.Reportes;
using gc.api.core.Entidades;
using gc.api.core.Interfaces.Datos;
using gc.infraestructura.Core.Exceptions;
using gc.infraestructura.Dtos.Consultas;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.EntidadesComunes.Options;
using gc.infraestructura.Helpers;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace gc.api.core.Servicios.Reportes
{
    public class R004_InformeComprobanteDetalle : Servicio<EntidadBase>, IGeneradorReporte
    {
        private readonly IConsultaServicio _consultaServicio;

        private readonly EmpresaGeco _empresaGeco;
        private readonly List<string> _titulos;
        private readonly List<string> _campos;
        private readonly ICuentaServicio _cuentaSv;
        private readonly ILogger _logger;


        public R004_InformeComprobanteDetalle(IUnitOfWork uow, IConsultaServicio consulta,
           IOptions<EmpresaGeco> empresa, ICuentaServicio consultaSv, ILogger logger) : base(uow)
        {
            _consultaServicio = consulta;

            _empresaGeco = empresa.Value;
            _titulos = new List<string> { "Fecha", "N° Cmpte", "Neto", "IVA", "TOTAL", "N° Doc", "Cargado", "Usuario" };
            _campos = new List<string> { "Fecha", "NCmpte", "Neto", "IVA", "Total", "NDoc", "Cargado", "Usuario" };
            _cuentaSv = consultaSv;
            _logger = logger;
        }

        public string Generar(ReporteSolicitudDto solicitud)
        {
            try
            {
                var registros = ObtenerDatos(solicitud, out var ctaId, out var titulo);
                if (registros == null || registros.Count == 0)
                    throw new NegocioException($"No se encontraron registros de la cuenta corriente {ctaId}.");

                var cuentas = _cuentaSv.GetCuentaComercialLista(ctaId, 'T');
                if (cuentas == null || cuentas.Count == 0)
                    throw new NegocioException($"No se encontraron datos del cliente {ctaId}.");

                return Convert.ToBase64String(CuentaCorrientePdf.DetalleComprobantes(
                    solicitud, _empresaGeco, cuentas[0], registros, titulo));
            }
            catch (NegocioException)
            {
                throw;
            }
            catch (Exception ex)
            {
                //_logger.Log(typeof(R001_InformeCuentaCorriente), Level.Error, $"Error al generar el informe de cuenta corriente: {ex.Message}", ex);
                _logger.LogError(ex, "Error en R004");
                throw new NegocioException("Se produjo un error al intentar generar el Informe de Cuenta Corriente. Para mayores datos ver el log.");
            }
        }

        private List<ConsCompDetDto> ObtenerDatos(ReporteSolicitudDto solicitud, out string ctaId, out string titulo)
        {
            //Se obtienen los parámetros del reporte
            ctaId = solicitud.Parametros.GetValueOrDefault("ctaId", "").ToString() ?? "";
            string mes = solicitud.Parametros.GetValueOrDefault("mes", "").ToString();
            bool relCuil = solicitud.Parametros.GetValueOrDefault("relCuil", "").ToBoolean();
            string userId = solicitud.Parametros.GetValueOrDefault("userId", "").ToString() ?? "";
            titulo = $"Ventas registradas · {mes}";
            return _consultaServicio.ConsultaComprobantesMesDetalle(ctaId, mes, relCuil, userId);

        }

        public string GenerarTxt(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            string tit;
            List<ConsCompDetDto> registros = ObtenerDatos(solicitud, out ctaId, out tit);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la cuenta corriente {ctaId}.");
            }
            var neto = registros.Sum(x => x.Cm_neto);
            var iva = registros.Sum(x => x.Cm_iva);
            var tot = registros.Sum(x => x.Cm_total);


            //hago el modelo de dato aca ya que necesito los datos de la cuenta
            var regs = registros.Select(x => new
            {
                Fecha = x.Cm_fecha,
                NCmpte = $"({x.Tco_id}) {x.Cm_compte}",
                Neto = x.Cm_neto,
                IVA = x.Cm_iva,
                Total = x.Cm_total,
                Cargado = x.Cm_fecha_carga,
                Usuario = x.Usu_id,


            }).ToList();


            #endregion

            return GeneraTXT(regs, _campos, "en-US", "dd/MM/yyyy");
        }

        public string GenerarXls(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            string tit;
            List<ConsCompDetDto> registros = ObtenerDatos(solicitud, out ctaId, out tit);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la cuenta corriente {ctaId}.");
            }
            var neto = registros.Sum(x => x.Cm_neto);
            var iva = registros.Sum(x => x.Cm_iva);
            var tot = registros.Sum(x => x.Cm_total);


            //hago el modelo de dato aca ya que necesito los datos de la cuenta
            var regs = registros.Select(x => new
            {
                Fecha = x.Cm_fecha,
                NCmpte = $"({x.Tco_id}) {x.Cm_compte}",
                Neto = x.Cm_neto,
                IVA = x.Cm_iva,
                Total = x.Cm_total,
                Cargado = x.Cm_fecha_carga,
                Usuario = x.Usu_id,


            }).ToList();


            #endregion

            return GeneraFileXLS(regs, _titulos, _campos, formatoFecha: "dd/MM/yyyy");
        }
    }
}
