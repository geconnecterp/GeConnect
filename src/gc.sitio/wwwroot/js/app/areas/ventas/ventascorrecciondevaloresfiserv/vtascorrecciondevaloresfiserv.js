let registrosFiserv = null;
let sucDesc_selected = null;
let sucId_selected = null;
let diaId_selected = null;
let fechaProceso_selected = null;
let fila_cierre_seleccionada_actual = null;
let fila_cupon_seleccionada_actual = null;
let caja_nro_proceso_selected = null;
let caja_nro_cierre_selected = null;
let caja_nro_rend_selected = null;
let cupon_caja_nro_proceso_selected = null;
let cupon_caja_nro_cierre_selected = null;
let cupon_caja_nro_rend_selected = null;
let cupon_rend_item_selected = null;
let cupon_ins_id_selected = null;
let filaCuponesNoEncontrados = null;

const reglasValidacion = {
	"TC": ["#listaMediosDePago", "#NroTarjeta", "#Lote", "#Cupon", "#Importe"],
	"TD": ["#listaMediosDePago", "#NroTarjeta", "#Lote", "#Cupon", "#Importe"],

	"MU": ["#listaMediosDePago", "#Titular", "#NroOrden", "#Cuit", "#Importe"],
	"BA": ["#listaMediosDePago", "#NroDeposito", "#Importe"],

	"CH": ["#listaBcoCheqs", "#NroCheque", "#Plaza", "#FechaVto", "#Importe", "#Rel01"],

	"CI": ["Certificado", "CUIT", "Rel01", "FechaEmision", "Importe"]
};

const camposPorModal = {
	"TC": ["listaMediosDePago", "NroTarjeta", "Lote", "Cupon", "Importe"],
	"TD": ["listaMediosDePago", "NroTarjeta", "Lote", "Cupon", "Importe"],

	"MU": ["MedioDePagoSeleccionado", "Titular", "NroOrden", "Cuit", "Importe"],
	"BA": ["listaMediosDePago", "Banco", "NroCuenta", "NroDeposito", "Importe"],

	"CH": ["BcoCheqsSeleccionado", "NroCheque", "Plaza", "FechaVto", "Importe", "Rel01"],

	"CI": ["Certificado", "CUIT", "Rel01", "FechaEmision", "Importe"]
};

$(function () {
	if ($("#divDetalle").is(":visible")) {
		$("#divDetalle").collapse("hide");
	}
	$("#divFiltro").collapse("show");

	$("#btnCancel").on("click", function () {
		window.location.href = homeCtlFiservUrl;
	});

	$("#lbSucursales").text("Sucursal");
	$("#lbDias").text("Día");

	$("#btnBuscar").on("click", function () {
		if (validarCamposSeleccionados()) {
			InicializarBusqueda();
		} else {
			AbrirMensaje("ATENCIÓN", "Debe seleccionar Sucursal y Día.", function () {
				$("#msjModal").modal("hide");
				return true;
			}, false, ["Aceptar"], "error!", null);
		}
	});

	$("#chkDias").on("click", function () {
		if ($("#chkDias").is(":checked")) {
			$("#listaDias").prop("disabled", false);
			$("#listaDias").trigger("focus");
		}
		else {
			$("#listaDias").prop("disabled", true).val("");
		}
	});
	$("#chkSucursales").prop("checked", true);
	$("#chkSucursales").prop("disabled", true);
	$("#chkSucursales").trigger('change');
	$("#listaSucursales").prop("disabled", false);

	$(document).on("change", "#listaSucursales", ControlalistaSucursalesSelected);

});

function ControlalistaSucursalesSelected() {
	var item = $("#listaSucursales").val();
	var data = { suc_id: item };
	AbrirWaiting("Cargando datos de días...");
	PostGenHtml(data, obtenerDiasPorSucursalUrl, function (html) {
		CerrarWaiting();
		$("#divListaDias").html(html);
		$("#divDetalle").empty();
		setTimeout(function () {
			$("#chkDias").prop("disabled", false);
			$("#chkDias").trigger('change');
			$("#chkDias").prop("checked", true);
			$("#listaDias").prop("disabled", false);
			$("#listaDias").trigger('focus');
		}, 0);
	});
}

function InicializarBusqueda() {
	sucDesc_selected = $("#listaSucursales").find("option:selected").text();
	sucId_selected = $("#listaSucursales").find("option:selected").val();

	const $diaSeleccionado = $("#listaDias").find("option:selected");
	diaId_selected = $diaSeleccionado.val();
	const textoDia = $diaSeleccionado.text();
	fechaProceso_selected = textoDia.split(" (")[0];

	var data = { admDesc: sucDesc_selected, admId: sucId_selected, nroProceso: diaId_selected, fechaProceso: fechaProceso_selected };
	AbrirWaiting("Inicializando vista...");
	PostGenHtml(data, inicializarVistaUrl, function (html) {
		$("#divDetalle").html(html);
		$("#divFiltro").collapse("hide");
		$("#divDetalle").collapse("show");
		CargarEventosEnPantallaPrincipal();
		CerrarWaiting();
	});
}

function CargarEventosEnPantallaPrincipal() {
	$(document).on("click", "#btnCargarArchivo", abrirModalImportar);
	$(document).on("click", "#btnAgregarCupon", agregarCupon);
	$(document).on("click", "#btnConfirmarArqueo", ConfirmarArqueos);
	$("#btnSalir").on("click", function () {
		window.location.href = homeCtlFiservUrl;
	});
	$("#btnAgregarCupon").prop("disabled", true);
	$("#btnConfirmarArqueo").prop("disabled", true);
}

