//variables globales que son declaradas al inicio para que tengan alcance a la 
//mayor cantidad de codigo.
var nnControlCta01 = "";
var nnControlCta02 = "";
var nnControlCta03 = "";
var nnControlCta04 = "";
var consCta = "";
var consRrss = "";
var consTipo = "";

consCta2 = "";
consRrss2 = "";
consTipo2 = "";

//arreglo destinado a contener los parametros del los reportes
//Inicialmente se genera con 300 posiciones
var arrRepoParams = new Array(300);

$(function () {

    // Remover tooltips anteriores para evitar duplicados
    $("#golden-tooltip").remove();

    // Crear el elemento tooltip con estilo golden
    $("body").append('<div id="golden-tooltip" class="tooltip-golden"></div>');

    // Añadir estilos específicos si no están ya definidos en el CSS
    if (!$("style#golden-tooltip-styles").length) {
        $("head").append(`
            <style id="golden-tooltip-styles">
                .tooltip-golden {
                    position: absolute;
                    display: none;
                    background: linear-gradient(135deg, #b8860b 0%, #daa520 100%);
                    color: #333;
                    text-shadow: 0 1px 1px rgba(255, 255, 255, 0.3);
                    padding: 0.5rem 1rem;
                    border-radius: 0.25rem;
                    font-size: 0.875rem;
                    font-weight: 600;
                    white-space: nowrap;
                    max-width: 80vw;
                    overflow: hidden;
                    text-overflow: ellipsis;
                    z-index: 9999;
                    pointer-events: none;
                    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
                    border: 1px solid #f5e7c1;
                }
                
                .tooltip-golden::after {
                    content: '';
                    position: absolute;
                    top: 100%;
                    left: 50%;
                    margin-left: -8px;
                    width: 0;
                    height: 0;
                    border-left: 8px solid transparent;
                    border-right: 8px solid transparent;
                    border-top: 8px solid #daa520;
                }
            </style>
        `);
    }

    // Variable para almacenar la instancia de Popper
    let popperInstance = null;

    // Manejadores de eventos para filas con atributo title
    $(document).on({
        mouseenter: function () {
            const title = $(this).attr('title');
            if (!title) return;

            // Guardar y eliminar el atributo title para evitar el tooltip nativo
            $(this).data('original-title', title);
            $(this).attr('title', '');

            // Mostrar nuestro tooltip personalizado con el contenido
            const tooltip = $("#golden-tooltip");
            tooltip.text(title).show();

            // Crear instancia de Popper para posicionar el tooltip
            popperInstance = Popper.createPopper(this, tooltip[0], {
                placement: 'top',
                modifiers: [
                    {
                        name: 'offset',
                        options: {
                            offset: [0, 8],
                        },
                    },
                    {
                        name: 'preventOverflow',
                        options: {
                            boundary: document.body,
                            padding: 10
                        }
                    },
                    {
                        name: 'flip',
                        options: {
                            fallbackPlacements: ['bottom', 'right', 'left'],
                            padding: 10
                        }
                    }
                ]
            });
        },
        mouseleave: function () {
            // Restaurar el atributo title original
            const originalTitle = $(this).data('original-title');
            if (originalTitle) {
                $(this).attr('title', originalTitle);
            }

            // Ocultar el tooltip
            $("#golden-tooltip").hide();

            // Destruir instancia de Popper para liberar recursos
            if (popperInstance) {
                popperInstance.destroy();
                popperInstance = null;
            }
        }
    }, 'tr[title]');

    // Desactivar el handler anterior
    $(document).off('mousemove.tooltip');

    /** FIN CODIGO TOOLTIP */

    // Reemplaza o modifica tu código actual de manejo de dropdown-submenu
    // Asegura que los clics en los elementos del menú no cierren el menú principal
    $('.dropdown-menu a.dropdown-toggle').on('click', function (e) {
        if ($(window).width() >= 992) {
            var $subMenu = $(this).next('.dropdown-menu');

            // Toggle la clase show para el submenu
            $subMenu.toggleClass('show');

            // Toggle la clase show para el item padre (para el giro del ícono)
            $(this).parent('.dropdown-submenu').toggleClass('show');

            // Oculta otros submenús al mismo nivel y quita su clase show
            var $siblings = $(this).parent().siblings();
            $siblings.removeClass('show');
            $siblings.find('.dropdown-menu').removeClass('show');

            // Previene cierre automático
            e.stopPropagation();
            e.preventDefault();
        }
    });

    // Para dispositivos móviles
    $('.dropdown-submenu > a').on('click', function (e) {
        if ($(window).width() < 992) {
            // Previene navegación si hay submenú
            if ($(this).next('.dropdown-menu').length > 0) {
                e.preventDefault();
                e.stopPropagation();

                const toggle = $(this);
                const submenu = toggle.next('.dropdown-menu');
                const parent = toggle.parent('.dropdown-submenu');
                const abrir = !parent.hasClass('show');

                // El estado se controla por clases. :visible no es confiable en
                // pantallas táctiles porque el hover puede quedar persistente.
                const siblings = parent.siblings('.dropdown-submenu');
                siblings.removeClass('show');
                siblings.find('.dropdown-submenu, .dropdown-menu').removeClass('show');
                siblings.find('a.dropdown-toggle').attr('aria-expanded', 'false');

                parent.toggleClass('show', abrir);
                submenu.removeAttr('style').toggleClass('show', abrir);
                toggle.attr('aria-expanded', abrir ? 'true' : 'false');
            }
        }
    });

    // Cuando se cierra un módulo principal, se limpia el estado de sus niveles
    // internos para que la próxima apertura comience de forma consistente.
    $('.navbar .dropdown').on('hidden.bs.dropdown', function () {
        $(this).find('.dropdown-submenu, .dropdown-menu').removeClass('show');
        $(this).find('.dropdown-menu').removeAttr('style');
        $(this).find('a.dropdown-toggle').attr('aria-expanded', 'false');
    });






    //const mainContent = $("main"); // Ajusta el selector según tu estructura HTML

    const modal = $("#msjModal");
    const btnAceptar = $("#btnMensajeAceptar");

    // Gestionar el foco y eliminar aria-hidden al mostrar el modal
    modal.on("show.bs.modal", function () {
        // Asegúrate de que aria-hidden no esté presente
        modal.removeAttr("aria-hidden");

        //mainContent.attr("inert", "true"); // Desactiva el contenido principal
    });

    // Mover el foco al botón "Aceptar" cuando el modal se abre
    modal.on("shown.bs.modal", function () {
        btnAceptar.trigger("focus");
    });

    // Restaurar aria-hidden y el foco al cerrar el modal
    modal.on("hide.bs.modal", function () {
        // Opcional: Si necesitas ocultar el modal de los lectores de pantalla
        modal.attr("aria-hidden", "true");

        //mainContent.removeAttr("inert"); // Reactiva el contenido principal
    });

    // Restaurar el foco al elemento que activó el modal cuando se cierra
    modal.on("hidden.bs.modal", function () {
        const triggerElement = $(document.activeElement);
        triggerElement.trigger("focus");
    });

    //check generico REL01 activando componentes disables
    $("#chkRel01").on("click", function () {
        if ($("#chkRel01").is(":checked")) {
            $("#Rel01").prop("disabled", false);
            $("#Rel01List").prop("disabled", false);
            $("#Rel01").trigger("focus");
        }
        else {


            $("#Rel01").prop("disabled", true).val("");
            $("#Rel01List").prop("disabled", true).empty();

        }
    });

    //check generico REL02 activando componentes disables
    $("#chkRel02").on("click", function () {
        if ($("#chkRel02").is(":checked")) {
            $("#Rel02").prop("disabled", false);
            $("#Rel02List").prop("disabled", false);
            $("#Rel02").trigger("focus");

        }
        else {
            $("#Rel02").prop("disabled", true).val("");
            $("#Rel02List").prop("disabled", true).empty();
        }
    });

    //check generico REL03 activando componentes disables
    $("#chkRel03").on("click", function () {
        if ($("#chkRel03").is(":checked")) {
            $("#Rel03").prop("disabled", false);
            $("#Rel03List").prop("disabled", false);
            $("#Rel03").trigger("focus");

        }
        else {
            $("#Rel03").prop("disabled", true).val("");
            $("#Rel03List").prop("disabled", true).empty();
        }
    });

    $("#chkRel04").on("click", function () {
        if ($("#chkRel04").is(":checked")) {
            $("#Rel04").prop("disabled", false);
            $("#Rel04List").prop("disabled", false);
            $("#Rel04").trigger("focus");

        }
        else {
            $("#Rel04").prop("disabled", true).val("");
            $("#Rel04List").prop("disabled", true).empty();
        }
    });

    $("#chkRel05").on("click", function () {
        if ($("#chkRel05").is(":checked")) {
            $("#Rel05").prop("disabled", false);
            $("#Rel05List").prop("disabled", false);
            $("#Rel05").trigger("focus");

        }
        else {
            $("#Rel05").prop("disabled", true).val("");
            $("#Rel05List").prop("disabled", true).empty();
        }
    });

    //check generico chkDescr activando componentes disables
    $(document).on("click", "input#chkDescr", function () {
        if ($(this).is(":checked")) {
            $("#Buscar").prop("disabled", false);
            $("#Buscar").trigger("focus");
        }
        else {
            $("#Buscar").val("").prop("disabled", true);
        }
    });

    //check generico chkDescr activando componentes disables
    $(document).on("click", "#chkDesdeHasta", function () {
        if ($(this).is(":checked")) {
            $("#Id").prop("disabled", false);
            $("#Id2").prop("disabled", false);
            $("#Id").trigger("focus");

        }
        else {
            $("#Id").val("").prop("disabled", true);
            $("#Id2").val("").prop("disabled", true);
        }
    });


    $("#UserPerfilId").on("change", cambiaMenuApp);
});

