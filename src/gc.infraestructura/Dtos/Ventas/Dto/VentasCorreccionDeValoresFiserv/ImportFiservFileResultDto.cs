
namespace gc.infraestructura.Dtos.Ventas
{
	public class ImportFiservFileResultDto : Dto
	{
		public string json_cierres { get; set; } = string.Empty;
		public string json_cupones { get; set; } = string.Empty;
		public string json_file { get; set; } = string.Empty;
	}
}