function agregarCupon() {
	if (filaCuponesNoEncontrados && filaCuponesNoEncontrados.length) {

		AbrirMensaje("ATENCIÓN",
			"¿Esta seguro que desea agregar el Cupón?",
			function (e) {

				$("#msjModal").modal("hide");

				if (e !== "SI")
					return true;

				const id = filaCuponesNoEncontrados.data("id");
				const n_term = filaCuponesNoEncontrados.data("n-term");
				const n_tran = filaCuponesNoEncontrados.data("n-tran");

				let nro_proceso;
				let nro_cierre;
				let nro_rend;

				const parte = filaCuponesNoEncontrados.data("parte");

				if (!parte || parte === "No detectado") {
					// comportamiento actual
					nro_proceso = caja_nro_proceso_selected;
					nro_cierre = caja_nro_cierre_selected;
					nro_rend = caja_nro_rend_selected;
				}
				else {
					const match = parte.match(/^(.+?)\s*\((\d+)\)$/);

					if (!match) {
						MostrarError(`Formato inválido de Parte: ${parte}`);
						return;
					}

					nro_proceso = match[1].trim();
					nro_cierre = parseInt(match[2], 10);

					nro_rend = ObtenerMaxNroRend(
						nro_proceso,
						nro_cierre
					);
				}

				var data = {
					id,
					n_term,
					n_tran,
					nro_proceso,
					nro_cierre,
					nro_rend
				};

				PostGen(data, agregarCuponUrl, function (obj) {
					CerrarWaiting();

					if (obj.error === true || obj.warn === true) {
						MostrarError(obj.msg);
					}
					else {
						AbrirMensaje("ATENCIÓN", "Se ha agregado el cupón con éxito.", function () {
							$("#msjModal").modal("hide");
							ActualizarDatosPostEdit();
							return;
						}, false, ["Aceptar"], "succ!", null);
					}
				});

				return true;
			},
			true,
			["SI", "NO"],
			"question!",
			null);
	}
	else {
		MostrarError("Debe seleccionar un registro em Cupones Archivo FISERV no encontrados en GECO");
	}
}

function ObtenerMaxNroRend(nroProceso, nroCierre) {

	let maxNroRend = 0;

	$("#tbCierresGeco tbody tr").each(function () {

		const $fila = $(this);

		const procesoFila = String($fila.data("nro-proceso"));
		const cierreFila = String($fila.data("nro-cierre"));
		if (
			procesoFila === String(nroProceso) &&
			cierreFila === String(nroCierre)
		) {
			const nroRend = parseInt(
				$fila.data("nro-rend") || 0,
				10
			);

			if (nroRend > maxNroRend) {
				maxNroRend = nroRend;
			}
		}
	});

	return maxNroRend;
}


function ConfirmarArqueos() {

	const registros = ObtenerFilasConfirmables();

	if (registros.length === 0) {
		MostrarError("No existen arqueos pendientes para procesar.");
		return;
	}

	AbrirMensaje("ATENCIÓN", `¿Esta seguro que desea confirmar el Arqueo?`, function (e) {
		$("#msjModal").modal("hide");
		switch (e) {
			case "SI":
				HanlderConfirmarArqueo();
				break;
			case "NO":
				break;
			default: //NO
				break;
		}
		return true;
	}, true, ["SI", "NO"], "question!", null);
	
}

async function HanlderConfirmarArqueo() {
	const registros = ObtenerFilasConfirmables();

	AbrirModalProcesoArqueos();

	let exitosos = 0;
	let errores = 0;

	for (let i = 0; i < registros.length; i++) {

		const item = registros[i];

		const porcentaje =
			Math.round(((i + 1) * 100) / registros.length);

		$("#pbProcesoArqueos")
			.css("width", porcentaje + "%")
			.text(porcentaje + "%");

		$("#lblProcesoActual").text(
			`Procesando ${i + 1} de ${registros.length}`
		);

		item.fila.removeClass("table-success table-danger");
		item.fila.addClass("table-warning");

		AgregarLogProceso(
			`Procesando Proceso ${item.caja_nro_proceso} | Cierre ${item.caja_nro_cierre} | Rend ${item.caja_nro_rend}`
		);

		try {

			const response = await PostGenAsync(
				{
					caja_nro_proceso: item.caja_nro_proceso,
					caja_nro_cierre: item.caja_nro_cierre,
					caja_nro_rend: item.caja_nro_rend
				},
				confirmarCtlArqueoUrl
			);
			if (response.ok) {

				exitosos++;

				item.fila
					.removeClass("table-warning")
					.addClass("table-success");

				AgregarLogProceso(
					`[${response.timestamp}] OK - Proceso ${response.caja_nro_proceso} / Cierre ${response.caja_nro_cierre} / Rend ${response.caja_nro_rend}`,
					"green"
				);
			}
			else {

				errores++;

				item.fila
					.removeClass("table-warning")
					.addClass("table-danger");

				AgregarLogProceso(
					`✖ ERROR - ${response.msg}`,
					"red"
				);
			}
		}
		catch (e) {

			errores++;

			item.fila
				.removeClass("table-warning")
				.addClass("table-danger");

			AgregarLogProceso(
				`✖ ERROR AJAX - Proceso ${item.caja_nro_proceso}`,
				"red"
			);
		}
	}

	$("#lblProcesoActual").html(
		`<b>Finalizado</b> | OK: ${exitosos} | Error: ${errores}`
	);

	AgregarLogProceso(
		"---------------------------------------"
	);

	AgregarLogProceso(
		`Finalizado. Exitosos: ${exitosos} - Errores: ${errores}`,
		"#0d6efd"
	);

	$("#btnSalirModalConfirmacionDeArqueo").prop("disabled", false);
}

function AbrirModalProcesoArqueos() {

	$("#pbProcesoArqueos")
		.css("width", "0%")
		.text("0%");

	$("#lblProcesoActual").text("Iniciando...");

	$("#divLogProceso").html("");
	$("#btnSalirModalConfirmacionDeArqueo").prop("disabled", true);
	$("#modalProcesoArqueos").on("hidden.bs.modal", RedirigirAlIndex);
	$("#modalProcesoArqueos").modal("show");
}

function RedirigirAlIndex() {
	window.location.href = homeCtlFiservUrl;
}

function CerrarModalProcesoArqueos() {

	$("#modalProcesoArqueos").modal("hide");
}

function AgregarLogProceso(texto, color = "black") {

	$("#divLogProceso").append(`
        <div style="color:${color}">
            ${texto}
        </div>
    `);

	const div = $("#divLogProceso")[0];
	div.scrollTop = div.scrollHeight;
}

function abrirModalImportar() {
	AbrirWaiting();
	var datos = {};
	PostGenHtml(datos, abrirModalImportarUrl, function (obj) {
		$("#divModalImportarArchivoFiserv").html(obj);
		const $modal = $("#modalImportarArchivo");

		$modal.modal({
			backdrop: 'static',
		});

		// Reiniciar estado visual del modal
		$("#archivoImportar").val("");
		$("#erroresImportacion").hide();
		$("#listaErroresImportacion").empty();
		$("#barraProgresoContainer").hide();
		$("#barraProgreso")
			.removeClass("bg-success bg-danger")
			.addClass("progress-bar-animated")
			.css("width", "0%")
			.text("0%");

		initializeUploadControls();
		$modal.modal('show');
		CerrarWaiting();
		return true
	});
}

