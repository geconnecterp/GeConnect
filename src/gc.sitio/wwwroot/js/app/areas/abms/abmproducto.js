$(function () {

    $(".barr").mask("00000", {
        reverse: true,
    });
    cargarEventosAbmProductos();

    $("#btnDetalle").prop("disabled", true);

    InicializaPantallaAbmProd("tbGridProd");
});

function cargarEventosAbmProductos() {

    //valida que los datos ingresados en barral sean válidos
    $(document).on("blur", ".barr", function () {
        var value = parseInt($(this).val(), 10);
        if (value < 1 || value > 99999) {
            AbrirMensaje("Atención!!", "El valor ingresado no es valido", function () {
                $(this).val(1);
                $(this).trigger("focus");
                $("#msjModal").modal("hide");
                return true;
            }, false, ["Aceptar"], "warn!", null);
        }
    });

    //eventos para controlar el doble click de las tablas.
    $(document).on("dblclick", "#" + tabGrid01 + " tbody tr", function () {
        x = $(this);
        regSelected = x;
        ejecutaDblClickGrid1(x);
    });
    $(document).on("dblclick", "#" + tabGrid02 + " tbody tr", function () {
        if (tabAbm === 1) {
            return false;
        }
        x = $(this);
        ejecutaDblClickGrid2(x);
    });
    $(document).on("dblclick", "#" + tabGrid03 + " tbody tr", function () {
        if (tabAbm === 1) {
            return false;
        }
        x = $(this);
        //se resguarda el registro de la tabla
        regSelected = x;
        ejecutaDblClickGridLIm(x);
    });


    $("#btnFiltro").on("click", function () {
        if ($("#divFiltro").hasClass("show")) {
            $("#divDetalle").collapse("hide");
        }
    });



    //busqueda no gen de proveedores
    $(document).on("keydown.autocomplete", "input#cta_lista", function () {
        $(this).autocomplete({
            source: function (request, response) {
                data = { prefix: request.term }
                $.ajax({
                    url: autoComRel01Url,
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
                AbrirWaiting("Armando combo Familia. Espere...");
                $("input#cta_id").val(ui.item.id);
                var data = { cta_id: ui.item.id };
                PostGen(data, comboFamiliaUrl, function (obj) {
                    if (obj.error === true) {
                        CerrarWaiting();
                        AbrirMensaje("ATENCIÓN", obj.msg, function () {
                            $("#msjModal").modal("hide");
                        }, false, ["Entendido"], "error!", null);
                    }
                    else {
                        //armado del ddl de Familia
                        var combo = $("#pg_id");
                        combo.empty();
                        var opc = "<option value=''>Seleccionar...</option>";
                        combo.append(opc);
                        $.each(obj.lista, function (i, item) {
                            opc = "<option value='" + item.value + "'>" + item.text + "</option>";
                            combo.append(opc);
                        });
                        CerrarWaiting();
                    }
                });

                //var opc = "<option value=" + ui.item.id + ">" + ui.item.value + "</option>"
                //$("#Rel01List").append(opc);
                return true;
            }
        });
    });
    //busqueda no gen de rubros
    $(document).on("keydown.autocomplete", "input#rub_lista", function () {
        $(this).autocomplete({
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
                $("input#rub_id").val(ui.item.id);
                return true;
            }
        });
    });

    $(document).off("change.addRel02Item").on("change.addRel02Item", "select#Rel02", function () {
        const $origen = $(this);
        const $destino = $("#Rel02List");
        const $seleccionadas = $origen.find("option:selected");
        if ($seleccionadas.length === 0) return;

        let huboCambios = false;

        $seleccionadas.each(function () {
            const val = this.value;
            const txt = this.text;
            if (!val) return;

            const existe = $destino.find("option[value='" + $.escapeSelector(val) + "']").length > 0;
            if (!existe) {
                $destino.append($("<option></option>").val(val).text(txt));
                huboCambios = true;
            }
        });

        if (huboCambios) {
            if ($.fn.selectpicker && $destino.hasClass("selectpicker")) {
                $destino.selectpicker("refresh");
            }
            $destino.trigger("change");
        }

        $origen.val("");
        if ($.fn.selectpicker && $origen.hasClass("selectpicker")) {
            $origen.selectpicker("refresh");
        }
    });


    $("#btnCancel").on("click", function () {
        window.location.href = homeProductoUrl;
    });
    $("#pagEstado").on("change", function () {
        var div = $("#divPaginacion");
        presentaPaginacion(div);
    });
    $("#btnBuscar").on("click", function () {

        //es una busqueda por filtro. siempre sera pagina 1
        if (accion !== AbmAction.MODIFICACION && accion !== AbmAction.ALTA) {
            //es nueva la busqueda no resguardamos la busqueda anterior. es util para paginado
            dataBak = "";
            pagina = 1;
            buscarProductos(pagina);
        }
        else {
            buscarProductos(pagina, function () {
                if (accion === AbmAction.MODIFICACION) {
                    // Seleccionar el registro modificado
                    selectRegProd(regSelected, Grids.GridProductos);
                } else if (accion === AbmAction.ALTA) {
                    // Presentar solo el registro recién creado
                    presentarRegistroAlta(regSelected);
                }
            });
        }

    });
    //este es el callback que se usa para la paginacion
    funcCallBack = buscarProductos;

    $(".inputEditable").on("keypress", analizaEnterInput);

    $("#BtnLiTab01").on("click", function () {
        tabAbm = 1;
       /* activarGrilla(tabGrid01);*/
        if (EntidadSelect !== "" && regSelected !== "") {
            activarBotones(true);
        }
    });

    $("#BtnLiTab02").on("click", presentarBarrado);
    $("#BtnLiTab03").on("click", presentarLimites);
    $("#btnDetalle").on("mousedown", analizaEstadoBtnDetalle);
}

//divpanel01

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
                    var texto = item.descripcion;
                    return {
                        label: texto,
                        value: item.descripcion,
                        id: item.id,
                        prov: item.provId, tipo: "P"
                    };
                }));
            }
        })
    },
    minLength: 3,

    focus: function (event, ui) {
        // evita que el # aparezca mientras navegas con flechas
        const partes = ui.item.value.split("#");
        $("#Rel01").val(partes.join(" "));
        return false;
    },

    select: function (event, ui) {
        const partes = ui.item.value.split("#");
        const textoSinSeparador = partes.join(" ");

        // Mostrar SIN el "#"
        $("#Rel01").val(textoSinSeparador);

        if ($("#Rel01List").has('option:contains("' + ui.item.id + '")').length === 0) {
            $("#Rel01Item").val(ui.item.id);
            var opc = "<option value=" + ui.item.id + ">" + textoSinSeparador + "</option>"
            $("#Rel01List").append(opc);
            $("#Rel01List").trigger("change");
            consCta = ui.item.id;
            consRrss = ui.item.label;
            consTipo = ui.item.tipo;
        }

        event.preventDefault();
        return true;
    }
}).autocomplete("instance")._renderItem = function (ul, item) {

    const partes = item.label.split("#");

    const ctaLista = partes[0];
    const tipoDesc = partes[1];

    return $("<li>")
        .append(
            `<div>
                <span style="font-weight:bold; font-size:14px;">
                    ${ctaLista}
                </span>
                <span style="font-size:13px; color:#555;">
                    ${tipoDesc}
                </span>
            </div>`
        )
        .appendTo(ul);
};

