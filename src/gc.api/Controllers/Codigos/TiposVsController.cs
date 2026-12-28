using AutoMapper;
using gc.api.core.Contratos.Servicios;
using gc.api.core.Contratos.Servicios.Tipos;
using gc.infraestructura.Core.Interfaces;
using gc.infraestructura.Core.Responses;
using gc.infraestructura.Dtos;
using gc.infraestructura.Dtos.Tipos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace gc.api.Controllers.Codigos
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class TiposVsController : ControllerBase
    {
        private readonly IMapper _mapper;       
        private readonly IUriService _uriService;
        private readonly ILogger<TiposVsController> _logger;
        private readonly ICondicionAfipServicio _condicionAfipServicio;
        private readonly ICondicionIBServicio _condicionIBServicio;
        private readonly IDepartamentoServicio _departamentoServicio;
        private readonly IFormaDePagoServicio _formaDePagoServicio;
        private readonly INaturalezaJuridicaServicio _naturalezaJuridicaServicio;
        private readonly IProvinciaServicio _provinciaServicio;
        private readonly ITipoCanalServicio _tipoCanalServicio;
        private readonly ITipoCuentaBcoServicio _tipoCuentaBcoServicio;
		private readonly ITiposDocumentoServicio _tiposDocumentoServicio;
		private readonly IListaPrecioServicio _listaPrecioServicio;
		private readonly IVendedorServicio _vendedorServicio;
		private readonly IRepartidorServicio _repartidorServicio;
		private readonly IFinancieroServicio _financieroServicio;
		private readonly ITipoContactoServicio _tipoContactoServicio;
		private readonly ITipoObsServicio _tipoObsServicio;
		private readonly ITipoOpeIvaServicio _tipoOpeIvaServicio;
		private readonly ITipoProveedorServicio _tipoProveedorServicio;
		private readonly ITipoGastoServicio _tipoGastoServicio;
		private readonly ITipoRetGanServicio _tipoRetGanServicio;
		private readonly ITipoRetIbServicio _tipoRetIbServicio;
		private readonly ITipoCuentaFinServicio _tipoCuentaFinServicio;
		private readonly ITipoCuentaGastoServicio _tipoCuentaGastoServicio;
		private readonly ITipoMonedaServicio _tipoMonedaServicio;
		private readonly IOrdenDeCompraEstadoServicio _ordenDeCompraEstadoServicio;
		private readonly ITipoTributoServicio _tipoTributoServicio;
		private readonly ITipoDtoValorizaRprServicio _tipoDtoValorizaRprServicio;
		private readonly ITipoOrdenDePagoServicio _tipoOrdenDePagoServicio;
		private readonly ITipoTransferenciaServicio _tipoTramsferenciaServicio;
		private readonly ITipoConciliadoServicio _tipoConciliadoServicio;
		private readonly ITipoAnticipoEmpleadoServicio _tipoAnticipoEmpleadoServicio;
		private readonly ITipoImpuestoServicio _tipoImpuestoServicio;
		private readonly ITipoMovStkServicio _tipoMovStkServicio;
		private readonly IInventarioEstadoServicio _inventarioEstadoServicio;
		private readonly ITipoInventarioServicio _tipoInventarioServicio;
		private readonly IPedidoDeClienteEstadoServicio _pedidoDeClienteServicio;
		private readonly IPedidoInternoEstadoServicio _pedidoInternoEstadoServicio;
		private readonly ITipoTRServicio _tipoTRServicio;

		public TiposVsController( IMapper mapper, IUriService uriService, ILogger<TiposVsController> logger, ICondicionAfipServicio condicionAfipServicio,
								ICondicionIBServicio condicionIBServicio, IDepartamentoServicio departamentoServicio, IFormaDePagoServicio formaDePagoServicio,
								INaturalezaJuridicaServicio naturalezaJuridicaServicio, IProvinciaServicio provinciaServicio, ITipoCanalServicio tipoCanalServicio,
								ITipoCuentaBcoServicio tipoCuentaBcoServicio, ITiposDocumentoServicio tiposDocumentoServicio, IListaPrecioServicio listaPrecioServicio,
								IVendedorServicio vendedorServicio, IRepartidorServicio repartidorServicio, IFinancieroServicio financieroServicio,
								ITipoContactoServicio tipoContactoServicio, ITipoObsServicio tipoObsServicio, ITipoOpeIvaServicio tipoOpeIvaServicio,
								ITipoProveedorServicio tipoProveedorServicio, ITipoGastoServicio tipoGastoServicio, ITipoRetGanServicio tipoRetGanServicio,
								ITipoRetIbServicio tipoRetIbServicio, ITipoCuentaFinServicio tipoCuentaFinServicio, ITipoMonedaServicio tipoMonedaServicio,
								ITipoCuentaGastoServicio tipoCuentaGastoServicio, IOrdenDeCompraEstadoServicio ordenDeCompraEstadoServicio, ITipoTributoServicio tipoTributoServicio,
								ITipoDtoValorizaRprServicio tipoDtoValorizaRprServicio, ITipoOrdenDePagoServicio tipoOrdenDePagoServicio, ITipoTransferenciaServicio tipoTransferenciaServicio,
								ITipoConciliadoServicio tipoConciliadoServicio, ITipoAnticipoEmpleadoServicio tipoAnticipoEmpleadoServicio, ITipoImpuestoServicio tipoImpuestoServicio,
								ITipoMovStkServicio tipoMovStkServicio, IInventarioEstadoServicio inventarioEstadoServicio, ITipoInventarioServicio tipoInventarioServicio,
								IPedidoDeClienteEstadoServicio pedidoDeClienteServicio, IPedidoInternoEstadoServicio pedidoInternoEstadoServicio, ITipoTRServicio tipoTRServicio)
        {
            _mapper = mapper;
            _uriService = uriService;
            _logger = logger;
            _condicionAfipServicio = condicionAfipServicio;
            _condicionIBServicio = condicionIBServicio;
            _departamentoServicio = departamentoServicio;
            _formaDePagoServicio = formaDePagoServicio;
            _naturalezaJuridicaServicio = naturalezaJuridicaServicio;
            _provinciaServicio = provinciaServicio;
            _tipoCanalServicio = tipoCanalServicio;
            _tipoCuentaBcoServicio = tipoCuentaBcoServicio;
			_tiposDocumentoServicio = tiposDocumentoServicio;
			_listaPrecioServicio = listaPrecioServicio;
			_vendedorServicio = vendedorServicio;
			_repartidorServicio = repartidorServicio;
			_financieroServicio = financieroServicio;
			_tipoContactoServicio = tipoContactoServicio;
			_tipoObsServicio = tipoObsServicio;
			_tipoOpeIvaServicio = tipoOpeIvaServicio;
			_tipoProveedorServicio = tipoProveedorServicio;
			_tipoGastoServicio = tipoGastoServicio;
			_tipoRetGanServicio = tipoRetGanServicio;
			_tipoRetIbServicio = tipoRetIbServicio;
			_tipoCuentaFinServicio = tipoCuentaFinServicio;
			_tipoMonedaServicio = tipoMonedaServicio;
			_tipoCuentaGastoServicio = tipoCuentaGastoServicio;
			_ordenDeCompraEstadoServicio = ordenDeCompraEstadoServicio;
			_tipoTributoServicio = tipoTributoServicio;
			_tipoDtoValorizaRprServicio = tipoDtoValorizaRprServicio;
			_tipoOrdenDePagoServicio = tipoOrdenDePagoServicio;
			_tipoTramsferenciaServicio = tipoTransferenciaServicio;
			_tipoConciliadoServicio = tipoConciliadoServicio;
			_tipoAnticipoEmpleadoServicio = tipoAnticipoEmpleadoServicio;
			_tipoImpuestoServicio = tipoImpuestoServicio;
			_tipoMovStkServicio = tipoMovStkServicio;
			_inventarioEstadoServicio = inventarioEstadoServicio;
			_tipoInventarioServicio = tipoInventarioServicio;
			_pedidoDeClienteServicio = pedidoDeClienteServicio;
			_pedidoInternoEstadoServicio = pedidoInternoEstadoServicio;
			_tipoTRServicio = tipoTRServicio;
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposCuentaGastoLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoCuentaGastoDto> condAfip = _tipoCuentaGastoServicio.GetTiposCuentaGasto();
			var lista = _mapper.Map<List<TipoCuentaGastoDto>>(condAfip);

			var response = new ApiResponse<List<TipoCuentaGastoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposCuentaFinLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoCuentaFinDto> condAfip = _tipoCuentaFinServicio.GetTiposCuentaFin();
			var lista = _mapper.Map<List<TipoCuentaFinDto>>(condAfip);

			var response = new ApiResponse<List<TipoCuentaFinDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoCuentaFinParaSeleccionDeValores(string app)
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoCuentaFinDto> condAfip = _tipoCuentaFinServicio.GetTipoCuentaFinParaSeleccionDeValores(app);
			var lista = _mapper.Map<List<TipoCuentaFinDto>>(condAfip);

			var response = new ApiResponse<List<TipoCuentaFinDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetFinancieroDesdeTipoParaSeleccionDeValores(string tcf_id, string adm_id, string ctaf_estado = "%")
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<FinancieroDesdeSeleccionDeTipoDto> condAfip = _financieroServicio.GetFinancieroDesdeTipoParaSeleccionDeValores(tcf_id, adm_id, ctaf_estado);
			var lista = _mapper.Map<List<FinancieroDesdeSeleccionDeTipoDto>>(condAfip);

			var response = new ApiResponse<List<FinancieroDesdeSeleccionDeTipoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetFinancieroCarteraParaSeleccionDeValores(string ctaf_id, string cta_id = "%")
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<FinancieroCarteraDto> condAfip = _financieroServicio.GetFinancieroCarteraParaSeleccionDeValores(ctaf_id, cta_id);
			var lista = _mapper.Map<List<FinancieroCarteraDto>>(condAfip);

			var response = new ApiResponse<List<FinancieroCarteraDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetCondicionesAfipLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<CondicionAfipDto> condAfip = _condicionAfipServicio.GetCondicionesAfipLista();
			var lista = _mapper.Map<List<CondicionAfipDto>>(condAfip);

			var response = new ApiResponse<List<CondicionAfipDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetCondicionIBLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
            List<CondicionIBDto> condIB = _condicionIBServicio.GetCondicionIBLista();
			var lista = _mapper.Map<List<CondicionIBDto>>(condIB);

			var response = new ApiResponse<List<CondicionIBDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetDepartamentoPorProvinciaLista(string prov_id)
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<DepartamentoDto> deptos = _departamentoServicio.GetDepartamentoPorProvinciaLista(prov_id);
			var lista = _mapper.Map<List<DepartamentoDto>>(deptos);

			var response = new ApiResponse<List<DepartamentoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetFormaDePagoLista(string tipo = "C")
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<FormaDePagoDto> formaPago = _formaDePagoServicio.GetFormaDePagoLista(tipo);
			var lista = _mapper.Map<List<FormaDePagoDto>>(formaPago);

			var response = new ApiResponse<List<FormaDePagoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetNaturalezaJuridicaLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<NaturalezaJuridicaDto> natJud = _naturalezaJuridicaServicio.GetNaturalezaJuridicaLista();
			var lista = _mapper.Map<List<NaturalezaJuridicaDto>>(natJud);

			var response = new ApiResponse<List<NaturalezaJuridicaDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetProvinciaLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<ProvinciaDto> provincia = _provinciaServicio.GetProvinciaLista();
			var lista = _mapper.Map<List<ProvinciaDto>>(provincia);

			var response = new ApiResponse<List<ProvinciaDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoCanalLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoCanalDto> tipoCanal = _tipoCanalServicio.GetTipoCanalLista();
			var lista = _mapper.Map<List<TipoCanalDto>>(tipoCanal);

			var response = new ApiResponse<List<TipoCanalDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoCuentaBcoLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoCuentaBcoDto> tipoCuentaBco = _tipoCuentaBcoServicio.GetTipoCuentaBcoLista();
			var lista = _mapper.Map<List<TipoCuentaBcoDto>>(tipoCuentaBco);

			var response = new ApiResponse<List<TipoCuentaBcoDto>>(lista);
			return Ok(response);
		}

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetTipoDocumentoLista()
        {
            _logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
            List<TipoDocumentoDto> tipoDoc = _tiposDocumentoServicio.GetTipoDocumentoLista();
            var lista = _mapper.Map<List<TipoDocumentoDto>>(tipoDoc);

            var response = new ApiResponse<List<TipoDocumentoDto>>(lista);
            return Ok(response);
        }

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetListaDePreciosLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<ListaPrecioDto> listaPrecio = _listaPrecioServicio.GetListaPrecio();
			var lista = _mapper.Map<List<ListaPrecioDto>>(listaPrecio);

			var response = new ApiResponse<List<ListaPrecioDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetVendedoresLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<VendedorDto> vendedores = _vendedorServicio.GetVendedorLista();
			var lista = _mapper.Map<List<VendedorDto>>(vendedores);

			var response = new ApiResponse<List<VendedorDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetRepartidoresLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<RepartidorDto> repartidores = _repartidorServicio.GetRepartidorLista();
			var lista = _mapper.Map<List<RepartidorDto>>(repartidores);

			var response = new ApiResponse<List<RepartidorDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetFinancierosPorTipoCfLista(string tcf_id)
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<FinancieroDto> financiero = _financieroServicio.GetFinancierosPorTipoCfLista(tcf_id);
			var lista = _mapper.Map<List<FinancieroDto>>(financiero);

			var response = new ApiResponse<List<FinancieroDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetFinancierosRelaPorTipoCfLista(string tcf_id)
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<FinancieroDto> financiero = _financieroServicio.GetFinancierosRelaPorTipoCfLista(tcf_id);
			var lista = _mapper.Map<List<FinancieroDto>>(financiero);

			var response = new ApiResponse<List<FinancieroDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoContactoLista(string tipo = "P")
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoContactoDto> tipoCanal = _tipoContactoServicio.GetTipoContactoLista(tipo);
			var lista = _mapper.Map<List<TipoContactoDto>>(tipoCanal);

			var response = new ApiResponse<List<TipoContactoDto>>(lista);
			return Ok(response);
		}

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetTipoObsLista(string tipo = "C")
        {
            _logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoObsDto> tipoCanal = _tipoObsServicio.GetTiposDeObs(tipo);
            var lista = _mapper.Map<List<TipoObsDto>>(tipoCanal);

            var response = new ApiResponse<List<TipoObsDto>>(lista);
            return Ok(response);
        }

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoOpeIva()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoOpeIvaDto> tipoOpe = _tipoOpeIvaServicio.GetTipoOpeIva();
			var lista = _mapper.Map<List<TipoOpeIvaDto>>(tipoOpe);

			var response = new ApiResponse<List<TipoOpeIvaDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposProveedor()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoProveedorDto> tipoOpe = _tipoProveedorServicio.GetTiposProveedor();
			var lista = _mapper.Map<List<TipoProveedorDto>>(tipoOpe);

			var response = new ApiResponse<List<TipoProveedorDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoGastos()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoGastoDto> tipoOpe = _tipoGastoServicio.GetTipoGastos();
			var lista = _mapper.Map<List<TipoGastoDto>>(tipoOpe);

			var response = new ApiResponse<List<TipoGastoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoRetGan()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoRetGananciaDto> tipoOpe = _tipoRetGanServicio.GetTiposRetGanancia();
			var lista = _mapper.Map<List<TipoRetGananciaDto>>(tipoOpe);

			var response = new ApiResponse<List<TipoRetGananciaDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoRetIb()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoRetIngBrDto> tipoOpe = _tipoRetIbServicio.GetTiposRetIngBr();
			var lista = _mapper.Map<List<TipoRetIngBrDto>>(tipoOpe);

			var response = new ApiResponse<List<TipoRetIngBrDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoMonedaLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoMonedaDto> tipoOpe = _tipoMonedaServicio.GetTiposMoneda();
			var lista = _mapper.Map<List<TipoMonedaDto>>(tipoOpe);

			var response = new ApiResponse<List<TipoMonedaDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetFinancierosEstados()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<FinancieroEstadoDto> financiero = _financieroServicio.GetFinancieroEstados();
			var lista = _mapper.Map<List<FinancieroEstadoDto>>(financiero);

			var response = new ApiResponse<List<FinancieroEstadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetPlanContableCuentaLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<PlanContableDto> financiero = _financieroServicio.GetPlanContableCuentaLista();
			var lista = _mapper.Map<List<PlanContableDto>>(financiero);

			var response = new ApiResponse<List<PlanContableDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetOrdenDeCompraEstadoLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<OrdenDeCompraEstadoDto> financiero = _ordenDeCompraEstadoServicio.GetOrdenDeCompraEstadoLista();
			var lista = _mapper.Map<List<OrdenDeCompraEstadoDto>>(financiero);

			var response = new ApiResponse<List<OrdenDeCompraEstadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoTributoLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoTributoDto> financiero = _tipoTributoServicio.GetTiposTributo();
			var lista = _mapper.Map<List<TipoTributoDto>>(financiero);

			var response = new ApiResponse<List<TipoTributoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoDtoValorizaRpr()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoDtoValorizaRprDto> financiero = _tipoDtoValorizaRprServicio.GetTipoDtoValorizaRpr();
			var lista = _mapper.Map<List<TipoDtoValorizaRprDto>>(financiero);

			var response = new ApiResponse<List<TipoDtoValorizaRprDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposOrdenDePago()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoOrdenDePagoDto> financiero = _tipoOrdenDePagoServicio.GetTiposDeOrdenDePago();
			var lista = _mapper.Map<List<TipoOrdenDePagoDto>>(financiero);

			var response = new ApiResponse<List<TipoOrdenDePagoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposTransferencia()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoTransferenciaDto> financiero = _tipoTramsferenciaServicio.GetTipoTransferenciaLista();
			var lista = _mapper.Map<List<TipoTransferenciaDto>>(financiero);

			var response = new ApiResponse<List<TipoTransferenciaDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetChequesEmitidosEstadosLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<ChequeEmitidoEstadoDto> financiero = _financieroServicio.GetChequeEmitidoEstadoLista();
			var lista = _mapper.Map<List<ChequeEmitidoEstadoDto>>(financiero);

			var response = new ApiResponse<List<ChequeEmitidoEstadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTipoConciliadoLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoConciliadoDto> financiero = _tipoConciliadoServicio.GetTipoConciliadoLista();
			var lista = _mapper.Map<List<TipoConciliadoDto>>(financiero);

			var response = new ApiResponse<List<TipoConciliadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposAnticipoEmpleado()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoAnticipoEmpleadoDto> condAfip = _tipoAnticipoEmpleadoServicio.GetTiposAnticipoEmpleado();
			var lista = _mapper.Map<List<TipoAnticipoEmpleadoDto>>(condAfip);

			var response = new ApiResponse<List<TipoAnticipoEmpleadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposImpuesto()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoImpuestoDto> condAfip = _tipoImpuestoServicio.GetTiposDeImpuestos();
			var lista = _mapper.Map<List<TipoImpuestoDto>>(condAfip);

			var response = new ApiResponse<List<TipoImpuestoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposMovStk()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoMovStkDto> condAfip = _tipoMovStkServicio.ObtenerTiposDeMovimientosDeStock();
			var lista = _mapper.Map<List<TipoMovStkDto>>(condAfip);

			var response = new ApiResponse<List<TipoMovStkDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetInventarioEstados()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<InventarioEstadoDto> condAfip = _inventarioEstadoServicio.GetInventarioEstadoLista();
			var lista = _mapper.Map<List<InventarioEstadoDto>>(condAfip);

			var response = new ApiResponse<List<InventarioEstadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposEnventario()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TipoInventarioDto> condAfip = _tipoInventarioServicio.GetTiposEnventario();
			var lista = _mapper.Map<List<TipoInventarioDto>>(condAfip);

			var response = new ApiResponse<List<TipoInventarioDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetPedidoDeClienteEstados()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<PedidoDeClienteEstadoDto> condAfip = _pedidoDeClienteServicio.GetPedidoDeClienteEstados();
			var lista = _mapper.Map<List<PedidoDeClienteEstadoDto>>(condAfip);

			var response = new ApiResponse<List<PedidoDeClienteEstadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetPedidoInternoEstados()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<PedidoInternoEstadoDto> condPIE = _pedidoInternoEstadoServicio.GetPedidoInternoEstados();
			var lista = _mapper.Map<List<PedidoInternoEstadoDto>>(condPIE);

			var response = new ApiResponse<List<PedidoInternoEstadoDto>>(lista);
			return Ok(response);
		}

		[HttpGet]
		[Route("[action]")]
		public IActionResult GetTiposTRLista()
		{
			_logger.LogInformation($"{GetType().Name} - {MethodBase.GetCurrentMethod()?.Name}");
			List<TRTipoDto> financiero = _tipoTRServicio.GetTiposTR();
			var lista = _mapper.Map<List<TRTipoDto>>(financiero);
			var response = new ApiResponse<List<TRTipoDto>>(lista);
			return Ok(response);
		}
	}
}
