namespace gc.api.core.Constantes
{
	public static class ConstantesGC
	{
		public static class Ordenamientos
		{
			public const string Ord_Productos = "p_id,p_desc,cta_denominacion,cta_lista,rub_id,rub_lista,p_activo,p_activo_des";
		}
		public static class StoredProcedures
		{
            //public const string FX_PASSWORD_ENCRIPTA = "dbo.sf_pass_e";
            //public const string FX_PASSWORD_DESENCRIPTA = "dbo.sf_pass_d";
            #region SOLICITUD AUTORIZACION

			public const string SP_AUTH_SOLICITUD_AUTORIZACION_PENDIENTES = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_PENDIENTES";
            public const string SP_AUTH_SOLICITUD_AUTORIZACION_HISTORICO = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_HISTORICO";
			public const string SP_AUTH_SOLICITUD_AUTORIZACION_BLOQUEAR = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_BLOQUEAR";
			public const string SP_AUTH_SOLICITUD_AUTORIZACION_CREAR = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_CREAR";
			public const string SP_AUTH_SOLICITUD_AUTORIZACION_RESOLVER = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_RESOLVER";
			public const string SP_AUTH_SOLICITUD_AUTORIZACION_OBTENER = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_OBTENER";
			public const string SP_AUTH_SOLICITUD_AUTORIZACION_OBTENER_EXPIRADAS = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_OBTENER_EXPIRADAS";
			public const string SP_AUTH_SOLICITUD_AUTORIZACION_EXPIRAR = "SPGECO_SAUTH_SOLICITUD_AUTORIZACION_EXPIRAR";
			public const string SP_AUTH_RESOLUCION_AUTORIZACION_HISTORICO = "SPGECO_SAUTH_RESOLUCION_AUTORIZACION_HISTORICO";
            public const string SP_SAUTH_BANDEJA_SALIDA_INSERTAR = "SPGECO_SAUTH_BANDEJA_SALIDA_INSERTAR";
            public const string SP_SAUTH_BANDEJA_SALIDA_OBTENER_PENDIENTES = "SPGECO_SAUTH_BANDEJA_SALIDA_OBTENER_PENDIENTES";
            public const string SP_SAUTH_BANDEJA_SALIDA_ACTUALIZAR = "SPGECO_SAUTH_BANDEJA_SALIDA_ACTUALIZAR";


            #endregion

            #region CAJA
            public const string SP_CAJA_VALIDA_INTEGRIDAD = "SPGECO_CAJA_Valida_Ingreso";
			public const string SP_CAJA_APERTURA = "SPGECO_CAJA_Apertura";
			public const string SP_CAJA_CIERRE = "SPGECO_CAJA_Apertura_Cierre";
			public const string SP_CAJA_BCUENTA = "SPGECO_CAJA_B_CUENTA";
			public const string SP_CAJA_BCUENTA_D = "SPGECO_CAJA_B_CUENTA_DATOS";
			public const string SP_CAJA_CF_CARGA = "SPGECO_CAJA_CF_CARGA";
			public const string SP_CAJA_CF_CONFIRMAR = "SPGECO_CAJA_CF_CONFIRMAR";
            public const string SP_CAJA_REIMPRIMIR_Z = "SPGECO_CAJA_Z";
            public const string SP_CAJA_DATOS = "SPGECO_CAJA_DATOS";
			public const string SP_CAJA_GRAL_CIERRE = "SPGECO_CAJA_Grl_Cierre";
			public const string SP_CAJA_GRAL_HAB = "SPGECO_CAJA_Grl_Habilitacion";
			public const string SP_CAJA_PV_ABIERTOS = "SPGECO_CAJA_PV_Abiertos";
            //en ApiProductoFactServicio.cs se llama a este SP para obtener los datos del producto al ingresar un producto en la caja.
			public const string SP_CAJA_BPROD_D = "SPGECO_CAJA_B_PRODUCTO_DATOS";
			public const string SP_CAJA_CALCULA_FILAS = "SPGECO_CAJA_Ope_Calcula_Filas";
			public const string SP_CAJA_CALCULA_FILA = "SPGECO_CAJA_Ope_Calcula_Fila";

			public const string SP_CAJA_PREFACTURA = "SPGECO_CAJA_B_Prefacturas";
			public const string SP_CAJA_COTIZACION = "SPGECO_CAJA_B_Cotizaciones";
            public const string SP_CAJA_PREFACTURA_CARGA = "SPGECO_CAJA_Prefacturas_Carga";
			public const string SP_CAJA_OPE_CONFIRMAR = "SPGECO_CAJA_Ope_Confirmar";

			public const string SP_CAJA_B_CC = "SPGECO_CAJA_B_CtaCte";

            //sobre facturación electrónica
            public const string SP_CAJA_FE = "SPGECO_CAJA_FE";
			public const string SP_CAJA_FE_D = "SPGECO_CAJA_FE_D";
            public const string SP_CAJA_FE_IVA = "SPGECO_CAJA_FE_IVA";
			public const string SP_CAJA_FE_PER = "SPGECO_CAJA_FE_PER"; //DE PERCEPCIONES

			//sobre pagos
			public const string SP_CAJA_VAL_PENDIENTES = "SPGECO_CAJA_VALORES_PENDIENTES";
			public const string SP_CAJA_VAL_NC = "SPGECO_CAJA_VALORES_NC";
			public const string SP_CAJA_VAL_MP = "SPGECO_CAJA_VALORES_MP";
			public const string SP_CAJA_VAL_INS = "SPGECO_CAJA_VALORES_INS"; //INSTRUMENTOS		

			//verificaciones
			public const string SP_CAJA_VALIDA_PV = "SPGECO_CAJA_Valida_PV";
			public const string SP_CAJA_STK_CARGA = "SPGECO_STK_Carga";

			//cobranza diferida
			public const string SP_CAJA_FACT_DIFE = "SPGECO_CAJA_B_Facturas_pendientes";

			//notas de credito
			public const string SP_CAJA_NC_VALIDA = "SPGECO_CAJA_NC_Valida";
			public const string SP_CAJA_NC_B_PRODUCTO = "SPGECO_CAJA_NC_B_Producto";	

			//rendiciones parciales
			public const string SP_CAJA_REND = "SPGECO_CAJA_Rend_Ins";
			public const string SP_CAJA_REND_NOMIN= "SPGECO_CAJA_REND_Ins_Nominaciones";
			public const string SP_CAJA_REND_CARGA = "SPGECO_CAJA_Rend_Carga";

			//anulacion de cobranza
			public const string SP_CAJA_B_COBRANZAS = "SPGECO_CAJA_B_Cobranzas";
			public const string SP_CAJA_OPE_ANULA_COBRANZA = "SPGECO_CAJA_Ope_Anula_Cobranza";
            #endregion

            #region VTAS
            public const string SP_VTAS_PV_CTL_PROCESOS = "SPGECO_Vtas_PV_CTL_Procesos";
			public const string SP_VTAS_PV_CTL_CIERRES = "SPGECO_Vtas_PV_CTL_Cierres";
			public const string SP_VTAS_PV_CTL_REND = "SPGECO_Vtas_PV_CTL_Rend";
			public const string SP_VTAS_PV_CTL_REND_DETALLE = "SPGECO_Vtas_PV_CTL_Rend_Detalle";
			public const string SP_VTAS_PV_CTL_NUEVO = "SPGECO_Vtas_PV_CTL_Nuevo";
			public const string SP_VTAS_PV_CTL_GUARDAR = "SPGECO_Vtas_PV_CTL_Guardar";
			public const string SP_VTAS_PV_CTL_CONFIRMAR = "SPGECO_Vtas_PV_CTL_Confirmar";
			public const string SP_VTAS_PV_CTL_ANULAR = "SPGECO_Vtas_PV_CTL_Anular";
			public const string SP_VTAS_PV_CTL_CCB = "SPGECO_Vtas_PV_CTL_CCB";
			public const string SP_VTAS_PV_CTL_ENTREGAS = "SPGECO_Vtas_PV_CTL_Entregas";
			public const string SP_VTAS_PV_CTL_ENTREGAS_REND = "SPGECO_Vtas_PV_CTL_Entregas_Rend";
			public const string SP_VTAS_PV_CTL_ENTREGAS_CONFIRMAR = "SPGECO_Vtas_PV_CTL_Entregas_Confirmar";
			public const string SP_VTAS_PV_CTL_ENTREGAS_ANULAR = "SPGECO_Vtas_PV_CTL_Entregas_Anular";
			public const string SP_VTAS_PV_CTL_FISERV_FILE = "SPGECO_Vtas_PV_CTL_Fiserv_File";
			public const string SP_VTAS_PV_CTL_MP_FILE = "SPGECO_Vtas_PV_CTL_MP_File";
			public const string SP_VTAS_REPO_PROCESOS = "SPGECO_Vtas_Repo_Procesos";
			public const string SP_VTAS_REPO_PROCESOS_CIERRES = "SPGECO_Vtas_Repo_Cierres";
			public const string SP_VTAS_REPO_RESUMEN = "SPGECO_Vtas_Repo_Resumen";
			public const string SP_VTAS_REPO_RENDICION = "SPGECO_Vtas_Repo_Rend";
			public const string SP_VTAS_REPO_RENDICION_DETALLE = "SPGECO_Vtas_Repo_Rend_d";
			public const string SP_VTAS_REPO_CTACTE = "SPGECO_Vtas_Repo_CtaCte";
			public const string SP_VTAS_REPO_COBRANZAS = "SPGECO_Vtas_Repo_Cobranzas";
			public const string SP_VTAS_REPO_ANTICIPOS = "SPGECO_Vtas_Repo_Anticipos";
			public const string SP_VTAS_REPO_CREDITOS_USADOS = "SPGECO_Vtas_Repo_Creditos_Usados";
			public const string SP_VTAS_REPO_NC = "SPGECO_Vtas_Repo_NC";
			public const string SP_VTAS_REPO_ND = "SPGECO_Vtas_Repo_ND";
			public const string SP_VTAS_REPO_CAMBIO_VALORES = "SPGECO_Vtas_Repo_Cambio_Valores";
			public const string SP_VTAS_REPO_Z = "SPGECO_Vtas_Repo_Z";
			public const string SP_VTAS_REPO_Analitico_Operaciones = "SPGECO_Vtas_Repo_Operaciones";
			#endregion

