
namespace gc.infraestructura.Dtos.Ventas
{
	public class CuponEnGecoDto : Dto
	{
		public string caja_nro_proceso { get; set; } = string.Empty;

		public int caja_nro_cierre { get; set; }

		public int caja_nro_rend { get; set; }

		public int rend_item { get; set; }

		public string rend_dato1_valor { get; set; } = string.Empty;

		public string rend_dato2_valor { get; set; } = string.Empty;

		public string rend_dato3_valor { get; set; } = string.Empty;

		public DateTime rend_fecha_valor { get; set; }

		public int rend_opcion_cuota { get; set; }

		public decimal rend_importe_ok { get; set; }

		public string ins_id { get; set; } = string.Empty;

		public string ins_desc { get; set; } = string.Empty;

		public string estado { get; set; } = string.Empty;
	}
}
