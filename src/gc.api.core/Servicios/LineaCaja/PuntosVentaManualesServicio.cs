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
}
