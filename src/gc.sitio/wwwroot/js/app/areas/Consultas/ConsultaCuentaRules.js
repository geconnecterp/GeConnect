$(function () {
    $("#btnImprimirCtaCte").on("click", function () {
        fkey = ModImpresion.ModCtaCte;
        var data = prepararContextoGestorCuenta(GeneradorParametros(fkey), [1]);
        console.log("btnImprimirCtaCte_click", data);
        invocacionGestorDoc(data);
    });
    $("#btnImprimirVenc").on("click", function () {
        fkey = ModImpresion.ModVenc;
        var data = prepararContextoGestorCuenta(GeneradorParametros(fkey), [2]);
        invocacionGestorDoc(data);
    });
    $("#btnImprimirComp").on("click", function () {
        fkey = ModImpresion.ModCmpte;
        var data = prepararContextoGestorCuenta(GeneradorParametros(fkey), [3]);
        invocacionGestorDoc(data);
    });
    $("#btnImprimirOP").on("click", function () {
        fkey = ModImpresion.ModOrdPagos;
        var data = prepararContextoGestorCuenta(GeneradorParametros(fkey), [5]);
        invocacionGestorDoc(data);
    });
    $("#btnImprimirRecP").on("click", function () {
        fkey = ModImpresion.ModRecProv;
        var data = prepararContextoGestorCuenta(GeneradorParametros(fkey), [7]);
        invocacionGestorDoc(data);
    });
    $("#btnImprimirChq").on("click", function () {
        fkey = ModImpresion.ModChqCart;
        var data = prepararContextoGestorCuenta(GeneradorParametros(fkey), [84]);
        invocacionGestorDoc(data);
        //ctaf_id = "%";
        //cta_id = consCta;
        //ctaf_desc = consRrss;
        //var data = { ctaf_id, cta_id, ctaf_desc };
        //cargarReporteEnArre(84, data, "Detalle de Valores en Cartera", "", "");
        //invocacionGestorDoc({});
    });
});

function prepararContextoGestorCuenta(data, reportesPreseleccionados) {
    if (!data) {
        return data;
    }

    data.moduloGestor = "CCUENTAS";
    data.reportesPreseleccionados = reportesPreseleccionados;
    console.log("prepararContextoGestorCuenta", data);
    return data;
}


//funciones que funcionaran como las variables de sesion para devolver estados de
//objetos.

function GridCtaCte() {
    grid = Grids.GridConsCtaCte;
    return hayRegistrosEnTabla(grid);
}

function GridVencimiento() {
    grid = Grids.GridConsVto;
    return hayRegistrosEnTabla(grid);
}

function GridCtaCte() {
    grid = Grids.GridConsCmpteTot;
    return hayRegistrosEnTabla(grid);
}

function GeneradorParametros(mod) {
    switch (mod) {
        case ModImpresion.ModCtaCte:
            fechaD = $("#fechaD").val();
            var data = {
                modulo: mod, parametros: [ consCta.toString(), fechaD.toString() ]
                //modulo: mod
            };
            console.log("GeneradorParametros", data);
            return data;

        case ModImpresion.ModVenc:
            fechaD = $("#cvfechaD").val();
            fechaH = $("#cvfechaH").val();
            var data = {
                modulo: mod, parametros: [consCta.toString(), fechaD.toString(), fechaH.toString()]
            };
            return data;
        case ModImpresion.ModCmpte:
            relCuil = false;
            if ($("#relCuil").is(":checked")) {
                relCuil = true;
            };
            meses = $("#inMeses").val();
            var data = {
                modulo: mod, parametros: [consCta.toString(), relCuil.toString(), meses.toString(), fkey.toString()]
            }; //recuperamos el periodo de la variable global
            return data;
        case ModImpresion.ModOrdPagos:
            fechaD = $("#opfechaD").val();
            fechaH = $("#opfechaH").val();
            var data = {
                modulo: mod, parametros: [consCta.toString(), fechaD.toString(), fechaH.toString(), fkey.toString()]
            };
            return data;
        case ModImpresion.ModRecProv:
            fechaD = $("#rpfechaD").val(); 
            fechaH = $("#rpfechaH").val();

            var data = {
                modulo: mod, parametros: [consCta.toString(), fechaD.toString(), fechaH.toString(), fkey.toString()]
            };
            return data;
        case ModImpresion.ModChqCart:
            ctaf_id = "%";
            cta_id = consCta;
            ctaf_desc = consRrss;
            var relVencidos = $("#relVencidos").is(":checked");
            var data = {
                modulo: mod, parametros: [ctaf_id, cta_id, ctaf_desc, relVencidos]
            };
            return data;
        default:
            return false;
    }
}
