
namespace gc.infraestructura.Dtos.Ventas
{
	public class CuponesNoEncontradosDto : Dto
	{
		public int id { get; set; }
		public DateTime fecha { get; set; }
		public string ins_id { get; set; } = string.Empty;
		public string rb_dato1_valor { get; set; } = string.Empty;
		public string rb_dato2_valor { get; set; } = string.Empty;
		public string rb_dato3_valor { get; set; } = string.Empty;
		public string rb_opcion_cuota { get; set; } = string.Empty;
		public decimal rb_importe { get; set; }
		public string estado { get; set; } = string.Empty;
		public string n_tran { get; set; } = string.Empty;
		public string n_term { get; set; } = string.Empty;
		public string producto { get; set; } = string.Empty;
		public string parte { get; set; } = string.Empty;
	}
}