//const AbmAction = {
//    ALTA: 'A',
//    BAJA: 'B',
//    MODIFICACION: 'M',
//    SUBMIT: 'S',
//    CANCEL: 'C'
//}

function PostGenAsync(data, url, datatype = "json") {

    return new Promise((resolve, reject) => {

        PostGen(
            data,
            url,
            function (response) {
                resolve(response);
            },
            function (xhr) {
                reject(xhr);
            },
            datatype
        );

    });
}

function PostGenHtml(data, path, retorno) {
    PostGen(data, path, retorno, fnError, "HTML");
}
function PostGenHtml(data, path, retorno, fxError) {
    PostGen(data, path, retorno, fxError, "HTML");
}

//DEJO COMENTADA LA SIGUIENTE FUNCION POR SI LA NUEVA NO RESULTA COMO SE ESPERA
//function PostGen(data, path, retorno) {
//    PostGen(data, path, retorno, fnError, "json");
//}
// function PostGen(data, path, retorno, fxError, datatype) {
//     $.ajax({
//         "dataType": datatype,
//         "url": path,
//         "type": "POST",
//         "data": data,
//         xhrFields: {
//             withCredentials: true
//         },
//         /*contentType: "application/json",*/
//         "success": retorno,
//         //beforeSend: function () { Bloquear();},
//         error: fxError
//     });
// }

///Nueva version de PostGen:
///Mejora en la obtencion de redireccion al login por vencimiento de token
function PostGen(data, path, retorno, fxError, datatype) {
    $.ajax({
        dataType: datatype,
        url: path,
        type: "POST",
        data: data,
        xhrFields: {
            withCredentials: true
        },
        success: function (response, status, xhr) {

            // Detectar si el servidor redirigió al login
            if (xhr.responseURL && xhr.responseURL.includes("/seguridad/Token/Login")) {
                window.location.href = xhr.responseURL;
                return;
            }

            // Detectar si el HTML recibido es el login
            if (typeof response === "string" &&
                (response.includes("id=\"loginForm\"") ||
                    response.includes("Iniciar sesión") ||
                    response.includes("Usuario") && response.includes("Contraseña"))) {

                window.location.href = "/seguridad/Token/Login";
                return;
            }

            retorno(response);
        },
        error: function (xhr) {

            // Si por alguna razón el backend devolvió 401 o 302
            if (xhr.status === 401 || xhr.status === 302) {
                window.location.href = "/seguridad/Token/Login";
                return;
            }

            fxError(xhr);
        }
    });
}


/**
 * Realiza una solicitud POST al servidor con datos JSON o FormData.
 * @param {Object|string|FormData} data - Datos a enviar (objeto JS, string JSON o FormData).
 * @param {string} url - URL del endpoint.
 * @param {Function} success - Callback para respuesta exitosa.
 * @param {Function} error - Callback para error (opcional).
 */
