
namespace gc.infraestructura.Dtos.Financieros
{
	public class FinancieroTopeCtaDto : Dtos.Dto
	{
		public decimal? saldo { get; set; }
	}

	public class FinancieroTopeCtaListaDto : Dtos.Dto
	{
		public string cta_id { get; set; }
		public decimal? saldo { get; set; }
	}
}
