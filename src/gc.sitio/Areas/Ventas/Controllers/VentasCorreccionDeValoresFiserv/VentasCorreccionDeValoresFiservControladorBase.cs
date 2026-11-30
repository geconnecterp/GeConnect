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

		public string JsonTransaccionesCierres
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("JsonTransaccionesCierres");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return string.Empty;
				}
				return JsonConvert.DeserializeObject<string>(json) ?? string.Empty;
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("JsonTransaccionesCierres", json);
			}
		}

		public string JsonTransaccionesCupones
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("JsonTransaccionesCupones");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return string.Empty;
				}
				return JsonConvert.DeserializeObject<string>(json) ?? string.Empty;
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("JsonTransaccionesCupones", json);
			}
		}

		public string JsonTransaccionesFile
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("JsonTransaccionesFile");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return string.Empty;
				}
				return JsonConvert.DeserializeObject<string>(json) ?? string.Empty;
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("JsonTransaccionesFile", json);
			}
		}

	}
}