			#region Sorteos (Ventas)
			public const string SP_SORTEOS_LISTA = "SPGECO_Sorteos_lista";
			public const string SP_SORTEOS_DATOS = "SPGECO_Sorteos_Datos";
			public const string SP_SORTEOS_PROD = "SPGECO_Sorteos_P";
			public const string SP_SORTEOS_ADM = "SPGECO_Sorteos_Adm";
			public const string SP_SORTEOS_CONFIRMA = "SPGECO_Sorteos_Confirma";
			public const string SP_SORTEOS_COMPTES = "SPGECO_Sorteos_Comptes";
			public const string SP_SORTEOS_ANALISIS_PROD= "SPGECO_Sorteos_Analisis_Productos";
			#endregion

			#region Análisis de Ventas
			public const string SP_E_AV_MES = "SPGECO_E_AV_mes";
			public const string SP_E_AV_DIAS = "SPGECO_E_AV_dias";
			public const string SP_E_AV_DIAS_HORA = "SPGECO_E_AV_dias_hora";
			public const string SP_E_AV_ADM = "SPGECO_E_AV_Adm";
			public const string SP_E_AV_ANUAL = "SPGECO_E_AV_Periodo";
			public const string SP_E_AV_CIERRES = "SPGECO_E_AV_Cierres";
			#endregion

			#region Reporte de Ranking y Rentabilidad de Ventas
			public const string SP_E_RANKING_VTAS_P = "SPGECO_E_Ranking_Vtas_P";
			public const string SP_E_RANKING_VTAS_SEC = "SPGECO_E_Ranking_Vtas_SEC";
			public const string SP_E_RANKING_VTAS_RUB = "SPGECO_E_Ranking_Vtas_RUB";
			public const string SP_E_RANKING_VTAS_CTA = "SPGECO_E_Ranking_Vtas_CTA";
			public const string SP_E_RANKING_VTAS_RUBG = "SPGECO_E_Ranking_Vtas_RUBG";
			#endregion

			#region Reporte de Evolución de Ventas con Períodos Anteriores
			public const string SP_E_EVO_VTAS_ANUAL_P = "SPGECO_E_Evo_Vtas_Anual_P";
			public const string SP_E_EVO_VTAS_ANUAL_SEC = "SPGECO_E_Evo_Vtas_Anual_SEC";
			public const string SP_E_EVO_VTAS_ANUAL_RUB = "SPGECO_E_Evo_Vtas_Anual_RUB";
			public const string SP_E_EVO_VTAS_ANUAL_CTA = "SPGECO_E_Evo_Vtas_Anual_CTA";
			#endregion

			#region Reporte de Variación de Ventas y Compras en los Últimos Doce Meses
			public const string SP_E_VAR_VTAS_COMP_P = "SPGECO_E_Var_Vtas_Comp_P";
			public const string SP_E_VAR_VTAS_COMP_SEC = "SPGECO_E_Var_Vtas_Comp_SEC";
			public const string SP_E_VAR_VTAS_COMP_RUB = "SPGECO_E_Var_Vtas_Comp_RUB";
			public const string SP_E_VAR_VTAS_COMP_CTA = "SPGECO_E_Var_Vtas_Comp_CTA";
			#endregion

			#region Análisis de Valores de Ventas
			public const string SP_E_AVALORES_MES = "SPGECO_E_AValores_mes";
			public const string SP_E_AVALORES_DIAS = "SPGECO_E_AValores_dias";
			public const string SP_E_AVALORES_DIAS_PV = "SPGECO_E_AValores_dias_PV";
			public const string SP_E_AVALORES_CB = "SPGECO_E_AValores_CashBack";
			#endregion

			#region Reporte de Evaluacion de Nivel de Servicio
			public const string SP_E_NS_P = "SPGECO_E_NS_P";
			public const string SP_E_NS_SEC = "SPGECO_E_NS_SEC";
			public const string SP_E_NS_RUB = "SPGECO_E_NS_RUB";
			public const string SP_E_NS_CTA = "SPGECO_E_NS_CTA";
			#endregion

			public const string MNU_GET_MENU_LIST = "dbo.SP_web_geco_get_menu_list";

			public const string SP_BILLETERAORD_CARGA = "dbo.SP_BilleteraOrdenCarga";
			public const string SP_BILLETERAORD_REGISTRA = "dbo.SP_BilleteraOrdenRegistro";
			public const string SP_BILLETERAORD_NOTIFICADO = "dbo.SP_BilleteraOrdenNotificado";
			public const string SP_BILLETERAORD_VERIFICA_PAGO = "dbo.SP_BilleteraOrdenVerificaPago";
			public const string SP_BILLETERAORD_OBTENER_BY_ID = "dbo.SP_BilleteraOrdenById";

			public const string SP_ADMINISTRACION_ACTUALIZA_MEPAID = "dbo.SP_AdministracionActualizaIdMePa";
			public const string SP_CAJA_ACTUALIZA_MEPAID = "dbo.SP_CajaActualizaIdMePa";
			public const string SP_PROVEEDOR_LISTA = "dbo.SPGECO_Proveedores_lista";
			public const string SP_RUBRO_LISTA = "dbo.SPGECO_Rubros_lista";
			public const string SP_RUBRO_UNO = "dbo.SPGECO_Rubros_Uno";
			public const string SP_PROVEEDOR_FAMILIA_LISTA = "dbo.SPGECO_Proveedores_Familia_lista";
			public const string SP_UP_LISTA = "SPGECO_UP_Lista";
			public const string SP_BARRADO_LISTA = "SPGECO_ABM_P_Barrados_Lista";
			public const string SP_BARRADO_DATO = "SPGECO_ABM_P_Barrados_Datos";

			public const string SP_LIMITESTK_LISTA = "SPGECO_ABM_P_LimiteStk_Lista";
			public const string SP_LIMITESTK_DATO = "SPGECO_ABM_P_LimiteStk_Datos";

			#region SPs de productos
			public const string SP_PRODUCTO_BUSQUEDA = "dbo.spgeco_p_busqueda";
			public const string SP_PRODUCTO_BUSQUEDA_LISTA = "SPGECO_P_Busqueda_Lista";

            //DATOS IMPOSITIVOS
            public const string SP_IVA_SITUACION_LISTA = "SPGECO_IVA_Situacion_Lista";
			public const string SP_IVA_ALICUOTA_LISTA = "SPGECO_IVA_Alicuotas_Lista";
			public const string SP_IVA_DATOS_IMP = "SPGECO_P_PR_Datos_Impositivos";


            public const string SP_PRODUCTO_BUSQUEDA_MUCHOS = "dbo.spgeco_p_busqueda_muchos";

