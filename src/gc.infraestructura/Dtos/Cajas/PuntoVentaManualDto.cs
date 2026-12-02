namespace gc.infraestructura.Dtos.Cajas;

public sealed class PuntoVentaManualDto
{
    public string caja_id { get; set; } = "";
    public string caja_nombre { get; set; } = "";
}

public sealed class TipoManualDto
{
    public string caja_id { get; set; } = "";
    public string tco_id { get; set; } = "";
    public string tco_desc { get; set; } = "";
    public string tco_letra { get; set; } = "";
    public string tco_tipo { get; set; } = "";
}