function analizaEstadoBtnDetalle() {
    tabAbm = 1;
    accion = "";

    $("divBarrado2").empty();
    $("tab211").empty();
    $("tab212").empty();

    $("divLimite2").empty();
    $("tab311").empty();

    // Ocultar detalle y mostrar filtro
    $("#divDetalle").collapse("hide");
    //$("#divFiltro").collapse("show");

    //se posiciona en el tab 1
    $("#BtnLiTab01").trigger("click");

    // Desactivar botón detalle
    $("#btnDetalle").prop("disabled", true);

    // Activar grilla
    activarGrilla(tabGrid01);

    // Limpiar selección visual
    $("#" + tabGrid01 + " tbody tr").removeClass("selectedEdit-row");

    // Resetear estado de botones
    activarBotones(false);


}

function limpiarProductoPresentado() {
    // 1. Limpiar todos los divs relevantes
    $("#divpanel01").empty();
    $("#divBarrado2").empty();

    /*Inicializa controles Barrado*/
    $("#p_id").val("");
    $("#p_id_barrado").val("");
    $("#p_unidad_pres").val("");
    $("#p_unidad_x_bulto").val("");
    $("#p_bulto_x_piso").val("");
    $("#p_piso_x_pallet").val("");
    $("#tba_id").val("");


    $("#divLimite2").empty();
    // Asignar los datos a los controles correctos del límite de stock
    $("#adm_id").val("");
    $("#p_stk_min").val("");
    $("#p_stk_max").val("");

    $("#divSucursal").empty();

    // 2. Ocultar explícitamente el panel de detalle
    $("#divDetalle").collapse("hide");

    // 3. Restablecer todas las variables de estado
    regSelected = "";
    EntidadSelect = "";
    EntidadEstado = "";

    // 4. Resetear a la primera pestaña (Productos)
    tabAbm = 1;
    $("#BtnLiTab01").tab("show");

    // 5. Configurar estado de botones
    $("#btnFiltro").prop("disabled", false);
    $("#btnDetalle").prop("disabled", true);

    // 6. Remover clases de selección de todas las grillas
    $("#" + tabGrid01 + " tbody tr").removeClass("selected-row").removeClass("selectedEdit-row");
    $("#" + tabGrid02 + " tbody tr").removeClass("selected-row").removeClass("selectedEdit-row");
    $("#" + tabGrid03 + " tbody tr").removeClass("selected-row").removeClass("selectedEdit-row");

    // 7. Activar la grilla principal
    activarGrilla(tabGrid01);

    // 8. Mostrar el filtro si es necesario
    if ($("#" + tabGrid01 + " tbody tr").length === 0) {
        $("#divFiltro").collapse("show");
    }

    // 9. Inicializar la pantalla como estado final
    accionBotones(AbmAction.CANCEL);

    return true;
}