			public const string SP_INFOPROD_STKD = "dbo.spgeco_p_info_stk_depo";
			public const string SP_INFOPROD_STKBOX = "dbo.spgeco_p_info_stk_box";
			public const string SP_INFOPROD_STKA = "dbo.spgeco_p_info_stk_adm";
			public const string SP_INFOPROD_MOVSTK = "dbo.spgeco_p_info_mov_stk";
			public const string SP_INFOPROD_LP = "dbo.spgeco_p_info_lp";
			public const string SP_INFOPROD_TM = "dbo.SPGECO_P_Info_Tipos_Mov_Stk";
			public const string SP_INFOPROD_IE_MESES = "dbo.SPGECO_P_Info_IE_x_Mes";
			public const string SP_INFOPROD_IE_SEMANAS = "dbo.SPGECO_P_Info_IE_x_Semanas";
			public const string SP_INFOPROD_SUSTITUTO = "dbo.SPGECO_P_Info_Sustituto";
			public const string SP_INFOPROD = "dbo.SPGECO_P_Info";
			public const string SP_INFO_MOV_STK_ALL = "dbo.SPGECO_P_Info_Mov_Stk_All";
			public const string SP_NECESIDADES_STK = "dbo.SPGECO_P_Necesidades_Stk";

			public const string SP_PROD_DETALLE_PROD = "SPGECO_P_PR_Carga";
			public const string SP_PROD_CARGA_ALL = "SPGECO_P_PR_Carga_All";
			public const string SP_PROD_CONFIRMA_TEMP = "SPGECO_P_PR_Confirma";
			public const string SP_PROD_TRACE = "SPGECO_P_PR_Trace";
			public const string SP_PROV_MODIFICA_PRECIO = "SPGECO_P_PR_Prov_sin_Modificaciones";

            //SP para la importacion de listas de precios y perfiles de proveedores
            public const string SP_PROD_PRECIO_FILE_DATOS = "SPGECO_P_PR_FILE_DATOS";
			public const string SP_PROD_PERFIL_PROV = "SPGECO_P_PR_FILE_PERFIL";
			public const string SP_PROD_PERFIL_CARGA =  "SPGECO_P_PR_PERFIL_CARGA";
			public const string SP_PROD_FILE_CARGA = "SPGECO_P_PR_FILE_CARGA";
			public const string SP_PROD_FILE_CONFIRMA = "SPGECO_P_PR_FILE_CONFIRMA";

			//SP para la Actualización de precios de proveedores.
			public const string SP_PROD_ACTUALIZA_PRECIO_PROV = "SPGECO_P_PR_Actu_Proveedores";
			public const string SP_PROD_ACTUALIZA_PRECIO_PROV_D = "SPGECO_P_PR_Actu_Proveedores_d";
            public const string SP_PROD_ACTUALIZA_CONFIRMAR = "SPGECO_P_PR_ACTU_Confirma";

            //SP PARA OFERTAS
			public const string SP_PROD_INFO_LP = "SPGECO_P_INFO_LP";
			public const string SP_PROD_CANALES_LIST = "SPGECO_ADMINISTRACIONES_LISTAS";
			public const string SP_PROD_TIPOS_OFERTAS = "SPGECO_Tipos_Ofertas";
			public const string SP_PROD_OFERTA_CARGA = "SPGECO_p_ofe_carga";
			public const string SP_PROD_OFERTA_ESTADO = "SPGECO_P_OFE_Obtener_Estados_Promocion_Producto";

			public const string SP_PROD_OFERTA_SIN_ACTIVAR = "SPGECO_P_Ofe_sin_Activar_Lista";
			public const string SP_PROD_OFERTA_ACTIVAR = "SPGECO_P_Ofe_Activar";
			public const string SP_PROD_OFERTA_ACTU_VTO_SINACT = "SPGECO_P_Ofe_Actu_Vto_SinActivar";
			public const string SP_PROD_OFERTA_ACTIVAS_A_SINACT = "SPGECO_P_Ofe_Activas_a_SinActivar";
			public const string SP_PROD_OFERTA_ELIMINA_A_SINACT = "SPGECO_P_Ofe_Elimina_SinActivar";

            public const string SP_PROD_OFERTA_ACTIVA = "SPGECO_P_Ofe_Activas_Lista";
            public const string SP_PROD_OFERTA_ELIMINA_ACTIVA = "SPGECO_P_Ofe_Elimina_Activas";
            public const string SP_PROD_OFERTA_COPIAR_A = "SPGECO_P_Ofe_Activas_Copy";
            
			//PROMOS Y COMBOS
			public const string SP_COMBO_TIPO =   "spgeco_combos_tipos ";
			public const string SP_COMBO_ESTADO = "spgeco_combos_estados ";
			public const string SP_COMBO_LISTA =  "spgeco_combos_lista ";
			public const string SP_COMBO_DATOS = "SPGECO_Combos_Datos ";
			public const string SP_COMBO_CANALES = "SPGECO_Combos_Canales ";
			public const string SP_COMBO_PRODUCTOS = "SPGECO_Combos_Prod";
			public const string SP_COMBO_SUSTITUTOS = "SPGECO_Combos_Prod_Sus";
			public const string SP_COMBO_CONFIRMAR = "SPGECO_Combos_Confirmar";
			public const string SP_COMBO_PRESET = "SPGECO_Combos_Pre_Seteados";

            public const string SP_COMBO_REPO = "SPGECO_Combos_Repo";

            //PRESUPUESTOS
            public const string SP_PRESUP_DATOS = "SPGECO_PRE_Datos";
            public const string SP_PRESUP_ESTADOS = "SPGECO_PRE_ESTADOS";
            public const string SP_PRESUP_LISTA = "SPGECO_PRE_LISTA";
            public const string SP_PRESUP_P = "SPGECO_PRE_P";
			public const string SP_PRESUP_TIPOS = "SPGECO_PRE_Tipos";
			public const string SP_PRESUP_CONFIRMAR = "SPGECO_PRE_Confirmar";
			public const string SP_PRESUP_P_ACTUALIZADO = "SPGECO_PRE_P_actualizado";

            //ETIQUETAS
			public const string SP_CARGA_PREVIA = "SPGECO_IE_Previos_Cargados_Usu_Lista";
			public const string SP_IE_LISTA = "SPGECO_IE_Lista";
			public const string SP_IE_DATOS = "SPGECO_IE_Datos";
			public const string SP_IE_CONFIRMA = "SPGECO_IE_Confirmar";
			public const string SP_IE_CARGA_CONTEOS = "SPGECO_IE_Cargar_Conteos_Previa";

			//LISTA DE PRECIOS
			public const string SP_LP_LISTA = "SPGECO_LP_Lista";
			public const string SP_LP_DETALLE = "SPGECO_P_PR_lista";
			public const string SP_LP_RUB_CTA = "SPGECO_LP_RUB_CTA";
			public const string SP_LP_CONFIRMA = "SPGECO_LP_Confirma";

			//DISCONTINUOS
			public const string SP_DISCONTINUO_DETALLE = "SPGECO_P_Pasar_DI_IN_Carga";
            public const string SP_DISCONTINUO_CONFIRMAR = "SPGECO_P_Pasar_DI_IN_Confirmar";
			#endregion

			#region INVENTARIO
			public const string SP_INV_LISTA = "SPGECO_INV_Lista";
			public const string SP_INV_RUBROS = "SPGECO_INV_Rub";
			public const string SP_INV_USUARIOS = "SPGECO_INV_Usu";
			public const string SP_INV_CTA = "SPGECO_INV_Cta";
			public const string SP_INV_CONFIRMAR = "SPGECO_INV_Confirmar";
			public const string SP_INV_BOX = "SPGECO_INV_Box";
			public const string SP_INV_PLANILLA = "SPGECO_INV_Planilla";
			public const string SP_INV_CONTEO_VALIDA = "SPGECO_INV_Conteos_Valida";
			public const string SP_INV_CARRITO_VALIDA = "SPGECO_INV_Carrito_Valida";
			public const string SP_INV_CONTEOS = "SPGECO_INV_Conteos";
			public const string SP_INV_CONTEO_CONFIRMA = "SPGECO_INV_Conteos_Confirma";
			public const string SP_INV_CONTEO_MOD = "SPGECO_INV_Conteos_Mod";
			public const string SP_INV_DATOS = "SPGECO_INV_Datos";
			public const string SP_INV_REGISTRA_CTRL_STK = "SPGECO_INV_Registra_STK";
			public const string SP_INV_PRODUCTOS = "SPGECO_INV_Productos";
			public const string SP_INV_VALORIZA = "SPGECO_INV_Valoriza";
			public const string SP_INV_CERRAR = "SPGECO_INV_Cerrar";
			public const string SP_INV_REPO_STK_VS_CONTEO = "SPGECO_INV_Repo_Stk_vs_Conteos";
			public const string SP_INV_REPO_VAL_X_SEC = "SPGECO_INV_Repo_Val_x_Sec";
			public const string SP_INV_REPO_VAL_X_RUB = "SPGECO_INV_Repo_Val_x_Rub";
			public const string SP_INV_REPO_VAL_DETALLE = "SPGECO_INV_Repo_Val";
			public const string SP_INV_REPO_CONTEO_X_USU = "SPGECO_INV_Repo_Conteos_x_Usu";
			#endregion

