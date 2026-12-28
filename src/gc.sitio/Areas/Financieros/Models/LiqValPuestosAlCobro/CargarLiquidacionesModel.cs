using gc.infraestructura.Dtos.Financieros;
using gc.infraestructura.Dtos.Gen;

namespace gc.sitio.Areas.Financieros.Models
{
	public class CargarLiquidacionesModel
	{
		public GridCoreSmart<LiquidacionesDto> GrillaLiquidaciones { get; set; }
	}
}
