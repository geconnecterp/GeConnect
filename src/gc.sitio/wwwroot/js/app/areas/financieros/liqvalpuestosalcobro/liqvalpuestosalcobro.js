$(function () {
	$(document).on("click", "#btnSiguiente1", btnSiguiente1Validar);
	$(document).on("click", "#btnSiguiente2", btnSiguiente2Validar);
	$(document).on("click", "#btnSiguiente3", btnSiguiente3Validar);
	$(document).on("click", "#btnAbmCancelar1", btnAbmCancelar1Validar);
	$(document).on("click", "#btnAnterior2", btnAnterior2Validar);
	$(document).on("click", "#btnAnterior3", btnAnterior3Validar);
	$(document).on("click", "#btnAnterior4", btnAnterior4Validar);
	$(document).on("click", "#btnConfirmar1", btnConfirmar1Validar);
	//
	$(document).on('change', 'tbValores input[type="checkbox"]', function () {
		ActualizarTotalSeleccionado();
	});
});

function btnSiguiente1Validar() {
	var tipo = $("#listaTipoMedioPago").val();
	if (tipo && tipo != "") {
		var tcf_id = tipo;
		tipoMedioPagoSelected = tipo;
		var data = { tcf_id };
		PostGenHtml(data, cargarLiquidacionesUrl, function (obj) {
			$("#divPrincipal").html(obj);
			CargarEventosCargaDeLiquidaciones();
		});
	}
	else {
		AbrirMensaje("ATENCIÓN", "Debe seleccionar un Tipo de Medio de Pago.", function () {
			$("#msjModal").modal("hide");
			$("#listaTipoMedioPago").trigger("focus");
			return true;
		}, false, ["Aceptar"], "error!", null);
	}
}

function InicializarGrillaObligaciones() {
	var data = {};
	PostGenHtml(data, cargarLiquidacionesUrl, function (obj) {
		$("#divObligaciones").html(obj);
	});
}

function CargarEventosCargaDeLiquidaciones() {

	// Evento delegado para cambios del checkbox
	$(document)
		.off("change.cargaLiquidaciones", "#chkCargarDesdeArchivo")
		.on("change.cargaLiquidaciones", "#chkCargarDesdeArchivo", function () {

			var cargarDesdeArchivo = $(this).is(":checked");

			$("#btnCargarDesdeArchivo").toggle(cargarDesdeArchivo);
			$("#listaOrigenFileLiquidacion").toggle(cargarDesdeArchivo);
			$("#btnCargarValoresAlCobro").toggle(!cargarDesdeArchivo);

		});

	// Establecer el estado inicial y sincronizar los controles
	$("#chkCargarDesdeArchivo")
		.prop("checked", true)
		.trigger("change");
}

function btnAnterior2Validar() {
	var data = {};
	PostGenHtml(data, paso1Url, function (obj) {
		$("#divPrincipal").html(obj);
	});
}

function btnSiguiente2Validar() { }
function btnSiguiente3Validar() { }
function btnAbmCancelar1Validar() { }
function btnAnterior3Validar() { }
function btnAnterior4Validar() { }
function btnConfirmar1Validar() { }