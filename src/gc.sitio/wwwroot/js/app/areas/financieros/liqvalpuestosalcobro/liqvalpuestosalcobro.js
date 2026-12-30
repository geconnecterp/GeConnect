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
			CargarSeccionDatosDeObligacion();
			InicializarTablaTotales();
			CargarGrillaOtrosTributos();
			CargarGrillaConceptosFacturados(true);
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

function InicializarTablaTotales() {
	var data = { tco_id: "", cm_compte: "", inicializa: true };
	PostGenHtml(data, inicializarTablaTotalesUrl, function (obj) {
		$("#divTotales").html(obj);
	});
}

function CargarSeccionDatosDeObligacion() {
	var data = {};
	PostGenHtml(data, inicializarSeccionDatosDeObligacionUrl, function (obj) {
		$("#divDatosDeObligacion").html(obj);
		$(".activable").prop("disabled", false);
		CargarEventosDeSeccionDatosDeObligacion();
		CargarMascaras();
	});
}

function onChangeCondAfip(x) {
	var condAfip = $("#listaCondAfip").val();
	if (condAfip != "") {
		var data = { condAfip };
		PostGenHtml(data, buscarTiposComptesUrl, function (obj) {
			$("#divTipoCompte").html(obj);
			return true
		});
	}
	AplicarMascaraCuit(condAfip)
}

function onChangeCuentaFinOrigen(x){

}

function CuitCompleto() {
	const valor = $("#itemLiq_cm_cuit").inputmask('unmaskedvalue');
	return valor.length === 11; // CUIT completo
}

function CargarMascaras() {
	//$("#itemLiq_cm_cuit").inputmask("99-99999999-9");
	var tipo = $("#listaCondAfip").val();
	if (tipo != "") {
		AplicarMascaraCuit(tipo);
	}
	else {
		AplicarMascaraCuit("00");
	}
	$("#itemLiq_cm_compte_pto_vta").inputmask("9999");
	$("#itemLiq_cm_compte_pto_nro").inputmask("99999999");

	//var now = moment().format('yyyy-MM-DD');
	var now = $("#itemLiq_cm_fecha").val();
	$("#itemLiq_cm_fecha").attr('max', now);
	$("#itemLiq_cm_fecha").val(now);
}

function AplicarMascaraCuit(valor) {
	const requiereCuit = ["01", "04", "06"].includes(valor);
	const $cuit = $("#itemLiq_cm_cuit");
	const $label = $("#lblCuit");

	if (requiereCuit) {
		// Cambiar label
		$label.text("CUIT:");

		// Aplicar máscara CUIT
		$cuit.inputmask("99-99999999-9");
		$cuit.prop("disabled", false);

	} else {
		// Cambiar label
		$label.text("Otro Doc.:");

		// Quitar máscara y limpiar
		$cuit.inputmask("remove");
		$cuit.val("");
		// Si querés deshabilitarlo:
		// $cuit.prop("disabled", true);
	}
}