			public const string SP_AJ_TIPOS = "dbo.SPGECO_AJ_Tipos";
			public const string SP_AJ_PREVIOS_CARGADOS = "dbo.SPGECO_AJ_Previos_Cargados";
			public const string SP_AJ_AJUSTE_REVERTIDO = "dbo.SPGECO_AJ_Datos";
			public const string SP_AJ_CONFIRMA = "dbo.SPGECO_AJ_Confirmar";
			public const string SP_AJ_CARGA_CONTEOS_PREVIA = "SPGECO_AJ_Cargar_Conteos_Previa";
			public const string SP_AJ_LISTA = "dbo.SPGECO_AJ_Lista";

			public const string SP_DV_PREVIOS_CARGADOS = "dbo.SPGECO_DV_Previos_Cargados";
			public const string SP_DV_DATOS = "dbo.SPGECO_DV_Datos";
			public const string SP_DV_CONFIRMA = "dbo.SPGECO_DV_Confirmar";
			public const string SP_DV_CARGA_CONTEOS_PREVIA = "SPGECO_DV_Cargar_Conteos_Previa";
			public const string SP_DV_LISTA = "SPGECO_DV_Lista";
			//

			public const string SP_RPR_PENDIENTES = "spgeco_RPR_Pendientes";
			public const string SP_RPR_REGISTRA = "SPGECO_RPR_Cargar_Conteos";
			public const string SP_RPR_DEPOSITOS = "SPGECO_RPR_Depositos";
			public const string SP_RPR_COMPTES_PENDIENTES = "spgeco_RPR_Comptes_Pendientes";
			public const string SP_RPR_TIPOS_COMPTES = "spgeco_RPR_Tipos_Comptes";
			public const string SP_BOX_LISTA = "SPGECO_BOX_Lista";
			public const string SP_VALIDAR_UL = "SPGECO_BOX_Valida_UL";
			public const string SP_VALIDAR_BOX = "SPGECO_BOX_Valida";
			public const string SP_BOX_ALMACENA_UL = "SPGECO_BOX_Almacena_UL";
			public const string SP_RPR_OC = "spgeco_rpr_oc";
			public const string SP_RPR_OC_D = "spgeco_rpr_oc_d";
			public const string SP_RPR_CARGAR = "spgeco_rpr_cargar";
			public const string SP_RPR_ELIMINA = "spgeco_rpr_elimina";
			public const string SP_RPR_DATOS_JSON = "spgeco_rpr_datos_json";
			public const string SP_RPR_VER_COMPTES = "spgeco_rpr_ver_comptes";
			public const string SP_RPR_VER_CONTEOS = "spgeco_rpr_ver_conteos";
			public const string SP_RPR_CONFIRMA = "spgeco_rpr_confirmar";
			public const string SP_RPR_UL = "SPGECO_UL_x_RPR";
			public const string SP_RPR_UL_D = "SPGECO_UL_d";
			public const string SP_INFO_UL_REPO = "SPGECO_UL_repo";
			public const string SP_INFO_UL_Imprime = "SPGECO_UL_Imprime";
			public const string SP_RPR_CTL_PENDIENTES = "SPGECO_RPR_CTL_Pendientes";
			public const string SP_RPR_CTL_D = "SPGECO_RPR_CTL_D";
			public const string SP_RPR_CTL_CONFIRMAR = "SPGECO_RPR_CTL_Confirmar";
			public const string SP_RPR_CTL_CAMBIAR_TCO = "SPGECO_RPR_CTL_Cambiar_tco";

			public const string SP_CUENTA_BUSQUEDA = "dbo.spgeco_c_busqueda_lista";
			public const string SP_CUENTA_DATO = "SPGECO_C_Contacto_Datos";
			public const string SP_CUENTA_OBS_DATO = "SPGECO_C_Obs_Datos";
			public const string SP_CUENTA_DATOS_X_CUIT = "SPGECO_C_Datos_x_CUIT";

			public const string SP_TR_AUTORIZACIONES_PENDIENTES = "SPGECO_TR_Pendientes";
			public const string SP_TR_Lista_BOX = "SPGECO_TR_Lista_BOX";
			public const string SP_TR_Lista_Rubros = "SPGECO_TR_Lista_Rubros";
			public const string SP_TR_Lista_Productos = "SPGECO_TR_Lista_Productos";
			public const string SP_TR_Carrito_Valida = "SPGECO_TR_Carrito_Valida";
			public const string SP_TR_Carrito_Carga = "SPGECO_TR_Carrito_Carga";
			public const string SP_TR_Pendientes = "SPGECO_TR_Pendientes";
			public const string SP_TR_Aut_Sucursales = "SPGECO_TR_Aut_Sucursales";
			public const string SP_TR_Aut_PI = "SPGECO_TR_Aut_PI";
			public const string SP_TR_Aut_PI_Detalle = "SPGECO_TR_Aut_PI_Detalle";
			public const string SP_TR_Aut_Depositos = "SPGECO_TR_Aut_Depositos";
			public const string SP_TR_Control_Salida = "SPGECO_TR_Ctl_Salida";
			public const string SP_TR_Nueva_Sin_Au = "SPGECO_TR_Nueva_Sin_Aut";
			public const string SP_TR_VALIDA_PENDIENTE = "SPGECO_TR_Valida_pendiente";
			public const string SP_TR_CONFIRMA = "SPGECO_TR_Confirmar";
			public const string SP_TR_Aut_Analiza = "SPGECO_TR_Aut_Analiza";
			public const string SP_TR_sustituto = "SPGECO_TR_Aut_Sustituto"; //En el docx figura SPGECO_TR_sustituto pero ese SP no existe
			public const string SP_TR_Aut_Nuevas = "SPGECO_TR_Aut_Nuevas";
			public const string SP_TR_VER_CTRL_SALIDA = "SPGECO_TR_Ver_CTL_Salida";
			public const string SP_TR_CARGAR_CTRL_SALIDA = "SPGECO_TR_Cargar_CTL_Salida";
			public const string SP_PI_DETALLE = "SPGECO_PI_Detalle";
			public const string SP_PI_PENDIENTE_DETALLE = "SPGECO_PI_Pendiente_Detalle";
			public const string SP_PI_CONFIRMAR = "SPGECO_PI_Confirma";
			public const string SP_PI_Lista = "SPGECO_PI_Lista";
			public const string SP_PI_Estados = "SPGECO_PI_Estados";
			public const string SP_PI_Cerrar = "SPGECO_PI_Cerrar";
			public const string SP_PI_Anular = "SPGECO_PI_Anular";
			public const string SP_TR_Lista = "SPGECO_TR_Lista";
			public const string SP_TR_Lista_Conteos = "SPGECO_TR_Lista_Conteos";
			public const string SP_TR_Lista_Remito = "SPGECO_TR_Remito_d";

