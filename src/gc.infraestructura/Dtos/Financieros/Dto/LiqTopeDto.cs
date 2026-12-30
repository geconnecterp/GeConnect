
namespace gc.infraestructura.Dtos.Financieros
{
	public class LiqTopeDto : Dtos.Dto
	{
		public string legajo { get; set; } = string.Empty;
		public decimal importe { get; set; } = 0.00M;
	}
}
