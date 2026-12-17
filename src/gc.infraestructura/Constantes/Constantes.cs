using System;

namespace gc.infraestructura.Constantes
{
    public class Constantes
    {
        public static class MensajeError
        {
            /// <summary>
            /// Se especifica el puntero "@campo" para que se inyecte en ese lugar el nombre del campo en conflicto.
            /// </summary>
            public const string ERR_VALOR_CAMPO_CRITICO = "No se recepcionó un campo crítico: @campo.";

            public const string ERR_AL_INSERTAR = "Hubo un error al intentar grabar en la base de datos.";

            public const string ERR_AL_ACTUALIZAR = "Hubo un error al intentar actualizar datos en la base.";

            public const string RPR_PRODUCTO_NO_ENCONTRADO_ACUMULACION = "No se encontró el producto en la lista de productos ingresados. Verifique. Si el problema persiste informa al administardor del sistema.";
            public const string RPR_PRODUCTO_ACUMULACION_UNIDAD_BULTO_DISTINTO = "La cantidad de unidades en el bulto difieren del ya cargado. Verifique. ";
            public const string TI_PROC_S_MAL_DETECTADO = "Se ha detectado una inconsistencia en el proceso al momento de Cargar el Carrito. " +
                            "Se esta indicando que el proceso es entre Sucursales, y el monitor, encargado de reconocer dicho proceso, se encuentra vacio. " +
                            "Por favor, salga y vuelva a ingresar. Si el problema persiste informe al Administrador del Sistema.";
            public const string TI_PROC_NO_DETECTADO = "No se puede indentificar a que proceso se refiere la llamada. Verifique. De ser necesario, salga y vuelva a ingresar al sistema.";

            public const string TI_PROC_SIN_ID = "No se puede indentificar a que proceso se refiere la llamada. Verifique. De ser necesario, salga y vuelva a ingresar al sistema.";
        }

        public static class MensajesOK
        {
            public const string RPR_PRODUCTO_ACUMULADO = "Se acumularon las cantidades del producto exitosamente.";
            public const string RPR_PRODUCTO_REMPLAZADO = "Se remplazo el producto exitosamente.";

        }

        public static class ValoresDefault
        {
            public const string TI_MODID = "###NO###";
            public const string TI_SIN_AU = "Se Generará Automáticamente";
            public const string TI_Dep_SAU = "E";
            public const string TI_Box_SAU = "O";
        }

        public static class EstadoColor
        {
            public const string Activo = "#34dc22"; //≈ Lima
            public const string NoActivo = "#f74146"; //≈ Sunset Orange
            public const string Discontinuo = "#4180f7"; //≈ Dodger Blue
        }

        public static class ModeloFilter
        {
            public const string MENU = "MENU";
            public const string ABM_PRODUCTO = "APRODUCTO";
            public const string ABM_CLIENTES = "ACLIENTES";
            public const string ABM_PROVEEDORES = "APROVEEDORES";
            public const string USUARIOS = "USUARIOS";
            public const string CONSULTAS = "CONSULTAS";
			public const string NECESIDADES_COMPRA = "NECESIDADES_COMPRA";
            public const string ORDEN_DE_COMPRA = "ORDEN_DE_COMPRA";
			public const string ORDEN_DE_COMPRA_CONSULTA = "ORDEN_DE_COMPRA_CONSULTA";
			public const string COMPROBANTE_DE_COMPRA = "COMPROBANTE_DE_COMPRA";
            public const string VENDEDORES = "VENDEDORES";
            public const string REPARTIDORES = "REPARTIDORES";
            public const string ZONAS = "ZONAS";
            public const string PLAN_CUENTA = "PLAN_CUENTA";
			public const string VALORIZACION_COMPROBANTE = "VALORIZACION_COMPROBANTE";
            public const string ASIENTO_TEMPORAL = "ASIENTO_TEMPORAL";
            public const string ASIENTO_DEFINITIVO = "ASIENTO_DEFINITIVO";
            public const string ORDEN_DE_PAGO_A_PROVEEDORES = "ORDEN_DE_PAGO_A_PROVEEDORES";
            public const string LIBRO_MAYOR = "LIBRO_MAYOR";
            public const string BSS = "BALANCE_SUMA_SALDOS";
            public const string LDIARIO = "LIBRO_DIARIO";
            public const string BGR = "BALANCE_GENERAL";
            public const string EJERCICIO_CONTABLE = "EJERCICIO_CONTABLE";
            public const string ASIENTO_AJUSTE = "ASIENTO_AJUSTE";
            public const string ORDEN_DE_PAGO_DIRECTA = "ORDEN_DE_PAGO_DIRECTA";
            public const string ASIENTO_RESULTADO = "ASIENTO_RESULTADO";
            public const string PRODUCTO_CARGA_PRECIO = "PRODUCTO_CARGA_PRECIO";
        
			public const string ORDEN_DE_PAGO_CONSULTA = "ORDEN_DE_PAGO_CONSULTA";
			public const string ANULACION_DE_COMPROBANTE_Y_VALORIZACION = "ANULACION_DE_COMPROBANTE_Y_VALORIZACION";
			public const string RELACIONAR_COMPROBANTE_SIN_RP = "RELACIONAR_COMPROBANTE_SIN_RP";

            public const string CARGA_INVENTARIO = "CARGA_INVENTARIO";

			public const string PROMO_COMBO = "PROMO_COMBO";
            public const string PRESUPUESTO = "PRESUPUESTO";
            public const string REASIGNACION_DE_FAMILIA = "REASIGNACION_DE_FAMILIA";
            public const string ETIQUETA = "ETIQUETA";
            public const string PRECIO_LISTA = "PRECIO_LISTA";
            public const string D_IMPOSITIVO = "D_IMPOSITIVO";
            public const string OF_REPORTE = "OF_REPORTE";
            public const string MODIF_PRECIO = "MODIF_PRECIO";
            public const string PROV_SIN_MOD = "PROV_SIN_MOD";

            public const string MEDIOS_DE_PAGO = "MEDIOS_DE_PAGO";
			public const string CUENTA_DIRECTA = "CUENTA_DIRECTA";

			public const string PEDIDO_DE_CLIENTE = "PEDIDO_DE_CLIENTE";
			public const string ORDEN_DE_REPARTO = "ORDEN_DE_REPARTO";
			public const string CAJA_CORRECCION_VALORES = "CAJA_CORRECCION_VALORES";
			public const string CAJA_CORRECCION_CUSTODIA = "CAJA_CORRECCION_CUSTODIA";
			public const string CAJA_CORRECCION_VALORES_FISERV = "CAJA_CORRECCION_VALORES_FISERV";
			public const string CAJA_CORRECCION_VALORES_MP = "CAJA_CORRECCION_VALORES_MP";

			public const string VENTA_SORTEO_CARGA = "VENTA_SORTEO_CARGA";
			public const string VENTA_SORTEO_CONSULTA = "VENTA_SORTEO_CONSULTA";
		}
    }
}
