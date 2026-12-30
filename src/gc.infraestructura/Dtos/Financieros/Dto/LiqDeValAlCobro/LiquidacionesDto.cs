
namespace gc.infraestructura.Dtos.Financieros.Dto.LiqDeValAlCobro
{
	public class LiquidacionesDto : Dtos.Dto
	{
		public string id { get; set; } = string.Empty;
		public string cuenta { get; set; } = string.Empty;
		public string comprobante { get; set; } = string.Empty;
		public DateTime vencimiento { get; set; }
		public decimal importe_comprobante { get; set; }
		public string cupon_liq { get; set; } = string.Empty;
		public string cupon_en_geco { get; set; } = string.Empty;
		public decimal al_cobro_liq { get; set; }
		public decimal al_cobro_acred { get; set; }
		public bool procesar { get; set; } = true;
	}
}