function validarCamposSeleccionados() {
	let sucSeleccionada = $("#listaSucursales").val();
	let diaSeleccionado = $("#listaDias").val();
	if (sucSeleccionada == null || sucSeleccionada == undefined || sucSeleccionada == "")
		return false;
	if (diaSeleccionado == null || diaSeleccionado == undefined || diaSeleccionado == "")
		return false;
	return true;
}

function initializeUploadControls() {
	$('[id^="uploadContainer"]').each(function () {
		const uploadId = $(this).attr('id').replace('uploadContainer', '');
		setupUploadControl(uploadId);
	});
	$("#btnProcesarArchivo").on("click", function () {
		EnviarJsonFiserv(registrosFiserv);

	});
	$("#btnReiniciarImportacion").on("click", function () {
		reiniciarImportacionDeArchivo("default");
	});
}

function setupUploadControl(uploadId) {
	const $dropZone = $(`#dropZone${uploadId}`);
	const $fileInput = $(`#fileInput${uploadId}`);
	const $uploadInfo = $(`#uploadInfo${uploadId}`);
	const $fileName = $(`#fileName${uploadId}`);
	const $fileSize = $(`#fileSize${uploadId}`);
	const $removeBtn = $(`#removeFile${uploadId}`);

	$dropZone.on('dragover dragenter', function (e) {
		e.preventDefault();
		e.stopPropagation();
		$(this).addClass('dragover');
	});

	$dropZone.on('dragleave dragend', function (e) {
		e.preventDefault();
		e.stopPropagation();
		$(this).removeClass('dragover');
	});

	$dropZone.on('drop', function (e) {
		e.preventDefault();
		e.stopPropagation();
		$(this).removeClass('dragover');

		const files = e.originalEvent.dataTransfer.files;
		if (files.length > 0) {
			handleFileSelection(files[0], uploadId);
		}
	});

	$fileInput.on('change', function () {
		if (this.files.length > 0) {
			handleFileSelection(this.files[0], uploadId);
		}
	});

	$removeBtn.on('click', function () {
		reiniciarImportacionDeArchivo(uploadId)
	});
}



function handleFileSelection(file, uploadId) {
	if (!validateFile(file)) {
		return;
	}

	const $dropZone = $(`#dropZone${uploadId}`);
	const $uploadInfo = $(`#uploadInfo${uploadId}`);
	const $fileName = $(`#fileName${uploadId}`);
	const $fileSize = $(`#fileSize${uploadId}`);

	$fileName.text(file.name);
	$fileSize.text(formatFileSize(file.size));

	$dropZone.hide();
	$uploadInfo.show();

	window[`selectedFile${uploadId}`] = file;

	$(document).trigger('fileSelected', [file, uploadId]);

}

function validateFile(file) {
	const allowedTypes = [
		'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', // .xlsx
		'application/vnd.ms-excel', // .xls
		'text/csv' // .csv (opcional)
	];
	const allowedExtensions = ['.xlsx', '.xls', '.csv'];
	const maxSize = 10 * 1024 * 1024; // 10MB
	const fileExtension = file.name.toLowerCase().split('.').pop();

	if (!allowedTypes.includes(file.type) && !allowedExtensions.includes(`.${fileExtension}`)) {
		showUploadError('Tipo de archivo no permitido. Solo se aceptan archivos Excel (.xlsx, .xls).');
		return false;
	}

	if (file.size > maxSize) {
		showUploadError('El archivo es demasiado grande. El tamaño máximo permitido es 10MB.');
		return false;
	}

	return true;
}

function showUploadError(message) {
	// ✅ MEJORAR: Usar sistema de notificaciones más robusto
	if (typeof AbrirMensaje === 'function') {
		AbrirMensaje("ERROR", message, () => $("#msjModal").modal("hide"), false, ["Aceptar"], "error!", null);
	} else if (typeof showNotification === 'function') {
		showNotification('error', message);
	} else {
		console.error('Upload Error:', message);
		alert(message);
	}
}