function CargarEventosDeSeccionDatosDeObligacion() {
	$(document).off("change", "#listaCuentafinOrigen");
	$(document).on("change", "#listaCuentafinOrigen", ControlalistaCuentaFinOrigenSelected);
	$(document).off("change", "#listaCondAfip");
	$(document).on("change", "#listaCondAfip", ControlalistaCondAfipSelected);
	$(document).off("change", "#listaTCompte");
	$(document).on("change", "#listaTCompte", ControlalistaTCompteSelected);
	$(document).off("keyup", "#itemLiq_cm_cuit");
	$(document).on("keyup", "#itemLiq_cm_cuit", ControlaKeyUpCmCuit);
	$(document).off("focusout", "#itemLiq_cm_cuit");
	$(document).on("focusout", "#itemLiq_cm_cuit", ControlaFocusOutCmCuit);
	$(document).off("keyup", "#itemLiq_cm_nombre");
	$(document).on("keyup", "#itemLiq_cm_nombre", ControlaKeyUpCmNombre);
	$(document).off("keyup", "#itemLiq_cm_domicilio");
	$(document).on("keyup", "#itemLiq_cm_domicilio", ControlaKeyUpCmDomicilio);
	$(document).off("keyup", "#itemLiq_cm_compte_pto_vta");
	$(document).on("keyup", "#itemLiq_cm_compte_pto_vta", ControlaKeyUpComptePtoVta);
	$(document).off("focusout", "#itemLiq_cm_compte_pto_vta");
	$(document).on("focusout", "#itemLiq_cm_compte_pto_vta", ControlaFocusOutComptePtoVta);
	$(document).off("keyup", "#itemLiq_cm_compte_pto_nro");
	$(document).on("keyup", "#itemLiq_cm_compte_pto_nro", ControlaKeyUpCompteNro);
	$(document).off("focusout", "#itemLiq_cm_compte_pto_nro");
	$(document).on("focusout", "#itemLiq_cm_compte_pto_nro", ControlaFocusOutCompteNro);
	$(document).off("keyup", "#itemLiq_cm_fecha");
	$(document).on("keyup", "#itemLiq_cm_fecha", ControlaKeyUpCmFecha);
	$(document).off("blur", "#itemLiq_cm_fecha");
	$(document).on("blur", "#itemLiq_cm_fecha", ValidarCMFecha);
	$(document).off("click", "#btnAgregarConceptoFacturado");
	$(document).on("click", "#btnAgregarConceptoFacturado", AbrirModalConceptoFacturado); //Abrir modal
	$(document).off("click", "#btnAgregarOtroTributo");
	$(document).on("click", "#btnAgregarOtroTributo", AbrirModalAgregarOtroTributo); //Abrir modal
}

function ValidarCMFecha() {
	const desde = $("#itemLiq_cm_fecha").val();
	var minDesde = moment(desde);
	var min = moment().add(-6, 'years');
	if (minDesde && min && minDesde < min) {
		$("#itemLiq_cm_fecha").val(moment().format('yyyy-MM-DD'));
		AbrirMensaje("ATENCIÓN", "El valór mínimo de fecha no puede superar los 6 años hacia atrás.", function () {
			$("#msjModal").modal("hide");
			$("#itemLiq_cm_fecha").trigger("focus");
			return true;
		}, false, ["Aceptar"], "error!", null);
	}
}

function ControlaKeyUpCmFecha(e) {
	if ($("#itemLiq_cm_fecha").val() != "") {
	}
}

function ControlaFocusOutCompteNro() {
	var nro = $("#itemLiq_cm_compte_pto_nro").inputmask('unmaskedvalue');
	if (nro != "") {
		var aux = $("#itemLiq_cm_compte_pto_nro").inputmask('unmaskedvalue').padStart(8, '0');
		$("#itemLiq_cm_compte_pto_nro").val(aux);
		$("#itemLiq_cm_fecha").trigger("focus");
	}
}

function ControlaKeyUpCompteNro(e) {
	if (e.which == 13 || e.which == 109) {
		var aux = $("#itemLiq_cm_compte_pto_nro").inputmask('unmaskedvalue').padStart(8, '0');
		$("#itemLiq_cm_compte_pto_nro").val(aux);
		$("#itemLiq_cm_fecha").trigger("focus");
	}
}

function ControlaFocusOutComptePtoVta() {
	var ptv = $("#itemLiq_cm_compte_pto_vta").inputmask('unmaskedvalue');
	if (ptv != "") {
		var aux = $("#itemLiq_cm_compte_pto_vta").inputmask('unmaskedvalue').padStart(4, '0');
		$("#itemLiq_cm_compte_pto_vta").val(aux);
		$("#itemLiq_cm_compte_pto_nro").trigger("focus");
	}
}

function ControlaKeyUpComptePtoVta(e) {
	if (e.which == 13 || e.which == 109) {
		var aux = $("#itemLiq_cm_compte_pto_vta").inputmask('unmaskedvalue').padStart(4, '0');
		$("#itemLiq_cm_compte_pto_vta").val(aux);
		$("#itemLiq_cm_compte_pto_nro").trigger("focus");
	}
}

