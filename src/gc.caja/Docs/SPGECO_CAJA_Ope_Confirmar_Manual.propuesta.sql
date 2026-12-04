/*
   GECO Caja | Propuesta para revisión de Carlos | 02/12/2026
   dbo.SPGECO_CAJA_Ope_Confirmar_Manual
   Referencia: definición de desarrollo de dbo.SPGECO_CAJA_Ope_Confirmar,
   SPGECO_CAJA_Ope_Calcula_Filas, catálogos manuales y SPGECO_IVA_V_D.

   Registración de un comprobante ya emitido: detalle, IVA, percepciones,
   cuenta corriente, vencimiento y traza de la operación en Caja.
   Se conserva el orden de los bloques, las temporales y la respuesta de Caja.
   La numeración, CAE/CAEA, controlador, stock, recibos y valores pertenecen
   a otros circuitos. Esta operación no los invoca.

   Acuerdos con Juan José:
   * Rechazar y avisar si ya existe el comprobante, incluso con datos idénticos.
   * Libro IVA del mes de carga (AAAAMM). Fecha fiscal y vencimiento: emisión.
   * Carlos definirá la clasificación de MA en los acumuladores del cierre.

   Antes de habilitar: en desarrollo falta MA en dbo.cajas_ope_tipos (FK real).
   En el bloque de cajas_ope se presenta una alternativa de traza con importes
   en cero. Carlos debe aprobarla o asignar las columnas de cierre y revisar
   los motivos propuestos para las familias FT/TK, ND y NC.
   La clave de ventas de esta base es (tco_id, cm_compte, cm_repetido).
   cm_compte incluye el PV; se buscan TODOS los repetidos. GECO opera aquí
   en el espacio de numeración del emisor de la base. Si la instalación aloja
   varios emisores con el mismo espacio, Carlos debe revisar la clave física.

   La API debe tomar cuenta y JSON del cálculo vigente de la sesión manual.
   @caja_id es el puesto operativo. @pv_manual es el talonario externo.
   @numero_manual es el componente numérico (1..8 dígitos), sin prefijo.
   El tipo y la letra se cotejan contra el catálogo vigente.
   La API debe invocar el SP sin transacción exterior, como una operación.
*/
CREATE PROCEDURE dbo.SPGECO_CAJA_Ope_Confirmar_Manual
    @caja_id          varchar(4),
    @usu_id           varchar(10),
    @adm_id           varchar(10),
    @lp_id            char(3),
    @caja_nro_proceso varchar(15),
    @caja_nro_cierre  int,
    @usu_id_autoriza  varchar(10) = NULL,
    @cta_id           varchar(10),
    @co_tipo          char(2) = 'MA',
    @tco_letra        varchar(1),
    @pv_manual        varchar(32),
    @tco_id           varchar(3),
    @numero_manual    varchar(32),
    @fecha_emision    date,
    @afip_id          char(2),
    @tdoc_id          varchar(2),
    @cta_documento    varchar(15),
    @cta_denominacion varchar(60),
    @cta_domicilio    varchar(80),
    @ve_id            varchar(2) = NULL,
    @json_p           varchar(max),
    @json_valores     varchar(max) = '[]',
    @json_cancela     varchar(max) = '[]',
    @json_union       varchar(max) = '[]',
    @json_subtotal    varchar(max),
    @json_sorteo      varchar(max) = '[]'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @hoy datetime = GETDATE(),
            @resultado smallint = 0, @resultado_msj nvarchar(2048) = N'OK',
            @resultado_id nvarchar(max), @cm_compte varchar(15), @cm_repetido char(1) = '0',
            @dia_movi varchar(15), @caja_nro_operacion int, @periodo char(6),
            @familia char(2), @mv_id char(2), @signo smallint,
            @total decimal(15,2), @saldo decimal(15,2), @ajuste decimal(15,2),
            @aux varchar(30), @orden int, @iva_alicuota decimal(10,2),
            @importe_aux decimal(15,2), @base_tot decimal(15,2), @base_iva decimal(15,2),
            @base decimal(15,2), @ajuste_acu decimal(15,2), @ajuste_base decimal(15,2),
            @ajuste_iva decimal(15,2);

    IF @@TRANCOUNT <> 0
    BEGIN
        SELECT CAST(-1 AS smallint) AS resultado, N'Invocar fuera de una transacción exterior.' AS resultado_msj,
               CAST(NULL AS nvarchar(max)) AS resultado_id;
        RETURN;
    END;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF ISNULL(@co_tipo,'') <> 'MA'
            THROW 51000, N'La operación debe ser MA.', 1;
        IF @fecha_emision IS NULL OR @fecha_emision NOT BETWEEN DATEADD(day,-21,CONVERT(date,@hoy)) AND CONVERT(date,@hoy)
            THROW 51000, N'La fecha de emisión debe estar entre hoy y los 21 días anteriores.', 1;
        IF ISNULL(DATALENGTH(@pv_manual),0) <> 4 OR @pv_manual COLLATE Latin1_General_100_BIN2 LIKE '%[^0-9]%'
           OR @pv_manual = @caja_id OR ISNULL(DATALENGTH(@numero_manual),0) NOT BETWEEN 1 AND 8
           OR @numero_manual COLLATE Latin1_General_100_BIN2 LIKE '%[^0-9]%'
           OR ISNULL(TRY_CONVERT(int,@numero_manual),0) < 1
            THROW 51000, N'Verifique el PV del talonario y el número externo.', 1;
        SET @cm_compte = @pv_manual + '-' + RIGHT('00000000' + @numero_manual,8);
        SET @periodo = CONVERT(char(6),@hoy,112);

        -- Cada valor debe ser un array JSON. El cálculo se transmite literalmente.
        IF EXISTS (SELECT 1 FROM (VALUES (@json_p),(@json_subtotal),(@json_valores),
                    (@json_cancela),(@json_union),(@json_sorteo)) j(doc)
                   WHERE ISNULL(ISJSON(j.doc),0) <> 1 OR
                     LEFT(LTRIM(REPLACE(REPLACE(REPLACE(j.doc,CHAR(9),' '),CHAR(10),' '),CHAR(13),' ')),1) <> '[')
            THROW 51000, N'El formato de los bloques JSON es inválido.', 1;
        IF EXISTS (SELECT 1 FROM OPENJSON(@json_valores) UNION ALL SELECT 1 FROM OPENJSON(@json_cancela)
                   UNION ALL SELECT 1 FROM OPENJSON(@json_union) UNION ALL SELECT 1 FROM OPENJSON(@json_sorteo))
            THROW 51000, N'Valores, cancelaciones, uniones y sorteos deben venir vacíos para MA.', 1;
        IF EXISTS (SELECT 1 FROM OPENJSON(@json_p) WHERE type <> 5
                   UNION ALL SELECT 1 FROM OPENJSON(@json_subtotal) WHERE type <> 5)
            THROW 51000, N'El cálculo debe contener filas de objetos.', 1;
            SELECT * Into #det
            FROM OPENJSON(@json_p)
            WITH(p_id varchar (10) '$.p_id',
                p_id_barrado varchar (30) '$.p_id_barrado',
                p_desc varchar (80) '$.p_desc',
                p_pcosto decimal(15,3) '$.p_pcosto',
                p_pcosto_repo decimal(15,3) '$.p_pcosto_repo',
                in_alicuota decimal(5,2) '$.in_alicuota',
                p_in decimal(15,2) '$.p_in',
                iva_situacion char (1) '$.iva_situacion',
                iva_alicuota decimal(5,2) '$.iva_alicuota',
                p_iva decimal(15,2) '$.p_iva',
                po bit '$.po',
                po_limite int '$.po_limite',
                p_pneto decimal(25,10) '$.p_pneto',
                p_margen_imp decimal(15,2) '$.p_margen_imp',
                p_margen_vig decimal(15,2) '$.p_margen_vig',
                p_pvta decimal(15,2) '$.p_pvta',
                lp_prevision_tot decimal(15,2) '$.lp_prevision_tot',
                lp_prevision_pin decimal(15,2) '$.lp_prevision_pin',
                cantidad_tot decimal(15,3) '$.cantidad_tot',
                p_pvta_tot decimal(15,2) '$.p_pvta_tot',
                bultos int '$.bultos',
                cm_gravado  decimal(15,2) '$.cm_gravado',
                cm_no_gravado decimal(15,2) '$.cm_no_gravado',
                cm_exento decimal(15,2) '$.cm_exento',
                cm_iva decimal(15,2) '$.cm_iva',
                cm_ii decimal(15,2) '$.cm_ii',
                cm_dto decimal(15,2) '$.cm_dto',
                cm_dto_porc decimal(15,2) '$.cm_dto_porc',

                cta_id varchar (8) '$.cta_id',
                pre_id varchar (50) '$.pre_id',
                cpf_nro varchar (50) '$.cpf_nro',

                cmb_p_id varchar (10) '$.cmb_p_id',
                cmb char (1) '$.cmb',
                cmb_id varchar (6) '$.cmb_id',
                cmb_dto decimal(15,2) '$.cmb_dto',
                cmb_cant decimal(15,3) '$.cmb_cant',
                cmb_desc varchar (25) '$.cmb_desc',
                barre char (1) '$.barre',
                item int '$.item'
                )

            SELECT * Into #sub
            FROM OPENJSON(@json_subtotal)
            WITH(orden smallint '$.orden',
                 tipo char(2) '$.tipo',
                 concepto varchar(60) '$.concepto',
                 base decimal(15,2) '$.base',
                 alicuota decimal(6,2) '$.alicuota',
                 importe decimal(15,2) '$.importe',
                 id_aux varchar(10) '$.id_aux',
                 barre char(1) '$.barre'
                )

        create Table #iva
        (alicuota_iva decimal(15,2),
        cmi_importe decimal(15,2),
        cmi_importe_no_gravado decimal(15,2),
        cmi_importe_gravado decimal(15,2),
        cmi_importe_iva decimal(15,2),
        cmi_importe_exento decimal(15,2),
        cmi_ajuste_base decimal(15,2),
        cmi_ajuste_iva decimal(15,2),
        barre char(1)
        )
        IF NOT EXISTS (SELECT 1 FROM #det) OR NOT EXISTS (SELECT 1 FROM #sub)
            THROW 51000, N'Falta el cálculo del detalle o de los subtotales.', 1;
        IF EXISTS (SELECT 1 FROM #det WHERE item IS NULL OR item < 1 OR NULLIF(TRIM(p_desc),'') IS NULL
                   OR ISNULL(cantidad_tot,0) <= 0 OR p_pvta_tot IS NULL OR iva_alicuota IS NULL
                   OR cm_gravado IS NULL OR cm_no_gravado IS NULL OR cm_exento IS NULL OR cm_iva IS NULL
                   OR cm_ii IS NULL OR cta_id IS NULL OR cta_id <> @cta_id)
           OR EXISTS (SELECT item FROM #det GROUP BY item HAVING COUNT(*) > 1)
            THROW 51000, N'El detalle calculado está incompleto o pertenece a otra cuenta.', 1;
        IF (SELECT COUNT(*) FROM #sub WHERE tipo='SU') <> 1
           OR EXISTS (SELECT 1 FROM #sub WHERE orden IS NULL OR importe IS NULL OR tipo IS NULL
                      OR tipo NOT IN ('SU','CO','RE','PE') OR
                      (tipo='PE' AND (NULLIF(TRIM(id_aux),'') IS NULL OR base IS NULL OR alicuota IS NULL)))
           OR EXISTS (SELECT orden FROM #sub GROUP BY orden HAVING COUNT(*) > 1)
           OR (SELECT SUM(p_pvta_tot) FROM #det) <> (SELECT importe FROM #sub WHERE tipo='SU')
            THROW 51000, N'Los subtotales del cálculo son inválidos o no corresponden al detalle.', 1;
        SELECT @total=SUM(importe), @ajuste=SUM(CASE WHEN tipo='RE' THEN importe ELSE 0 END) FROM #sub;
        IF @total <= 0 THROW 51000, N'El total calculado debe ser positivo antes del signo del tipo.', 1;
        UPDATE #sub SET barre = CASE WHEN tipo IN ('CO','RE') THEN 'S' ELSE 'N' END;

        -- IVA por alícuota y distribución de bonificaciones/recargos del SP original.
            Insert #iva
            select iva_alicuota,
                0,
                Isnull(sum(cm_no_gravado), 0),
                Isnull(sum(cm_gravado), 0),
                Isnull(sum(cm_iva), 0),
                Isnull(sum(cm_exento), 0),
                0,
                0,
                'N'
            From #det
            Group by iva_alicuota

            While Exists (select 1 from #sub where tipo in ('CO','RE') and barre = 'S')
            Begin
                Select @orden = min (orden) From #sub where tipo in ('CO','RE') and barre = 'S'
                Select @importe_aux = 0
                Select @importe_aux = importe from #sub where orden = @orden and barre = 'S'

                Select @base_tot = sum(cmi_importe_iva + cmi_ajuste_iva + cmi_importe_gravado + cmi_importe_no_gravado + cmi_importe_exento + cmi_ajuste_base ) from #iva
                Select @ajuste_acu = 0
                update #iva
                set barre = 'S'

                While Exists (select 1 from #iva where barre = 'S')
                Begin
                    select @ajuste_iva = 0 , @ajuste_base = 0
                    select @iva_alicuota = min(alicuota_iva) from #iva where barre = 'S'
                    select @base_iva = (cmi_importe_iva + cmi_ajuste_iva ), @base = (cmi_importe_gravado + cmi_importe_no_gravado + cmi_importe_exento + cmi_ajuste_base ) from #iva where alicuota_iva = @iva_alicuota and barre = 'S'

                    select @aux = convert(varchar, (@base_iva * @importe_aux / @base_tot) -  (SIGN((@base_iva * @importe_aux / @base_tot)) * FLOOR(ABS((@base_iva * @importe_aux / @base_tot)))))

                    If convert(smallint, substring(@aux,5,1)) >= 6
                    Begin
                        Select @ajuste_iva =  Round( @base_iva * @importe_aux / @base_tot,2,1)
                    End
                    Else
                    Begin
                        Select @ajuste_iva =  Round( @base_iva * @importe_aux / @base_tot,2)
                    End

                    If @iva_alicuota = 0
                    Begin
                        Select @ajuste_base =  Round( @base * @importe_aux/ @base_tot, 2)
                    End
                    Else
                    Begin
                        Select @ajuste_base =  Round(  ( @base_iva * @importe_aux / @base_tot    ) / (@iva_alicuota / 100 ), 2)
                    End

                    Select @ajuste_acu = @ajuste_acu + @ajuste_iva + @ajuste_base

                    If (select count(*) from #iva where barre = 'S') = 1
                    Begin
                        If @ajuste_acu <> @importe_aux
                        Begin
                            Select @ajuste_base = @ajuste_base + (@importe_aux - @ajuste_acu)
                        End
                    End

                    Update #iva
                    set barre = 'N',
                        cmi_ajuste_iva = cmi_ajuste_iva + @ajuste_iva,
                        cmi_ajuste_base = cmi_ajuste_base + @ajuste_base
                    Where alicuota_iva = @iva_alicuota

                End

                Update #sub
                set barre = 'N'
                Where orden = @orden
            End

        BEGIN TRANSACTION;
        SELECT @dia_movi=dia_movi
        FROM dbo.cajas WITH (UPDLOCK,HOLDLOCK)
        WHERE caja_id=@caja_id AND adm_id=@adm_id AND usu_id=@usu_id AND caja_activa='N'
          AND caja_estado='A' AND caja_habilitadas='S'
          AND caja_nro_proceso=@caja_nro_proceso AND caja_nro_cierre=@caja_nro_cierre;
        IF NULLIF(TRIM(@dia_movi),'') IS NULL
            THROW 51000, N'La caja operativa, el usuario, el proceso o el cierre cambiaron.', 1;

        SELECT @familia=t.tco_tipo FROM dbo.cajas p WITH (HOLDLOCK)
        JOIN dbo.cajas_numeraciones n WITH (HOLDLOCK) ON n.caja_id=p.caja_id
        JOIN dbo.tipos_comprobantes t WITH (HOLDLOCK) ON t.tco_id=n.tco_id
        WHERE p.adm_id=@adm_id AND p.caja_id=@pv_manual AND t.tco_id=@tco_id AND t.tco_letra=@tco_letra;
        IF @familia IS NULL OR @familia NOT IN ('FT','TK','ND','NC')
            THROW 51000, N'El PV, tipo o letra no son válidos para este comprobante.', 1;

        -- La PK permite cm_repetido distintos; la regla MA rechaza cualquiera.
        IF EXISTS (SELECT 1 FROM dbo.comptes_vtas WITH (UPDLOCK,HOLDLOCK)
                   WHERE tco_id=@tco_id AND cm_compte=@cm_compte)
            THROW 51001, N'Comprobante duplicado: el tipo y número ya están registrados.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.clientes WITH (HOLDLOCK) WHERE cta_id=@cta_id AND ctac_habilitada='S')
           AND NOT EXISTS (SELECT 1 FROM dbo.proveedores WITH (HOLDLOCK) WHERE cta_id=@cta_id AND ctap_habilitada='S')
            THROW 51000, N'La cuenta seleccionada no está habilitada.', 1;

        IF EXISTS (SELECT 1 FROM dbo.comptes_vtas_iva_mensual WITH (UPDLOCK,HOLDLOCK) WHERE periodo>=@periodo)
            THROW 51000, N'El período IVA de la carga ya está cerrado.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.cajas_ope_tipos WITH (HOLDLOCK) WHERE co_tipo=@co_tipo)
            THROW 51000, N'Falta habilitar MA en el catálogo de operaciones de Caja.', 1;

        -- Motivos tomados de las ramas de venta y de ajustes por conceptos del confirmador original.
        SELECT @mv_id=CASE @familia WHEN 'NC' THEN 'CB' WHEN 'ND' THEN 'DP' ELSE 'FV' END,
               @signo=CASE @familia WHEN 'NC' THEN -1 ELSE 1 END;
        SELECT @caja_nro_operacion=ISNULL(MAX(caja_nro_operacion),0)+1 FROM dbo.cajas_ope WITH (UPDLOCK,HOLDLOCK)
        WHERE caja_nro_proceso=@caja_nro_proceso AND caja_nro_cierre=@caja_nro_cierre;

        -- LIBRO IVA. Escritura directa de los mismos cuatro destinos del confirmador.
        INSERT dbo.comptes_vtas
            (tco_id,cm_compte,cm_repetido,cm_compte_hasta,dia_movi,afip_id,adm_id,cta_id,mon_codigo,mv_id,
             usu_id,tdoc_id,cm_cuit,cm_nombre,cm_domicilio,cm_fecha,cm_libro_iva,cm_gravado,cm_no_gravado,
             cm_exento,cm_dto,cm_dto_porc,cm_ii,cm_iva,cm_percepciones,cm_total,cm_compte_obs,
             cm_controlador_fiscal,cm_percep_imp_nacionales,cm_percep_imp_municipales,cm_ib,
             cm_cae,cm_cae_vto,cm_caea_procesado,cm_fecha_carga,caja_nro_proceso,caja_nro_cierre,caja_id,lp_id,ve_id)
        SELECT @tco_id,@cm_compte,@cm_repetido,@cm_compte,@dia_movi,@afip_id,@adm_id,@cta_id,'PES',@mv_id,
               @usu_id,@tdoc_id,@cta_documento,@cta_denominacion,@cta_domicilio,@fecha_emision,@periodo,
               SUM(CASE WHEN alicuota_iva>0 THEN cmi_importe_gravado+cmi_ajuste_base ELSE 0 END)*@signo,
               SUM(CASE WHEN alicuota_iva=0 AND cmi_importe_no_gravado<>0 THEN cmi_importe_no_gravado+cmi_ajuste_base ELSE 0 END)*@signo,
               SUM(CASE WHEN alicuota_iva=0 AND cmi_importe_exento<>0 THEN cmi_importe_exento+cmi_ajuste_base ELSE 0 END)*@signo,
               -@ajuste*@signo, CASE WHEN @ajuste=0 THEN 0 ELSE ROUND(-100.0*@ajuste/(@total-@ajuste),2) END,
               (SELECT SUM(cm_ii) FROM #det)*@signo, SUM(cmi_importe_iva+cmi_ajuste_iva)*@signo,
               ISNULL((SELECT SUM(importe) FROM #sub WHERE tipo='PE'),0)*@signo, @total*@signo,'','N',
               ISNULL((SELECT SUM(importe) FROM #sub WHERE tipo='PE' AND id_aux='IV'),0)*@signo,
               ISNULL((SELECT SUM(importe) FROM #sub WHERE tipo='PE' AND id_aux<>'IV'),0)*@signo,
               @cta_documento,NULL,NULL,'S',@hoy,@caja_nro_proceso,@caja_nro_cierre,@caja_id,@lp_id,@ve_id
        FROM #iva;

        INSERT dbo.comptes_vtas_iva
            (tco_id,cm_compte,cm_repetido,alicuota_iva,cmi_importe,cmi_importe_no_gravado,
             cmi_importe_gravado,cmi_importe_iva,cmi_importe_exento)
        SELECT @tco_id,@cm_compte,@cm_repetido,alicuota_iva,cmi_importe*@signo,
               (cmi_importe_no_gravado+CASE WHEN cmi_importe_no_gravado<>0 THEN cmi_ajuste_base ELSE 0 END)*@signo,
               (cmi_importe_gravado+CASE WHEN cmi_importe_gravado<>0 THEN cmi_ajuste_base ELSE 0 END)*@signo,
               (cmi_importe_iva+cmi_ajuste_iva)*@signo,
               (cmi_importe_exento+CASE WHEN cmi_importe_exento<>0 THEN cmi_ajuste_base ELSE 0 END)*@signo
        FROM #iva;

        INSERT dbo.comptes_vtas_per (tco_id,cm_compte,cm_repetido,imp_id,base,ali,percepcion)
        SELECT @tco_id,@cm_compte,@cm_repetido,id_aux,base*@signo,alicuota,importe*@signo
        FROM #sub WHERE tipo='PE';

        INSERT dbo.comptes_vtas_d
            (tco_id,cm_compte,cm_repetido,cmd_item,cm_hoja,p_id,p_desc,cmd_cantidad,cmd_pcosto,
             cmd_dto_porc,cmd_dto,in_alicuota,cmd_in,iva_situacion,iva_alicuota,cmd_iva,cmd_pneto,
             cmd_mgn_imp,cmd_mgn,cmd_pvta,cmd_piva,cmd_oferta,cmd_cmb,cmd_cmb_id,cmd_cmb_dto,cmd_cmb_cant,cmd_cmb_desc)
        SELECT @tco_id,@cm_compte,@cm_repetido,item,1,p_id,p_desc,cantidad_tot*@signo,p_pcosto,cm_dto_porc,
               cm_dto,in_alicuota,p_in,iva_situacion,iva_alicuota,p_iva,CONVERT(decimal(15,3),ROUND(p_pneto,3,1)),
               0,0,p_pvta,'S',CASE WHEN po=1 THEN 'S' ELSE 'N' END,CASE WHEN cmb='S' THEN 'S' ELSE 'N' END,
               ISNULL(cmb_id,''),ISNULL(cmb_dto,0),ISNULL(cmb_cant,0),TRIM(cmb_desc)
        FROM #det;

        -- OPERACIÓN DE CAJA. Alternativa de revisión: traza con MA y acumuladores en cero.
        -- Carlos define si corresponde distribuir el importe en alguna columna del cierre.
        INSERT dbo.cajas_ope
            (caja_nro_proceso,caja_nro_cierre,caja_nro_operacion,caja_id,co_operacion_dia,co_tipo,
             co_fecha,co_anulado,lp_id,lp_porc_dto,tco_id,cm_compte,cm_compte_hasta,
             co_facturacion,co_ctacte,co_cobranza,co_cobranza_dif,co_nota_credito,co_creditos_gen,
             co_creditos_usados,co_nota_debito_prov,co_devolucion_dinero,co_vuelto_up,co_ingresos,
             cta_id,co_pd_pend,usu_id_autoriza)
        VALUES (@caja_nro_proceso,@caja_nro_cierre,@caja_nro_operacion,@caja_id,1,@co_tipo,
                @hoy,'N',@lp_id,0,@tco_id,@cm_compte,@cm_compte,
                0,0,0,0,0,0,0,0,0,0,0,@cta_id,'N',@usu_id_autoriza);

        -- CUENTA CORRIENTE. El saldo sigue el orden de registración del día operativo.
        SELECT @saldo=ISNULL(SUM(cc_debe-cc_haber),0)
        FROM dbo.ctacte WITH (UPDLOCK,HOLDLOCK) WHERE cta_id=@cta_id;
        INSERT dbo.ctacte
            (cta_id,dia_movi,tco_id,cm_compte,cc_fecha,cc_concepto,cc_debe,cc_haber,cc_saldo,usu_id)
        VALUES (@cta_id,@dia_movi,@tco_id,@cm_compte,@hoy,'',
                CASE WHEN @signo=1 THEN @total ELSE 0 END,
                CASE WHEN @signo=-1 THEN @total ELSE 0 END,@saldo+@total*@signo,@usu_id);

        INSERT dbo.ctacte_vto
            (cta_id,dia_movi,tco_id,cm_compte,cm_compte_cuota,cv_fecha_vto,cv_importe,cv_importe_ori,
             cv_estado,cv_fecha_carga,cv_concepto,ve_id,ccb_id)
        VALUES (@cta_id,@dia_movi,@tco_id,@cm_compte,1,@fecha_emision,@total*@signo,@total*@signo,
                NULL,@hoy,'',NULL,NULL);

        SET @resultado_id=(SELECT @tco_letra AS tco_letra,@tco_id AS tco_id,@cm_compte AS cm_compte,
                                  @cm_repetido AS cm_repetido FOR JSON PATH, INCLUDE_NULL_VALUES);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        SET @resultado=-1;
        SET @resultado_id=NULL;
        SET @resultado_msj=CASE WHEN ERROR_NUMBER()=51001 THEN
            CONCAT(N'Comprobante duplicado: tipo ',@tco_id,N', número ',@cm_compte,N'.')
            ELSE ERROR_MESSAGE() END;
    END CATCH;

    SELECT @resultado AS resultado,@resultado_msj AS resultado_msj,@resultado_id AS resultado_id;
END;
GO
/*
   Controles para la homologación con Carlos
   1. FT y ND generan debe; NC genera haber y vencimiento acreedor. Comprobar
      las familias habilitadas por PV, incluido el tratamiento de FCE 031.
   2. Verificar el libro con SPGECO_IVA_V_D por mes de carga y el vencimiento
      por fecha de emisión. Ejemplo: emisión 30/11 y carga 02/12 -> 202612.
   3. Comparar con el resumen que vio el operador: dos alícuotas, un no gravado,
      percepciones y un ajuste negativo; conservar el signo de cada concepto.
      Por indicación de Juan José se conserva el mapeo de cm_percep_imp_municipales
      (id_aux distinto de IV). Revisarla con el reporte para percepciones IB.
   4. Repetir tipo y número desde otra caja o cuenta y en dos sesiones
      simultáneas. Debe quedar una sola alta y un rechazo explícito.
   5. Forzar un error al grabar el vencimiento en una base de pruebas:
      deben revertirse IVA, detalle, movimiento de Caja y cuenta corriente.
   6. Acordar clasificación MA, motivos y el tratamiento del estado CAEA para
      documentos externos. Verificar el cierre con y sin un MA del mismo día.
*/