function PostGen2(data, url, success, error) {
    let dataToSend;
    let contentType;
    let processData = true;

    // Si es FormData (para archivos)
    if (typeof FormData !== "undefined" && data instanceof FormData) {
        dataToSend = data;
        contentType = false; // Deja que el navegador lo maneje
        processData = false;
    }
    // Si es string y parece JSON
    else if (typeof data === "string" &&
        ((data.trim().startsWith('{') && data.trim().endsWith('}')) ||
            (data.trim().startsWith('[') && data.trim().endsWith(']')))) {
        dataToSend = data;
        contentType = "application/json";
    }
    // Si es objeto JS normal
    else if (typeof data === "object" && data !== null) {
        dataToSend = JSON.stringify(data);
        contentType = "application/json";
    }
    // Cualquier otro tipo (fallback)
    else {
        dataToSend = data;
        contentType = "application/x-www-form-urlencoded; charset=UTF-8";
    }

    $.ajax({
        url: url,
        type: "POST",
        data: dataToSend,
        contentType: contentType,
        processData: processData,
        success: function (response) {
            if (typeof success === 'function') {
                success(response);
            }
        },
        error: function (xhr, status, errorThrown) {
            if (window.console) {
                console.error("Error en solicitud AJAX:", {
                    url: url,
                    status: status,
                    error: errorThrown,
                    response: xhr.responseText
                });
            }
            if (typeof error === 'function') {
                error({
                    status: xhr.status,
                    statusText: xhr.statusText,
                    message: errorThrown || "Error en la solicitud",
                    responseText: xhr.responseText
                });
            }
        }
    });
}

function fnError(jqXHR) {
    //alert(jqXHR);
    if (jqXHR.error)
        ControlaMensajeError(jqXHR.error);
    else
        ControlaMensajeError(jqXHR);
}

function AbrirWaiting(Mensaje) {
    if (Mensaje != "") {
        $('#lblWaiting').text(Mensaje);
    } else {
        $('#lblWaiting').text("Cargando...");
    }
    $('#wWaiting').fadeIn(0);
}


///debo mandar true siempre y cuando
///haya definido una funcion de callback, 
///para ejecutar funcionalidad luego de cerrar modal waiting
function CerrarWaiting(ejecutar) {
    $('#wWaiting').fadeOut(0);
    if (ejecutar === true) {
        FunctionCallback();
        return true;
    }
    return true;
}

function CerrarMensaje(Value) {
    //$('#msjModal').fadeOut(0);
    FunctionCallback(Value);
}

function AceptarMensaje(Value) {
    FunctionCallback(Value);
}

var FunctionCallback = null;
var FunctionCallBackExportar = null;

function AbrirMensaje(Titulo, Mensaje, CallBack, EsConfirmacion, Botones, Tipo, CallBackExportar) {
    if (EsConfirmacion) {
        if (Botones.length > 2) {
            $("#btnMensajeAceptar").show();
            $("#btnMensajeAlternativa").show();
            $("#btnMensajeCancelar").show();
        }
        else {
            $("#btnMensajeAceptar").show();
            $("#btnMensajeAlternativa").hide();
            $("#btnMensajeCancelar").show();
        }

    } else {
        $("#btnMensajeAceptar").show();
        $("#btnMensajeAlternativa").hide();
        $("#btnMensajeCancelar").hide();
    }
    if (Mensaje != null) {
        $('#msjContenido').html(Mensaje);
    } else {
        $('#msjContenido').html('Error inesperado, intente de nuevo en unos minutos...');
    }
    if (Titulo != null) {
        $('#msjTitulo').text(Titulo);
    } else {
        $('#msjTitulo').text('¡Atención!');
    }
    FunctionCallback = CallBack;
    if (Botones != null) {
        if (Botones.length == 1) {
            $("#btnMensajeAceptar").text(Botones[0]);
        }
        if (Botones.length == 2) {
            $("#btnMensajeAceptar").text(Botones[0]);
            $("#btnMensajeCancelar").text(Botones[1]);
        }
        else {
            $("#btnMensajeAceptar").text(Botones[0]);
            $("#btnMensajeAlternativa").text(Botones[1]);
            $("#btnMensajeCancelar").text(Botones[2]);
        }
        if (Botones.length == 0) {
            $("#btnMensajeCancelar").text("Cancelar");
        }
    } else {
        $("#btnMensajeAceptar").text("Aceptar");
        $("#btnMensajeCancelar").text("Cancelar");
    }
    //$('#msjModal').fadeIn(0);
    $("#msjIcono").html("");
    // Al inicio del switch, antes de aplicar nuevos estilos:
    $("#msjHeader").removeClass("info warn error success");
    // Aplicar clases según el tipo de mensaje
    switch (Tipo) {
        case "info!":
            $("#msjTitulo").prop("class", "text-info");
            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-info-circle text-info"></i>');
            $("#msjHeader").addClass("info"); // Agregar clase al encabezado
            break;
        case "warn!":
            $("#msjTitulo").prop("class", "text-warning");
            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-error text-warning"></i>');
            $("#msjHeader").addClass("warn"); // Agregar clase al encabezado
            break;
        case "error!":
            $("#msjTitulo").prop("class", "text-danger");
            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-hand text-danger"></i>');
            $("#msjHeader").addClass("error"); // Agregar clase al encabezado
            break;
        case "succ!":
            $("#msjTitulo").prop("class", "text-success");
            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-check text-success"></i>');
            $("#msjHeader").addClass("success"); // Agregar clase al encabezado (nota: usamos "success", no "succ")
            break;
        default:
            $("#msjIcono").prop("class", "");
            $("#msjIcono").html('');
            break;
    }

    $("#btnMensajeExportar").hide();
    if (CallBackExportar != null) {
        FunctionCallBackExportar = CallBackExportar;
        $("#btnMensajeExportar").show();
        $("#btnMensajeAceptar").hide();
        $("#btnMensajeCancelar").show();
    }

    $('#msjModal').modal('show');
}

function MostrarErrorSimplificado(msg, cerrarW = false) {
    AbrirMensaje("ATENCIÓN", msg, function () {
        $("#msjModal").modal("hide");
		if (cerrarW) { CerrarWaiting(); }
        return true;
    },
        false, ["Aceptar"], "error!", null
    );
}

function MostrarWarningSimplificado(msg, cerrarW = false) {
    AbrirMensaje("ATENCIÓN", msg, function () {
        $("#msjModal").modal("hide");
		if (cerrarW) { CerrarWaiting(); }
        return true;
    },
        false, ["Aceptar"], "warn!", null
    );
}


//function AbrirMensaje(Titulo, Mensaje, CallBack, EsConfirmacion, Botones, Tipo, CallBackExportar) {
//    if (EsConfirmacion) {
//        if (Botones.length > 2) {
//            $("#btnMensajeAceptar").show();
//            $("#btnMensajeAlternativa").show();
//            $("#btnMensajeCancelar").show();
//        }
//        else {
//            $("#btnMensajeAceptar").show();
//            $("#btnMensajeAlternativa").hide();
//            $("#btnMensajeCancelar").show();
//        }