function ControlalistaTCompteSelected() {
	if ($("#listaTCompte").val() != "") {
		$("#itemLiq_cm_compte_pto_vta").trigger("focus");
	}
}

function ControlaKeyUpCmDomicilio(e) {
	if (e.which == 13 || e.which == 109) {
		$("#listaTCompte").trigger("focus");
	}
}

function ControlaKeyUpCmNombre() {
	if (e.which == 13 || e.which == 109) {
		$("#itemLiq_cm_domicilio").trigger("focus");
	}
}

function ControlaFocusOutCmCuit() {
	if (CuitCompleto()) {
		BuscarCuentaPorCuit($("#itemLiq_cm_cuit").inputmask('unmaskedvalue'));
	}
}
function ControlaKeyUpCmCuit(e) {
	if (e.which == 13 || e.which == 109) {
		if (CuitCompleto()) {
			BuscarCuentaPorCuit($("#itemLiq_cm_cuit").inputmask('unmaskedvalue'));
		}
	}
}

function ControlalistaCuentaFinOrigenSelected() {
	if ($("#listaCuentafinOrigen").val() != "") {
		$("#listaCondAfip").trigger("focus");
	}
}

function ControlalistaCondAfipSelected() {
	if ($("#listaCondAfip").val() != "") {
		$("#itemLiq_cm_cuit").trigger("focus");
	}
}

function InicializarGrillaObligaciones() {
	var data = {};
	PostGenHtml(data, cargarLiquidacionesUrl, function (obj) {
		$("#divObligaciones").html(obj);
	});
}