function formatFileSize(bytes) {
	if (bytes === 0) return '0 Bytes';

	const k = 1024;
	const sizes = ['Bytes', 'KB', 'MB', 'GB'];
	const i = Math.floor(Math.log(bytes) / Math.log(k));

	return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

function EnviarJsonFiserv(registrosFiserv) {
	var data = {
		json: JSON.stringify(registrosFiserv),
		fecha: $("#FechaProceso").val()
	};

	AbrirWaiting("Cargando datos...");
	PostGen(data, importarArchivoUrl, function (obj) {
		CerrarWaiting();
		if (obj.error === true || obj.warn === true) {
			AbrirMensaje("ATENCIÓN", obj.msg, function () {
				$("#msjModal").modal("hide");
				existe_edicion = false;
				return true;
			}, false, ["Aceptar"], "error!", null);
		}
		else {
			const $modal = $("#modalImportarArchivo");
			$modal.modal('hide');
			ActualizarGrillas();
			ActualizarEstadosDeBotones();
			CerrarWaiting();
		}
	});
}

function ActualizarDatosPostEdit() {
	AbrirWaiting("Actualizando vistas...");
	var data = {
		fecha: $("#FechaProceso").val()
	};
	PostGen(data, actualizarDatosPostEditUrl, function (html) {
		const $modal = $("#modalImportarArchivo");
		$modal.modal('hide');
		ActualizarGrillas();
		ActualizarEstadosDeBotones();
		CerrarWaiting();
	});
}

function ActualizarGrillas() {
	//cargar tabla Cierres Geco
	var data = {};
	PostGenHtml(data, cargarTablaCierresGecoUrl, function (html) {
		$("#divCierresGeco").html(html);
		CargarEventosEnTabCierresGeco();
		CerrarWaiting();
	});

	//cargar tabla cupones no encontrados
	var data = {};
	PostGenHtml(data, cargarTablaCuponesNoEncontradosUrl, function (html) {
		$("#divCuponesNoEncontrados").html(html);
		CargarEventosEnTabCuponesNoEncontrados();
		CerrarWaiting();
	});
}

function CargarEventosEnTabCuponesNoEncontrados() {
	filaCuponesNoEncontrados = null;
	$(document).off("click", "#tbCuponesNoEncontrados tbody tr");
	$(document).on("click", "#tbCuponesNoEncontrados tbody tr", function (e) {

		if ($(e.target).is("button, a, .btn, i")) return;

		const $nuevaFila = $(this);
		ProcesarSeleccionFilaCuponesNoEncontrados($nuevaFila);
	});
}

function ProcesarSeleccionFilaCuponesNoEncontrados($nuevaFila) {
	// Quitar selección previa
	$("#tbCuponesNoEncontrados tbody tr").removeClass("selected-row");

	// Marcar fila seleccionada
	$nuevaFila.addClass("selected-row");

	// Guardar referencia
	filaCuponesNoEncontrados = $nuevaFila;

	$("#btnAgregarCupon").prop("disabled", false);
}

function ObtenerFilasConfirmables() {

	const filas = [];

	$("#tbCierresGeco tbody tr.fila-dato").each(function () {

		const $fila = $(this);

		if (
			Number($fila.data("cupones-totales")) ===
			Number($fila.data("cupones-encontrados"))
		) {
			filas.push({
				fila: $fila,
				caja_nro_proceso: $fila.data("nro-proceso"),
				caja_nro_cierre: $fila.data("nro-cierre"),
				caja_nro_rend: $fila.data("nro-rend")
			});
		}

	});

	return filas;
}

function SeleccionarPrimeraFilaCierres() {

	const $primera = $("#tbCierresGeco tbody tr.fila-dato").first();

	if ($primera.length === 0)
		return;
	$("#btnConfirmarArqueo").prop("disabled", false);
	fila_cierre_seleccionada_actual = $primera;

	$("#tbCierresGeco tbody tr").removeClass("selected-row");
	$primera.addClass("selected-row");

	ProcesarSeleccionFilaCierres($primera);
}

function ProcesarSeleccionFilaCierres($fila) {

	// Quitar selección previa
	$("#tbCierresGeco tbody tr").removeClass("selected-row");

	// Marcar fila seleccionada
	$fila.addClass("selected-row");

	// Guardar referencia
	fila_cierre_seleccionada_actual = $fila;

	// Guardar valores seleccionados
	caja_nro_proceso_selected = $fila.data("nro-proceso");
	caja_nro_cierre_selected = $fila.data("nro-cierre");
	caja_nro_rend_selected = $fila.data("nro-rend");

	// Cargar grilla de cupones en GECO
	if (caja_nro_proceso_selected) {
		CargarGrillaCuponesEnGeco();
	}
}

function CargarGrillaCuponesEnGeco() {
	if (!validarCierreSeleccionado()) {
		AbrirMensaje("ATENCIÓN", "Debe seleccionar un Cierre.", function () {
			$("#msjModal").modal("hide");
			return;
		}, false, ["Aceptar"], "error!", null);
	}
	else {
		var data = { nro_proceso: caja_nro_proceso_selected, nro_cierre: caja_nro_cierre_selected, caja_nro_rend: caja_nro_rend_selected };
		AbrirWaiting("Cargando datos de cupones de Cierre seleccionado...");
		PostGenHtml(data, cargarTablaCuponesEnGecoUrl, function (html) {
			CerrarWaiting();
			$("#divCuponesEnGeco").html(html);
			InicializaEventosGrillaCuponesEnGeco();
			RestaurarSeleccionCupon();
		});
	}
}

function InicializaEventosGrillaCuponesEnGeco() {
	$(document).off("click", "#tbCuponesEnGeco tbody tr");
	$(document).on("click", "#tbCuponesEnGeco tbody tr", function (e) {

		if ($(e.target).is("button, a, .btn, i")) return;

		const $nuevaFila = $(this);
		ProcesarSeleccionFila($nuevaFila);
	});

	$(document).off("click", ".btnEditarValor");
	$(document).on("click", ".btnEditarValor", function (e) {
		e.stopPropagation(); // evita seleccionar la fila

		const $btn = $(this);

		const ins_id = $btn.data("ins-id");
		const caja_nro_proceso = $btn.data("nro-proceso");
		const caja_nro_cierre = $btn.data("nro-cierre");
		const caja_nro_rend = $btn.data("nro-rend");
		const rend_item = $btn.data("rend-item");

		// Lógica de edición
		AbrirModalEditarValor(ins_id, caja_nro_proceso, caja_nro_cierre, caja_nro_rend, rend_item);
	});
}

function ProcesarSeleccionFila($fila) {

	// Quitar selección previa
	$("#tbCuponesEnGeco tbody tr").removeClass("selected-row");

	// Marcar fila seleccionada
	$fila.addClass("selected-row");

	// Guardar referencia a la fila actual
	fila_cupon_seleccionada_actual = $fila;

	// Guardar valores seleccionados
	cupon_caja_nro_proceso_selected = $fila.data("nro-proceso");
	cupon_caja_nro_cierre_selected = $fila.data("nro-cierre");
	cupon_caja_nro_rend_selected = $fila.data("nro-rend");
	cupon_rend_item_selected = $fila.data("rend-item");
	cupon_ins_id_selected = $fila.data("ins-id");
}

function CargarEventosEnTabCierresGeco() {

	if (!RestaurarSeleccionCierre()) {
		SeleccionarPrimeraFilaCierres();
	}

	$(document).off("click", "#tbCierresGeco tbody tr");

	$(document).on("click", "#tbCierresGeco tbody tr", function (e) {

		if ($(e.target).is("button, a, .btn, i"))
			return;

		ProcesarSeleccionFilaCierres($(this));
	});
}

function CargarEventosEnTabCuponesGeco() {
	
}

function AbrirModalEditarValor(ins_id, caja_nro_proceso, caja_nro_cierre, caja_nro_rend, rend_item) {
	if (ins_id == "") {
		AbrirMensaje("ATENCIÓN", "Faltan datos...", function () {
			$("#msjModal").modal("hide");
			return true;
		}, false, ["Aceptar"], "error!", null);
	}
	else {
		AbrirWaiting("Cargando datos...");
		var data = { ins_id, caja_nro_proceso, caja_nro_cierre, caja_nro_rend, rend_item };
		PostGenHtml(data, obtenerPartialDeValoresUrl, function (obj) {
			$("#divEdicionDeValores").html(obj);

			getMaskForMoneyType("#Importe");
			$(document).off("click", "#btnAceptarDesdeModalValores");
			$(document).on("click", "#btnAceptarDesdeModalValores", function () {
				ConfirmarGuardarDetalleDeValor(ins_id);
			});

			getMaskForCardNumber("#NroTarjeta");
			inicializarCamposTC_TD();
			CargarCamposEnTC_TD();
			
			const $modal = $("#modalEdicionDeValores");
			$modal.data("tcf-id", "TC");
			$modal.data("ins-id", ins_id);
			//$modal.data("ins-detalle", ins_detalle);
			$modal.data("rend-item", rend_item);

			$modal.modal({
				backdrop: 'static',
			});
			// Activar navegación con ENTER
			habilitarNavegacionEnModal("#modalEdicionDeValores");
			$modal.modal('show');

			CerrarWaiting();
			return true

		});
	}
}

function ConfirmarGuardarDetalleDeValor(ins_id) {
	if (!ValidarGuardarDetalleDeValor(ins_id)) {
		AbrirMensaje("ATENCIÓN", "Existen datos incompletos, por favor revise.", function () {
			$("#msjModal").modal("hide");
			return true;
		}, false, ["Aceptar"], "error!", null);
	}
	else {
		AbrirMensaje("ATENCIÓN", `¿Esta seguro que desea guardar los datos ingresados?`, function (e) {
			$("#msjModal").modal("hide");
			switch (e) {
				case "SI":
					GuardarDetalleDeValor(ins_id);
					break;
				case "NO":
					break;
				default: //NO
					break;
			}
			return true;
		}, true, ["SI", "NO"], "question!", null);
	}
}

function GuardarDetalleDeValor(ins_id) {
	// Obtener datos del modal
	const data = obtenerDatosDelModal("TC");

	if (!data) {
		AbrirMensaje("ATENCIÓN", "Se ha producido un error al intentar obtener los datos para guardar.", function () {
			$("#msjModal").modal("hide");
			return true;
		}, false, ["Aceptar"], "error!", null);
		return;
	}
	const resultadoValidacion = validarCamposObligatorios("TC");
	if (!resultadoValidacion.ok) {
		AbrirMensaje("ATENCIÓN", resultadoValidacion.mensaje, function () {
			$("#msjModal").modal("hide");
			return true;
		}, false, ["Aceptar"], "error!", null);
		return;
	}
	// URL según tipo de medio de pago
	let request;
	let url = "";
	let tcf_id = "TC";
	switch (tcf_id) {
		case "TC":
		case "TD":
			url = actualizarItemConceptoValorEnDetalleRendUrl;
			request = new ObjValorCorreccionVtaPV(tcf_id, data.NroTarjeta, "Tarjeta", data.Lote, "Lote", data.Cupon, "Cupon", data.Importe, obtenerFechaActualISO(), "");
			break;
		default:
			AbrirMensaje("ATENCIÓN", "El tipo de instrumento no tiene asociado un marco de guardado.", function () {
				$("#msjModal").modal("hide");
				return true;
			}, false, ["Aceptar"], "error!", null);
			return;
	}
	const $modal = $("#modalEdicionDeValores");
	let ins_id_2 = "";
	let ins_des = "";
	if (data.listaMediosDePago != undefined) {
		let ins = data.listaMediosDePago.split("#");
		if (ins.length > 1) {
			ins_id_2 = ins[0];
			ins_des = ins[1];
		}
	}
	else {
		ins_id_2 = $("#ins_id").val();
		ins_des = $("#ins_desc").val();
	}
	const rend_item = $modal.data("rend-item");

	debeSeleccionarItemEditado = true;
	rend_item_editado = rend_item;
	request.ins_id = ins_id_2;
	request.ins_des = ins_des;
	var dataToSend = {
		caja_nro_proceso: caja_nro_proceso_selected,
		caja_nro_cierre: caja_nro_cierre_selected,
		caja_nro_rend: caja_nro_rend_selected,
		tcf_id: tcf_id,
		ins_id: ins_id_2,
		ins_des: ins_des,
		rend_item: rend_item,
		detalle: request
	};
	AbrirWaiting("Actualizando valor...");
	PostGen(dataToSend, url, function (obj) {
		CerrarWaiting();
		if (obj.error === true || obj.warn === true) {
			AbrirMensaje("ATENCIÓN", obj.msg, function () {
				$("#msjModal").modal("hide");
				existe_edicion = false;
				return true;
			}, false, ["Aceptar"], "error!", null);
		}
		else {
			AbrirMensaje("ATENCIÓN", "Se ha editado el cupón con éxito.", function () {
				$("#msjModal").modal("hide");
				ActualizarDatosPostEdit();
				existe_edicion = true;
				$("#modalEdicionDeValores").modal("hide");
				return;
			}, false, ["Aceptar"], "succ!", null);
			
		}
	});
}

function validarCamposObligatorios(tcf_id) {

	const campos = reglasValidacion[tcf_id];
	if (!campos) return true;

	for (const selector of campos) {

		const $campo = $(selector);
		if ($campo.length === 0) continue;

		const valor = ($campo.val() || "").trim();

		// Validación básica
		if (valor === "" || valor === "Seleccionar") {
			marcarError($campo);
			return { ok: false, mensaje: `El campo ${obtenerNombreCampo(selector)} es obligatorio` };
		}

		// Validación CUIT
		if (selector === "#Cuit" && !validarCUIT(valor)) {
			marcarError($campo);
			return { ok: false, mensaje: "El CUIT ingresado no es válido" };
		}

		// Validación tarjeta (Luhn)
		if (selector === "#NroTarjeta" && valor === "") {
			marcarError($campo);
			return false;
		}
		//if (selector === "#NroTarjeta" && !validarTarjetaLuhn(valor)) {
		//	marcarError($campo);
		//	return { ok: false, mensaje: "El número de tarjeta no es válido" };
		//}

		// Validación fecha cheque
		if (selector === "#FechaVto" && !validarFechaCheque(valor)) {
			marcarError($campo);
			return { ok: false, mensaje: "La fecha de vencimiento no puede ser pasada" };
		}
	}

	return { ok: true, mensaje: "" };

	function marcarError($c) {
		$c.focus(); // 🔥 foco inmediato
	}
}

function obtenerNombreCampo(selector) {
	switch (selector) {
		case "#listaMediosDePago": return "Medio de Pago";
		case "#NroTarjeta": return "Número de Tarjeta";
		case "#Lote": return "Lote";
		case "#Cupon": return "Cupón";
		case "#Importe": return "Importe";
		case "#Titular": return "Titular";
		case "#NroOrden": return "Número de Orden";
		case "#Cuit": return "CUIT";
		case "#listaBcoCheqs": return "Banco";
		case "#NroCheque": return "Número de Cheque";
		case "#Plaza": return "Plaza";
		case "#FechaVto": return "Fecha de Vencimiento";
		case "#Rel01": return "Cliente";
		default: return selector;
	}
}

function validarCUIT(cuit) {
	cuit = cuit.replace(/\D/g, "");

	if (cuit.length !== 11) return false;

	const coef = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];
	let suma = 0;

	for (let i = 0; i < 10; i++) {
		suma += parseInt(cuit[i]) * coef[i];
	}

	let resto = suma % 11;
	let digito = resto === 0 ? 0 : resto === 1 ? 9 : 11 - resto;

	return digito === parseInt(cuit[10]);
}

