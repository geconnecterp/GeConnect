// Cabecera del talonario. El detalle y el resumen usan el editor de conceptos de Caja.
(function () {
    'use strict';

    const bloque = document.getElementById('cabeceraManual');
    const pv = document.getElementById('manualPv');
    const tipo = document.getElementById('manualTipo');
    const numero = document.getElementById('manualNumero');
    const fecha = document.getElementById('manualFecha');
    const estado = document.getElementById('manualEstado');
    const reintentar = document.getElementById('manualReintentar');
    let consulta = 0;

    const avisoFecha = document.getElementById('manualFechaAviso') || fecha.insertAdjacentElement('afterend', document.createElement('div'));
    avisoFecha.id = 'manualFechaAviso';
    avisoFecha.className = 'small text-danger';
    avisoFecha.setAttribute('aria-live', 'polite');
    fecha.setAttribute('aria-describedby', avisoFecha.id);

    function actualizarAvisoFecha() {
        let mensaje = fecha.validationMessage;
        if (fecha.validity.rangeUnderflow) {
            mensaje = 'Fecha mínima: ' + fecha.min.split('-').reverse().join('/') + '.';
        } else if (fecha.validity.rangeOverflow) {
            mensaje = 'Fecha máxima: ' + fecha.max.split('-').reverse().join('/') + '.';
        }
        fecha.classList.toggle('is-invalid', !fecha.validity.valid);
        fecha.setAttribute('aria-invalid', String(!fecha.validity.valid));
        if (avisoFecha.textContent !== mensaje) avisoFecha.textContent = mensaje;
    }

    function opciones(select, texto) {
        select.replaceChildren(new Option(texto, ''));
        select.disabled = true;
    }

    async function consultar(url) {
        const response = await fetch(url, { cache: 'no-store' });
        if (!response.ok) throw new Error('No se pudo consultar el catálogo.');
        const datos = await response.json();
        if (!datos.ok) throw new Error(datos.mensaje || 'No se pudo consultar el catálogo.');
        return datos;
    }

    function aviso(mensaje, error = false) {
        estado.textContent = mensaje;
        reintentar.classList.toggle('d-none', !error);
    }

    async function cargarPuntos() {
        const actual = ++consulta;
        opciones(pv, 'Seleccione el PV manual');
        opciones(tipo, 'Seleccione primero un PV');
        document.getElementById('manualPrefijo').textContent = 'PV';
        aviso('Consultando puntos de venta…');
        try {
            const { puntos } = await consultar(bloque.dataset.puntos);
            if (consulta !== actual) return;
            for (const p of puntos) pv.add(new Option(p.caja_id + ' · ' + p.caja_nombre, p.caja_id));
            pv.disabled = !puntos.length;
            aviso(puntos.length ? '' : 'La sucursal no tiene puntos de venta manuales disponibles.');
        } catch (e) {
            if (consulta === actual) aviso(e.message, true);
        }
    }

    async function cargarTipos() {
        const actual = ++consulta;
        const punto = pv.value;
        opciones(tipo, punto ? 'Seleccione el tipo' : 'Seleccione primero un PV');
        numero.value = '';
        document.getElementById('manualPrefijo').textContent = punto || 'PV';
        aviso('');
        if (!punto) return;
        aviso('Consultando tipos de comprobante…');
        try {
            const url = new URL(bloque.dataset.tipos, document.baseURI);
            url.searchParams.set('punto', punto);
            const { tipos } = await consultar(url);
            if (actual !== consulta) return;
            for (const t of tipos) tipo.add(new Option(t.tco_id + ' · ' + t.tco_desc, t.tco_id));
            tipo.disabled = !tipos.length;
            aviso(tipos.length ? '' : 'El PV seleccionado no tiene tipos de comprobante habilitados.');
        } catch (e) {
            if (actual === consulta) aviso(e.message, true);
        }
    }

    fecha.addEventListener('input', actualizarAvisoFecha);
    fecha.addEventListener('change', actualizarAvisoFecha);
    actualizarAvisoFecha();
    pv.addEventListener('change', cargarTipos);
    reintentar.addEventListener('click', () => pv.value ? cargarTipos() : cargarPuntos());
    numero.addEventListener('input', () => numero.setCustomValidity(''));

    function leer(cuentaId) {
        if (pv.disabled || tipo.disabled) {
            aviso('Seleccione un PV con tipos de comprobante disponibles.', true);
            return null;
        }
        numero.setCustomValidity(/^0+$/.test(numero.value) ? 'El número debe ser mayor que cero.' : '');
        if (![pv, tipo, numero, fecha].every(campo => campo.reportValidity())) return null;
        return { cuentaId, puntoVenta: pv.value, tcoId: tipo.value, numero: numero.value, fecha: fecha.value };
    }

    window.cabeceraComprobanteManual = {
        headers: { RequestVerificationToken: bloque.querySelector('[name="__RequestVerificationToken"]').value },
        cargarPuntos, leer,
        resumen: cabecera => [cabecera.tipo, cabecera.comprobante, cabecera.fecha.split('-').reverse().join('/')].join(' · ')
    };
})();