			#region Financieros
			public const string SP_F_TR_CONFIRMA = "SPGECO_F_TR_Confirma";
			public const string SP_F_TRA_REPO_CTAG = "SPGECO_F_Tra_Repo_Ctag";
			public const string SP_F_TRA_REPO_D = "SPGECO_F_Tra_Repo_D";
			public const string SP_F_CUENTA_AL_COBRO_RELA = "SPGECO_F_Cuenta_al_Cobro_rela";
			public const string SP_F_CHEQUES_DEPOSITADOS = "SPGECO_F_Cheques_Depositados";
			public const string SP_F_TR_USUARIOS = "SPGECO_F_TR_Usu";
			public const string SP_F_TR_LISTA = "SPGECO_F_TR_Lista";
			public const string SP_F_TR_ANULAR = "SPGECO_F_TR_Anula_Confirma";
			public const string SP_F_TR_LISTA_REPORTE = "SPGECO_F_TR_Lista_Reporte";
			public const string SP_F_BCO_EXTRACTO = "SPGECO_F_BCO_Extracto";
			public const string SP_F_BCO_CTA_CTE = "SPGECO_F_BCO_CtaCte";
			public const string SP_F_BCO_LIBRO_RESUMEN = "SPGECO_F_BCO_Libro_Resumen";
			public const string SP_F_BCO_LIBRO = "SPGECO_F_BCO_Libro";
			public const string SP_F_BCO_CH_VTO_PROY = "SPGECO_F_BCO_CH_Vto_Proy";
			public const string SP_F_BCO_CH_EMITIDOS_LISTA = "SPGECO_F_BCO_CH_Emitidos_lista";
			public const string SP_F_BCO_CH_ESTADOS = "SPGECO_F_BCO_CH_Estados";
			public const string SP_F_BCO_CH_MODIFICADOS = "SPGECO_F_BCO_CH_Modificados";
			public const string SP_F_BCO_CH_MODIFICAR = "SPGECO_F_BCO_CH_Modificar";
			public const string SP_F_BCO_CH_ENTREGA = "SPGECO_F_BCO_CH_Entrega";
			public const string SP_F_BCO_CH_RECHAZAR = "SPGECO_F_BCO_CH_Rechazar";
			public const string SP_F_BCO_CH_E_CHEQ = "SPGECO_F_BCO_CHE_E_Cheq";
			public const string SP_F_BCO_EXTRACTO_FILE = "SPGECO_F_BCO_Extracto_File";
			public const string SP_F_BCO_EXTRACTO_CONFIRMAR = "SPGECO_F_BCO_Extracto_Confirmar";
			public const string SP_F_CONCILIA_DATOS = "SPGECO_F_Concilia_Datos";
			public const string SP_F_CONCILIA_NRO = "SPGECO_F_Concilia_Nro";
			public const string SP_F_CONCILIA_DESCONCILIA_NRO = "SPGECO_F_Concilia_Desconcilia_Nro";
			public const string SP_F_CONCILIA_CONFIRMAR = "SPGECO_F_Concilia_Confirmar";
			public const string SP_F_REPO_FINAN_PROY = "SPGECO_F_Repo_Finan_Proy";
			public const string SP_F_REPO_FINAN_SALDOS = "SPGECO_F_Repo_Finan_Saldos";
			public const string SP_F_REPO_FINAN_FLUJO = "SPGECO_F_Repo_Finan_Flujo";
			public const string SP_F_AN_CONFIRMA = "SPGECO_F_AN_Confirmar";
			public const string SP_F_OBTENER_TOPE_CTA = "SPGECO_F_Obtener_Topes_Cta";
			public const string SP_F_OBTENER_TOPE_CTA_LISTA = "SPGECO_F_Obtener_Topes_Ctas_Lista";
			public const string SP_F_AN_DETALLE = "SPGECO_F_AN_Detalle";
			public const string SP_F_AN_DETALLE_X_CTA = "SPGECO_F_AN_Detalle_X_Cta";
			public const string SP_F_AN_USU = "SPGECO_F_AN_Usu";
			public const string SP_F_AN_LISTA = "SPGECO_F_AN_Lista";
			public const string SP_F_AN_ANULA_CONFIRMAR = "SPGECO_F_AN_Anula_Confirmar";
			public const string SP_F_LE_PROXIMA = "SPGECO_F_LE_proxima";
			public const string SP_F_LE_CARGA = "SPGECO_F_LE_Carga";
			public const string SP_F_LE_CONFIRMAR = "SPGECO_F_LE_Confirmar";
			public const string SP_F_LE_DETALLE = "SPGECO_F_LE_Detalle";
			public const string SP_F_LE_ANULA_CONFIRMAR = "SPGECO_F_LE_Anula_Confirmar";
			public const string SP_F_LE_LISTA = "SPGECO_F_LE_Lista";
			public const string SP_F_LE_FILE_BCO = "SPGECO_F_LE_File_Bco";
			public const string SP_F_CUENTAS_LISTA = "SPGECO_F_Cuentas_Lista";
			public const string SP_F_VC_FILE_ORIGEN = "SPGECO_F_VC_File_Origen";
			#endregion

			#region SP Depositos
			public const string SP_DEPOSITO_LISTA = "SPGECO_Depo_Lista";
			public const string SP_DEPOSITO_INFO_BOX = "SPGECO_DEPO_Info_BOX";
			public const string SP_DEPOSITO_INFO_STK = "SPGECO_DEPO_Info_Stk";
			public const string SP_DEPOSITO_INFO_STK_VAL = "SPGECO_DEPO_Info_Stk_Valorizado";



			#endregion

			public const string SP_TI_VALIDA_USUARIO = "SPGECO_USU_OK";
			public const string SP_TR_Ver_Conteos = "SPGECO_TR_Ver_Conteos";
			public const string SP_TR_Ctl_Salida = "SPGECO_TR_Ctl_Salida";

			public const string SP_RTR_Pendientes = "SPGECO_RTR_Pendientes";
			public const string SP_RTR_Setea_Estado = "SPGECO_RTR_Setea_Estado";
			public const string SP_RTR_Ver_Conteos = "SPGECO_RTR_Ver_Conteos";
			public const string SP_RTR_Confirma = "SPGECO_RTR_Confirmar";
			public const string SP_RTR_Verifica_Producto = "SPGECO_RTR_VERIFICA_PRODUCTO";
			public const string SP_RTR_Cargar_Conteos = "SPGECO_RTR_Cargar_Conteos";
			public const string SP_RTR_Cargar_Conteos_x_ul = "SPGECO_UL_x_RTR";

			#region Orden de Compra
			public const string SP_OC_Productos = "SPGECO_OC_Productos";
			public const string SP_OC_Pendientes = "SPGECO_OC_Pendientes";
			public const string SP_OC_Carga_Pedido = "SPGECO_OC_Carga_Pedido";
			public const string SP_OC_Carga_Detalle = "SPGECO_OC_Carga_Detalle";
			public const string SP_OC_Tope = "SPGECO_OC_Tope";
			public const string SP_OC_Carga_Resumen = "SPGECO_OC_Carga_Resumen";
			public const string SP_OC_Confirmar = "SPGECO_OC_Confirma";
			public const string SP_OC_Lista = "SPGECO_OC_Lista";
			public const string SP_OC_Detalle = "SPGECO_OC_d";
			public const string SP_OC_RPR_ASOCIADA = "SPGECO_OC_RPR_Asociadas";
			public const string SP_OC_OBTENER_POR_OC_COMPTE = "SPGECO_OC_Obtener_Por_Occompte";

			//Acciones sobre las OC
			public const string SP_OC_ACCIONES_ACTIVAR = "SPGECO_OC_Activar";
			public const string SP_OC_ACCIONES_CERRAR = "SPGECO_OC_Cerrar";
			public const string SP_OC_ACCIONES_ANULAR = "SPGECO_OC_Anular";
			public const string SP_OC_ACCIONES_DESANULAR = "SPGECO_OC_DesAnular";
			public const string SP_OC_ACCIONES_CAMBIA_ADM = "SPGECO_OC_Cambia_Adm";
			public const string SP_OC_VALIDAR = "SPGECO_OC_Validar";
			#endregion

			public const string SP_BOX_INFO = "SPGECO_BOX_Info";
			public const string SP_BOX_INFO_STK = "SPGECO_BOX_Info_Stk";
			public const string SP_BOX_INFO_MOV_STK = "SPGECO_BOX_Info_Mov_Stk";
			public const string SP_BOX_LISTA_X_NOMENCLATURA = "SPGECO_BOX_Lista_x_Nomenclatura";

			#region Orden de Pago a Proveedores
			public const string SP_OP_VALIDACIONES_PREV = "SPGECO_OP_Validaciones_Prev";
			public const string SP_OP_VTO = "SPGECO_OP_Vto";
			public const string SP_OP_CARGAR_SACAR = "SPGECO_OP_cargar_sacar";
			public const string SP_OP_RETENCIONES = "SPGECO_OP_Retenciones";
			public const string SP_OP_VALORES = "SPGECO_OP_Valores";
			public const string SP_OP_SV_TCF = "SPGECO_OP_SV_tcf";
			public const string SP_OP_SV_CTAF = "SPGECO_OP_SV_Ctaf";
			public const string SP_OP_SV_CARTERA = "SPGECO_OP_SV_Cartera";
			public const string SP_OP_CONFIRMAR = "SPGECO_OP_Confirmar";
			public const string SP_OP_MOTIVOS_CTAG = "SPGECO_OP_Motivos_Ctag";
			public const string SP_OPD_CONFIRMAR = "SPGECO_OPD_Confirmar";
			public const string SP_OP_USU = "SPGECO_OP_Usu";
			public const string SP_OP_LISTA = "SPGECO_OP_Lista";
			public const string SP_OP_LISTA_REPORTE = "SPGECO_OP_Lista_Reporte";
			public const string SP_OP_ANULAR = "SPGECO_OP_Anular";
			public const string SP_OP_ANULAR_CERTIFICADO = "SPGECO_OP_Anular_Certificado";
			#endregion

			#region Cliente
			public const string SP_CLIENTE_LISTA = "spgeco_clientes_lista";
			#endregion

