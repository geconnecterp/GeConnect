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
    public class R001_InformeCuentaCorriente : Servicio<EntidadBase>, IGeneradorReporte
    {
        private readonly IConsultaServicio _consultaServicio;

        private readonly EmpresaGeco _empresaGeco;
        private readonly List<string> _titulos;
        private readonly List<string> _campos;
        private readonly ICuentaServicio _cuentaSv;
        private readonly ILogger _logger;
        public R001_InformeCuentaCorriente(IUnitOfWork uow, IConsultaServicio consulta,
           IOptions<EmpresaGeco> empresa, ICuentaServicio consultaSv,ILogger logger) : base(uow)
        {
            _consultaServicio = consulta;

            _empresaGeco = empresa.Value;
            _titulos = new List<string> {"N° Mov", "Fecha",  "Descripcion", "Debe", "Haber", "Saldo" };
            _campos = new List<string> {"Movimiento", "Fecha", "Descripion", "Debe", "Haber", "Saldo" };
            _cuentaSv = consultaSv;
            _logger = logger;
        }

        public string Generar(ReporteSolicitudDto solicitud)
        {

            try
            {
                #region Obteniendo registros desde la base de datos
                string ctaId;
                List<ConsCtaCteDto> registros = ObtenerDatos(solicitud, out ctaId);

                if (registros == null || registros.Count == 0)
                {
                    throw new NegocioException($"No se encontraron registros de la cuenta corriente {ctaId}.");
                }

                //buscando datos del cliente
                var c = _cuentaSv.GetCuentaComercialLista(ctaId, 'T');

                if (c == null || c.Count == 0)
                {
                    throw new NegocioException($"No se encontraron datos del cliente {ctaId}.");
                }
                var cliente = c[0];
                cliente.Monto = registros[^1].Cc_saldo;
                cliente.MontoEtiqueta = "Saldo:";

                #endregion
                // Presentación exclusiva de R001; los helpers compartidos y las exportaciones no cambian.
                return Convert.ToBase64String(CuentaCorrientePdf.Generar(solicitud, _empresaGeco, cliente, registros));

            }
            catch (NegocioException)
            {
                throw;
            }
            catch (Exception ex)
            {
                //_logger.Log(typeof(R001_InformeCuentaCorriente), Level.Error, $"Error al generar el informe de cuenta corriente: {ex.Message}", ex);
                _logger.LogError(ex, "Error en R001");

                throw new NegocioException("Se produjo un error al intentar generar el Informe de Cuenta Corriente. Para mayores datos ver el log.");
            }

        }


        public string GenerarTxt(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            List<ConsCtaCteDto> registros = ObtenerDatos(solicitud, out ctaId);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la {solicitud.Reporte} {ctaId}.");
            }
            var regs = registros.Select(x => new
            {
                Movimiento = string.IsNullOrEmpty(x.Dia_movi) ? "0000-00000000" : x.Dia_movi,
                Fecha = x.Cc_fecha,
                Descripion = $"{x.Tco_desc} {x.Cm_compte} {x.Cc_concepto}".Trim(),
                Debe = x.Cc_debe,
                Haber = x.Cc_haber,
                Saldo = x.Cc_saldo
            }).ToList();
            #endregion

            return GeneraTXT(regs, _campos, "en-US", "dd/MM/yyyy");
        }



        public string GenerarXls(ReporteSolicitudDto solicitud)
        {
            #region Obteniendo registros desde la base de datos
            string ctaId;
            List<ConsCtaCteDto> registros = ObtenerDatos(solicitud, out ctaId);

            if (registros == null || registros.Count == 0)
            {
                throw new NegocioException($"No se encontraron registros de la {solicitud.Reporte} {ctaId}.");
            }
            var regs = registros.Select(x => new
            {
                Movimiento = string.IsNullOrEmpty(x.Dia_movi) ? "0000-00000000" : x.Dia_movi,
                Fecha = x.Cc_fecha,
                Descripion = $"{x.Tco_desc} {x.Cm_compte} {x.Cc_concepto}".Trim(),
                Debe = x.Cc_debe,
                Haber = x.Cc_haber,
                Saldo = x.Cc_saldo
            }).ToList();
            #endregion

            return GeneraFileXLS(regs, _titulos, _campos, formatoFecha: "dd/MM/yyyy");
        }



        private List<ConsCtaCteDto> ObtenerDatos(ReporteSolicitudDto solicitud, out string ctaId)
        {

            //Se obtienen los parámetros del reporte
            //Se obtiene la cuenta del cliente (ctaId) y la fecha desde (fechaD)
            ctaId = solicitud.Parametros.GetValueOrDefault("ctaId", "").ToString() ?? "";
            DateTime fechaD;
            var fechaStr = solicitud.Parametros.GetValueOrDefault("fechaD", "").ToString();

            if (string.IsNullOrEmpty(fechaStr) || !DateTime.TryParse(fechaStr, out fechaD))
            {
                throw new NegocioException("La fecha desde es inválida.");
            }

            fechaD = fechaStr.ToDateTime();

            //Se obtiene el id del usuario (userId) y se asignan los valores de pag y reg
            string userId = solicitud.Parametros.GetValueOrDefault("userId", "").ToString() ?? "";

            int pag = 1;
            int reg = 99999999;

            return _consultaServicio.ConsultarCuentaCorriente(ctaId, fechaD, userId, pag, reg);
        }


    }
}