function InicializaPantallaAbmProd(grilla) {
    if (grilla !== tabGrid01 && grilla !== tabGrid02 && grilla !== tabGrid03) {
        switch (tabAbm) {
            case 1:
                grilla = Grids.GridProductos;
                if ($("#divDetalle").is(":visible")) {
                    $("#divDetalle").collapse("hide");
                }
                break;
            case 2:
                grilla = Grids.GridBarrado;
                break;
            case 3:
                grilla = Grids.GridLimite;
                break;
            default:
                return false;
        }
    }
    nng = "#" + grilla;
    tb = $(nng + " tbody tr");
    if (tb.length === 0) {
        switch (tabAbm) {
            case 1:
                $("#divFiltro").collapse("show");
                break;
            case 2:
                presentarBarrado();
                break;
            case 3:
                presentarLimites();
                break;
            default:
                return false;
        }
    }

    accionBotones(AbmAction.CANCEL);

    //borra seleccion de registro si hubiera cargdo algun grid
    //TODO: ESTO SOLO LO HACE SI ES LA GRILLA PPAL (TABAMB = 1)
    if (tabAbm === 1) {
        $("#" + grilla + " tbody tr").each(function (index) {
            $(this).removeClass("selectedEdit-row");
        });
    }

    CerrarWaiting();
    return true;
}

function cargaPaginacion() {
    $("#divPaginacion").pagination({
        items: totalRegs,
        itemsOnPage: pagRegs,
        cssStyle: "dark-theme",
        currentPage: pagina,
        onPageClick: function (num) {
            buscarProductos(num);
        }
    });
    $("#pagEstado").val(false);
    $("#divFiltro").collapse("hide")
    return true;
}

/**
 * ✅ OPTIMIZACIÓN: Evitar múltiples refrescos de grilla
 */