//    } else {
//        $("#btnMensajeAceptar").show();
//        $("#btnMensajeAlternativa").hide();
//        $("#btnMensajeCancelar").hide();
//    }
//    if (Mensaje != null) {
//        $('#msjContenido').html(Mensaje);
//    } else {
//        $('#msjContenido').html('Error inesperado, intente de nuevo en unos minutos...');
//    }
//    if (Titulo != null) {
//        $('#msjTitulo').text(Titulo);
//    } else {
//        $('#msjTitulo').text('¡Atención!');
//    }
//    FunctionCallback = CallBack;
//    if (Botones != null) {
//        if (Botones.length == 1) {
//            $("#btnMensajeAceptar").text(Botones[0]);
//        }
//        if (Botones.length == 2) {
//            $("#btnMensajeAceptar").text(Botones[0]);
//            $("#btnMensajeCancelar").text(Botones[1]);
//        }
//        else {
//            $("#btnMensajeAceptar").text(Botones[0]);
//            $("#btnMensajeAlternativa").text(Botones[1]);
//            $("#btnMensajeCancelar").text(Botones[2]);
//        }
//        if (Botones.length == 0) {
//            $("#btnMensajeCancelar").text("Cancelar");
//        }
//    } else {
//        $("#btnMensajeAceptar").text("Aceptar");
//        $("#btnMensajeCancelar").text("Cancelar");
//    }
//    //$('#msjModal').fadeIn(0);
//    $("#msjIcono").html("");
//    switch (Tipo) {
//        case "info!":
//            $("#msjTitulo").prop("class", "text-info");
//            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-info-circle text-info"></i>');
//            break;
//        case "warn!":
//            $("#msjTitulo").prop("class", "text-warning");
//            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-error text-warning"></i>');
//            break;
//        case "error!":
//            $("#msjTitulo").prop("class", "text-danger");
//            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-hand text-danger"></i>');
//            break;
//        case "succ!":
//            $("#msjTitulo").prop("class", "text-success");
//            $("#msjIcono").html('<i class="bx bx-md bx-spin bx-check text-success"></i>');
//            break;
//        default:
//            $("#msjIcono").prop("class", "");
//            $("#msjIcono").html('');
//            break;
//    }
//    $("#btnMensajeExportar").hide();
//    if (CallBackExportar != null) {
//        FunctionCallBackExportar = CallBackExportar;
//        $("#btnMensajeExportar").show();
//        $("#btnMensajeAceptar").hide();
//        $("#btnMensajeCancelar").show();
//    }

//    $('#msjModal').modal('show');
//}

function normalizarProveedorAutocomplete(item) {
    const descripcion = String(item.descripcion || "");
    const separador = descripcion.indexOf("#");
    const descripcionPrincipal = (separador >= 0 ? descripcion.substring(0, separador) : descripcion).trim();
    const tipoDescLegacy = separador >= 0 ? descripcion.substring(separador + 1).trim() : "";

    return {
        label: descripcionPrincipal,
        value: descripcionPrincipal,
        id: item.id,
        prov: item.provId,
        tipo: "P",
        tipoDesc: String(item.tipoDesc || item.tipo_desc || tipoDescLegacy || "").trim()
    };
}

function aplicarRenderProveedorAutocomplete($input) {
    const autocomplete = $input.autocomplete("instance");
    if (!autocomplete) {
        return;
    }

    autocomplete._renderItem = function (ul, item) {
        const $contenido = $("<div>");
        $("<span>")
            .addClass("autocomplete-proveedor-principal")
            .text(item.label || "")
            .appendTo($contenido);

        if (item.tipoDesc) {
            $("<span>")
                .addClass("autocomplete-proveedor-tipo")
                .text(item.tipoDesc)
                .appendTo($contenido);
        }

        return $("<li>").append($contenido).appendTo(ul);
    };
}

// Contrato visual común para búsquedas de clientes. Mantiene compatibilidad
// con endpoints antiguos que sólo devuelven descripcion/id.
function normalizarClienteAutocomplete(item) {
    const descripcion = String(item.descripcion || item.Descripcion || "");
    const separador = descripcion.indexOf("#");
    const tipoDescLegacy = separador >= 0 ? descripcion.substring(separador + 1).trim() : "";
    const tipoDesc = String(item.tipoDesc || item.TipoDesc || item.tipo_desc || item.tipo_Desc || item.Tipo_Desc || tipoDescLegacy || "").trim();
    const id = String(item.id || item.Id || item.cta_Id || item.Cta_Id || "").trim();
    let nombrePrincipal = String(item.nombre || item.Nombre || item.cta_Denominacion || item.Cta_Denominacion || "").trim();
    let descripcionPrincipal = (separador >= 0 ? descripcion.substring(0, separador) : descripcion).trim();

    // Algunos endpoints históricos agregan el tipo al final de descripcion.
    // Se lo separa sólo para el render, sin modificar el contrato recibido.
    if (tipoDesc && descripcionPrincipal.endsWith(tipoDesc)) {
        descripcionPrincipal = descripcionPrincipal.substring(0, descripcionPrincipal.length - tipoDesc.length).trim();
    }

    // Cuando el endpoint entrega campos estructurados, se arma una única leyenda
    // canónica. Así se evita mostrar la cuenta dos veces sin alterar el id elegido.
    if (nombrePrincipal) {
        if (id) {
            const cuenta = `(${id})`;
            let posicion = nombrePrincipal.toUpperCase().indexOf(cuenta.toUpperCase());
            while (posicion >= 0) {
                nombrePrincipal = `${nombrePrincipal.substring(0, posicion)}${nombrePrincipal.substring(posicion + cuenta.length)}`
                    .replace(/\s{2,}/g, " ")
                    .trim();
                posicion = nombrePrincipal.toUpperCase().indexOf(cuenta.toUpperCase());
            }
            descripcionPrincipal = `${nombrePrincipal} (${id})`;
        } else {
            descripcionPrincipal = nombrePrincipal;
        }
    }

    return {
        label: descripcionPrincipal,
        value: descripcionPrincipal,
        id: id,
        nombre: nombrePrincipal || descripcionPrincipal,
        domicilio: item.domicilio || item.Domicilio || item.cta_Domicilio || item.Cta_Domicilio || "",
        habilitada: item.habilitada || item.Habilitada || item.ctac_habilitada || item.Ctac_habilitada || "",
        tipo: item.tipo || item.Tipo || "C",
        tipoDesc: tipoDesc
    };
}

