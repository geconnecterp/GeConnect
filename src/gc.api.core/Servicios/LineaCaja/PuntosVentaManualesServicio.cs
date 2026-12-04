using System.Data;
using gc.api.core.Constantes;
using gc.infraestructura.Dtos.Cajas.Request;
using gc.infraestructura.Dtos.Gen;
using Microsoft.Data.SqlClient;
using gc.api.core.Entidades;
using gc.api.core.Interfaces.Datos;
using gc.infraestructura.Dtos.Cajas;

namespace gc.api.core.Servicios.LineaCaja;

public sealed class PuntosVentaManualesServicio(IUnitOfWork unidad) : Servicio<EntidadBase>(unidad)
{
    public List<PuntoVentaManualDto> Puntos(string sucursal) =>
        _repository.EjecutarLstSpExt<PuntoVentaManualDto>("SPGECO_CAJA_PV_Manuales", [new("@adm_id", sucursal)])
            .Where(p => !string.IsNullOrWhiteSpace(p.caja_id))
            .Select(p => new PuntoVentaManualDto { caja_id = p.caja_id.Trim(), caja_nombre = p.caja_nombre.Trim() })
            .DistinctBy(p => p.caja_id).OrderBy(p => p.caja_id).ToList();

    public List<TipoManualDto> Tipos(string sucursal, string punto)
    {
        if (!Puntos(sucursal).Any(p => p.caja_id == punto))
            throw new ArgumentException("El PV manual no pertenece a la sucursal.");
        return _repository.EjecutarLstSpExt<TipoManualDto>("SPGECO_CAJA_PV_Manuales_Tco", [new("@caja_id", punto)])
            .Where(t => t.caja_id?.Trim() == punto && !string.IsNullOrWhiteSpace(t.tco_id))
            .Select(t => new TipoManualDto {
                caja_id = punto, tco_id = t.tco_id.Trim(), tco_desc = t.tco_desc.Trim(),
                tco_tipo = t.tco_tipo.Trim(), tco_letra = t.tco_letra.Trim()
            }).DistinctBy(t => t.tco_id).OrderBy(t => t.tco_id).ToList();
    }

    public RespuestaDto Confirmar(ConfirmarManualDto r, string sucursal, string usuario)
    {
        var caja = _repository.EjecutarLstSpExt<CajaDatosDto>(ConstantesGC.StoredProcedures.SP_CAJA_DATOS,
            [new("@caja_id", r.caja_id)]).SingleOrDefault();
        if (caja?.adm_id?.Trim() != sucursal || caja.caja_nro_proceso?.Trim() != r.caja_nro_proceso ||
            !int.TryParse(caja.caja_nro_cierre, out var cierre) || cierre != r.caja_nro_cierre)
            return new() { resultado = -1, resultado_msj = "El puesto, el proceso o el cierre ya no corresponde a la sesión. Vuelva a ingresar a Caja." };

        return _repository.EjecutarLstSpExt<RespuestaDto>("SPGECO_CAJA_Ope_Confirmar_Manual",
        [
            new("@caja_id", r.caja_id), new("@usu_id", usuario), new("@adm_id", sucursal),
            new("@caja_nro_proceso", r.caja_nro_proceso), new("@caja_nro_cierre", SqlDbType.Int) { Value = cierre },
            new("@usu_id_autoriza", SqlDbType.VarChar, 10) { Value = DBNull.Value },
            new("@cta_id", r.cta_id), new("@co_tipo", "MA"), new("@tco_letra", r.tco_letra),
            new("@pv_manual", r.pv_manual), new("@tco_id", r.tco_id), new("@numero_manual", r.numero_manual),
            new("@fecha_emision", SqlDbType.Date) { Value = r.fecha_emision.ToDateTime(TimeOnly.MinValue) },
            new("@afip_id", r.afip_id), new("@tdoc_id", r.tdoc_id), new("@cta_documento", r.cta_documento),
            new("@cta_denominacion", r.cta_denominacion), new("@cta_domicilio", r.cta_domicilio),
            new("@json_p", SqlDbType.VarChar, -1) { Value = r.json_p },
            new("@json_subtotal", SqlDbType.VarChar, -1) { Value = r.json_subtotal }
        ]).Single();
    }
}
