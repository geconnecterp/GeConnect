using gc.infraestructura.Core.EntidadesComunes.Options;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Financieros;
using gc.sitio.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace gc.sitio.Areas.Financieros.Controllers.LiqValPuestosAlCobro
{
	public class LiqValPuestosAlCobroControladorBase : ControladorBase
	{
		private readonly AppSettings _setting;
		public LiqValPuestosAlCobroControladorBase(IOptions<AppSettings> options, IHttpContextAccessor contexto, ILogger logger) : base(options, contexto, logger)
		{
			_setting = options.Value;
		}

		public string CtafIdSelected
		{
			get
			{
				var txt = _context.HttpContext?.Session.GetString("CtafIdSelected");
				if (string.IsNullOrEmpty(txt) || string.IsNullOrWhiteSpace(txt))
				{
					return string.Empty;
				}
				return JsonConvert.DeserializeObject<string>(txt) ?? string.Empty;
			}
			set
			{
				var txt = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("CtafIdSelected", txt);
			}
		}

		public List<FinancieroDesdeSeleccionDeTipoDto> ListaFinancieroDesdeSeleccionDeTipo
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaFinancieroDesdeSeleccionDeTipo");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<FinancieroDesdeSeleccionDeTipoDto>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaFinancieroDesdeSeleccionDeTipo", json);
			}
		}

		public List<LiquidacionesDto> ListaLiquidaciones
		{
			get
			{
				var json = _context.HttpContext?.Session.GetString("ListaLiquidaciones");
				if (string.IsNullOrEmpty(json) || string.IsNullOrWhiteSpace(json))
				{
					return [];
				}
				return JsonConvert.DeserializeObject<List<LiquidacionesDto>>(json) ?? [];
			}
			set
			{
				var json = JsonConvert.SerializeObject(value);
				_context.HttpContext?.Session.SetString("ListaLiquidaciones", json);
			}
		}
	}
}