function aplicarRenderClienteAutocomplete($input) {
    const autocomplete = $input.autocomplete("instance");
    if (!autocomplete) {
        return;
    }

    autocomplete._renderItem = function (ul, item) {
        const $contenido = $("<div>");
        $("<span>")
            .addClass("autocomplete-cuenta-principal")
            .text(item.label || "")
            .appendTo($contenido);

        if (item.tipoDesc) {
            $("<span>")
                .addClass("autocomplete-cuenta-tipo")
                .text(item.tipoDesc)
                .appendTo($contenido);
        }

        return $("<li>").append($contenido).appendTo(ul);
    };
}

// Los módulos específicos se cargan en archivos separados y necesitan acceder
// explícitamente al contrato común definido dentro de este inicializador.
window.normalizarClienteAutocomplete = normalizarClienteAutocomplete;
window.aplicarRenderClienteAutocomplete = aplicarRenderClienteAutocomplete;

//codigo generico para autocomplete 01
$("#Rel01").autocomplete({
    source: function (request, response) {

        data = { prefix: request.term }; Rel01

        $.ajax({
            url: autoComRel01Url,
            type: "POST",
            dataType: "json",
            data: data,
            success: function (obj) {
                response($.map(obj, function (item) {
                    return normalizarProveedorAutocomplete(item);
                }));
            }
        })
    },
    minLength: 3,
    select: function (event, ui) {
        if ($("#Rel01List").has('option:contains("' + ui.item.id + '")').length === 0) {
            $("#Rel01Item").val(ui.item.id);
            var opc = "<option value=" + ui.item.id + ">" + ui.item.value + "</option>"
            $("#Rel01List").append(opc);
            $("#Rel01List").trigger("change");
            consCta = ui.item.id;
            consRrss = ui.item.label;
            consTipo = ui.item.tipo;
        }
        return true;
    }
});

aplicarRenderProveedorAutocomplete($("#Rel01"));

//codigo generico para autocomplete 02
$("#Rel02").autocomplete({
    source: function (request, response) {
        data = { prefix: request.term }
        $.ajax({
            url: autoComRel02Url,
            type: "POST",
            dataType: "json",
            data: data,
            success: function (obj) {
                response($.map(obj, function (item) {
                    var texto = item.descripcion;
                    return { label: texto, value: item.descripcion, id: item.id };
                }));
            }
        })
    },
    minLength: 3,
    select: function (event, ui) {
        if ($("#Rel02List").has('option:contains("' + ui.item.id + '")').length === 0) {
            $("#Rel02Item").val(ui.item.id);
            var opc = "<option value=" + ui.item.id + ">" + ui.item.value + "</option>"
            $("#Rel02List").append(opc);
        }
        return true;
    }
});

//exclusivo para Proveedor en EDIT PRODUCTO
$("input#Cta_Lista").autocomplete({
    source: function (request, response) {
        data = { prefix: request.term }
        $.ajax({
            url: autoComRel01Url,
            type: "POST",
            dataType: "json",
            data: data,
            success: function (obj) {
                response($.map(obj, function (item) {
                    return normalizarProveedorAutocomplete(item);
                }));
            }
        })
    },
    minLength: 3,
    select: function (event, ui) {
        $("#Cta_Id").val(ui.item.id);
        //var opc = "<option value=" + ui.item.id + ">" + ui.item.value + "</option>"
        //$("#Rel01List").append(opc);
        return true;
    }
});

aplicarRenderProveedorAutocomplete($("input#Cta_Lista"));

function presentaPaginacion(div) {
    div.pagination({
        items: totalRegs,
        itemsOnPage: pagRegs,
        cssStyle: "dark-theme",
        currentPage: pagina,
        onPageClick: function (num) {
            //buscarProductos(num);
            if (funcCallBack !== null) {
                funcCallBack(num);
            }
        }
    });
    $("#pagEstado").val(false);
}

function analizaEnterInput(e) {
    if (e.which == "13") {
        tope = 99999;
        index = -1;
        //obtengo los inputs dentro del div
        var inputss = $("main :input:not(:disabled)");
        tope = inputss.length;
        //le el id del input en el que he dado enter
        var cual = $(this).prop("id");
        inputss.each(function (i, item) {
            if ($(item).prop("id") === cual) {
                index = i;
                return false;
            }
        });
        if (index > -1 && tope > index + 1) {
            inputss[index + 1].focus();
        }

        ////verifico cuantos input habilitados encuentro
        //var $nextInput = $(this).nextAll("input:not(:disabled)");
        //if ($nextInput.length>0) {
        //    $nextInput.first().focus();
        //    return true;
        //} else if ($(this).prop("id") === "unid") {
        //    e.preventDefault();
        //    $("#btnCargarProd").focus();
        //}
    }
    return true;
}


function selectReg(x, gridId) {
    $("#" + gridId + " tbody tr").each(function (index) {
        $(this).removeClass("selected-row");
        $(this).removeClass("selectedEdit-row");
    });
    $(x).addClass("selected-row");

}

function desactivarGrilla(gridId) {
    const $grid = $("#" + gridId);
    $grid.addClass("disable-table-rows");
    $grid.closest(".table-wrapper").css("overflow", "hidden");
}

function activarGrilla(gridId) {
    const $grid = $("#" + gridId);
    $grid.removeClass("disable-table-rows");
    $grid.closest(".table-wrapper").css("overflow", "auto");

}

function desactivaGrillav2(gridId, esPadre = true) {
    const $grid = $( gridId);
    $grid.addClass("disable-table-rows");
    if (esPadre) {
        $grid.closest(".table-wrapper").css("overflow", "hidden");
    }
    else {
        $grid.find(".table-wrapper").css("overflow", "hidden");
    }
}

function activaGrillav2(gridId, esPadre = true) {
    const $grid = $( gridId);
    $grid.removeClass("disable-table-rows");
    if (esPadre) {
        $grid.closest(".table-wrapper").css("overflow", "auto");
    }
    else {
        $grid.find(".table-wrapper").css("overflow", "auto");
    }
}

//function desactivarGrillav2(gridId) {
//    $("#" + gridId).addClass("grid-disabled").closest(".table-wrapper").css("overflow", "hidden");
//}

//function activarGrillav2(gridId) {
//    $("#" + gridId).removeClass("grid-disabled").closest(".table-wrapper").css("overflow", "auto");
//}


