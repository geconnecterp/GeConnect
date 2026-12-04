// Modulo: Nota de Debito, Nota de Credito y Factura de Servicio
// Lote 1: busqueda y seleccion de cuenta con app=ND.

(function () {
    'use strict';

    const APP_BUSQUEDA = 'ND';
    const manual = window.cabeceraComprobanteManual;
    const fechaManual = document.getElementById('manualFecha');
    const LOG_PREFIX = manual ? '[MANUALES]' : '[ND/NC/FS]';
    const SELECTORES = {
        modal: '#modalIdentificarCliente',
        inputBusqueda: '#txtBuscarCliente',
        btnBuscar: '#btnBuscarCliente',
        btnCancelar: '#btnCancelarCliente',
        btnSalir: '#btnSalirFacturacion',
        btnSeguir: '#btnSeguirCliente',
        cardDatos: '#cardDatosCliente',
        alertSinCliente: '#alertSinCliente',
        txtNombre: '#txtNombre',
        txtClienteId: '#txtClienteId',
        txtDomicilio: '#txtDomicilio',
        txtCondicionAfip: '#txtCondicionAfip',
        txtTipoNumero: '#txtTipoNumero',
        txtEmite: '#txtEmite',
        txtEmail: '#txtEmail',
        txtMovil: '#txtMovil',
        resumenCuenta: '#ndcfsResumenCuenta',
        modalConceptos: '#modalNdcfsConceptos',
        modalCalculo: '#modalNdcfsCalculo',
        operacion: '#cmbNdcfsOperacion',
        tcoOri: '#txtNdcfsTcoOri',
        comboTcoOri: '#cmbNdcfsTcoOri',
        puntoVentaOri: '#txtNdcfsPuntoVentaOri',
        numeroCompteOri: '#txtNdcfsNumeroCompteOri',
        compteOri: '#txtNdcfsCompteOri',
        repetidoOri: '#txtNdcfsRepetidoOri',
        cantidad: '#txtNdcfsCantidad',
        neto: '#txtNdcfsNeto',
        alicuota: '#txtNdcfsAlicuota',
        iva: '#cmbNdcfsIva',
        perIb: '#txtNdcfsPerIb',
        perIva: '#txtNdcfsPerIva',
        concepto: '#txtNdcfsConcepto',
        mensajeConcepto: '#ndcfsMensajeConcepto',
        btnAgregarConcepto: '#btnNdcfsAgregarConcepto',
        btnCancelarConceptos: '#btnNdcfsCancelarConceptos',
        btnSeguirConceptos: '#btnNdcfsSeguirConceptos',
        tbodyConceptos: '#tbodyNdcfsConceptos',
        totalConceptos: '#lblNdcfsTotalConceptos',
        tbodySubtotales: '#tbodyNdcfsSubtotales',
        totalCalculo: '#tdNdcfsTotalCalculo',
        btnVolverCalculo: '#btnNdcfsVolverCalculo',
        btnFinalizar: '#btnNdcfsFinalizar'
    };

    let cuentaSeleccionada = null;
    let busquedaEnCurso = false;
    let conceptos = [];
    let calculoActual = null;
    let calculoEnCurso = false;
    let confirmacionEnCurso = false;
    let confirmacionPendiente = false;
    let operacionFinalizada = false;
    let estadoBloqueoPantalla = null;
    let ivaAlicuotasCargadas = false;
    let tiposComprobanteOrigenCargados = false;

    $(function () {
        logPaso('Inicializando modulo', {
            buscarClienteUrl: window.BuscarClienteUrl,
            registrarCuentaUrl: window.ndcfsRegistrarCuentaUrl,
            calcularUrl: window.ndcfsCalcularConceptosUrl,
            confirmarUrl: window.ndcfsConfirmarOperacionUrl,
            tiposComprobanteUrl: window.ndcfsObtenerTiposComprobanteUrl
        });
        reiniciarEstadoModulo();
        inicializarVista();
        registrarEventos();

        setTimeout(function () {
            logPaso('Abriendo modal inicial de busqueda de cuenta');
            $(SELECTORES.modal).modal('show');
        }, 250);
    });

    function reiniciarEstadoModulo() {
        cuentaSeleccionada = null;
        busquedaEnCurso = false;
        conceptos = [];
        calculoActual = null;
        actualizarEstadoOperacionPorConceptos();
        calculoEnCurso = false;
        confirmacionEnCurso = false;
    }

    function inicializarVista() {
        $(SELECTORES.cardDatos).hide();
        $(SELECTORES.alertSinCliente).show();
        $(SELECTORES.btnSeguir).prop('disabled', true);
        $('#seccionAutoConfirmar, #seccionAccionRapida').addClass('d-none');
        $('#txtListaPrecioActual').closest('.row').addClass('d-none');
    }

    function registrarEventos() {
        $(document).on('click', SELECTORES.btnBuscar, buscarCuenta);

        $(document).on('keydown', SELECTORES.inputBusqueda, function (event) {
            if (event.key !== 'Enter') {
                return;
            }

            event.preventDefault();
            buscarCuenta();
        });

        $(document).on('click', SELECTORES.btnCancelar, limpiarBusqueda);

        $(document).on('click', [SELECTORES.btnSalir, '#btnSalirManual'].join(', '), function () {
            cancelarOperacion(function () {
                window.location.href = window.ndcfsMenuCajaUrl || '/';
            });
        });

        $(document).on('click', SELECTORES.btnSeguir, function () {
            if (!cuentaSeleccionada) {
                mostrarMensaje('Atencion', 'Debe seleccionar una cuenta habilitada para continuar.', 'warn!');
                return;
            }

            registrarCuentaSeleccionada();
        });

        $(document).on('dblclick', '.cliente-row', function () {
            seleccionarCuentaDesdeFila($(this));
        });

        $(document).on('click', '.btn-seleccionar-cliente', function (event) {
            event.preventDefault();
            event.stopPropagation();
            seleccionarCuentaDesdeFila($(this).closest('.cliente-row'));
        });

        $(document).on('click', '#btnCerrarGrilla', function () {
            $('#cardGrillaClientes').remove();
        });

        $(document).on('change', SELECTORES.operacion, actualizarVisibilidadOrigenNc);
        $(document).on('change', SELECTORES.comboTcoOri, sincronizarTipoComprobanteOrigen);
        $(document).on('input', `${SELECTORES.puntoVentaOri}, ${SELECTORES.numeroCompteOri}`, function () {
            limitarSoloDigitos($(this), this.id === 'txtNdcfsPuntoVentaOri' ? 4 : 8);
            sincronizarComprobanteOrigen();
        });
        $(document).on('input', SELECTORES.neto, function () {
            limitarInputDecimal($(this));
            recalcularAlicuota();
        });
        $(document).on('change', SELECTORES.iva, recalcularAlicuota);
        $(document).on('focus', SELECTORES.neto, function () {
            normalizarInputParaEdicion($(this));
            this.select();
        });
        $(document).on('keydown', SELECTORES.neto, permitirSoloDecimal);
        $(document).on('paste', SELECTORES.neto, function () {
            const $input = $(this);
            setTimeout(function () {
                limitarInputDecimal($input);
                recalcularAlicuota();
            }, 0);
        });
        $(document).on('blur', SELECTORES.neto, function () {
            formatearInputNumerico($(this), 2);
            recalcularAlicuota();
        });
        $(document).on('blur', SELECTORES.cantidad, function () {
            formatearInputNumerico($(this), 0);
        });
        $(document).on('focus', SELECTORES.cantidad, function () {
            normalizarInputParaEdicion($(this));
            this.select();
        });
        $(document).on('focus', SELECTORES.concepto, function () {
            this.select();
        });
        // Enter recorre los campos de carga y termina en el boton Agregar.
        const recorridoConcepto = [
            SELECTORES.neto, SELECTORES.iva, SELECTORES.cantidad,
            SELECTORES.concepto, SELECTORES.btnAgregarConcepto
        ];
        $(SELECTORES.modalConceptos).on('keydown.ndcfsNavegacion',
            recorridoConcepto.slice(0, -1).join(', '), function (event) {
                if (event.key !== 'Enter' || event.ctrlKey || event.altKey ||
                    event.metaKey || event.shiftKey || event.originalEvent?.isComposing) {
                    return;
                }

                event.preventDefault();
                event.stopPropagation();
                if (event.originalEvent?.repeat) {
                    return;
                }

                const indice = recorridoConcepto.indexOf(`#${this.id}`);
                $(recorridoConcepto[indice + 1]).trigger('focus');
            });
        $(document).on('click', SELECTORES.btnAgregarConcepto, agregarConcepto);
        $(document).on('click', '.btn-ndcfs-eliminar-concepto', function () {
            eliminarConcepto($(this).data('index'));
        });
        $(document).on('click', SELECTORES.btnCancelarConceptos, function () {
            cancelarOperacion(function () {
                window.location.href = window.ndcfsMenuCajaUrl || '/';
            });
        });
        $(fechaManual).on('input change', actualizarSeguirConceptos);
        $(document).on('click', SELECTORES.btnSeguirConceptos, calcularConceptos);
        $(document).on('click', SELECTORES.btnVolverCalculo, function () {
            $(SELECTORES.modalCalculo).modal('hide');
            $(SELECTORES.modalConceptos).modal('show');
        });
        $(document).on('click', SELECTORES.btnFinalizar, confirmarOperacion);
    }

    function actualizarEstadoOperacionPorConceptos() {
        const tieneConceptos = conceptos.length > 0;
        $(SELECTORES.operacion).prop('disabled', tieneConceptos);
    }

    function buscarCuenta() {
        if (busquedaEnCurso) {
            return;
        }

        const criterio = String($(SELECTORES.inputBusqueda).val() || '').trim();
        logPaso('Inicio busqueda de cuenta', { criterio: criterio, app: APP_BUSQUEDA });

        if (!criterio) {
            logWarn('Busqueda cancelada: criterio vacio');
            mostrarMensaje('Atencion', 'Ingrese CUIT, DNI, ID o nombre para buscar la cuenta.', 'warn!');
            return;
        }

        const url = String(window.BuscarClienteUrl || '').trim();

        if (!url) {
            logError('Busqueda cancelada: URL no encontrada');
            mostrarMensaje('Error', 'No se encontro la URL de busqueda de cuentas.', 'error!');
            return;
        }

        let grillaPendiente = false;
        bloquearBusqueda(true);
        limpiarSeleccionVisual(false);
        mostrarLoaderNdcfs('Buscando cuenta...');

        $.ajax({
            url: url,
            type: 'POST',
            dataType: 'json',
            data: {
                criterio: criterio,
                app: APP_BUSQUEDA
            },
            timeout: 30000
        })
            .done(function (response) {
                logPaso('Respuesta busqueda de cuenta', response);
                if (!response || response.ok !== true) {
                    limpiarSeleccionVisual(true);
                    mostrarMensaje(
                        'Atencion',
                        response?.mensaje || 'No se encontraron cuentas habilitadas para operar.',
                        'warn!'
                    );
                    return;
                }

                if ((response.cantidadResultados || 0) === 1 && response.cliente) {
                    logPaso('Busqueda resolvio una cuenta unica', response.cliente);
                    procesarCuentaSeleccionada(response.cliente);
                    return;
                }

                logPaso('Busqueda requiere seleccion en grilla', { cantidadResultados: response.cantidadResultados });
                grillaPendiente = true;
                cargarGrillaCuentas();
            })
            .fail(function (xhr) {
                logError('Error AJAX buscando cuenta', {
                    status: xhr?.status,
                    response: xhr?.responseJSON || xhr?.responseText
                });
                limpiarSeleccionVisual(true);
                mostrarMensaje(
                    'Error de Comunicacion',
                    xhr?.responseJSON?.mensaje || 'Ocurrio un error al buscar la cuenta.',
                    'error!'
                );
            })
            .always(function () {
                bloquearBusqueda(false);
                if (!grillaPendiente) {
                    ocultarLoaderNdcfs();
                }
                logPaso('Fin busqueda de cuenta');
            });
    }

    function cargarGrillaCuentas() {
        const url = String(window.TraerGrillaClientesUrl || '').trim();

        if (!url) {
            logError('Carga de grilla cancelada: URL no encontrada');
            mostrarMensaje('Error', 'No se encontro la URL para mostrar las cuentas encontradas.', 'error!');
            return;
        }

        logPaso('Solicitando grilla de cuentas', { url: url });
        mostrarLoaderNdcfs('Cargando cuentas encontradas...');

        $.ajax({
            url: url,
            type: 'POST',
            dataType: 'html',
            timeout: 30000
        })
            .done(function (html) {
                logPaso('Grilla de cuentas recibida', { bytes: html ? html.length : 0 });
                $('#cardGrillaClientes').remove();
                $(SELECTORES.cardDatos).after(
                    `<div id="cardGrillaClientes" class="mt-3">${html}</div>`
                );
                $(SELECTORES.alertSinCliente).hide();
            })
            .fail(function () {
                logError('No se pudo cargar la grilla de cuentas');
                limpiarSeleccionVisual(true);
                mostrarMensaje('Error', 'No se pudo cargar la grilla de cuentas encontradas.', 'error!');
            })
            .always(function () {
                ocultarLoaderNdcfs();
            });
    }

    function obtenerRechazoCuenta(cuenta) {
        const origen = String(cuenta?.origen || '').trim().toUpperCase();
        if (origen === 'N') return 'El cliente seleccionado no está habilitado.';
        if (origen === 'Q') return 'El proveedor seleccionado no está habilitado.';
        if (manual && origen === 'F') return 'Seleccione una cuenta registrada para cargar el comprobante manual.';
        if (origen === 'F') return 'Para emitir NC o Factura de Servicio debe seleccionar un cliente registrado con cta_id válido. Consumidor final no está habilitado en este módulo.';
        if (origen !== 'C' && origen !== 'P') return 'El origen de la cuenta no está habilitado para este módulo.';
        if (!String(cuenta?.cta_id ?? cuenta?.id ?? '').trim()) return 'La cuenta seleccionada no posee un cta_id válido.';
        return '';
    }

    function seleccionarCuentaDesdeFila($fila) {
        if (busquedaEnCurso) return;
        if (!$fila || $fila.length === 0) {
            mostrarMensaje('Atención', 'No se pudo identificar la cuenta seleccionada.', 'warn!');
            return;
        }
        const cuenta = {
            id: String($fila.data('cta-id') || '').trim(),
            origen: String($fila.data('cta-origen') || '').trim().toUpperCase()
        };
        const rechazo = obtenerRechazoCuenta(cuenta);
        if (rechazo) {
            mostrarMensaje('Cuenta no habilitada', rechazo, 'warn!');
            return;
        }
        const url = String(window.ndcfsBuscarCuentaPorIdUrl || '').trim();
        if (!url) {
            mostrarMensaje('Error', 'No se encontró la URL para cargar la cuenta seleccionada.', 'error!');
            return;
        }

        // Cargar la fila exacta evita repetir una búsqueda general y reconstruir la grilla.
        bloquearBusqueda(true);
        limpiarSeleccionVisual(false);
        mostrarLoaderNdcfs('Cargando cuenta seleccionada...');
        $.ajax({
            url: url, type: 'POST', dataType: 'json', timeout: 30000,
            data: { clienteId: cuenta.id, origen: cuenta.origen,
                documento: String($fila.data('cta-documento') || '').trim() }
        }).done(function (response) {
            if (!response || response.ok !== true || !response.cliente) {
                mostrarMensaje('Atención', response?.mensaje || 'No se pudo cargar la cuenta seleccionada.', 'warn!');
                return;
            }
            const recibida = response.cliente;
            if (String(recibida.cta_id ?? recibida.id ?? '').trim().toUpperCase() !== cuenta.id.toUpperCase() ||
                String(recibida.origen || '').trim().toUpperCase() !== cuenta.origen) {
                mostrarMensaje('Atención', 'La respuesta no corresponde a la cuenta seleccionada. Vuelva a seleccionarla.', 'warn!');
                return;
            }
            procesarCuentaSeleccionada(recibida);
        }).fail(function (xhr) {
            logError('No se pudo cargar la cuenta seleccionada', { status: xhr?.status });
            mostrarMensaje('Error de comunicación', 'No se pudo cargar la cuenta. Puede volver a seleccionarla.', 'error!');
        }).always(function () {
            bloquearBusqueda(false);
            ocultarLoaderNdcfs();
        });
    }

    function procesarCuentaSeleccionada(cuenta) {
        const rechazo = obtenerRechazoCuenta(cuenta);
        if (rechazo) {
            limpiarSeleccionVisual(true);
            mostrarMensaje('Cuenta no habilitada', rechazo, 'warn!');
            return;
        }
        cuentaSeleccionada = cuenta;
        $('#cardGrillaClientes').remove();
        hidratarDatosCuenta(cuenta);
        $(SELECTORES.cardDatos).show();
        $(SELECTORES.alertSinCliente).hide();
        $(SELECTORES.btnSeguir).prop('disabled', false);
    }

    function hidratarDatosCuenta(cuenta) {
        const origen = String(cuenta?.origen || '').trim().toUpperCase();
        const idVisible = origen === 'F'
            ? 'N/A'
            : cuenta?.id || '';

        $(SELECTORES.txtNombre).val(cuenta?.denominacion || cuenta?.nombre || '');
        $(SELECTORES.txtClienteId).val(idVisible);
        $(SELECTORES.txtDomicilio).val(cuenta?.domicilio || '');
        $(SELECTORES.txtCondicionAfip).val(cuenta?.condicionAfip || '');
        $(SELECTORES.txtTipoNumero).val(cuenta?.tipoNumero || cuenta?.documento || '');
        $(SELECTORES.txtEmite).val(cuenta?.emite || '');
        $(SELECTORES.txtEmail).val(cuenta?.email || '');
        $(SELECTORES.txtMovil).val(cuenta?.movil || '');
    }

    function limpiarBusqueda() {
        logPaso('Limpiando busqueda de cuenta');
        cuentaSeleccionada = null;
        $(SELECTORES.inputBusqueda).val('').focus();
        $('#cardGrillaClientes').remove();
        limpiarSeleccionVisual();

        const url = String(window.LimpiarSesionClientesUrl || '').trim();
        if (url) {
            logPaso('Limpiando sesion de clientes');
            $.post(url);
        }
    }

    function registrarCuentaSeleccionada() {
        if (busquedaEnCurso) return;
        const rechazo = obtenerRechazoCuenta(cuentaSeleccionada);
        if (rechazo) {
            mostrarMensaje('Cuenta no habilitada', rechazo, 'warn!');
            return;
        }
        const url = String(window.ndcfsRegistrarCuentaUrl || '').trim();

        if (!url) {
            logError('Registro de cuenta cancelado: URL no encontrada');
            mostrarMensaje('Error', 'No se encontro la URL para registrar la cuenta seleccionada.', 'error!');
            return;
        }

        logPaso('Registrando cuenta seleccionada');
        mostrarLoaderNdcfs('Preparando operacion...');
        $(SELECTORES.btnSeguir).prop('disabled', true);

        $.ajax({
            url: url,
            type: 'POST',
            dataType: 'json',
            timeout: 30000,
            headers: manual?.headers,
            data: manual ? { cuentaId: cuentaSeleccionada.cta_id || cuentaSeleccionada.id } : undefined
        })
            .done(function (response) {
                logPaso('Respuesta registro de cuenta', response);
                if (!response || response.ok !== true) {
                    mostrarMensaje(
                        'Atencion',
                        response?.mensaje || 'No se pudo registrar la cuenta seleccionada.',
                        'warn!'
                    );
                    $(SELECTORES.btnSeguir).prop('disabled', false);
                    return;
                }

                cuentaSeleccionada = {
                    ...(cuentaSeleccionada || {}),
                    ...(response.cuenta || {}),
                    operacionesPermitidas: response.operacionesPermitidas || []
                };

                mostrarResumenCuenta(response);
                $(SELECTORES.modal).modal('hide');
                abrirModalConceptos(response);
            })
            .fail(function (xhr) {
                logError('Error AJAX registrando cuenta', {
                    status: xhr?.status,
                    response: xhr?.responseJSON || xhr?.responseText
                });
                mostrarMensaje(
                    'Error de Comunicacion',
                    xhr?.responseJSON?.mensaje || 'Ocurrio un error al registrar la cuenta seleccionada.',
                    'error!'
                );
                $(SELECTORES.btnSeguir).prop('disabled', false);
            })
            .always(function () {
                ocultarLoaderNdcfs();
            });
    }

    function abrirModalConceptos(response) {
        logPaso('Abriendo modal de conceptos', {
            cuenta: response?.cuenta || cuentaSeleccionada,
            operacionesPermitidas: response?.operacionesPermitidas || cuentaSeleccionada?.operacionesPermitidas || []
        });
        conceptos = [];
        calculoActual = null;
        cargarOperaciones(response?.operacionesPermitidas || cuentaSeleccionada?.operacionesPermitidas || []);
        cargarIvaAlicuotas();
        if (manual) manual.cargarPuntos();
        else cargarTiposComprobanteOrigen();
        hidratarDatosCuentaModulo(cuentaSeleccionada || response?.cuenta || {}, 'Conceptos');
        limpiarInputsConcepto();
        renderConceptos();
        actualizarVisibilidadOrigenNc();
        $(SELECTORES.modalConceptos).modal('show');
        setTimeout(function () {
            $(manual ? '#manualPv' : SELECTORES.neto).trigger('focus');
        }, 350);
    }

    function cargarOperaciones(operaciones) {
        logPaso('Cargando operaciones permitidas', operaciones);
        const $select = $(SELECTORES.operacion);
        $select.empty();

        normalizarOperacionesObjetos(operaciones).forEach(function (operacion) {
            $select.append(
                `<option value="${escaparHtml(operacion.codigo)}">${escaparHtml(operacion.descripcion)}</option>`
            );
        });

        if (!$select.val()) {
            $select.append('<option value="">Sin operaciones disponibles</option>');
        }
    }

    function cargarTiposComprobanteOrigen() {
        if (tiposComprobanteOrigenCargados) {
            return;
        }

        const url = String(window.ndcfsObtenerTiposComprobanteUrl || '').trim();
        const $select = $(SELECTORES.comboTcoOri);

        if (!url || $select.length === 0) {
            logWarn('No se encontro URL o combo para tipos de comprobante origen');
            $select.html('<option value="">Sin tipos disponibles</option>');
            return;
        }

        logPaso('Solicitando tipos de comprobante origen', { url: url });
        $select.prop('disabled', true).html('<option value="">Cargando...</option>');

        $.ajax({
            url: url,
            type: 'GET',
            dataType: 'json',
            timeout: 30000
        })
            .done(function (response) {
                logPaso('Respuesta tipos de comprobante origen', response);
                const datos = Array.isArray(response?.datos) ? response.datos : [];
                if (!response || response.ok !== true || datos.length === 0) {
                    const mensaje = response?.mensaje || 'No se encontraron tipos de comprobante origen.';
                    logWarn('Tipos de comprobante origen no disponibles', response);
                    $select.html(`<option value="">${escaparHtml(mensaje)}</option>`);
                    return;
                }

                hidratarComboTiposComprobanteOrigen(datos);
                tiposComprobanteOrigenCargados = true;
            })
            .fail(function (xhr) {
                logError('Error AJAX obteniendo tipos de comprobante origen', {
                    status: xhr?.status,
                    response: xhr?.responseJSON || xhr?.responseText
                });
                $select.html('<option value="">No disponible</option>');
            })
            .always(function () {
                $select.prop('disabled', false);
                sincronizarTipoComprobanteOrigen();
            });
    }

    function hidratarComboTiposComprobanteOrigen(tipos) {
        const $select = $(SELECTORES.comboTcoOri);
        $select.empty().append('<option value="">Seleccione...</option>');

        tipos.forEach(function (tipo) {
            const id = String(tipo.tco_id || '').trim();
            if (!id) {
                return;
            }

            const descripcion = String(tipo.tco_desc || '').trim();
            const letra = String(tipo.tco_letra || '').trim();
            const texto = `${id}${letra ? ` ${letra}` : ''}${descripcion ? ` - ${descripcion}` : ''}`;
            $select.append(
                `<option value="${escaparHtml(id)}" data-letra="${escaparHtml(letra)}">${escaparHtml(texto)}</option>`
            );
        });
    }

    function sincronizarTipoComprobanteOrigen() {
        $(SELECTORES.tcoOri).val(obtenerTipoComprobanteOrigen());
    }

    function sincronizarComprobanteOrigen() {
        $(SELECTORES.compteOri).val(obtenerComprobanteOrigenFormateado());
    }

    function obtenerTipoComprobanteOrigen() {
        return String($(SELECTORES.comboTcoOri).val() || $(SELECTORES.tcoOri).val() || '').trim();
    }

    function obtenerComprobanteOrigenFormateado() {
        const puntoVenta = String($(SELECTORES.puntoVentaOri).val() || '').trim();
        const numero = String($(SELECTORES.numeroCompteOri).val() || '').trim();

        if (!puntoVenta || !numero) {
            return '';
        }

        return `${puntoVenta.padStart(4, '0')}-${numero.padStart(8, '0')}`;
    }

    function validarComprobanteOrigenNc() {
        const tco = obtenerTipoComprobanteOrigen();
        const puntoVenta = String($(SELECTORES.puntoVentaOri).val() || '').trim();
        const numero = String($(SELECTORES.numeroCompteOri).val() || '').trim();

        if (!tco) {
            logWarn('Calculo cancelado: NC sin tipo de comprobante origen');
            mostrarMensajeConcepto('Para Nota de Credito debe seleccionar el tipo de comprobante origen.');
            $(SELECTORES.comboTcoOri).trigger('focus');
            return false;
        }

        if (!/^\d{1,4}$/.test(puntoVenta)) {
            logWarn('Calculo cancelado: PV origen invalido', { puntoVenta: puntoVenta });
            mostrarMensajeConcepto('El punto de venta origen debe contener entre 1 y 4 digitos numericos.');
            $(SELECTORES.puntoVentaOri).trigger('focus');
            return false;
        }

        if (!/^\d{1,8}$/.test(numero)) {
            logWarn('Calculo cancelado: numero origen invalido', { numero: numero });
            mostrarMensajeConcepto('El numero de comprobante origen debe contener entre 1 y 8 digitos numericos.');
            $(SELECTORES.numeroCompteOri).trigger('focus');
            return false;
        }

        sincronizarTipoComprobanteOrigen();
        sincronizarComprobanteOrigen();
        return true;
    }

    function limpiarComprobanteOrigenNc() {
        $(SELECTORES.comboTcoOri).val('');
        $(SELECTORES.tcoOri).val('');
        $(SELECTORES.puntoVentaOri).val('');
        $(SELECTORES.numeroCompteOri).val('');
        $(SELECTORES.compteOri).val('');
        $(SELECTORES.repetidoOri).val('0');
    }

    function limitarSoloDigitos($input, maxLength) {
        const valor = String($input.val() || '');
        const limpio = valor.replace(/\D/g, '').slice(0, maxLength);
        if (valor !== limpio) {
            $input.val(limpio);
        }
    }
    function permitirSoloDecimal(event) {
        const teclasPermitidas = ['Backspace', 'Delete', 'Tab', 'Enter', 'Escape', 'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End'];
        if (event.ctrlKey || event.metaKey || teclasPermitidas.includes(event.key)) {
            return;
        }
        if (/^[0-9.,]$/.test(event.key)) {
            return;
        }
        event.preventDefault();
    }

    function limitarInputDecimal($input) {
        const valor = String($input.val() || '');
        const limpio = valor.replace(/[^0-9.,]/g, '');
        if (valor !== limpio) {
            $input.val(limpio);
        }
    }

    function cargarIvaAlicuotas() {
        if (ivaAlicuotasCargadas) {
            logPaso('Alicuotas IVA ya cargadas');
            recalcularAlicuota();
            return;
        }

        const url = String(window.ndcfsObtenerIvaAlicuotasUrl || '').trim();
        const $select = $(SELECTORES.iva);

        if (!url) {
            logError('No se encontro URL para obtener alicuotas IVA');
            cargarIvaAlicuotasFallback();
            return;
        }

        logPaso('Solicitando alicuotas IVA', { url: url });
        $select.prop('disabled', true).html('<option value="">Cargando...</option>');

        $.ajax({
            url: url,
            type: 'GET',
            dataType: 'json',
            timeout: 30000
        })
            .done(function (response) {
                logPaso('Respuesta alicuotas IVA', response);
                if (!response || response.ok !== true || !Array.isArray(response.lista) || response.lista.length === 0) {
                    logWarn('Alicuotas IVA no disponibles desde servicio', response);
                    cargarIvaAlicuotasFallback();
                    return;
                }

                hidratarComboIva(response.lista);
                ivaAlicuotasCargadas = true;
            })
            .fail(function (xhr) {
                logError('Error AJAX obteniendo alicuotas IVA', {
                    status: xhr?.status,
                    response: xhr?.responseJSON || xhr?.responseText
                });
                cargarIvaAlicuotasFallback();
            })
            .always(function () {
                $select.prop('disabled', false);
                recalcularAlicuota();
            });
    }

    function hidratarComboIva(lista) {
        const $select = $(SELECTORES.iva);
        $select.empty();

        lista
            .map(function (item) {
                return {
                    valor: parsearNumero(item.ivaAlicuota ?? item.IVA_Alicuota, NaN),
                    grl: item.ivaGrl ?? item.IVA_Grl ?? '',
                    extra: item.ivaExtra ?? item.IVA_Extra ?? '',
                    afip: item.ivaAfip ?? item.IVA_Afip ?? ''
                };
            })
            .filter(function (item) {
                return Number.isFinite(item.valor) && item.valor >= 0;
            })
            .sort(function (a, b) {
                return a.valor - b.valor;
            })
            .forEach(function (item) {
                const textoBase = formatearPorcentaje(item.valor);
                
                $select.append(
                    `<option class="text-end" value="${item.valor}" data-iva-grl="${escaparHtml(item.grl)}" data-iva-extra="${escaparHtml(item.extra)}" data-iva-afip="${escaparHtml(item.afip)}">${escaparHtml(textoBase)}</option>`
                );
            });

        if ($select.find('option[value="21"]').length > 0) {
            $select.val('21');
        }

        if (!$select.val()) {
            $select.prop('selectedIndex', 0);
        }
    }

    function cargarIvaAlicuotasFallback() {
        if (manual) {
            $(SELECTORES.iva).empty().append(new Option('Sin alícuotas disponibles', ''));
            mostrarMensajeConcepto('No se pudo cargar el catálogo de IVA. Reintente al agregar el concepto.');
            return;
        }
        logWarn('Usando fallback local de alicuotas IVA');
        const $select = $(SELECTORES.iva);
        $select.html(`
            <option class="text-end" value="0">0.00</option>
            <option class="text-end" value="10.5">10.50</option>
            <option class="text-end" value="21" selected>21.00</option>
            <option class="text-end" value="27">27.00</option>
        `);
        ivaAlicuotasCargadas = true;
    }

    function agregarConcepto() {
        if (manual && !ivaAlicuotasCargadas) {
            cargarIvaAlicuotas();
            return;
        }
        const concepto = {
            concepto: String($(SELECTORES.concepto).val() || '').trim().toUpperCase(),
            cantidad: parsearNumero($(SELECTORES.cantidad).val(), 1),
            netoGravado: parsearNumero($(SELECTORES.neto).val(), 0),
            alicuotaIva: parsearNumero($(SELECTORES.iva).val(), 0),
            alicuotaMonto: parsearNumero($(SELECTORES.alicuota).val(), 0),
            percepcionIb: parsearNumero($(SELECTORES.perIb).val(), 0),
            percepcionIva: parsearNumero($(SELECTORES.perIva).val(), 0)
        };
        logPaso('Intentando agregar concepto', concepto);

        const validacion = validarConcepto(concepto);
        if (!validacion.ok) {
            logWarn('Concepto invalido', validacion);
            mostrarMensajeConcepto(validacion.mensaje);
            return;
        }

        conceptos.push(concepto);
        logPaso('Concepto agregado', { cantidadConceptos: conceptos.length, total: calcularTotalConceptos() });
        limpiarInputsConcepto();
        renderConceptos();
        $(SELECTORES.neto).trigger('focus');
    }

    function validarConcepto(concepto) {
        if (!concepto.concepto) {
            return { ok: false, mensaje: 'Ingrese la descripcion del concepto.' };
        }

        if (!Number.isFinite(concepto.netoGravado) || concepto.netoGravado <= 0) {
            return { ok: false, mensaje: 'Ingrese un neto mayor a cero.' };
        }

        if (!Number.isFinite(concepto.cantidad) || concepto.cantidad <= 0) {
            return { ok: false, mensaje: 'Ingrese una cantidad mayor a cero.' };
        }

        if (!Number.isFinite(concepto.alicuotaIva) || concepto.alicuotaIva < 0) {
            return { ok: false, mensaje: 'Seleccione una alicuota de IVA valida.' };
        }

        if (concepto.percepcionIb < 0 || concepto.percepcionIva < 0) {
            return { ok: false, mensaje: 'Las percepciones no pueden ser negativas.' };
        }

        return { ok: true, mensaje: 'OK' };
    }

    function eliminarConcepto(index) {
        const indice = Number(index);
        if (!Number.isInteger(indice) || indice < 0 || indice >= conceptos.length) {
            return;
        }

        conceptos.splice(indice, 1);
        logPaso('Concepto eliminado', { index: indice, cantidadConceptos: conceptos.length });
        renderConceptos();
    }

    function actualizarSeguirConceptos() {
        const fechaInvalida = fechaManual && !fechaManual.validity.valid;
        $(SELECTORES.btnSeguirConceptos).prop('disabled', calculoEnCurso || conceptos.length === 0 || !!fechaInvalida);
    }

    function renderConceptos() {
        actualizarSeguirConceptos();
        const $tbody = $(SELECTORES.tbodyConceptos);
        $tbody.empty();

        if (conceptos.length === 0) {
            $tbody.html(`
                <tr id="rowNdcfsSinConceptos">
                    <td colspan="7" class="text-center text-muted py-4">
                        <i class="bx bx-info-circle"></i>
                        Sin conceptos cargados
                    </td>
                </tr>
            `);
            $(SELECTORES.totalConceptos).text(formatearMoneda(0));
            actualizarEstadoOperacionPorConceptos();
            return;
        }

        let total = 0;
        conceptos.forEach(function (item, index) {
            const precioUnitario = calcularPrecioUnitario(item);
            const totalItem = redondearImporte(precioUnitario * item.cantidad);
            total += totalItem;

            $tbody.append(`
                <tr>
                    <td class="ndcfs-descripcion"><span title="${escaparHtml(item.concepto.toUpperCase())}">${escaparHtml(item.concepto.toUpperCase())}</span></td>
                    <td class="text-end">${formatearMoneda(item.netoGravado)}</td>
                    <td class="text-end">${formatearPorcentaje(item.alicuotaIva)}</td>
                    <td class="text-end">${formatearMoneda(precioUnitario)}</td>
                    <td class="text-end">${formatearNumero(item.cantidad, 0)}</td>
                    <td class="text-end fw-bold">${formatearMoneda(totalItem)}</td>
                    <td class="text-center">
                        <button type="button"
                                class="btn btn-sm btn-danger btn-ndcfs-eliminar-concepto"
                                data-index="${index}"
                                title="Eliminar concepto">
                            <i class="bx bx-trash"></i>
                        </button>
                    </td>
                </tr>
            `);
        });

        $(SELECTORES.totalConceptos).text(formatearMoneda(total));
        actualizarEstadoOperacionPorConceptos();
    }

    function calcularConceptos() {
        if (calculoEnCurso) {
            logWarn('Calculo ignorado: ya existe uno en curso');
            return;
        }

        if (conceptos.length === 0) {
            logWarn('Calculo cancelado: no hay conceptos');
            mostrarMensajeConcepto('Debe cargar al menos un concepto.');
            return;
        }

        const coTipo = String($(SELECTORES.operacion).val() || '').trim().toUpperCase();
        if (!coTipo) {
            logWarn('Calculo cancelado: operacion no seleccionada');
            mostrarMensajeConcepto('Seleccione el tipo de comprobante a emitir.');
            return;
        }

        if (coTipo === 'NC' && !validarComprobanteOrigenNc()) {
            return;
        }

        const url = String(window.ndcfsCalcularConceptosUrl || '').trim();
        if (!url) {
            logError('Calculo cancelado: URL no encontrada');
            mostrarMensaje('Error', 'No se encontro la URL de calculo.', 'error!');
            return;
        }

        const identificacion = manual?.leer(cuentaSeleccionada.cta_id || cuentaSeleccionada.id);
        if (manual && !identificacion) return;
        const request = {
            manual: identificacion,
            coTipo: coTipo,
            tcoIdOri: obtenerTipoComprobanteOrigen(),
            cmCompteOri: obtenerComprobanteOrigenFormateado(),
            cmRepetidoOri: String($(SELECTORES.repetidoOri).val() || '').trim(),
            conceptos: conceptos.map(function (item) {
                return {
                    concepto: item.concepto,
                    cantidad: item.cantidad,
                    netoGravado: item.netoGravado,
                    alicuotaIva: item.alicuotaIva,
                    percepcionIb: item.percepcionIb,
                    percepcionIva: item.percepcionIva
                };
            })
        };

        logPaso('Request calculo de conceptos', request);
        calculoEnCurso = true;
        calculoActual = null;
        mostrarLoaderNdcfs('Calculando operacion...');
        actualizarSeguirConceptos();
        $(SELECTORES.btnSeguirConceptos).html('<i class="bx bx-loader-alt bx-spin"></i> CALCULANDO');

        $.ajax({
            url: url,
            type: 'POST',
            contentType: 'application/json',
            dataType: 'json',
            headers: manual?.headers,
            data: JSON.stringify(request),
            timeout: 45000
        })
            .done(function (response) {
                logPaso('Response calculo de conceptos', response);
                if (!response || response.ok !== true) {
                    mostrarMensajeConcepto(response?.mensaje || 'No se pudo calcular la operacion.');
                    mostrarMensaje('Error de calculo', response?.mensaje || 'No se pudo calcular la operacion.', 'error!');
                    return;
                }

                calculoActual = response;
                abrirModalCalculo(response);
            })
            .fail(function (xhr) {
                logError('Error AJAX calculando conceptos', {
                    status: xhr?.status,
                    response: xhr?.responseJSON || xhr?.responseText
                });
                mostrarMensaje('Error de Comunicacion', xhr?.responseJSON?.mensaje || 'Ocurrio un error al calcular.', 'error!');
            })
            .always(function () {
                calculoEnCurso = false;
                ocultarLoaderNdcfs();
                actualizarSeguirConceptos();
                $(SELECTORES.btnSeguirConceptos).html('<i class="bx bx-right-arrow-circle"></i> SEGUIR');
            });
    }

    function abrirModalCalculo(response) {
        logPaso('Abriendo modal de calculo', response);
        hidratarDatosCuentaModulo(cuentaSeleccionada || response?.cuenta || {}, 'Calculo');
        renderSubtotales(response);

        const operacion = response?.operacion || {};
        $('#lblNdcfsOperacionCalculo').text(`${operacion.codigo || ''} - ${operacion.descripcion || ''}`.trim());
        $('#lblNdcfsCuentaCalculo').text(cuentaSeleccionada?.cta_denominacion || cuentaSeleccionada?.denominacion || cuentaSeleccionada?.nombre || '-');
        $('#lblNdcfsOrigenComprobanteCalculo').text(manual ? manual.resumen(response.manual) : obtenerTextoComprobanteOrigen());
        $('#lblNdcfsCantidadConceptosCalculo').text(String(conceptos.length));

        $(SELECTORES.modalConceptos).modal('hide');
        $(SELECTORES.modalCalculo).modal('show');
    }

    function renderSubtotales(response) {
        const $tbody = $(SELECTORES.tbodySubtotales);
        const subtotales = obtenerSubtotalesCalculo(response);
        $tbody.empty();

        if (subtotales.length === 0) {
            $tbody.html(`
                <tr>
                    <td colspan="2" class="text-center text-muted py-4">
                        <i class="bx bx-info-circle"></i>
                        Sin subtotales calculados
                    </td>
                </tr>
            `);
        } else {
            ordenarConceptosCalculo(subtotales).forEach(function (item) {
                const importe = parsearNumero(item.importe, 0);
                $tbody.append(`
                    <tr>
                        <td class="ndcfs-descripcion"><span title="${escaparHtml(item.concepto || item.tipo || '-')}">${escaparHtml(item.concepto || item.tipo || '-')}</span></td>
                        <td class="text-end ${esTotal(item) ? 'fw-bold text-success' : ''}">
                            ${formatearMoneda(importe)}
                        </td>
                    </tr>
                `);
            });
        }

        const total = manual ? response.calculo.total : calcularTotalSubtotales(subtotales);
        $(SELECTORES.totalCalculo).text(formatearMoneda(total));
    }

    function obtenerSubtotalesCalculo(response) {
        if (Array.isArray(response?.subtotales) && response.subtotales.length > 0) {
            return response.subtotales;
        }

        const jsonSubtotal =
            response?.calculo?.json_subtotal ||
            response?.calculo?.jsonSubtotal ||
            response?.json_subtotal ||
            response?.jsonSubtotal ||
            '';

        return normalizarSubtotalesCalculo(parsearJsonSeguro(jsonSubtotal));
    }

    function normalizarSubtotalesCalculo(origen) {
        const filas = Array.isArray(origen)
            ? origen
            : Array.isArray(origen?.subtotales)
                ? origen.subtotales
                : Array.isArray(origen?.Subtotales)
                    ? origen.Subtotales
                    : Array.isArray(origen?.data)
                        ? origen.data
                        : Array.isArray(origen?.Data)
                            ? origen.Data
                            : [];

        return filas.map(function (item) {
            const fila = item || {};
            return {
                orden: fila.orden ?? fila.Orden ?? null,
                concepto: fila.concepto || fila.Concepto || fila.descripcion || fila.Descripcion || fila.tipo || fila.Tipo || '',
                tipo: fila.tipo || fila.Tipo || '',
                importe: parsearNumero(fila.importe ?? fila.Importe ?? fila.total ?? fila.Total ?? fila.monto ?? fila.Monto, 0)
            };
        }).filter(function (item) {
            return item.concepto || item.tipo || item.importe !== 0;
        });
    }

    function parsearJsonSeguro(valor) {
        if (!valor) {
            return [];
        }

        if (Array.isArray(valor) || typeof valor === 'object') {
            return valor;
        }

        if (typeof valor !== 'string') {
            return [];
        }

        try {
            const parseado = JSON.parse(valor);
            return typeof parseado === 'string'
                ? parsearJsonSeguro(parseado)
                : parseado;
        } catch (error) {
            logWarn('No se pudo parsear json_subtotal', {
                error: String(error || ''),
                jsonSubtotal: valor
            });
            return [];
        }
    }

    function calcularTotalSubtotales(subtotales) {
        if (!Array.isArray(subtotales)) {
            return 0;
        }

        return subtotales.reduce(function (total, item) {
            return total + parsearNumero(item?.importe, 0);
        }, 0);
    }

    function confirmarOperacion() {
        if (confirmacionEnCurso || confirmacionPendiente || operacionFinalizada) {
            logWarn('Confirmacion ignorada: ya existe una en curso');
            return;
        }

        if (!calculoActual) {
            logWarn('Confirmacion cancelada: no hay calculo actual');
            mostrarMensaje('Atencion', 'Debe calcular la operacion antes de finalizar.', 'warn!');
            return;
        }

        logPaso('Solicitando confirmacion final al operador', calculoActual);
        confirmacionPendiente = true;
        AbrirMensaje(
            manual ? 'Registrar comprobante manual' : 'Confirmar Operacion',
            manual ? `<p>¿Registrar en cuenta corriente el comprobante <strong>${escaparHtml(manual.resumen(calculoActual.manual))}</strong> por <strong>${formatearMoneda(calculoActual.calculo.total)}</strong>?</p>
                <p>El comprobante ya fue emitido. Esta carga no genera una impresión.</p>` : `
                <div class="text-start">
                    <p class="mb-2"><strong>Â¿Desea finalizar la operacion?</strong></p>
                    <p class="mb-0">Se emitira el comprobante y se registrara en cuenta corriente.</p>
                </div>
            `,
            function (respuesta) {
                confirmacionPendiente = false;
                $('#msjModal').modal('hide');
                if (respuesta !== 'SI') {
                    return;
                }

                ejecutarConfirmacion();
            },
            true,
            ['Confirmar', 'Cancelar'],
            'quest!',
            null
        );
    }

    function ejecutarConfirmacion() {
        if (confirmacionEnCurso || operacionFinalizada) {
            return;
        }
        const url = String(window.ndcfsConfirmarOperacionUrl || '').trim();
        if (!url) {
            logError('Confirmacion cancelada: URL no encontrada');
            mostrarMensaje('Error', 'No se encontro la URL de confirmacion.', 'error!');
            return;
        }

        logPaso('Ejecutando confirmacion de operacion', { url: url, calculoActual: calculoActual });
        confirmacionEnCurso = true;
        mostrarEsperaFinalizacion();
        $(SELECTORES.btnFinalizar).prop('disabled', true).html('<i class="bx bx-loader-alt bx-spin"></i> FINALIZANDO');

        $.ajax({
            url: url,
            type: 'POST',
            dataType: 'json',
            headers: manual?.headers,
            data: manual ? { revision: calculoActual.revisionManual } : undefined,
            timeout: 45000
        })
            .done(function (response) {
                logPaso('Response confirmacion de operacion', response);
                ocultarEsperaFinalizacion();
                operacionFinalizada = response?.ok === true || response?.operacion_confirmada === true || response?.resultado_incierto === true;
                if (!response || response.ok !== true) {
                    mostrarMensaje('Atencion', escaparHtml(response?.mensaje || 'No se pudo confirmar la operacion.'), 'warn!');
                    return;
                }

                procesarConfirmacionExitosa(response);
            })
            .fail(function (xhr) {
                ocultarEsperaFinalizacion();
                // Sin respuesta concluyente no se permite reenviar una emision fiscal.
                operacionFinalizada = true;
                logError('Error AJAX confirmando operacion', {
                    status: xhr?.status,
                    response: xhr?.responseJSON || xhr?.responseText
                });
                mostrarMensaje('Resultado no verificado', manual ? 'Verifique si el comprobante manual quedó registrado antes de intentar otra carga.' : 'No se pudo verificar si el comprobante fue emitido. No repita la operacion; verifique el resultado antes de continuar.', 'error!');
            })
            .always(function () {
                confirmacionEnCurso = false;
                ocultarEsperaFinalizacion();
                $(SELECTORES.btnFinalizar).prop('disabled', operacionFinalizada).html('<i class="bx bx-check-circle"></i> ' + (manual ? 'REGISTRAR' : 'FINALIZAR'));
                $(SELECTORES.btnVolverCalculo).prop('disabled', operacionFinalizada);
            });
    }

    function mostrarEsperaFinalizacion() {
        if (estadoBloqueoPantalla) {
            return;
        }
        if (typeof cerrarTecladoDigital === 'function') cerrarTecladoDigital();
        estadoBloqueoPantalla = [...document.body.children].map(elemento => ({ elemento, inert: elemento.inert }));
        if (document.activeElement instanceof HTMLElement) document.activeElement.blur();
        estadoBloqueoPantalla.forEach(({ elemento }) => { elemento.inert = true; });
        $('body').append(`
            <div id="ndcfsEsperaFinalizacion" role="status" aria-live="polite" tabindex="-1">
                <div class="ndcfs-espera-contenido">
                    <i class="bx bx-loader-alt bx-spin fs-3" aria-hidden="true"></i>
                    <strong>Finalizando operacion.</strong>
                    <div>Aguarde hasta que el proceso termine.</div>
                </div>
            </div>
        `);
        document.getElementById('ndcfsEsperaFinalizacion').focus();
        document.addEventListener('keydown', impedirTecladoDuranteConfirmacion, true);
    }

    function ocultarEsperaFinalizacion() {
        if (!estadoBloqueoPantalla) return;
        document.removeEventListener('keydown', impedirTecladoDuranteConfirmacion, true);
        $('#ndcfsEsperaFinalizacion').remove();
        estadoBloqueoPantalla.forEach(({ elemento, inert }) => { elemento.inert = inert; });
        estadoBloqueoPantalla = null;
    }

    function impedirTecladoDuranteConfirmacion(event) {
        event.preventDefault();
        event.stopImmediatePropagation();
    }

    function obtenerUrlReinicioModulo() {
        return window.ndcfsModuloIndexUrl || window.location.pathname || '/';
    }

    function procesarConfirmacionExitosa(response) {
        const comprobante = Array.isArray(response?.data)
            ? response.data[0]
            : null;
        const debeImprimir = !manual && response?.debe_imprimir === true;
        const modoReporte = String(response?.reporte_modo || 'PANTALLA')
            .trim()
            .toUpperCase();
        const mensajeOperacion = construirMensajeConfirmacion(response, comprobante);

        const mostrarResultadoYVolver = function (titulo, mensaje, tipo) {
            AbrirMensaje(
                titulo,
                mensaje,
                function () {
                    $('#msjModal').modal('hide');
                    window.location.href = manual ? window.ndcfsMenuCajaUrl : obtenerUrlReinicioModulo();
                },
                false,
                ['Aceptar'],
                tipo || 'success!',
                null
            );
        };

        const cerrarConExito = function () {
            mostrarResultadoYVolver(
                manual ? 'Comprobante registrado' : 'Operacion Confirmada',
                mensajeOperacion,
                manual ? 'succ!' : 'success!'
            );
        };

        if (!debeImprimir) {
            cerrarConExito();
            return;
        }

        if (!comprobante) {
            mostrarResultadoYVolver(
                'Operacion Confirmada',
                `${mensajeOperacion}<br>` +
                '<span class="text-warning">No se recibieron datos suficientes para presentar el comprobante.</span>',
                'warn!'
            );
            return;
        }

        if (typeof ModuloReportes === 'undefined') {
            mostrarResultadoYVolver(
                'Operacion Confirmada',
                `${mensajeOperacion}<br>` +
                '<span class="text-warning">No se encontro el modulo de reportes para presentar el comprobante.</span>',
                'warn!'
            );
            return;
        }

        mostrarLoaderNdcfs('Generando comprobante...');
        ModuloReportes.generarYVisualizarReporte(
            {
                tco_letra: comprobante.tco_letra,
                tco_id: comprobante.tco_id,
                cm_compte: comprobante.cm_compte,
                cm_repetido: comprobante.cm_repetido
            },
            {
                modo: modoReporte,
                titulo: 'Operacion Confirmada'
            }
        ).then(function (exitoso) {
            logPaso('Generacion de reporte de comprobante finalizada', { exitoso: exitoso });
            cerrarConExito();
        }).catch(function (error) {
            logError('Error generando reporte de comprobante', error);
            cerrarConExito();
        }).finally(function () {
            ocultarLoaderNdcfs();
        });
    }
    function construirMensajeConfirmacion(response, comprobante) {
        const mensajePrincipal = response?.mensaje || 'La operacion fue confirmada correctamente.';
        const mensajeDetalle = response?.resultado_completo || response?.resultado_msj || '';
        const numero = comprobante?.cm_compte || '';
        const letra = comprobante?.tco_letra || '';
        const tipo = comprobante?.tco_id || '';

        let html = `<div class="text-center">
            <div class="mb-3">
                <i class='bx bx-check-circle text-golden' style="font-size: 4rem;"></i>
            </div>
            <h4 class="text-golden mb-3">${escaparHtml(mensajePrincipal)}</h4>`;

        if (numero || letra || tipo) {
            html += `<div class="alert alert-success mb-3">
                <div class="mb-2">
                    <strong class="d-block text-uppercase">${manual ? 'Comprobante registrado' : 'Comprobante emitido'}</strong>
                    ${letra ? `<span class="badge bg-primary fs-6">${escaparHtml(letra)}</span>` : ''}
                </div>
                <div class="mt-2">
                    <small class="text-muted">Numero:</small><br>
                    <strong class="fs-5">${escaparHtml(numero || '-')}</strong>
                </div>
                ${tipo ? `<div class="mt-2"><small class="text-muted">Tipo: ${escaparHtml(tipo)}</small></div>` : ''}
            </div>`;
        }

        if (response?.mensaje_emision) {
            html += `<p class="text-muted mb-2">${escaparHtml(response.mensaje_emision)}</p>`;
        }

        if (mensajeDetalle && mensajeDetalle !== mensajePrincipal) {
            html += `<div class="alert alert-info text-start mb-0">
                <i class='bx bx-info-circle'></i> ${escaparHtml(mensajeDetalle)}
            </div>`;
        }

        html += '</div>';
        return html;
    }
    function actualizarVisibilidadOrigenNc() {
        const coTipo = String($(SELECTORES.operacion).val() || '').trim().toUpperCase();
        const descripcion = obtenerDescripcionOperacion(coTipo);
        $('#txtNdcfsEmiteConceptos').val(descripcion).attr('title', descripcion);
        logPaso('Cambio de operacion', { coTipo: coTipo });
        $('.ndcfs-origen-nc').toggleClass('d-none', coTipo !== 'NC');

        if (coTipo === 'NC') {
            cargarTiposComprobanteOrigen();
            sincronizarTipoComprobanteOrigen();
            sincronizarComprobanteOrigen();
        } else {
            limpiarComprobanteOrigenNc();
        }
    }
    function hidratarDatosCuentaModulo(cuenta, sufijo) {
        const nombre = cuenta.cta_denominacion || cuenta.denominacion || cuenta.nombre || '';
        const id = cuenta.cta_id || cuenta.id || '';
        const domicilio = cuenta.cta_domicilio || cuenta.domicilio || '';
        const tipoNumero = cuenta.cta_documento || cuenta.tipoNumero || cuenta.documento || '';
        const afip = cuenta.afip_desc || cuenta.condicionAfip || '';
        const email = cuenta.cta_email || cuenta.email || '';
        const movil = cuenta.cta_celu || cuenta.movil || '';
        const emite = obtenerDescripcionOperacion(String($(SELECTORES.operacion).val() || ''));
        const origen = cuenta.origen_desc || cuenta.origenDesc || cuenta.origen || '';

        $(`#txtNdcfsNombre${sufijo}`).val(nombre).attr('title', nombre);
        $(`#txtNdcfsId${sufijo}`).val(id).attr('title', id);
        $(`#txtNdcfsDomicilio${sufijo}`).val(domicilio).attr('title', domicilio);
        $(`#txtNdcfsTipoNumero${sufijo}`).val(tipoNumero).attr('title', tipoNumero);
        $(`#txtNdcfsAfip${sufijo}`).val(afip).attr('title', afip);
        $(`#txtNdcfsEmail${sufijo}`).val(email).attr('title', email);
        $(`#txtNdcfsMovil${sufijo}`).val(movil).attr('title', movil);
        $(`#txtNdcfsEmite${sufijo}`).val(emite).attr('title', emite);
        $(`#txtNdcfsOrigen${sufijo}`).val(origen).attr('title', origen);
    }

    function limpiarInputsConcepto() {
        $(SELECTORES.cantidad).val('1');
        $(SELECTORES.neto).val('');
        $(SELECTORES.alicuota).val('0.00');
        $(SELECTORES.perIb).val('0.00');
        $(SELECTORES.perIva).val('0.00');
        $(SELECTORES.concepto).val('');
        $(SELECTORES.mensajeConcepto).addClass('d-none').empty();
    }

    function recalcularAlicuota() {
        const neto = parsearNumero($(SELECTORES.neto).val(), 0);
        const porcentajeIva = parsearNumero($(SELECTORES.iva).val(), 0);
        const alicuota = calcularIva(neto, porcentajeIva);

        $(SELECTORES.alicuota).val(formatearNumero(alicuota, 2));
    }

    function formatearInputNumerico($input, decimales) {
        const valor = parsearNumero($input.val(), 0);
        $input.val(formatearNumero(valor, decimales));
    }

    function normalizarInputParaEdicion($input) {
        const valorActual = String($input.val() || '').trim();
        if (!valorActual) {
            return;
        }

        const valor = parsearNumero(valorActual, 0);
        $input.val(Number.isFinite(valor) ? String(valor) : '');
    }

    function mostrarMensajeConcepto(mensaje) {
        $(SELECTORES.mensajeConcepto)
            .removeClass('d-none')
            .html(`<i class="bx bx-info-circle"></i> ${escaparHtml(mensaje)}`);
    }

    function cancelarOperacion(callback) {
        const url = String(window.ndcfsCancelarOperacionUrl || '').trim();
        logPaso('Cancelando operacion', { url: url });

        if (!url) {
            callback?.();
            return;
        }

        $.ajax({
            url: url,
            type: 'POST',
            dataType: 'json',
            timeout: 10000,
            headers: manual?.headers
        })
            .always(function () {
                callback?.();
            });
    }

    function limpiarSeleccionVisual() {
        cuentaSeleccionada = null;
        const mostrarSinCliente = arguments.length === 0 ? true : arguments[0] === true;
        $(SELECTORES.txtNombre).val('');
        $(SELECTORES.txtClienteId).val('');
        $(SELECTORES.txtDomicilio).val('');
        $(SELECTORES.txtCondicionAfip).val('');
        $(SELECTORES.txtTipoNumero).val('');
        $(SELECTORES.txtEmite).val('');
        $(SELECTORES.txtEmail).val('');
        $(SELECTORES.txtMovil).val('');
        $(SELECTORES.cardDatos).hide();
        $(SELECTORES.alertSinCliente).toggle(mostrarSinCliente);
        $(SELECTORES.btnSeguir).prop('disabled', true);
        $(SELECTORES.resumenCuenta).addClass('d-none').empty();
    }

    function mostrarResumenCuenta(response) {
        const cuenta = response?.cuenta || cuentaSeleccionada || {};
        const operaciones = normalizarOperaciones(
            response?.operacionesPermitidas || cuenta.operacionesPermitidas || []
        );
        const origen = String(cuenta.origen_desc || cuenta.origenDesc || cuenta.origen || '').trim();
        const nombre = cuenta.cta_denominacion || cuenta.denominacion || cuenta.nombre || '';

        $(SELECTORES.resumenCuenta)
            .removeClass('d-none')
            .html(`
                <div class="d-flex align-items-start">
                    <i class="bx bx-check-circle fs-3 me-3 text-golden-dark"></i>
                    <div>
                        <strong>Cuenta seleccionada.</strong>
                        <div class="small mt-1">
                            ${escaparHtml(nombre)}
                            ${origen ? ` - ${escaparHtml(origen)}` : ''}
                        </div>
                        ${operaciones.length > 0
                            ? `<div class="small mt-2">
                                Operaciones habilitadas: ${operaciones.map(escaparHtml).join(', ')}
                               </div>`
                            : ''}
                    </div>
                </div>
            `);
    }

    function mostrarLoaderNdcfs(mensaje) {
        if (typeof mostrarLoader === 'function') {
            mostrarLoader(mensaje || 'Procesando...');
        }
    }

    function ocultarLoaderNdcfs() {
        if (typeof ocultarLoader === 'function') {
            ocultarLoader();
        }
    }

    function logPaso(paso, datos) {
        if (datos === undefined) {
            console.log(LOG_PREFIX, paso);
            return;
        }

        console.log(LOG_PREFIX, paso, datos);
    }

    function logWarn(paso, datos) {
        if (datos === undefined) {
            console.warn(LOG_PREFIX, paso);
            return;
        }

        console.warn(LOG_PREFIX, paso, datos);
    }

    function logError(paso, datos) {
        if (datos === undefined) {
            console.error(LOG_PREFIX, paso);
            return;
        }

        console.error(LOG_PREFIX, paso, datos);
    }

    function normalizarOperaciones(operaciones) {
        if (!Array.isArray(operaciones)) {
            return [];
        }

        return operaciones
            .map(function (operacion) {
                if (typeof operacion === 'string') {
                    return operacion;
                }

                const codigo = operacion?.codigo || '';
                const descripcion = operacion?.descripcion || '';
                return descripcion ? `${codigo} - ${descripcion}` : codigo;
            })
            .filter(Boolean);
    }

    function normalizarOperacionesObjetos(operaciones) {
        if (!Array.isArray(operaciones)) {
            return [];
        }

        return operaciones
            .map(function (operacion) {
                if (typeof operacion === 'string') {
                    return {
                        codigo: operacion,
                        descripcion: obtenerDescripcionOperacion(operacion)
                    };
                }

                return {
                    codigo: String(operacion?.codigo || '').trim(),
                    descripcion: String(operacion?.descripcion || operacion?.codigo || '').trim()
                };
            })
            .filter(function (operacion) {
                return operacion.codigo;
            });
    }

    function obtenerDescripcionOperacion(codigo) {
        switch (String(codigo || '').trim().toUpperCase()) {
            case 'ND':
                return 'Nota de Debito';
            case 'NC':
                return 'Nota de Credito';
            case 'FS':
                return 'Factura de Servicio';
            case 'MA':
                return 'Comprobante manual';
            default:
                return '';
        }
    }

    function obtenerTextoComprobanteOrigen() {
        const coTipo = String($(SELECTORES.operacion).val() || '').trim().toUpperCase();
        if (coTipo !== 'NC') {
            return 'No requiere';
        }

        const tco = obtenerTipoComprobanteOrigen();
        const compte = obtenerComprobanteOrigenFormateado();
        const repetido = String($(SELECTORES.repetidoOri).val() || '').trim();
        return `${tco} ${compte}${repetido ? ` (${repetido})` : ''}`.trim();
    }

    function parsearNumero(valor, defecto) {
        if (typeof valor === 'number') {
            return Number.isFinite(valor) ? valor : defecto;
        }

        let normalizado = String(valor ?? '')
            .replace(/\$/g, '')
            .replace(/\s/g, '')
            .trim();

        if (!normalizado) {
            return defecto;
        }

        const ultimoPunto = normalizado.lastIndexOf('.');
        const ultimaComa = normalizado.lastIndexOf(',');

        if (ultimoPunto >= 0 && ultimaComa >= 0) {
            const separadorDecimal = ultimoPunto > ultimaComa ? '.' : ',';
            const separadorMiles = separadorDecimal === '.' ? ',' : '.';
            normalizado = normalizado
                .replaceAll(separadorMiles, '')
                .replace(separadorDecimal, '.');
        } else if (ultimaComa >= 0) {
            const decimales = normalizado.length - ultimaComa - 1;
            normalizado = decimales === 3
                ? normalizado.replaceAll(',', '')
                : normalizado.replace(',', '.');
        } else if (ultimoPunto >= 0) {
            const decimales = normalizado.length - ultimoPunto - 1;
            normalizado = decimales === 3
                ? normalizado.replaceAll('.', '')
                : normalizado;
        }

        const numero = parseFloat(normalizado);
        return Number.isFinite(numero) ? numero : defecto;
    }

    function calcularIva(neto, alicuota) {
        return redondearImporte(Number(neto || 0) * Number(alicuota || 0) / 100);
    }

    function calcularTotalConceptos() {
        return conceptos.reduce(function (total, item) {
            return redondearImporte(total + calcularPrecioUnitario(item) * item.cantidad);
        }, 0);
    }

    function redondearImporte(valor) {
        return Math.round((Number(valor) + Number.EPSILON) * 100) / 100;
    }

    function calcularPrecioUnitario(item) {
        return redondearImporte(Number(item.netoGravado) + calcularIva(item.netoGravado, item.alicuotaIva)
            + Number(item.percepcionIb || 0) + Number(item.percepcionIva || 0));
    }

    function formatearMoneda(valor) {
        return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'ARS',
            currencyDisplay: 'narrowSymbol',
            minimumFractionDigits: 2
        }).format(Number(valor || 0));
    }

    function formatearNumero(valor, decimales) {
        const digitos = Number.isInteger(decimales) ? decimales : null;
        return new Intl.NumberFormat('en-US', {
            minimumFractionDigits: digitos ?? 0,
            maximumFractionDigits: digitos ?? 3
        }).format(Number(valor || 0));
    }

    function formatearPorcentaje(valor) {
        return new Intl.NumberFormat('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        }).format(Number(valor || 0));
    }

    function esTotal(item) {
        const concepto = String(item?.concepto || item?.tipo || '').trim().toUpperCase();
        return concepto === 'TOTAL';
    }

    function bloquearBusqueda(bloquear) {
        busquedaEnCurso = bloquear;
        $(SELECTORES.inputBusqueda).prop('disabled', bloquear);
        $(SELECTORES.btnBuscar).prop('disabled', bloquear);
        $(SELECTORES.btnCancelar).prop('disabled', bloquear);
        $('#cardGrillaClientes .btn-seleccionar-cliente').prop('disabled', bloquear);
    }

    function mostrarMensaje(titulo, mensaje, tipo) {
        AbrirMensaje(
            titulo,
            mensaje,
            function () {
                $('#msjModal').modal('hide');
            },
            false,
            ['Aceptar'],
            tipo || 'info!'
        );
    }

    function escaparHtml(valor) {
        return String(valor ?? '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#039;');
    }
})();