function validarTarjetaLuhn(numero) {
	numero = numero.replace(/\D/g, "");

	let suma = 0;
	let alternar = false;

	for (let i = numero.length - 1; i >= 0; i--) {
		let n = parseInt(numero[i]);

		if (alternar) {
			n *= 2;
			if (n > 9) n -= 9;
		}

		suma += n;
		alternar = !alternar;
	}

	return (suma % 10) === 0;
}

function validarFechaCheque(fechaStr) {
	if (!fechaStr) return false;

	const hoy = new Date();
	hoy.setHours(0, 0, 0, 0);

	const fecha = new Date(fechaStr);
	fecha.setHours(0, 0, 0, 0);

	return fecha >= hoy;
}

function obtenerDatosDelModal(tcf_id) {

	const campos = camposPorModal[tcf_id];
	if (!campos) return null;

	const data = {};

	campos.forEach(nombre => {
		const selector = `#${nombre}`;
		const $campo = $(selector);

		if ($campo.length > 0) {

			if (nombre === "Importe") {

				const unmasked = $campo.inputmask("unmaskedvalue");
				data[nombre] = parseFloat(unmasked || "0");

			} else if (nombre === "listaMediosDePago") {

				const val = $campo.val(); // ID
				const texto = $campo.find("option:selected").text(); // "(TC01) Visa Crédito"

				// Quitar "(TC01)" del texto
				const textoLimpio = texto.replace(/\(.*?\)\s*/g, "").trim();

				// Concatenar ID#Texto
				data[nombre] = `${val}#${textoLimpio}`;

			} else {

				data[nombre] = $campo.val();
			}
		}
	});

	data["tcf_id"] = tcf_id;

	return data;
}

