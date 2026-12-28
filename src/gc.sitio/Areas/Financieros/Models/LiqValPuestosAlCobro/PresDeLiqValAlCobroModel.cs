using Microsoft.AspNetCore.Mvc.Rendering;

namespace gc.sitio.Areas.Financieros.Models
{
	public class PresDeLiqValAlCobroModel
	{
		public string tpo_medio { get; set; } = string.Empty;
		public SelectList ListaTipoMedioDePago { get; set; }
	}
}
