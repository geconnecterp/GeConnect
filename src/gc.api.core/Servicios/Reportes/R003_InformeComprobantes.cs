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
    public class R003_InformeComprobantes : Servicio<EntidadBase>, IGeneradorReporte
    {
        private readonly IConsultaServicio _consultaServicio;

        private readonly EmpresaGeco _empresaGeco;
        private readonly List<string> _titulos;
        private readonly List<string> _campos;
        private readonly ICuentaServicio _cuentaSv;
        private readonly ILogger _logger;

        public R003_InformeComprobantes(IUnitOfWork uow, IConsultaServicio consulta,
           IOptions<EmpresaGeco> empresa, ICuentaServicio consultaSv, ILogger logger) : base(uow)
        {
            _consultaServicio = consulta;

            _empresaGeco = empresa.Value;
            _titulos = new List<string> { "Mes", "Tot.Neto", "Tot.Fact", "Dif.Mes Ant" };
            _campos = new List<string> { "Mes", "TotNeto", "TotFact", "DifMesAnt" };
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

                return Convert.ToBase64String(CuentaCorrientePdf.Comprobantes(
                    solicitud, _empresaGeco, cuentas[0], registros, titulo));
            }
            catch (NegocioException)
            {
                throw;
            }
            catch (Exception ex)
            {
                //_logger.Log(typeof(R001_InformeCuentaCorriente), Level.Error, $"Error al generar el informe de cuenta corriente: {ex.Message}", ex);
                _logger.LogError(ex, "Error en R003");
                throw new NegocioException("Se produjo un error al intentar generar el Informe de Cuenta Corriente. Para mayores datos ver el log.");
            }
        }

        

        private List<ConsCompTotDto> ObtenerDatos(ReporteSolicitudDto solicitud, out string ctaId,out string titulo)
        {
            //Se obtienen los parámetros del reporte
            ctaId = solicitud.Parametros.GetValueOrDefault("ctaId", "").ToString() ?? "";
            int meses = solicitud.Parametros.GetValueOrDefault("meses", "").ToInt();
            bool relCuil = solicitud.Parametros.GetValueOrDefault("relCuil", "").ToBoolean();
            //Se obtiene el id del usuario (userId) y se asignan los valores de pag y reg
            string userId = solicitud.Parametros.GetValueOrDefault("userId", "").ToString() ?? "";
            titulo = $"Compras de los últimos {meses} meses";
            return _consultaServicio.ConsultaComprobantesMeses(ctaId, meses, relCuil, userId);

        }

        public string GenerarTxt(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            string tit;
            List<ConsCompTotDto> registros = ObtenerDatos(solicitud, out ctaId, out tit);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la cuenta corriente {ctaId}.");
            }
            var neto = registros.Sum(x => x.Cm_total);
            var tot = registros.Sum(x => x.Nc_cm_total);

            var regs = registros.Select(x => new
            {
                Mes = $"{x.Periodo}",
                TotNeto = x.Cm_neto,
                TotFact = x.Cm_total,
                DifMesAnt = x.Dif_m_ant,

            }).ToList();

            #endregion

            return GeneraTXT(regs, _campos, "en-US", "dd/MM/yyyy");
        }

        public string GenerarXls(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            string tit;
            List<ConsCompTotDto> registros = ObtenerDatos(solicitud, out ctaId, out tit);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la cuenta corriente {ctaId}.");
            }
            var neto = registros.Sum(x => x.Cm_total);
            var tot = registros.Sum(x => x.Nc_cm_total);

            var regs = registros.Select(x => new
            {
                Mes = $"{x.Periodo}",
                TotNeto = x.Cm_neto,
                TotFact = x.Cm_total,
                DifMesAnt = x.Dif_m_ant,

            }).ToList();

            #endregion

            return GeneraFileXLS(regs, _titulos, _campos, formatoFecha: "dd/MM/yyyy");
        }
    }
}