function ValidarGuardarDetalleDeValor(tcf_id) {
	const campos = reglasValidacion[tcf_id];
	if (!campos) return true; // si no hay reglas, no valida

	let valido = true;
	let primerError = null;

	campos.forEach(selector => {
		const $campo = $(selector);

		if ($campo.length === 0) return;

		const valor = ($campo.val() || "").trim();

		// Validación básica
		if (valor === "" || valor === "Seleccionar") {
			valido = false;

			$campo.addClass("is-invalid");

			if (!primerError) primerError = $campo;
		} else {
			$campo.removeClass("is-invalid");
		}
	});

	if (!valido && primerError) {
		primerError.focus();
	}

	return valido;
}

function ActualizarEstadosDeBotones() {
	$("#btnCargarArchivo").prop("disabled", true);
}

function normalizarFechaSqlServer(fechaTexto) {

	if (!fechaTexto)
		return "";

	const partes = fechaTexto.split(" ");

	if (partes.length !== 2)
		return fechaTexto;

	const fecha = partes[0];
	const hora = partes[1];

	const [dia, mes, anio] = fecha.split("/");

	return `${anio}-${mes}-${dia} ${hora}`;
}

$(document).on('fileSelected', function (event, file, uploadId) {
	ProcesarArchivoFiserv(file);
});

function ProcesarArchivoFiserv(archivo) {

	if (!archivo)
		return;

	limpiarErroresImportacion();

	$("#barraProgresoContainer").show();

	actualizarProgreso(
		10,
		"Leyendo archivo...",
		true
	);

	const reader = new FileReader();

	reader.onload = function (evt) {

		try {

			actualizarProgreso(
				30,
				"Procesando hoja Excel...",
				true
			);

			const data = new Uint8Array(evt.target.result);

			const workbook = XLSX.read(data, {
				type: "array"
			});

			const nombreHoja = workbook.SheetNames[0];

			const hoja = workbook.Sheets[nombreHoja];

			const matriz = XLSX.utils.sheet_to_json(hoja, {
				header: 1,
				defval: ""
			});

			actualizarProgreso(
				60,
				"Validando información...",
				true
			);

			let errores = [];

			if (matriz.length <= 1) {
				errores.push("El archivo no contiene registros.");
			}

			errores.push(...ValidarFormatoFiserv(matriz));

			if (errores.length > 0) {
				mostrarErroresImportacion(errores);
				return;
			}

			registrosFiserv = GenerarJsonFiserv(matriz);

			actualizarProgreso(
				90,
				"Generando JSON...",
				true
			);

			actualizarProgreso(
				100,
				"Importación completa",
				false,
				true
			);

			// Próximo paso:
			// EnviarJsonFiserv(registros);

			AbrirMensaje(
				"ATENCIÓN",
				`Se importaron ${registrosFiserv.length} registros.`,
				function () {
					$("#msjModal").modal("hide");
					$("#btnProcesarArchivo").prop("disabled", false);
					$("#btnReiniciarImportacion").prop("disabled", false);
					return true;
				},
				false,
				["Aceptar"]
			);
		}
		catch (error) {

			mostrarErroresImportacion([
				"Ocurrió un error al procesar el archivo."
			]);
		}
	};

	reader.readAsArrayBuffer(archivo);
}

function GenerarJsonFiserv(matriz) {

	const nombresPropiedades = [
		"n_tran",          // A
		"fecha",           // B
		"n_term",          // C
		"operacion",       // D
		"estado",          // E
		"adquiriente",     // F
		"billetera",       // G
		"producto",        // H
		"respuesta",       // I
		"autorizacion",    // J
		"moneda",          // K
		"importe",         // L
		"importe_con_dto", // M
		"comercio",        // N
		"n_term_sello",    // O
		"propina",         // P
		"cashback",        // Q
		"impuesto_dev",    // R
		"mes_dife",        // S
		"cuota",           // T
		"factura",         // U
		"branch",          // V
		"impuesto_cod",    // W
		"cupon",           // X
		"lote",            // Y
		"adi",             // Z
		"tarjeta_n",       // AA
		"tarjeta_v",       // AB
		"tarjeta_mod"      // AC
	];

	return matriz
		.slice(1)
		.filter(fila => fila.some(celda => celda !== ""))
		.map(fila => {

			const obj = {};

			nombresPropiedades.forEach((propiedad, indice) => {

				let valor = fila[indice] ?? "";

				if (propiedad === "fecha" && valor) {
					valor = normalizarFechaSqlServer(valor);
				}

				obj[propiedad] = valor;
			});

			return obj;
		});
}

