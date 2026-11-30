let registrosFiserv = null;
let sucDesc_selected = null;
let sucId_selected = null;
let diaId_selected = null;
let fechaProceso_selected = null;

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

	//$("#archivoImportar").on("change", function () {
	//	const archivo = this.files[0];
	//	const extensionesValidas = [".xlsx", ".txt"];

	//	if (archivo && extensionesValidas.some(ext => archivo.name.toLowerCase().endsWith(ext))) {
	//		$("#btnProcesarArchivo").prop("disabled", false);
	//	} else {
	//		$("#btnProcesarArchivo").prop("disabled", true);
	//		alert("Formato de archivo no válido. Solo se permite .xlsx o .txt tabulado.");
	//		$(this).val("");
	//	}
	//});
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
	console.log("InicializarBusqueda()");
	sucDesc_selected = $("#listaSucursales").find("option:selected").text();
	sucId_selected = $("#listaSucursales").find("option:selected").val();

	const $diaSeleccionado = $("#listaDias").find("option:selected");
	diaId_selected = $diaSeleccionado.val();
	const textoDia = $diaSeleccionado.text();
	fechaProceso_selected = textoDia.split(" (")[0];

	var data = { admDesc: sucDesc_selected, admId: sucId_selected, nroProceso: diaId_selected, fechaProceso: fechaProceso_selected };
	console.log("data", data);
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

	console.log(`✅ Archivo seleccionado (${uploadId}):`, file.name, formatFileSize(file.size));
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

	console.log("data", data);
	AbrirWaiting("Cargando datos...");
	PostGen(data, importarArchivoUrl, function (html) {
		const $modal = $("#modalImportarArchivo");
		$modal.modal('hide');
		//ActualizarGrillas();
		CerrarWaiting();
	});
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

	console.log('✅ Archivo seleccionado:', file.name);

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

			if (!matriz[0] || matriz[0].length < 29) {
				errores.push("El archivo no posee todas las columnas requeridas hasta AC.");
			}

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

			console.log("JSON generado", registrosFiserv);

			actualizarProgreso(
				100,
				"Importación completa",
				false,
				true
			);

			console.log("Cantidad registros:", registrosFiserv.length);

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

			console.error(error);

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