function buscarProductos(pag, callback) {
    AbrirWaiting();
    activarBotones(false);

    const buscar = $("#Buscar").val();
    const id = $("#Id").val();
    const id2 = $("#Id2").val();
    const r01 = [];
    const r02 = [];
    
    $("#Rel01List").children().each(function (i, item) { 
        r01.push($(item).val()); 
    });
    $("#Rel02List").children().each(function (i, item) { 
        r02.push($(item).val()); 
    });

    const data1 = {
        id, id2,
        rel01: r01,
        rel02: r02,
        rel03: [],
        fechaD: null,
        fechaH: null,
        buscar,
    };

    const buscaNew = JSON.stringify(dataBak) !== JSON.stringify(data1);

    if (buscaNew === false || callback !== undefined) {
        pagina = pag;
        if (callback !== undefined && dataBak === "") {
            dataBak = data1;
        }
    } else {
        dataBak = data1;
        pagina = 1;
        pag = 1;
    }

    const data = $.extend({}, data1, { 
        sort: null, 
        sortDir: null, 
        pag, 
        buscaNew 
    });

    PostGenHtml(data, buscarUrl, function (obj) {
        $("#divGrilla").html(obj);
        $("#divFiltro").collapse("hide");
        
        PostGen({}, buscarMetadataURL, function (obj) {
            if (obj.error === true) {
                AbrirMensaje("ATENCIÓN", obj.msg, function () {
                    $("#msjModal").modal("hide");
                    return true;
                }, false, ["Aceptar"], "error!", null);
            } else {
                totalRegs = obj.metadata.totalCount;
                pags = obj.metadata.totalPages;
                pagRegs = obj.metadata.pageSize;
                $("#pagEstado").val(true).trigger("change");
            }
        });
        
        CerrarWaiting();
        
        // ✅ CLAVE: Ejecutar callback después de asegurar renderizado completo
        if (typeof callback === "function") {
            // Usar setTimeout para asegurar que el DOM esté estable
            setTimeout(callback, 50);
        }
    }, function (obj) {
        ControlaMensajeError(obj.message);
        CerrarWaiting();
    });
}

function buscarProductoServer(data) {
    PostGenHtml(data, buscarProdUrl, function (obj) {
        $("#divpanel01").html(obj);
        // Aplicar máscara a los 12 campos de estacionalidad
        getMaskForTwoDecimals("#divpanel01 .input_estacionalidad");
        //se procede a buscar la grilla de barrado
        buscarBarrado(data);
        //se procede a buscar la grilla de Sucursales
        buscarLimite(data);

        $("#btnDetalle").prop("disabled", false);
        $("#divFiltro").collapse("hide");
        $("#divDetalle").collapse("show");

        //activar botones de acción
        activarBotones(true);

        if (EntidadEstado !== "S" && accion !== "") {
            $("#BtnLiTab02").prop("disabled", true);
            $("#BtnLiTab02").addClass("text-danger");
            $("#BtnLiTab03").prop("disabled", true);
            $("#BtnLiTab03").addClass("text-danger");

        }

        CerrarWaiting();

    });
}

function selectRegProd(x, gridId) {
    //reinvoco para que me marque el registro 
    selectReg(x, gridId);
    //limpio el tab01 para que se seleccione el registro.
    //y desactivo el tab
    switch (tabAbm) {
        case 1:
            if (gridId === "tbGridBarr" || gridId === "tbGridLim")
                return;
            $("#divpanel01").empty();
            if ($("#divDetalle").is(":visible")) {
                $("#divDetalle").collapse("hide");
            }
            $("#btnDetalle").prop("disabled", true);
            activarGrilla(tabGrid01);
            activarBotones(false);
            break;
        case 2:
        case 3:
            break;
        default:
            return false;
    }

}

function ejecutaDblClickGrid1(x) {
    AbrirWaiting("Espere mientras se busca el producto seleccionado...");
    selectAbmRegDbl(x, tabGrid01);
}
function ejecutaDblClickGrid2(x) {
    AbrirWaiting("Espere mientras se busca el Barrado seleccionado...");
    selectAbmRegDbl(x, tabGrid02);

}
function ejecutaDblClickGridLIm(x) {
    AbrirWaiting("Espere mientras se busca el Límite de Stock seleccionado...");
    selectAbmRegDbl(x, tabGrid03);
}