function actualizarProgreso(
	porcentaje,
	texto,
	animado = true,
	exitoso = false
) {

	const $barra = $("#barraProgreso");

	$barra.css("width", porcentaje + "%");
	$barra.text(texto);

	if (animado) {
		$barra.addClass("progress-bar-animated");
	}
	else {
		$barra.removeClass("progress-bar-animated");
	}

	if (exitoso) {

		$barra
			.removeClass("bg-danger")
			.addClass("bg-success");
	}
}

function mostrarErroresImportacion(errores) {

	$("#listaErroresImportacion").empty();

	errores.forEach(error => {

		$("#listaErroresImportacion")
			.append(`<li>${error}</li>`);

	});

	$("#erroresImportacion").show();

	$("#barraProgreso")
		.removeClass("progress-bar-animated")
		.removeClass("bg-success")
		.addClass("bg-danger")
		.css("width", "100%")
		.text("Error en la importación");

	$("#btnReiniciarImportacion")
		.prop("disabled", false);
}

function limpiarErroresImportacion() {

	$("#erroresImportacion").hide();

	$("#listaErroresImportacion").empty();

	$("#btnReiniciarImportacion")
		.prop("disabled", true);
}

function reiniciarImportacionDeArchivo(uploadId) {

	const $dropZone = $(`#dropZone${uploadId}`);
	const $uploadInfo = $(`#uploadInfo${uploadId}`);
	const $fileInput = $(`#fileInput${uploadId}`);

	$fileInput.val("");

	$uploadInfo.hide();

	$dropZone.show();

	delete window[`selectedFile${uploadId}`];

	limpiarErroresImportacion();

	$("#barraProgresoContainer").hide();

	$("#barraProgreso")
		.removeClass("bg-success bg-danger")
		.addClass("progress-bar-animated")
		.css("width", "0%")
		.text("0%");

	$("#btnProcesarArchivo").prop("disabled", true);
	$("#btnReiniciarImportacion").prop("disabled", true);
}

function getMaskForMoneyType(selector) {
	$(selector).inputmask({
		alias: 'numeric',
		groupSeparator: ',',
		radixPoint: '.',
		digits: 2,
		digitsOptional: false,
		allowMinus: false,
		prefix: '',
		suffix: '',
		rightAlign: true,
		unmaskAsNumber: true
	});
}

function getMaskForCardNumber(selector) {
	$(selector).inputmask({
		mask: "99999999",
		placeholder: " ",
		showMaskOnHover: false,
		showMaskOnFocus: true,
		clearIncomplete: true
	});
}

function inicializarCamposTC_TD() {

	// Aplicar máscara numérica estricta
	$("#Lote, #Cupon").inputmask({
		mask: "999999",
		placeholder: "",
		showMaskOnHover: false,
		showMaskOnFocus: true,
		clearIncomplete: false,
		rightAlign: false
	});

	// Al salir del campo → completar con ceros
	$(document).off("blur", "#Lote, #Cupon");
	$(document).on("blur", "#Lote, #Cupon", function () {
		let val = $(this).val().replace(/\D/g, "");
		$(this).val(padLeftZeros(val, 6));
	});
}

function CargarCamposEnTC_TD() {
	//Tarjeta
	const rend_dato1_valor = $("#rend_dato1_valor").val() || "";
	//Lote
	const rend_dato2_valor = $("#rend_dato2_valor").val() || "";
	//Cupón
	const rend_dato3_valor = $("#rend_dato3_valor").val() || "";
	//Importe
	const rend_importe_ok = $("#rend_importe_ok").val() || 0;
	//Instrumento
	const ins_id = $("#ins_id").val() || "";

	if (rend_dato1_valor != "") {
		$("#NroTarjeta").val(rend_dato1_valor);
		getMaskForCardNumber($("#NroTarjeta"));
	}
	if (rend_dato2_valor != "") {
		$("#Lote").val(padLeftZeros(rend_dato2_valor, 6));
	}
	if (rend_dato3_valor != "") {
		$("#Cupon").val(padLeftZeros(rend_dato3_valor, 6));
	}
	if (rend_importe_ok > 0) {
		$("#Importe").val(FormatearPrecio(rend_importe_ok));
		getMaskForMoneyType($("#Importe"));
	}
	if (ins_id != "") {
		$("#listaMediosDePago").val(ins_id);
	}
}

function habilitarNavegacionEnModal(modalSelector) {

	const selectorFocusables = `
        ${modalSelector} input:visible:not([disabled]):not([readonly]),
        ${modalSelector} select:visible:not([disabled]):not([readonly]),
        ${modalSelector} textarea:visible:not([disabled]):not([readonly]),
        ${modalSelector} button:visible:not([disabled])
    `;

	$(document).on("keydown", selectorFocusables, function (e) {

		const $modal = $(modalSelector);

		const $elements = $modal
			.find("input:visible:not([disabled]):not([readonly]), " +
				"select:visible:not([disabled]):not([readonly]), " +
				"textarea:visible:not([disabled]):not([readonly]), " +
				"button:visible:not([disabled])");

		const index = $elements.index(this);

		const isAceptar = $(this).is("#btnAceptarDesdeModalValores");
		const isCancelar = $(this).is("#btnSalir");
		const $primero = $modal.find("#listaMediosDePago");

		// ============================
		// ENTER
		// ============================
		if (e.key === "Enter") {
			e.preventDefault();

			if (isAceptar) {
				// ENTER en Aceptar → ejecutar click
				$(this).trigger("click");
				return;
			}

			if (isCancelar) {
				// ENTER en Cancelar → ejecutar click
				$(this).trigger("click");
				return;
			}

			// ENTER normal → siguiente
			if (index < $elements.length - 1) {
				$elements.eq(index + 1).focus();
			} else {
				// Último → ejecutar Aceptar
				$modal.find("#btnAceptarDesdeModalValores").trigger("click");
			}

			return;
		}

		// ============================
		// TAB (sin SHIFT)
		// ============================
		if (e.key === "Tab" && !e.shiftKey) {
			e.preventDefault();

			if (isAceptar) {
				// TAB en Aceptar → pasar a Cancelar (NO ejecutar click)
				$modal.find("#btnSalir").focus();
				return;
			}

			if (isCancelar) {
				// TAB en Cancelar → volver al primer elemento
				$primero.focus();
				return;
			}

			// TAB normal → siguiente
			if (index < $elements.length - 1) {
				$elements.eq(index + 1).focus();
			} else {
				// Último → ejecutar Aceptar
				$modal.find("#btnAceptarDesdeModalValores").trigger("click");
			}

			return;
		}

		// ============================
		// SHIFT+TAB → anterior
		// ============================
		if ((e.key === "Tab" && e.shiftKey) || (e.key === "Enter" && e.shiftKey)) {
			e.preventDefault();

			if (index > 0) {
				$elements.eq(index - 1).focus();
			}

			return;
		}
	});


}

