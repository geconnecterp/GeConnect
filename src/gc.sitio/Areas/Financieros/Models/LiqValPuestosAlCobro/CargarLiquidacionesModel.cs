using gc.infraestructura.Dtos.Financieros;
using gc.infraestructura.Dtos.Gen;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gc.sitio.Areas.Financieros.Models
{
	public class CargarLiquidacionesModel
	{
		public GridCoreSmart<LiquidacionesDto> GrillaLiquidaciones { get; set; }
		public string origen { get; set; } = string.Empty;
		public SelectList ListaOrigenFileLiquidacion { get; set; }
	}
}
