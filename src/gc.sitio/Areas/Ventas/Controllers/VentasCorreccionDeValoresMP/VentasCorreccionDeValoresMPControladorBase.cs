using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Almacen;
using gc.infraestructura.Dtos.Ventas;
using gc.sitio.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using static gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresFiserv.VentasCorreccionDeValoresFiservController;
using static gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresMP.VentasCorreccionDeValoresMPController;

namespace gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresMP
{
	public class VentasCorreccionDeValoresMPControladorBase : ControladorBase
	{
		private readonly AppSettings _setting;
		public VentasCorreccionDeValoresMPControladorBase(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger logger) : base(options, contexto, logger)
		{
			_setting = options.Value;
		}

		public List<CuentaDto> ClientesLista
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ClientesLista") ?? string.Empty;
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return new List<CuentaDto>();
				}
				return JsonConvert.DeserializeObject<List<CuentaDto>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ClientesLista", json);
			}
		}

		public List<VtasPVCtlProcesoDto> VtasPVCtlProcesoLista
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("VtasPVCtlProcesoLista") ?? string.Empty;
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<VtasPVCtlProcesoDto>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("VtasPVCtlProcesoLista", json);
			}
		}

		public List<TransaccionMPModel> JsonTransaccionesMPSource
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("JsonTransaccionesMPSource");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<TransaccionMPModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("JsonTransaccionesMPSource", json);
			}
		}

		public List<CierreMPModel> ListaTransaccionesCierresMP
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaTransaccionesCierresMP");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<CierreMPModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaTransaccionesCierresMP", json);
			}
		}

		public List<CuponMPModel> ListaTransaccionesCuponesMP
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaTransaccionesCuponesMP");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<CuponMPModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaTransaccionesCuponesMP", json);
			}
		}

		public List<CuponNoEncontradoMPModel> ListaTransaccionesFileMP
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaTransaccionesFileMP");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<CuponNoEncontradoMPModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaTransaccionesFileMP", json);
			}
		}


		public List<ABMChequeListaDto> ChequesLista
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ChequesLista") ?? string.Empty;
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return new List<ABMChequeListaDto>();
				}
				return JsonConvert.DeserializeObject<List<ABMChequeListaDto>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ChequesLista", json);
			}
		}
	}
}
