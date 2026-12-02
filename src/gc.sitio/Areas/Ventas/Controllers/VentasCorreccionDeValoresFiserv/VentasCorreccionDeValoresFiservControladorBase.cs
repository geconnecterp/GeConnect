using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Almacen;
using gc.infraestructura.Dtos.Ventas;
using gc.sitio.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using static gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresFiserv.VentasCorreccionDeValoresFiservController;

namespace gc.sitio.Areas.Ventas.Controllers.VentasCorreccionDeValoresFiserv
{
	public class VentasCorreccionDeValoresFiservControladorBase : ControladorBase
	{
		private readonly AppSettings _setting;
		public VentasCorreccionDeValoresFiservControladorBase(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger logger) : base(options, contexto, logger)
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

		public List<TransaccionFiservModel> JsonTransaccionesSource
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("JsonTransaccionesSource");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<TransaccionFiservModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("JsonTransaccionesSource", json);
			}
		}

		public List<CierreFiservModel> ListaTransaccionesCierres
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaTransaccionesCierres");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<CierreFiservModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaTransaccionesCierres", json);
			}
		}

		public List<CuponFiservModel> ListaTransaccionesCupones
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaTransaccionesCupones");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<CuponFiservModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaTransaccionesCupones", json);
			}
		}

		public List<CuponNoEncontradoModel> ListaTransaccionesFile
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaTransaccionesFile");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<CuponNoEncontradoModel>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaTransaccionesFile", json);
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