//== codigo nuevo
/**
 * Desactiva una grilla (dinámica o estática) y su contenedor
 * @param {string|HTMLElement|jQuery} gridIdentifier - ID de grilla, elemento DOM o selector jQuery
 * @param {string} wrapperClass - Clase del contenedor (opcional, por defecto 'table-wrapper')
 */
function desactivarGrillav2(gridIdentifier, wrapperClass = 'table-wrapper') {
    const $grid = resolverGrilla(gridIdentifier);

    if ($grid.length === 0) {
        console.warn(`⚠️ No se encontró la grilla: ${gridIdentifier}`);
        return false;
    }

    $grid.addClass("grid-disabled");

    // Buscar el wrapper más cercano con la clase especificada
    const $wrapper = $grid.closest(`.${wrapperClass}`);
    if ($wrapper.length > 0) {
        $wrapper.css("overflow", "hidden");
    }

    return true;
}

/**
 * Activa una grilla (dinámica o estática) y su contenedor
 * @param {string|HTMLElement|jQuery} gridIdentifier - ID de grilla, elemento DOM o selector jQuery
 * @param {string} wrapperClass - Clase del contenedor (opcional, por defecto 'table-wrapper')
 */
function activarGrillav2(gridIdentifier, wrapperClass = 'table-wrapper') {
    const $grid = resolverGrilla(gridIdentifier);

    if ($grid.length === 0) {
        console.warn(`⚠️ No se encontró la grilla: ${gridIdentifier}`);
        return false;
    }

    $grid.removeClass("grid-disabled");

    // Buscar el wrapper más cercano con la clase especificada
    const $wrapper = $grid.closest(`.${wrapperClass}`);
    if ($wrapper.length > 0) {
        $wrapper.css("overflow", "auto");
    }

    return true;
}

/**
 * Resuelve el identificador de grilla a un objeto jQuery
 * Soporta: ID string, elemento DOM, objeto jQuery, selector complejo
 * @param {string|HTMLElement|jQuery} identifier - Identificador de la grilla
 * @returns {jQuery} Objeto jQuery con la grilla encontrada
 */