function BuscarCuentaPorCuit(cuit) {
	AbrirWaiting("Buscando datos de la cuenta por CUIT...");
	var data = { cuit: cuit };
	PostGen(data, buscarCuentaPorCuitUrl, function (obj) {
		CerrarWaiting();
		if (obj.error === true) {
			ControlaMensajeError(obj.msg);
			$("#itemLiq_cm_nombre").val("");
			$("#itemLiq_cm_domicilio").val("");
			aNombreDe = "";
			$("#itemLiq_cm_cuit").trigger("focus");
		}
		else {
			if (obj.data != null) {
				$("#CtaId").val(obj.data.cta_id);
				$("#itemLiq_cm_nombre").val(obj.data.nombre);
				$("#itemLiq_cm_domicilio").val(obj.data.domicilio);
				aNombreDe = obj.data.nombre;
				$("#itemLiq_cm_nombre").trigger("focus");
			}
			else {
				ControlaMensajeError("No se encontró una cuenta asociada al CUIT ingresado.");
				$("#itemLiq_cm_nombre").val("");
				$("#itemLiq_cm_domicilio").val("");
				aNombreDe = "";
				$("#itemLiq_cm_cuit").trigger("focus");
			}
		}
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

function tableUpDownArrow() {
	var table = document.querySelector('#tbGridOtroTributo tbody');
	if (table == undefined)
		return;
	if (table.rows[0] == undefined)
		return;
	const myTable = table
		, nbRows = myTable.rows.length
		, nbCells = myTable.rows[0].cells.length
		, movKey = {
			ArrowUp: p => { p.r = (--p.r + nbRows) % nbRows }
			, ArrowLeft: p => { p.c = (--p.c + nbCells) % nbCells }
			, ArrowDown: p => {
				p.r = ++p.r % nbRows
			}
			, ArrowRight: p => { p.c = ++p.c % nbCells }
			, Tab: p => {
				p.r = ++p.r % nbRows
			}
		}

	myTable
		.querySelectorAll('input, [contenteditable=true]')
		.forEach(elm => {
			elm.onfocus = e => {
				let sPos = myTable.querySelector('.selected-row')
					, tdPos = elm.parentNode

				if (sPos) sPos.classList.remove('selected-row')

				tdPos.classList.add('selected-row')
			}
		})


	document.onkeydown = e => {
		let sPos = myTable.querySelector('.selected-row')
			, evt = (e == null ? event : e)
			, pos = {
				r: sPos ? sPos.rowIndex : -1
				, c: sPos ? (sPos.cellIndex ? sPos.cellIndex : cellIndexTemp) : -1
			}

		if (sPos &&
			(evt.altKey && evt.shiftKey && movKey[evt.code])
			||
			(evt.ctrlKey && movKey[evt.code])
			//||
			//evt.code === 'Tab'
		) {
			let loop = true
				, nxFocus = null
				, cell = null

			do {
				if (evt.code === 'ArrowDown' && pos.r == nbRows)
					pos.r = 0;
				if (evt.code === 'Tab' && evt.shiftKey && pos.r == 0)
					pos.r = nbRows - 1;
				if (evt.code === 'Tab' && evt.shiftKey) {
					movKey['ArrowUp'](pos)
				}
				else
					movKey[evt.code](pos);

				if (pos.r == nbRows)
					cell = myTable.rows[pos.r - 1].cells[pos.c];
				else
					cell = myTable.rows[pos.r].cells[pos.c];
				if (pos.r == 0)
					pos.r = nbRows;
				else if (pos.r == nbRows)
					pos.r = nbRows;

				nxFocus = myTable.rows[pos.r - 1].cells[pos.c]

				if (nxFocus
					&& cell.style.display !== 'none'
					&& cell.parentNode.style.display !== 'none') {
					nxFocus.focus();
					nxFocus.closest('tr').classList.add('selected-row');
					nxFocus.focus();
					loop = false
				}
			}
			while (loop)
			if (evt.code === 'Tab') {
				event.preventDefault();
			}
		}
		else if (evt.code === 'Enter')
			event.preventDefault();
		else if (evt.code === 'NumpadEnter')
			event.preventDefault();
	}
}

function FormatearValores(grilla, idx) {
	$(grilla).find('tr').each(function (i, el) {
		var td = $(this).find('td');
		if (td.length > 0) {
			for (var i = 0; i < idx.length; i++) {
				if (td[idx[i]].innerText !== undefined) {
					td[idx[i]].innerText = formatter.format(td[idx[i]].innerText);
				}
			}
		}
	});
}

function CalcularIva(e) {
	var sit_id = $("#listaIvaSit option:selected").val()
	var ali_id = $("#listaIvaAli option:selected").val()
	var subt = $("#ConceptoFacturado_subtotal").inputmask('unmaskedvalue');
	var iva = $("#ConceptoFacturado_iva").inputmask('unmaskedvalue');

	if (subt > 0 && sit_id == "G") {
		if (ali_id != "") {
			if (e.target.id != "ConceptoFacturado_iva") {
				var calc = (subt * parseFloat(ali_id)) / 100;
				$("#ConceptoFacturado_iva").val(calc.toFixed(2).replace(".", ","));
				$("#ConceptoFacturado_total").val((subt + calc).toFixed(2));
			}
			else {
				var calc = subt + iva;
				$("#ConceptoFacturado_total").val((calc).toFixed(2));
			}
		}
	}
	else if (subt > 0 && sit_id != "G") {
		if (e.target.id != "ConceptoFacturado_iva") {
			$("#ConceptoFacturado_iva").val(0);
			$("#ConceptoFacturado_total").val(subt);
		}
		else {
			$("#ConceptoFacturado_total").val(subt);
		}
	}
}

const IvaSituacion = {
	GRAVADO: 'G',
	NO_GRAVADO: 'N',
	EXENTO: 'E'
}

const formatter = new Intl.NumberFormat('de-DE', {
	minimumFractionDigits: 2,
	maximumFractionDigits: 2
});

var keysAceptadas = [8, 37, 39, 46, 96, 97, 98, 99, 100, 101, 102, 103, 104, 105, 110, 190];
var accion = "";