using gc.infraestructura.Dtos.Almacen.Request;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gc.sitio.Areas.Financieros.Models
{
	public class ComprobanteLiqModel
	{
		public SelectList listaTiposComptes { get; set; }
		public SelectList listaCondAfip { get; set; }
		public SelectList listaCuentaFinOrigen { get; set; }
		public AgregarCompLiqRequest itemLiq { get; set; }
	}
}
