using gc.api.core.Contratos.Servicios;
using gc.api.core.Contratos.Servicios.Reportes;
using gc.api.core.Entidades;
using gc.api.core.Interfaces.Datos;
using gc.infraestructura.Core.Exceptions;
using gc.infraestructura.Dtos.Consultas;
using gc.infraestructura.Dtos.Gen;
using gc.infraestructura.EntidadesComunes.Options;
using gc.infraestructura.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace gc.api.core.Servicios.Reportes
{
    public class R002_InformeVencimiento : Servicio<EntidadBase>, IGeneradorReporte
    {
        private readonly IConsultaServicio _consultaServicio;

        private readonly EmpresaGeco _empresaGeco;
        private readonly List<string> _titulos;
        private readonly List<string> _campos;
        private readonly ICuentaServicio _cuentaSv;
        private readonly ILogger _logger;

        public R002_InformeVencimiento(IUnitOfWork uow, IConsultaServicio consulta,
           IOptions<EmpresaGeco> empresa, ICuentaServicio consultaSv, ILogger logger) : base(uow)
        {
            _consultaServicio = consulta;

            _empresaGeco = empresa.Value;
            _titulos = new List<string> { "Descripcion", "Cuota", "Est.", "Fecha Comp.", "Fecha Vto", "Importe" };
            _campos = new List<string> { "Descripion", "Cuota", "Est", "FechaComp", "FechaVto", "Importe" };
            _cuentaSv = consultaSv;
            _logger = logger;
        }

        public string Generar(ReporteSolicitudDto solicitud)
        {
            try
            {
                var registros = ObtenerDatos(solicitud, out var ctaId);
                if (registros == null || registros.Count == 0)
                    throw new NegocioException($"No se encontraron registros para el Informe de Vencimientos {ctaId}.");

                var cuentas = _cuentaSv.GetCuentaComercialLista(ctaId, 'T');
                if (cuentas == null || cuentas.Count == 0)
                    throw new NegocioException($"No se encontraron datos del cliente {ctaId}.");

                return Convert.ToBase64String(CuentaCorrientePdf.Vencimientos(
                    solicitud, _empresaGeco, cuentas[0], registros));
            }
            catch (NegocioException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en R002");

                throw new NegocioException("Se produjo un error al intentar generar el Informe de Vencimiento de Comprobantes. Para mayores datos ver el log.");
            }

        }

        public string GenerarTxt(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            List<ConsVtoDto> registros = ObtenerDatos(solicitud, out ctaId);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la {solicitud.Reporte} {ctaId}.");
            }
            var regs = registros.Select(x => new
            {
                Descripion = $"{x.Tco_desc}-{x.Cm_compte}",
                Cuota = x.Cm_compte_cuota,
                Est = x.Cv_estado,
                FechaComp = x.Cv_fecha_carga.ToString("dd/MM/yyyy"),
                FechaVto = x.Cv_fecha_vto.ToString("dd/MM/yyyy"),
                Importe = x.Cv_importe,
            }).ToList();

            #endregion

            return GeneraTXT(regs, _campos, "en-US", "dd/MM/yyyy");
        }



        public string GenerarXls(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            List<ConsVtoDto> registros = ObtenerDatos(solicitud, out ctaId);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la  {solicitud.Reporte}  {ctaId}.");
            }
            var regs = registros.Select(x => new
            {
                Descripion = $"{x.Tco_desc}-{x.Cm_compte}",
                Cuota = x.Cm_compte_cuota,
                Est = x.Cv_estado,
                FechaComp = x.Cv_fecha_carga.ToString("dd/MM/yyyy"),
                FechaVto = x.Cv_fecha_vto.ToString("dd/MM/yyyy"),
                Importe = x.Cv_importe,
            }).ToList();

            #endregion

            return GeneraFileXLS(regs, _titulos, _campos, formatoFecha: "dd/MM/yyyy");
        }



        private List<ConsVtoDto> ObtenerDatos(ReporteSolicitudDto solicitud, out string ctaId)
        {

            //Se obtienen los parámetros del reporte
            //Se obtiene la cuenta del cliente (ctaId) y la fecha desde (fechaD)
            ctaId = solicitud.Parametros.GetValueOrDefault("ctaId", "").ToString() ?? "";
            DateTime fechaD, fechaH;
            var fechaStr = solicitud.Parametros.GetValueOrDefault("fechaD", "").ToString();

            if (string.IsNullOrEmpty(fechaStr) || !DateTime.TryParse(fechaStr, out fechaD))
            {
                throw new NegocioException("La fecha desde es inválida.");
            }
            fechaD = fechaStr.ToDateTime();

            fechaStr = solicitud.Parametros.GetValueOrDefault("fechaH", "").ToString();

            if (string.IsNullOrEmpty(fechaStr) || !DateTime.TryParse(fechaStr, out fechaH))
            {
                throw new NegocioException("La fecha desde es inválida.");
            }
            fechaH = fechaStr.ToDateTime();

            //Se obtiene el id del usuario (userId) y se asignan los valores de pag y reg
            string userId = solicitud.Parametros.GetValueOrDefault("userId", "").ToString() ?? "";

            return _consultaServicio.ConsultaVencimientoComprobantesNoImputados(ctaId, fechaD, fechaH, userId);
        }
    }
}
