
namespace gc.infraestructura.Dtos.Financieros
{
	public class FinancieroConciliaDatosDto : Dtos.Dto
	{
		public string json_s { get; set; } = string.Empty;
		public string json_e { get; set; } = string.Empty;
	}

	public class FinancieroConciliaNroDto : FinancieroConciliaDatosDto
	{
	}
}
