using gc.infraestructura.Dtos.Ventas;

namespace gc.sitio.Areas.Ventas.Models.VentasCajasCorreccionValores
{
	//EF -> Efectivo
	public class MedioDePagoFiservEFModel : IMedioDePago
	{
		public VtasPVCtlRendDetalleDto Item { get; set; }
	}
}