			#region Usuarios
			public const string SP_USU_X_IDYADM = "SPGECO_USU_X_IDYADM";
			public const string SP_USU_PERFILES_LISTA = "SPGECO_ABM_Usu_perfiles_Lista";
			public const string SP_USU_PERFIL_DATOS = "SPGECO_ABM_Usu_perfiles_Datos";
			public const string SP_USU_PERFxUSU_LISTA = "SPGECO_ABM_Usu_Perfiles_Usu_Lista";
			/// <summary>
			/// SE OBTIENEN TODOS LOS MENUES QUE EXISTEN EN LA BASE
			/// </summary>
			public const string SP_MENU_ID = "SPGECO_ABM_Usu_Menues";
			/// <summary>
			/// SE OBTIENE TODO EL MENU CON LAS MARCAS QUE CORRESPONDEN A UN PERFIL ESPECIFICO
			/// </summary>
			public const string SP_MENU_ITEMS = "SPGECO_ABM_Usu_Menu_x_Perfiles";
			/// <summary>
			/// SE OBTIENEN TODOS LOS PERFILES DE UN USUARIO
			/// </summary>
			public const string SP_USU_PERFILES = "SPGECO_Usu_Perfiles_x_Usu";
			/// <summary>
			/// Este SP hace predeterminado un perfil de usuario, para un usuario especifico.
			/// </summary>
			public const string SP_USU_PERFIL_DEFAULT = "SPGECO_Usu_Perfil_Usu_Default_update";
			/// <summary>
			/// SE OBTIENE EL MENU ESPECIFICO DEL USUARIO, SEGUN SU PERFIL         
			/// </summary>
			public const string SP_USU_MENU_PERSONAL = "SPGECO_Usu_Menu_x_Perfiles";
			/// <summary>
			/// SE DEVUELVE UNA LISTA DE USUARIOS EN FUNCION DEL FILTRO DE DATOS
			/// </summary>
			public const string SP_USU_FILTRO = "SPGECO_ABM_Usu_Usu_Lista";
			/// <summary>
			/// SE DEVUELVE LOS DATOS DEL USUARIO
			/// </summary>
			public const string SP_USU_DATO = "SPGECO_ABM_Usu_Usu_Datos";
			/// <summary>
			/// DEVUELVE TODOS LOS PERFILES EXISTENTES PERO SE DETALLA CUALES ESTAN ASIGNADOS Y CUAL ES EL DEFAULT.
			/// </summary>
			public const string SP_USU_PERFIL = "SPGECO_ABM_Usu_USU_PERFIL";
			/// <summary>
			/// DEVUELVE TODAS LAS ADMINISTRACIONES CON LA MARCA EN CUALES ESTA ASIGNADO.
			/// </summary>
			public const string SP_USU_ADM = "SPGECO_ABM_USU_USU_ADM";
			/// <summary>
			/// DEVUELVE TODOS LOS DERECHOS CON EL DETALLE DE LOS DERECHOS ASIGNADOS.
			/// </summary>
			public const string SP_USU_DER = "SPGECO_ABM_USU_USU_DER";

			#endregion

			#region Consultas de Cuenta Corriente

			public const string SP_CONS_CTACTE = "SPGECO_C_CtaCte";
			public const string SP_CONS_VENCIMIENTOS_CMP_SINPUTAR = "SPGECO_C_Vto";
			public const string SP_CONS_COMPROBANTES_TOT = "SPGECO_C_Comptes_Tot";
			public const string SP_CONS_COMPROBANTES_DET = "SPGECO_C_Comptes_Det";
			public const string SP_CONS_OPAGO_PROVEEDORES = "SPGECO_C_OP";
			public const string SP_CONS_OPAGO_PROVEEDORES_DET = "SPGECO_C_OP_d";
			public const string SP_CONS_RECEPCIONES_PROV = "SPGECO_C_RP";
			public const string SP_CONS_RECEPCIONES_PROV_DET = "SPGECO_C_RP_d";
			public const string SP_CONS_VENCIMIENTOS_POR_TIPO = "SPGECO_C_Vto_X_Tipos";
			public const string SP_CONS_CERT_NRNP = "SPGECO_C_Cert_NRNP";
			public const string SP_CONS_STOCK_LISTA = "SPGECO_STK_Lista";
			public const string SP_CONS_STOCK_VALOR_P = "SPGECO_STK_Valorizado_P";
			public const string SP_CONS_STOCK_VALOR_SEC = "SPGECO_STK_Valorizado_SEC";
			public const string SP_CONS_STOCK_VALOR_RUBG = "SPGECO_STK_Valorizado_RUBG";
			public const string SP_CONS_STOCK_VALOR_RUB = "SPGECO_STK_Valorizado_RUB";
			public const string SP_CONS_STOCK_VALOR_CTA = "SPGECO_STK_Valorizado_CTA";
			public const string SP_CONS_STOCK_COMP = "SPGECO_STK_Compensados";
			public const string SP_CONS_C_VTO_X_VE = "SPGECO_C_Vto_X_Ve";
			public const string SP_CONS_C_VTO_X_VE_RESUMEN = "SPGECO_C_Vto_X_Ve_Resumen";
			public const string SP_CONS_C_COMISIONES_VE = "SPGECO_C_Comisiones_Ve";
			public const string SP_CONS_C_COMISIONES_VE_RESUMEN = "SPGECO_C_Comisiones_Ve_Resumen";
			public const string SP_CONS_C_COMISIONES_RP = "SPGECO_C_Comisiones_Rp";
			public const string SP_CONS_C_COMISIONES_RP_RESUMEN = "SPGECO_C_Comisiones_Rp_Resumen";
			#endregion

			#region Certificados
			public const string SP_C_CERT_RETEN_GA = "SPGECO_C_Cert_Reten_GA";
			public const string SP_C_CERT_RETEN_GA_FROM_LIST = "SPGECO_C_Cert_Reten_GA_From_List";
			public const string SP_C_CERT_RETEN_IB = "SPGECO_C_Cert_Reten_IB";
			public const string SP_C_CERT_RETEN_IB_FROM_LIST = "SPGECO_C_Cert_Reten_IB_From_List";
			public const string SP_C_CERT_RETEN_IVA = "SPGECO_C_Cert_Reten_IVA";
			public const string SP_C_CERT_RETEN_IVA_FROM_LIST = "SPGECO_C_Cert_Reten_IVA_From_List";
			#endregion

			#region ABM
			public const string SP_ABM_P_LISTA = "SPGECO_ABM_P_Lista";
			public const string SP_ABM_P_DATOS = "SPGECO_ABM_P_Datos";

			public const string SP_ABM_CLI_LISTA = "SPGECO_ABM_Cli_Lista";
			public const string SP_ABM_CLI_Datos = "SPGECO_ABM_Cli_Datos";
			public const string SP_ABM_CLI_FP_Lista = "SPGECO_ABM_Cuenta_FP_Lista";
			public const string SP_ABM_CLI_FP_Datos = "SPGECO_ABM_Cuenta_FP_Datos";
			//
			public const string SP_ABM_CLI_CONTACTOS_Lista = "SPGECO_ABM_Cuenta_CONTACTOS_Lista";
			public const string SP_ABM_CLI_CONTACTOS_Datos = "SPGECO_ABM_Cuenta_CONTACTOS_Datos";
			public const string SP_ABM_CLI_OBS_Lista = "SPGECO_ABM_Cuenta_Obs_Lista";
			public const string SP_ABM_CLI_OBS_Datos = "SPGECO_ABM_Cuenta_Obs_Datos";
			public const string SP_ABM_CLI_NOTA_Lista = "SPGECO_ABM_Cuenta_Nota_Lista";
			public const string SP_ABM_CLI_NOTA_Datos = "SPGECO_ABM_Cuenta_Nota_Datos";

			public const string SP_ABM_PROV_LISTA = "SPGECO_ABM_Prov_Lista";
			public const string SP_ABM_PROV_DATOS = "SPGECO_ABM_Prov_Datos";
			public const string SP_ABM_PROV_FAMILIA_LISTA = "SPGECO_ABM_Prov_Familia_Lista";
			public const string SP_ABM_PROV_FAMILIA_DATOS = "SPGECO_ABM_Prov_Familia_Datos";

			public const string SP_ABM_CONFIRMAR = "SPGECO_ABM_Confirmar";

			public const string SP_ABM_SECTOR_LISTA = "SPGECO_ABM_Sectores_Lista";
			public const string SP_ABM_SECTOR_DATOS = "SPGECO_ABM_Sectores_Datos";
			public const string SP_ABM_SUB_SECTOR_LISTA = "SPGECO_ABM_Sub_Sectores_Lista";
			public const string SP_ABM_SUB_SECTOR_DATOS = "SPGECO_ABM_Sub_Sectores_Datos";
			public const string SP_ABM_RUBRO_LISTA = "SPGECO_ABM_Rubros_Lista";
			public const string SP_ABM_RUBRO_DATOS = "SPGECO_ABM_Rubros_Datos";