function buscaElDatoDelBarral(id, abrirTab = false) {
    //se busca el dato del barral
    AbrirWaiting("Cargando Datos del Barral....");
    if (abrirTab) {
        $("#BtnLiTab02").trigger("click");
    }

    setTimeout(function () {
        var data = { barradoId: id };
        PostGen(data, buscarBarradoUrl, function (obj) {
            CerrarWaiting();
            if (obj.error === true) {
                AbrirMensaje("¡¡Algo no fué bien!!", obj.msg, function () {
                    $("#msjModal").modal("hide");
                    return true;
                }, false, ["Aceptar"], "error!", null);
            } else if (obj.warn === true) {
                AbrirMensaje("ATENCIÓN", obj.msg, function () {
                    if (obj.auth === true) {
                        window.location.href = login;
                    } else {
                        $("#msjModal").modal("hide");
                    }
                    return true;
                }, false, ["Aceptar"], "warn!", null);
            }
            else {
                //se presentan los datos en los controles

                $("#p_id").val(obj.datos.p_id);
                $("#p_id_barrado").val(obj.datos.p_id_barrado);
                $("#p_unidad_pres").val(obj.datos.p_unidad_pres);
                $("#p_unidad_x_bulto").val(obj.datos.p_unidad_x_bulto);
                $("#p_bulto_x_piso").val(obj.datos.p_bulto_x_piso);
                $("#p_piso_x_pallet").val(obj.datos.p_piso_x_pallet);
                $("#tba_id").val(obj.datos.tba_id);
                //activar botones de acción
                activarBotones(true);

                $("#BtnLiTab01").prop("disabled", true);
                $("#BtnLiTab01").addClass("text-danger");
                $("#BtnLiTab03").prop("disabled", true);
                $("#BtnLiTab03").addClass("text-danger");
            }

        });
    }, 200);


}

function buscarDatoslimiteStock(x, abrirTab = false) {
    if (abrirTab) {
        $("#BtnLiTab02").trigger("click");
    }

    setTimeout(function () {
        // Obtener el ID de administración (que está en la primera columna de la grilla)
        var admId = x.find("td:nth-child(1)").text();

        // Crear los datos con el ID de administración
        var data = { admId: admId };

        PostGen(data, BuscaLimiteDatoUrl, function (obj) {
            CerrarWaiting();
            if (obj.error === true) {
                AbrirMensaje("¡¡Algo no fué bien!!", obj.msg, function () {
                    $("#msjModal").modal("hide");
                    return true;
                }, false, ["Aceptar"], "error!", null);
            } else if (obj.warn === true) {
                AbrirMensaje("ATENCIÓN", obj.msg, function () {
                    if (obj.auth === true) {
                        window.location.href = login;
                    } else {
                        $("#msjModal").modal("hide");
                    }
                    return true;
                }, false, ["Aceptar"], "warn!", null);
            }
            else {
                // Asignar los datos a los controles correctos del límite de stock
                $("#adm_id").val(obj.datos.adm_id);
                $("#p_stk_min").val(obj.datos.p_stk_min);
                $("#p_stk_max").val(obj.datos.p_stk_max);
                $("#aplica_todas").prop("checked", false);
                $("#p_excluye").prop("checked", obj.datos.p_excluye === 'S');
                // Activar los botones de acción
                activarBotones(true);
            }

        });
    }, 200);
}

