
namespace gc.infraestructura.Dtos.Ventas
{
	public class CierreGecoDto : Dto
	{
		public string adm_id { get; set; } = string.Empty;
		public string adm_nombre { get; set; } = string.Empty;
		public string usu_id { get; set; } = string.Empty;
		public string caja_nro_proceso { get; set; } = string.Empty;
		public int caja_nro_cierre { get; set; }
		public int caja_nro_rend { get; set; }
		public int cupones_totales { get; set; }
		public int cupones_encontrados { get; set; }
	}
}