			public const string SP_ABM_MEDIOS_PAGOS_LISTA = "SPGECO_ABM_MediosPagos_Lista";
			public const string SP_ABM_MEDIOS_PAGOS_LISTA_2 = "SPGECO_ABM_MediosPagos_Lista_2";
			public const string SP_ABM_MEDIOS_PAGOS_DATOS = "SPGECO_ABM_MediosPagos_Datos";
			public const string SP_ABM_OPCION_CUOTA_LISTA = "SPGECO_ABM_MediosPagos_Cuotas_Lista";
			public const string SP_ABM_OPCION_CUOTA_DATOS = "SPGECO_ABM_MediosPagos_Cuotas_Datos";
			public const string SP_ABM_CUENTA_FIN_LISTA = "SPGECO_ABM_MediosPagos_Ctaf_Lista";
			public const string SP_ABM_CUENTA_FIN_DATOS = "SPGECO_ABM_MediosPagos_Ctaf_Datos";
			public const string SP_ABM_BANCO_LISTA = "SPGECO_ABM_Bancos_Lista";
			public const string SP_ABM_BANCO_DATOS = "SPGECO_ABM_Bancos_Datos";
			public const string SP_ABM_BCO_CH_LISTA = "SPGECO_ABM_BCO_CH_Lista";
			public const string SP_ABM_BCO_CH_LISTA_2 = "SPGECO_ABM_BCO_CH_Lista_2";
			public const string SP_ABM_GASTOS_LISTA = "SPGECO_ABM_Gastos_Lista";
			public const string SP_ABM_GASTOS_DATOS = "SPGECO_ABM_Gastos_Datos";

			public const string SP_ABM_VENDEDOR_LISTA = "SPGECO_ABM_Ve_Lista";
			public const string SP_ABM_VENDEDOR_DATO = "SPGECO_ABM_Ve_Datos";

			public const string SP_ABM_REPARTIDOR_LISTA = "SPGECO_ABM_RT_Lista";
			public const string SP_ABM_REPARTIDOR_DATO = "SPGECO_ABM_RT_Datos";

			public const string SP_ABM_ZONA_LISTA = "SPGECO_ABM_Zn_Lista";
			public const string SP_ABM_ZONA_DATO = "SPGECO_ABM_Zn_Datos";

			public const string SP_CCB_PLANCUENTAS_LISTA = "SPGECO_ABM_CCB_Lista";
			public const string SP_CCB_PLANCUENTAS_DATO = "SPGECO_ABM_CCB_Datos";

			public const string SP_ABM_GASTOS_PROY_LISTA = "SPGECO_ABM_Gastos_Proy_Lista";
			public const string SP_ABM_GASTOS_PROY_DATOS = "SPGECO_ABM_Gastos_Proy_Datos";
			#endregion

			#region Tipos
			public const string SP_TIPOS_NEGOCIO_LISTA = "SPGECO_Tipos_Negocios_Lista";
			public const string SP_ZONAS_LISTA = "SPGECO_Zonas_Lista";
			public const string SP_CONDICION_AFIP_LISTA = "SPGECO_Condiciones_AFIP_Lista";
			public const string SP_NATURALEZA_JURIDICA_LISTA = "SPGECO_Naturaleza_Juridicas_Lista";
			public const string SP_TIPO_DOCUMENTO_LISTA = "SPGECO_Tipos_Documentos_Lista";
			public const string SP_CONDICION_IB_LISTA = "SPGECO_Condiciones_IB_Lista";
			public const string SP_PROVINCIA_LISTA = "SPGECO_Provincias_Lista";
			public const string SP_PROVINCIA_DEPTOS_LISTA = "SPGECO_Provincias_Departamentos_Lista";
			public const string SP_TIPO_CUENTA_BCO_LISTA = "SPGECO_Tipos_Cuentas_BCO_Lista";
			public const string SP_LISTA_PRECIO = "SPGECO_LP_Lista";
			public const string SP_TIPO_CANAL_LISTA = "SPGECO_Tipos_Canales_Lista";
			public const string SP_VENDEDOR_LISTA = "SPGECO_Vendedores_Lista";
			public const string SP_REPARTIDOR_LISTA = "SPGECO_Repartidores_Lista";
			public const string SP_FINANCIEROS_LISTA = "SPGECO_Financieros_Lista";
			public const string SP_FINANCIEROS_RELA_LISTA = "SPGECO_Financieros_Rela_Lista";
			public const string SP_FORMA_PAGO_LISTA = "SPGECO_Formas_Pagos_Lista";
			public const string SP_TIPO_CONTACTO_LISTA = "SPGECO_Tipos_Contactos_Lista";
			public const string SP_TIPO_OBS_LISTA = "SPGECO_Tipos_Obs_Lista";
			public const string SP_TIPO_OPE_IVA = "SPGECO_Tipos_Ope_IVA";
			public const string SP_TIPO_PROV = "SPGECO_Tipos_Prov";
			public const string SP_TIPO_GASTO = "SPGECO_G_Cuentas_Lista";
			public const string SP_TIPO_RET_GAN = "SPGECO_Reten_GA";
			public const string SP_TIPO_RET_IB = "SPGECO_Reten_IB";
			public const string SP_TIPO_CUENTA_FIN_LISTA = "SPGECO_Tipos_Cuentas_Fin_Lista";
			public const string SP_TIPOS_MONEDA_LISTA = "SPGECO_Monedas";
			public const string SP_FINANCIERO_ESTADOS = "SPGECO_Financieros_Estados";
			public const string SP_CCB_CUENTA_LISTA = "SPGECO_CCB_Cuentas_Lista";
			public const string SP_TIPO_CUENTA_GASTO_LISTA = "SPGECO_Tipos_Cuentas_Gastos_Lista";
			public const string SP_OC_ESTADO_LISTA = "SPGECO_Estados_OC_Lista";
			public const string SP_TIPO_COMPROBANTE = "SPGECO_Tipos_Comprobantes";
			public const string SP_TIPO_TRIBUTO = "SPGECO_Tipos_Tributos";
			public const string SP_TIPO_DTOS_VALORIZA_RPR_LISTA = "SPGECO_Tipos_Dtos_Valoriza_RPR_Lista";
			public const string SP_TIPO_ORDEN_PAGO = "SPGECO_Tipos_Orden_Pagos";
			public const string SP_TIPO_TRANSFERENCIA = "SPGECO_Tipos_Transferencias";
			public const string SP_TIPO_CONCILIADO = "SPGECO_Tipos_Conciliados";
			public const string SP_TIPO_ANTICIPOS = "SPGECO_Tipos_Anticipos";
			public const string SP_TIPO_IMPUESTOS = "SPGECO_Tipos_Impuestos";
			public const string SP_TIPO_MOV_STK = "SPGECO_Tipos_Mov_Stk";
			public const string SP_INV_ESTADOS = "SPGECO_INV_Estados";
			public const string SP_INV_TIPOS = "SPGECO_INV_Tipos";
			public const string SP_TR_TIPOS = "SPGECO_TR_Tipos";
			#endregion

			public const string SP_G_MOVIMIENTOS = "SPGECO_G_Movimientos";
			public const string SP_SECTORES_LISTA = "SPGECO_Sectores_Lista";
			public const string SP_USUARIOS_LISTA = "SPGECO_Usuarios_Lista";

			public const string SP_ADMINISTRACIONES = "SPGECO_Administraciones";
			public const string SP_COMPTE_DATOS_PROV = "SPGECO_Compte_DatosProv";
			public const string SP_COMPTE_CARGA_RPR = "SPGECO_Compte_Carga_RPR";
			public const string SP_COMPTE_CARGA_A_CTA = "SPGECO_Compte_Carga_A_Cta";
			public const string SP_COMPTE_CARGA_CONFIRMA = "SPGECO_Compte_Carga_Confirma";
			public const string SP_COMPTE_VALORIZA_PENDIENTES = "SPGECO_Compte_Valoriza_Pendientes";
			public const string SP_COMPTE_VALORIZA_DETALLE_RPR = "SPGECO_Compte_Valoriza_Detalle_RPR";
			public const string SP_COMPTE_VALORIZA_DTOS = "SPGECO_Compte_Valoriza_Dtos";
			public const string SP_COMPTE_VALORIZA = "SPGECO_Compte_Valoriza";
			public const string SP_COMPTE_VALORIZA_COSTO_OC = "SPGECO_Compte_Valoriza_Costo_OC";
			public const string SP_COMPTE_ANULA_LISTA = "SPGECO_Compte_Anula_Lista";
			public const string SP_COMPTE_ANULA_A_CTA = "SPGECO_Compte_Anula_A_Cta";
			public const string SP_COMPTE_ANULA_CONFIRMA = "SPGECO_Compte_Anula_Confirma";
			public const string SP_COMPTE_CARGA_JBI = "SPGECO_Compte_Jbi";
			public const string SP_COMPTE_JBI_CONFIRMA = "SPGECO_Compte_Jbi_Confirma";
			public const string SP_COMPTE_VALORIZA_RPR = "SPGECO_Compte_Valoriza_RPR";
			public const string SP_COMPTE_VALORIZA_AGREGAR_PRODUCTO = "SPGECO_Compte_Valoriza_Agragar_Producto";
			public const string SP_COMPTE_VAL_LISTA = "SPGECO_Compte_Val_Lista";
			public const string SP_COMPTE_VAL = "SPGECO_Compte_Val";
			#region Asientos
			public const string SP_EJERCICIOS_LISTA = "SPGECO_Conta_Ejercicios";
			public const string SP_CONTA_USU_ASIENTOS = "SPGECO_Conta_Usu_Asientos";
			public const string SP_TIPO_ASIENTO = "SPGECO_Tipos_Asientos";
			public const string SP_CONTA_ASIENTOS_TMP = "SPGECO_Conta_Asiento_TMP_Lista";
			public const string SP_ASIENTO_TMP_PASA = "SPGECO_Conta_Asiento_TMP_Pasa";
			public const string SP_ASIENTO_TMP_DETALLE = "SPGECO_Conta_Asiento_TMP_Datos";