function FormatearPrecio(valor) {
	return Number(valor).toLocaleString("en-US", {
		minimumFractionDigits: 2,
		maximumFractionDigits: 2
	});
}

function padLeftZeros(value, length) {
	return value.toString().padStart(length, "0");
}

function obtenerFechaActualISO() {
	return new Date().toISOString().split("T")[0];
}

class ObjValorCorreccionVtaPV {
	constructor(tcf_id, op_dato1_valor, op_dato1_desc, op_dato2_valor, op_dato2_desc, op_dato3_valor, op_dato3_desc, op_importe, op_fecha_valor, cta_id) {
		this.tcf_id = tcf_id;
		this.op_dato1_valor = op_dato1_valor;
		this.op_dato1_desc = op_dato1_desc;
		this.op_dato2_valor = op_dato2_valor;
		this.op_dato2_desc = op_dato2_desc;
		this.op_dato3_valor = op_dato3_valor;
		this.op_dato3_desc = op_dato3_desc;
		this.op_fecha_valor = op_fecha_valor;
		this.op_importe = op_importe;
		this.cta_id = cta_id;
	}
};

function validarCierreSeleccionado() {
	if (caja_nro_proceso_selected == null || caja_nro_proceso_selected == undefined || caja_nro_proceso_selected == "")
		return false;
	if (caja_nro_cierre_selected == null || caja_nro_cierre_selected == undefined || caja_nro_cierre_selected == "")
		return false;
	return true;
}

function MostrarError(msg) {
	AbrirMensaje(
		"ATENCIÓN",
		msg,
		function () {
			$("#msjModal").modal("hide");
			return true;
		},
		false,
		["Aceptar"],
		"error!",
		null
	);
}

function RestaurarSeleccionCierre() {

	const $fila = $("#tbCierresGeco tbody tr.fila-dato").filter(function () {

		return String($(this).data("nro-proceso")) === String(caja_nro_proceso_selected)
			&& String($(this).data("nro-cierre")) === String(caja_nro_cierre_selected)
			&& String($(this).data("nro-rend")) === String(caja_nro_rend_selected);

	}).first();

	if ($fila.length) {

		$("#tbCierresGeco tbody tr").removeClass("selected-row");

		$fila.addClass("selected-row");

		fila_cierre_seleccionada_actual = $fila;

		ScrollFilaVisible(
			$fila,
			"#containerCierresGeco"
		);

		// refrescar variables globales
		caja_nro_proceso_selected = $fila.data("nro-proceso");
		caja_nro_cierre_selected = $fila.data("nro-cierre");
		caja_nro_rend_selected = $fila.data("nro-rend");

		// cargar cupones del cierre restaurado
		CargarGrillaCuponesEnGeco();

		return true;
	}

	return false;
}

function RestaurarSeleccionCupon() {

	const $fila = $("#tbCuponesEnGeco tbody tr").filter(function () {

		return String($(this).data("nro-proceso")) === String(cupon_caja_nro_proceso_selected)
			&& String($(this).data("nro-cierre")) === String(cupon_caja_nro_cierre_selected)
			&& String($(this).data("nro-rend")) === String(cupon_caja_nro_rend_selected)
			&& String($(this).data("rend-item")) === String(cupon_rend_item_selected)
			&& String($(this).data("ins-id")) === String(cupon_ins_id_selected);

	}).first();

	if ($fila.length) {

		$("#tbCuponesEnGeco tbody tr").removeClass("selected-row");

		$fila.addClass("selected-row");

		fila_cupon_seleccionada_actual = $fila;

		ScrollFilaVisible(
			$fila,
			"#containerCuponesEnGeco"
		);

		return true;
	}

	return false;
}

function ValidarFormatoFiserv(matriz) {

	const errores = [];

	const encabezadosEsperados = [
		"NRO. TRANSACCIÓN",
		"FECHA",
		"TERMINAL",
		"TIPO DE TRANSACCIÓN",
		"ESTADO",
		"ADQUIRENTE",
		"BILLETERA",
		"PRODUCTO",
		"CÓD. RESPUESTA",
		"AUTORIZACIÓN",
		"MONEDA",
		"MONTO TOTAL",
		"TOTAL CON DTO LEY",
		"CÓD. COMERCIO",
		"TERMINAL AL SELLO",
		"PROPINA",
		"CASHBACK",
		"DEVOLUCIÓN IMPUESTOS",
		"MESES DIFERIDOS",
		"CUOTAS",
		"FACTURA",
		"BRANCH",
		"CÓDIGO IMPUESTO",
		"TICKET",
		"LOTE",
		"DATOS ADICIONALES",
		"TARJETA",
		"FECHA VENCIMIENTO",
		"MODO DE INGRESO"
	];

	const encabezadosArchivo = (matriz[0] || [])
		.map(NormalizarEncabezado);

	if (encabezadosArchivo.length < encabezadosEsperados.length) {

		errores.push(
			`El archivo posee ${encabezadosArchivo.length} columnas y se requieren ${encabezadosEsperados.length} columnas hasta AC.`
		);

		return errores;
	}

	for (let i = 0; i < encabezadosEsperados.length; i++) {

		const esperado = NormalizarEncabezado(
			encabezadosEsperados[i]
		);

		const recibido = encabezadosArchivo[i] || "";

		if (esperado !== recibido) {

			errores.push(
				`El archivo no corresponde al formato Fiserv. La columna ${i + 1} debería ser "${encabezadosEsperados[i]}" y se encontró "${matriz[0][i] || ""}".`
			);

			break;
		}
	}

	return errores;
}

function NormalizarEncabezado(valor) {
	return String(valor || "")
		.normalize("NFD")
		.replace(/[\u0300-\u036f]/g, "")
		.replace(/\s+/g, " ")
		.trim()
		.toUpperCase();
}

function ScrollFilaVisible($fila, selectorContenedor) {

	if (!$fila || !$fila.length)
		return;

	const $contenedor = $(selectorContenedor);

	const contenedorTop = $contenedor.offset().top;
	const filaTop = $fila.offset().top;

	const scrollActual = $contenedor.scrollTop();

	const nuevoScroll =
		scrollActual +
		(filaTop - contenedorTop) -
		($contenedor.height() / 2);

	$contenedor.animate(
		{ scrollTop: nuevoScroll },
		150
	);
}