function selectAbmRegDbl(x, gridId) {
    $("#" + gridId + " tbody tr").each(function (index) {
        $(this).removeClass("selectedEdit-row");
    });
    $(x).addClass("selectedEdit-row");
    var id = x.find("td:nth-child(1)").text();

    switch (tabAbm) {
        case 1:
            switch (gridId) {
                case tabGrid02: //buscaElDatoDelBarral(id);                                        
                case tabGrid03: //buscarDatoslimiteStock(x);                    
                    return false;
                    break;
                default:
                    //se agrega por inyection el tab con los datos del producto
                    EntidadEstado = x.find("td:nth-child(9)").text();
                    var data = { p_id: id };
                    EntidadSelect = id;
                    $("#BtnLiTab02").prop("disabled", false);
                    $("#BtnLiTab03").prop("disabled", false);
                    desactivarGrilla(tabGrid01);
                    buscarProductoServer(data);
                    posicionarRegOnTop(x);
                    break;
            }
            break;
        case 2:
            buscaElDatoDelBarral(id);
            console.log("Intentando bloquear grid #divBarrado2 table#tbGridLim");
            desactivaGrillav2("#divBarrado2 table#" + gridId, false);
            
            break;
        case 3:
            buscarDatoslimiteStock(x);
            console.log("Intentando bloquear grid #divLimite2 table#tbGridLim");
            desactivaGrillav2("#divLimite2 table#"+ gridId, false);
            break;
        default:
            return false;
    }


    //agrego el id en el control de busqueda simple y acciono el buscar.
    //$("#busquedaModal").modal("toggle");
    //$("input#Busqueda").val(id);
    //$("#btnBusquedaBase").trigger("click");
}

function buscarBarrado(data) {
    PostGenHtml(data, buscarBarradosUrl, function (obj) {
        $("#divBarrado").html(obj);
    });
}

function presentarBarrado(callback) {
    AbrirWaiting("Buscando Barrados...");
    tabAbm = 2;
    //desactivarGrilla(Grids.GridBarrado);
    InicializaPantallaAbmProd("divBarrado2 table#"+Grids.GridBarrado);
    $("#divBarrado2").empty();
    PostGenHtml({}, presentarBarradoUrl, function (obj) {
        $("#divBarrado2").html(obj);

        var tb = $("#divBarrado2 table#" + Grids.GridBarrado + " tbody tr");
        if (tb.length === 0) {
            $("#tab2l1").hide();
            $("#tab2l2").hide();
        }
        else {
            $("#tab2l1").show();
            $("#tab2l2").show();
        }

        CerrarWaiting();
        // Ejecutar callback si existe (para seleccionar registro después de buscar)
        if (callback && typeof callback === 'function') {
            callback();
        }
    });
}

function presentarLimites(callback) {
    AbrirWaiting("Buscando Límites de Stock...");
    tabAbm = 3;
    //desactivarGrilla(tabGrid01);
    InicializaPantallaAbmProd("divLimite2 table#tbGridLim");

    // Verificar si hay un producto seleccionado
    if (EntidadSelect === "") {
        CerrarWaiting();
        AbrirMensaje("Atención", "Debe seleccionar un producto primero", function () {
            $("#msjModal").modal("hide");
            // Volver a la pestaña de productos
            $("#BtnLiTab01").trigger("click");
        }, false, ["Aceptar"], "warn!", null);
        return;
    }

    // Incluir el ID del producto en la petición
    var data = { p_id: EntidadSelect };

    //PostGenHtml(data, presentarLimitesUrl, function (obj) {
    //    $("#divLimite2").html(obj);

    // Usar el mismo ID del producto para cargar los límites
    PostGenHtml(data, buscarLimiteUrl, function (innerObj) {
        // Reemplazar el contenido completo (no buscar un divLimite2 dentro de divLimite2)
        $("#divLimite2").html(innerObj);

        var tb = $("#divLimite2 table#" + tabGrid03 + " tbody tr");
        if (tb.length === 0) {
            $("#tab3l1").hide();
        }
        else {
            $("#tab3l1").show();
        }

        CerrarWaiting();
        // Ejecutar callback si existe (para seleccionar registro después de buscar)
        if (callback && typeof callback === 'function') {
            callback();
        }
    });


    /* });*/
}




function buscarLimite(data) {
    PostGenHtml(data, buscarLimiteUrl, function (obj) {
        $("#divSucursal").html(obj);
    });
}

function getMaskForTwoDecimals(selector) {
    $(selector).inputmask({
        alias: 'numeric',
        groupSeparator: ',',
        radixPoint: '.',
        digits: 2,
        digitsOptional: false,
        allowMinus: false,
        min: 0,
        max: 100,
        prefix: '',
        suffix: '',
        rightAlign: true,
        unmaskAsNumber: true
    });
}