			public const string SP_CONTA_ASIENTOS_DEF = "SPGECO_Conta_Asiento_DEF_Lista";
			public const string SP_ASIENTO_DEF_DETALLE = "SPGECO_Conta_Asiento_DEF_Datos";
			public const string SP_ASIENTO_DETALLE_REPO = "SPGECO_Conta_Asiento_Repo";
			public const string SP_ASIENTO_LIBRO_DIARIO = "SPGECO_Conta_Libro_Diario";
			public const string SP_ASIENTO_LIBRO_DIARIO_RESUMEN = "SPGECO_Conta_Libro_Diario_Resumen";
			public const string SP_ASIENTO_AJUSTE_INFLACION = "SPGECO_Conta_Asiento_Ajuste_CCB_Lista";
			public const string SP_ASIENTO_AJUSTE_CCB = "SPGECO_Conta_Asiento_Ajuste_CCB";
			public const string SP_ASIENTO_AJUSTE_PG_CCB = "SPGECO_Conta_Asiento_PG_CCB_Lista";
			public const string SP_ASIENTO_AJUSTE_CONFIRMAR = "SPGECO_Conta_Asiento_Ajuste_Confirma";
			public const string SP_ASIENTO_AJUSTE_PG_CONFIRMAR = "SPGECO_Conta_Asiento_PG_Confirma";



            #endregion

            #region Libros Contables
            public const string SP_LIBRO_MAYOR_LISTA = "SPGECO_Conta_Libro_Mayor";
			public const string SP_BALANCE_SS_LISTA = "SPGECO_Conta_BSS";
			public const string SP_BALANCE_GR_LISTA = "SPGECO_Conta_BGRL";

			#endregion

			#region Pedido de Clientes
			public const string SP_PC_ESTADOS = "SPGECO_PC_Estados";
			public const string SP_PC_LISTA = "SPGECO_PC_lista";
			public const string SP_PC_LISTA_2 = "SPGECO_PC_lista_2";
			public const string SP_PC_DATOS = "SPGECO_PC_Datos";
			public const string SP_PC_PRODUCTOS = "SPGECO_PC_p";
			public const string SP_PC_CONFIRMA = "SPGECO_PC_Confirma";
			public const string SP_PC_CF = "SPGECO_PC_CF";
			public const string SP_PC_DIVIDE = "SPGECO_PC_Divide";
			#endregion

			#region Orden de Reparto
			public const string SP_OR_ESTADOS = "SPGECO_OR_Estados";
			public const string SP_OR_LISTA = "SPGECO_OR_lista";
			public const string SP_OR_PEDIDOS_EN_OR = "SPGECO_OR_d_PC";
			public const string SP_OR_CONFIRMA = "SPGECO_OR_Confirma";
			public const string SP_OR_AUT_ANALIZA = "SPGECO_OR_Aut_Analiza";
			public const string SP_OR_LISTA_BOX = "SPGECO_OR_Lista_BOX";
			public const string SP_OR_LISTA_RUBROS = "SPGECO_OR_Lista_Rubros";
			public const string SP_OR_LISTA_PRODUCTOS = "SPGECO_OR_LISTA_PRODUCTOS";
			public const string SP_OR_AEN_CURSO = "SPGECO_OR_AEnCurso";
			public const string SP_OR_CARRITO_VALIDA = "SPGECO_OR_Carrito_Valida";
			public const string SP_OR_CARRITO_CARGA = "SPGECO_OR_Carrito_Carga";
            public const string SP_OR_CARGA_CTL_SALIDA = "SPGECO_OR_CARGAR_Ctl_Salida";
			public const string SP_OR_VER_CTL_SALIDA = "SPGECO_OR_Ver_CTL_Salida";

            public const string SP_OR_CTL_SALIDA = "SPGECO_OR_CARGAR_Ctl_Salida";
			public const string SP_OR_A_CONSOLIDAR = "SPGECO_OR_AConsolidar";
			public const string SP_OR_ACONSOLIDAR_PC_DETALLE = "SPGECO_OR_AConsolidar_PC_d";
			public const string SP_OR_ACONSOLIDAR_CONTEOS = "SPGECO_OR_AConsolidar_Conteos";
			public const string SP_OR_PRECIOS_DIFERENTES = "SPGECO_OR_Precios_Diferentes";
			public const string SP_OR_PRECIOS_CAMBIA = "SPGECO_OR_Precios_Cambia";
			public const string SP_OR_SETEA = "SPGECO_OR_Setea";
			public const string SP_OR_D = "SPGECO_OR_d";
			#endregion

			#region ReporteLink
			public const string SP_REPO_INSERTAR = "SPGECO_REPO_ReporteLink_Insert";
			public const string SP_REPO_RESUELVE = "SPGECO_REPO_ReporteLink_ResuelveTodoEnUno";
			public const string SP_REPO_EXISTE = "SPGECO_REPO_ReporteLink_ExisteXCodigo";
            public const string SP_REPO_DELETE = "SPGECO_REPO_ReporteLink_EliminarExpirados";
            public const string SP_REPO_CONFIRMAR_DESCARGA = "SPGECO_REPO_ReporteLink_ConfirmarDescarga";
            public const string SP_REPO_REGISTRAR_FALLO = "SPGECO_REPO_ReporteLink_RegistrarFallo";

			#endregion

			public const string SP_RE_VALIDA = "SPGECO_RE_Valida";
			public const string SP_RE_CONFIRMAR = "SPGECO_RE_Confirmar";
			public const string SP_RE_LISTA = "SPGECO_RE_Lista";
			public const string SP_RE_DATOS = "SPGECO_RE_Datos";

			public const string SP_COMPTE_REPO_CAB = "SPGECO_Compte_REPO_Cab";
			public const string SP_COMPTE_REPO_IVA = "SPGECO_Compte_REPO_IVA";
			public const string SP_COMPTE_REPO_PER = "SPGECO_Compte_REPO_Per";

			#region PV
			public const string SP_PV_REMITO_REPO = "SPGECO_PV_REMITO_REPO";
			#endregion

			#region PEF
			public const string SP_PEF_CONFIRMAR = "SPGECO_PEF_Confirmar";
			public const string SP_PEF_DATOS = "SPGECO_PEF_Datos";
			public const string SP_PEF_LISTA = "SPGECO_PEF_Lista";
			#endregion

			#region FAL
			public const string SP_FAL_NO_PROCESADOS_C = "SPGECO_FAL_No_procesados_C";
			public const string SP_FAL_NO_PROCESADOS_D = "SPGECO_FAL_No_procesados_D";
			public const string SP_FAL_ULTIMA_FECHA = "SPGECO_FAL_Ultima_Fecha";
			public const string SP_FAL_CONFIRMAR = "SPGECO_FAL_Confirmar";
			public const string SP_FAL_CONSULTA = "SPGECO_FAL_Consulta";
			#endregion
		}

		public static class StoredFunctions
		{
			public const string FX_PASSWORD_ENCRIPTA = "dbo.sf_pass_e";
			public const string FX_PASSWORD_DESENCRIPTA = "dbo.sf_pass_d";

			public const string FX_PROD_COSTO = "dbo.SF_PCosto";
			public const string FX_PROD_PVTA_LISTA_BASE = "dbo.SF_PVta_Lista_Base";
			public const string FX_PROD_PVTA_LISTA_LINK = "dbo.SF_PVta_Lista_Link";
			public const string FX_PROD_PVTA_MARGEN = "dbo.SF_PVta_x_Mg";

			public const string FX_PROD_OFERTA = "dbo.SF_P_Oferta_PC";

        }
	}

}