function resolverGrilla(identifier) {
    // Si ya es un objeto jQuery
    if (identifier instanceof jQuery) {
        return identifier;
    }

    // Si es un elemento DOM
    if (identifier instanceof HTMLElement) {
        return $(identifier);
    }

    // Si es un string
    if (typeof identifier === 'string') {
        identifier = identifier.trim();

        // Si está vacío
        if (identifier.length === 0) {
            return $();
        }

        // Si ya es un selector completo (empieza con #, ., [, etc.)
        if (/^[#.\[:]/.test(identifier)) {
            return $(identifier);
        }

        // Si es solo un ID, agregamos el #
        const $byId = $(`#${identifier}`);
        if ($byId.length > 0) {
            return $byId;
        }

        // Intentar como selector de clase
        const $byClass = $(`.${identifier}`);
        if ($byClass.length > 0) {
            return $byClass;
        }

        // Intentar como selector de atributo data-grid
        const $byDataAttr = $(`[data-grid="${identifier}"]`);
        if ($byDataAttr.length > 0) {
            return $byDataAttr;
        }

        // Intentar como selector personalizado
        return $(identifier);
    }

    // Si no es ninguno de los anteriores, retornar jQuery vacío
    return $();
}

/**
 * Versión compatible con el código legacy (mantiene la firma original)
 */
function desactivarGrillav1(gridId) {
    const $grid = resolverGrilla(gridId);

    if ($grid.length === 0) {
        console.warn(`⚠️ No se encontró la grilla: ${gridId}`);
        return false;
    }

    $grid.addClass("disable-table-rows");
    $grid.closest(".table-wrapper").css("overflow", "hidden");
    return true;
}

/**
 * Versión compatible con el código legacy (mantiene la firma original)
 */
function activarGrillav1(gridId) {
    const $grid = resolverGrilla(gridId);

    if ($grid.length === 0) {
        console.warn(`⚠️ No se encontró la grilla: ${gridId}`);
        return false;
    }

    $grid.removeClass("disable-table-rows");
    $grid.closest(".table-wrapper").css("overflow", "auto");
    return true;
}

//=====================

//mueve registro al top de la grilla
//se envia el registro seleccionado y la clase que realiza el scroll.
//puesde ser table-wrapper-200,table-wrapper-300, etc.
function posicionarRegOnTop(x,classWrapper="") {

    if (classWrapper.trim() == "") {
        classWrapper = ".table-wrapper";
    }

    var $registro = $(x); // El registro seleccionado
    //var $contenedor = $(".table-wrapper"); // El contenedor desplazable
    var $contenedor = $(classWrapper); // El contenedor desplazable
    var $header = $contenedor.find("thead"); // El header fijo de la tabla

    // Calcular la posición del registro relativo al contenedor
    var registroOffset = $registro.offset().top; // Posición del registro en el documento
    var contenedorOffset = $contenedor.offset().top; // Posición del contenedor en el documento
    var scrollActual = $contenedor.scrollTop(); // Posición actual del scroll del contenedor

    // Obtener la altura del header
    var headerHeight = $header.outerHeight() || 0; // Si no hay header, usar 0

    // Calcular el nuevo scroll para que el registro quede en la parte superior
    var nuevoScroll = scrollActual + (registroOffset - contenedorOffset) - headerHeight;

    // Animar el scroll del contenedor para posicionar el registro en la parte superior
    $contenedor.animate({
        scrollTop: nuevoScroll
    }, 500);

    //rowOffset = 0;
    //posActScrollTop = 0;
    //newPosScrollTop = 0

    //posTabla = $(".table-wrapper");
    ////calculamos la posicion del offset del registro seleccionado
    //rowOffset = x.position().top;
    ////posición actual del scroll
    //posActScrollTop = posTabla.scrollTop();
    ////calculamos la nueva posición del scroll
    //newPosScrollTop = rowOffset + posActScrollTop - posTabla.position().top;
    //posTabla.animate({
    //    scrollTop: newPosScrollTop
    //}, 500);
}

/**
 * ✅ OPTIMIZACIÓN: Versión mejorada que previene reajustes de scroll no deseados
 * @param {jQuery} $registro - El registro seleccionado
 * @param {string} classWrapper - Clase del contenedor (default: ".table-wrapper")
 */
function posicionarRegOnTopMejorado($registro, classWrapper = ".table-wrapper") {
    if (!$registro || $registro.length === 0) {
        console.warn("⚠️ posicionarRegOnTopMejorado: registro inválido");
        return;
    }

    const $contenedor = $($registro).closest(classWrapper);

    if ($contenedor.length === 0) {
        console.warn("⚠️ posicionarRegOnTopMejorado: contenedor no encontrado");
        return;
    }

    // ✅ Deshabilitar animaciones de scroll temporal
    $contenedor.css('scroll-behavior', 'auto');

    const $header = $contenedor.find("thead");
    const headerHeight = $header.outerHeight() || 0;

    // Calcular posición relativa
    const registroOffset = $registro.position().top;
    const scrollActual = $contenedor.scrollTop();

    // ✅ Agregar offset adicional para compensar headers fijos
    const offsetAdicional = 5;
    const nuevoScroll = scrollActual + registroOffset - headerHeight - offsetAdicional;

    // ✅ Scroll instantáneo sin animación para evitar conflictos
    $contenedor.scrollTop(nuevoScroll);

    // ✅ Restaurar comportamiento suave después de un breve delay
    setTimeout(function () {
        $contenedor.css('scroll-behavior', '');
    }, 100);
}

/**
 * ✅ Mantener función original por compatibilidad
 */
function posicionarRegOnTop(x, classWrapper = "") {
    if (classWrapper.trim() === "") {
        classWrapper = ".table-wrapper";
    }

    const $registro = $(x);
    const $contenedor = $(classWrapper);
    const $header = $contenedor.find("thead");

    const registroOffset = $registro.offset().top;
    const contenedorOffset = $contenedor.offset().top;
    const scrollActual = $contenedor.scrollTop();
    const headerHeight = $header.outerHeight() || 0;

    const nuevoScroll = scrollActual + (registroOffset - contenedorOffset) - headerHeight;

    // ✅ Reducir duración de animación para minimizar conflictos
    $contenedor.animate({
        scrollTop: nuevoScroll
    }, 300);
}

function cambiaMenuApp() {
    var perf = $("#UserPerfilId option:selected").val();
    var data = { perId: perf };

    PostGen(data, cambiaMenu, function (obj) {
        if (obj.error === true) {
            CerrarWaiting();
            AbrirMensaje("ALGO NO SALIO BIEN!", obj.msg, function () {
                $("#msjModal").modal("hide");
            }, false, ["CONTINUAR"], "error!", null);
        }
        else if (obj.warn === true) {
            CerrarWaiting();

            AbrirMensaje("ATENCIÓN", obj.msg, function () {
                if (obj.auth === true) {
                    window.location.href = login;
                }
                else {
                    $("#msjModal").modal("hide");
                }
            }, false, ["CONTINUAR"], "warn!", null);

        }
        else {
            CerrarWaiting();
            AbrirMensaje("ATENCIÓN", obj.msg, function () {
                window.location.href = home;

            }, false, ["CONTINUAR"], "succ!", null);
        }
    });

}

function formatoFechaYMD(pFecha) {
    var f = new Date(pFecha);
    var month = ('0' + (f.getMonth() + 1)).slice(-2); // Asegura que el mes siempre tenga dos dígitos
    var day = ('0' + f.getDate()).slice(-2); // Asegura que el día siempre tenga dos dígitos
    return f.getFullYear() + '-' + month + '-' + day;
}

function formatoFecha_ddMMyyyy(pFecha) {
    var f = new Date(pFecha);
    var month = ('0' + (f.getMonth() + 1)).slice(-2); // Asegura que el mes siempre tenga dos dígitos
    var day = ('0' + f.getDate()).slice(-2); // Asegura que el día siempre tenga dos dígitos
    return day + "/" + month + "/" + f.getFullYear();
 
}

function restarFecha(pFecha, diasRestar) {
    var fecha = new Date(pFecha);
    fecha.setDate(fecha.getDate() - diasRestar);
    return fecha;
}

function hayRegistrosEnTabla(grid) {
    if ($(grid).length) {
        var tb = $(grid + " tbody tr");
        if (tb.length === 0) {
            return false;
        } else {
            return true;
        }
    }
    else {
        return false;
    }
}

/**
 * Carga los datos de un reporte en la posición correspondiente del arreglo.
 * @param {number} numeroReporte - El índice (número de reporte).
 * @param {Object} parametros - Objeto con los parámetros clave-valor del reporte.
 * @param {string} titulo - Título del reporte.
 * @param {string} observacion - Observación del reporte.
 * @param {number} admId - ID de la Sucursal.
 */
function cargarReporteEnArre(numeroReporte, parametros, titulo, observacion, admId) {
    if (numeroReporte - 1 < 0 || numeroReporte - 1 >= arrRepoParams.length) {
        let msg = "El número de reporte está fuera de rango (0-" + arrRepoParams.length + "). Verifique la identificación del Reporte. El mismo no se ha resguardado. ";
        ControlaMensajeWarning(msg);
        console.error("Número de reporte fuera de rango (0-299).");
        return;
    }

    arrRepoParams[numeroReporte - 1] = {
        reporte: numeroReporte,
        parametros: parametros,
        titulo: titulo,
        observacion: observacion,
        administracion: admId,
        logoPath: "",
        formato: ""
    };
}

function ReporteResetCeldaEnArre(numeroReporte) {
    if (numeroReporte - 1 < 0 || numeroReporte - 1 >= arrRepoParams.length) {
        let msg = "El número de reporte está fuera de rango (0-" + arrRepoParams.length + "). Verifique la identificación del Reporte. El mismo no se ha reseteado. ";
        ControlaMensajeWarning(msg);
        console.error("Número de reporte fuera de rango (0-299).");
        return;
    }

    arrRepoParams[numeroReporte - 1] = undefined;
}

function ReporteResetArre() {
    arrRepoParams = new Array(300);
}

/**
 * Activa o desactiva un componente (input, select, etc.) según el estado de un checkbox.
 * Si el checkbox está marcado, habilita el componente y restaura su estilo visual.
 * Si el checkbox está desmarcado, deshabilita el componente y aplica un estilo de fondo y negrita.
 * @param {string} checkboxId - El ID del checkbox que controla el estado.
 * @param {string} componentSelector - Selector jQuery del componente a activar/desactivar.
 */
function toggleComponent(checkboxId, componentSelector) {
    try {
        const isChecked = $(`#${checkboxId}`).is(':checked');
        const $component = $(componentSelector);

        if (isChecked) {
            $component.prop('disabled', false).css({
                'background-color': '',
                'font-weight': 'normal'
            });
        } else {
            $component.prop('disabled', true).css({
                'background-color': 'rgb(251,255,195)',
                'font-weight': '900'
            });
        }
    } catch (error) {
        console.error(`Error al procesar el checkbox ${checkboxId}:`, error);
    }
}

/**
* Convierte un string Base64 a un objeto Blob
* @param {string} b64Data - Datos en formato Base64
* @param {string} contentType - Tipo de contenido MIME
* @param {number} sliceSize - Tamaño de las porciones de datos (opcional)
* @returns {Blob} - Objeto Blob con los datos
*/
function b64toBlob(b64Data, contentType, sliceSize) {
    contentType = contentType || "";
    sliceSize = sliceSize || 512;

    const byteCharacters = atob(b64Data);
    const byteArrays = [];

    for (let offset = 0; offset < byteCharacters.length; offset += sliceSize) {
        const slice = byteCharacters.slice(offset, offset + sliceSize);

        const byteNumbers = new Array(slice.length);
        for (let i = 0; i < slice.length; i++) {
            byteNumbers[i] = slice.charCodeAt(i);
        }

        const byteArray = new Uint8Array(byteNumbers);
        byteArrays.push(byteArray);
    }

    return new Blob(byteArrays, { type: contentType });
}

/**
 * Valida que la fecha Desde no sea mayor a la fecha Hasta
 */
function validarRangoFechas() {
    // Remover mensaje de error previo
    $("#fechaError").remove();

    const fechaDesde = $("input[name='Desde']").val();
    const fechaHasta = $("input[name='Hasta']").val();

    // Solo validar si ambas fechas tienen valor
    if (fechaDesde && fechaHasta) {
        const desde = parseFechaES(fechaDesde);
        const hasta = parseFechaES(fechaHasta);

        if (desde && hasta && desde > hasta) {
            // Agregar mensaje de error después del campo Hasta
            $("input[name='Hasta']").parent().after(
                `<div id="fechaError" class="text-danger small mt-1">
                    <i class="bx bx-error-circle"></i> 
                    La fecha Desde no puede ser mayor a la fecha Hasta
                </div>`
            );

            // Cambiar estilo de los campos de fecha para indicar error
            $("input[name='Desde'], input[name='Hasta']").addClass("is-invalid");
        } else {
            // Quitar estilo de error si las fechas son válidas
            $("input[name='Desde'], input[name='Hasta']").removeClass("is-invalid");
        }
    }
}

function validarRangoFechasC() {
    // Remover mensaje de error previo
    $("#fechaError").remove();

    const fechaDesde = $("input[name='DesdeFC']").val();
    const fechaHasta = $("input[name='HastaFC']").val();

    // Solo validar si ambas fechas tienen valor
    if (fechaDesde && fechaHasta) {
        const desde = parseFechaES(fechaDesde);
        const hasta = parseFechaES(fechaHasta);

        if (desde && hasta && desde > hasta) {
            // Agregar mensaje de error después del campo Hasta
            $("input[name='HastaFC']").parent().after(
                `<div id="fechaError" class="text-danger small mt-1">
                    <i class="bx bx-error-circle"></i> 
                    La fecha Desde no puede ser mayor a la fecha Hasta
                </div>`
            );

            // Cambiar estilo de los campos de fecha para indicar error
            $("input[name='DesdeFC'], input[name='HastaFC']").addClass("is-invalid");
        } else {
            // Quitar estilo de error si las fechas son válidas
            $("input[name='DesdeFC'], input[name='HastaFC']").removeClass("is-invalid");
        }
    }
}

/**
 * Parsea una fecha en formato DD/MM/YYYY a objeto Date
 * @param {string} fechaStr - Fecha en formato DD/MM/YYYY
 * @returns {Date|null} Objeto Date o null si el formato es inválido
 */
function parseFechaES(fechaStr) {
    if (!fechaStr) return null;

    // Diferentes formatos posibles (DD/MM/YYYY o YYYY-MM-DD)
    let fecha;

    if (fechaStr.includes('/')) {
        // Formato DD/MM/YYYY
        const partes = fechaStr.split('/');
        if (partes.length !== 3) return null;

        fecha = new Date(parseInt(partes[2]), parseInt(partes[1]) - 1, parseInt(partes[0]));
    } else if (fechaStr.includes('-')) {
        // Formato YYYY-MM-DD
        fecha = new Date(fechaStr);
    } else {
        return null;
    }

    // Verificar si la fecha es válida
    return isNaN(fecha.getTime()) ? null : fecha;
}

function extraerValoresDeSelect(selectId, fallbackId, checkId) {
    const valores = [];

    if (!$(checkId).is(":checked")) {
        return valores;
    }

    const $opts = $(selectId).find("option");
    if ($opts.length > 0) {
        const visto = {};
        $opts.each(function () {
            let v = $(this).val();
            if (v != null) {
                v = String(v).trim();
                if (v.length > 0 && !visto[v]) {
                    visto[v] = true;
                    valores.push(v);
                }
            }
        });
    } else if (fallbackId) {
        let unicoVal = $(fallbackId).val();
        if (unicoVal != null) {
            unicoVal = String(unicoVal).trim();
            if (unicoVal.length > 0) {
                valores.push(unicoVal);
            }
        }
    }

    return valores;
}

// ===================================================
//  Funciones para renderizar los filtros en vistas
// ===================================================

function listFrom(id) {
    return $("#" + id + " option").map(function () {
        return $(this).text();
    }).get();
}

function renderGroup(label, items) {
    if (!items || items.length === 0) return '';
    if (items.length === 1) return `<span class="badge bg-secondary">${label}: ${items[0]}</span>`;
    const listItems = items.map(i => `<li class="dropdown-item text-wrap">${i}</li>`).join('');
    return `
			<div class="btn-group">
				<button type="button"
						class="badge-dropdown-filtros dropdown-toggle"
						data-bs-toggle="dropdown"
						aria-expanded="false"
						data-bs-boundary="viewport">
					${label}: ${items.length} seleccionados
				</button>
				<ul class="dropdown-menu p-0" style="min-width:200px;">
					${listItems}</ul>
				</div>`;
}
// ===================================================
//  FIN: Funciones para renderizar los filtros en vistas
// ===================================================



// ===============================
//  Task Manager Reutilizable
// ===============================

window.TaskManager = window.TaskManager || (function () {

    let pending = 0;

    function start() {
        if (pending === 0) AbrirWaiting();
        pending++;
    }

    function end() {
        pending--;
        if (pending <= 0) {
            pending = 0;
            CerrarWaiting();
        }
    }

    function getPending() {
        return pending;
    }

    return { start, end, getPending };

})();

