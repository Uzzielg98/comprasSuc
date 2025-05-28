using ComprasPlaza.Modals;
using Newtonsoft.Json;
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.App_Code
{
    public class Repository
    {
        public static Respuesta getProveedores()
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                string claves = ConfigurationSettings.AppSettings["CVE_PROVEEDORES"].ToString();

                string[] arr_claves = claves.Split(',');

                string sql = "";

                foreach (string cve in arr_claves)
                {
                    sql += "'" + cve + "',";
                }
                sql = sql.Substring(0, sql.Length - 1);


                strCon.Append($@"SELECT RTRIM(LTRIM(proveedor)) AS Clave, 
                                       RTRIM(LTRIM(nom)) AS Valor  
                                 FROM cprprv 
                                        WHERE proveedor IN ({sql})
                                 ORDER BY nom");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getArticulos(string sAlmacen)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT RTRIM(LTRIM(UPPER(I.cve_lar))) AS Codigo,
                                       RTRIM(LTRIM(I.art)) AS Art, 
                                       RTRIM(LTRIM(I.des1)) AS Des1, 
	                                   A.precio_vta1 AS PrecioPza, 
	                                   A.precio_vta3 as PrecioCaja, 
	                                   A.FAC_COSTO AS FacCosto, 
                                       V.UDS_ENT,
		                               V.fac_ent_sal,
	                                   LTRIM(RTRIM(A.imp1)) as Imp, 
	                                   S.c_TasaOCuota_1, 
	                                   S.c_TasaOCuota_2,
                                        des_pro_adi0,
										des_pro_adi1,
										des_pro_adi2,
										des_pro_adi3 
                                FROM inviar I 
	                                INNER JOIN invart A ON I.art=A.art
                                    INNER JOIN INVARS V ON I.art = V.CVE_ART
	                                INNER JOIN comimp_sat S ON A.imp1 = S.clave
                                where I.status = '00' AND A.status = '00' AND A.ALM = '{sAlmacen}' and sub_alm = '{sAlmacen}V' and Clasif NOT in ('I','O')");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }
        public DataTable GetArticulosDTOld(string sAlmacen, string SArt)
        {
            DataTable DtDat = new DataTable();
            string SSql = "";
            string SWhere = "";
            string SCondicion = "";
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                string[] SDesArt = SArt.Split(' ');
                for (int IArr = 0; IArr <= SDesArt.Length - 1; IArr++)
                {
                    SCondicion += "I.des1 like '%" + SDesArt[IArr].ToString().Trim() + "%' AND ";
                }

                SCondicion = SCondicion.Substring(0, SCondicion.Length - 4);

                SSql = "SELECT RTRIM(LTRIM(I.cve_lar)) AS Codigo, ";
                SSql += "RTRIM(LTRIM(I.art)) AS Art, ";
                SSql += "RTRIM(LTRIM(I.des1)) AS Des1, ";
                SSql += "A.precio_vta1 AS PrecioPza, ";
                SSql += "A.precio_vta3 as PrecioCaja, ";
                SSql += "A.FAC_COSTO AS FacCosto, ";
                SSql += "V.UDS_ENT, ";
                SSql += "V.fac_ent_sal, ";
                SSql += "LTRIM(RTRIM(A.imp1)) as Imp, ";
                SSql += "S.c_TasaOCuota_1, ";
                SSql += "S.c_TasaOCuota_2, ";
                SSql += "des_pro_adi0, ";
                SSql += "des_pro_adi1, ";
                SSql += "des_pro_adi2, ";
                SSql += "des_pro_adi3 ";
                SSql += "FROM inviar I ";

                SSql += "INNER JOIN invart A ON I.art = A.art ";
                SSql += "INNER JOIN INVARS V ON I.art = V.CVE_ART ";

                SSql += "INNER JOIN comimp_sat S ON A.imp1 = S.clave ";
                SSql += "where I.status = '00' AND A.status = '00' AND A.ALM =  '" + sAlmacen + "' and sub_alm = '" + sAlmacen + "V' and Clasif NOT in ('I', 'O') ";

                SWhere = "(" + SCondicion + ")";
                if (!string.IsNullOrEmpty(SWhere))
                {
                    SSql += " AND " + SWhere;
                }

                DtDat = db.GetQuery(SSql);
            }
            catch (Exception ex)
            {

            }
            return DtDat;
        }
        public DataTable GetTipoGasto()
        {
            string SSql = "";
            DataTable DtDat = new DataTable();
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                SSql = "exec CP_GetTipoGasto";
                DtDat = db.GetQuery(SSql);
            }
            catch (Exception ex)
            {

            }
            return DtDat;
        }
        public DataTable GetEvidenciaGasto(int IIdCom)
        {
            string SSql = "";
            DataTable DtDat = new DataTable();
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                SSql = "exec CP_GetEvidenciaGasto " + IIdCom.ToString() + "";
                DtDat = db.GetQuery(SSql);
            }
            catch (Exception ex)
            {

            }
            return DtDat;
        }
        public int InsGasto(string SAlm, int IIdCom, string SFecCom, string SUsuReg, decimal DImpGas, string SEstGas, string STipGas,
            string SNomDoc)
        {
            int IReg = 0;
            string SSql = "";
            DataTable DtDat = new DataTable();
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                SSql = "exec CP_InsGasto '" + SAlm + "', " + IIdCom.ToString() + ", '" + SFecCom + "', '" + SUsuReg + "', " + DImpGas.ToString() + ", '" + SEstGas + "', '" + STipGas + "', '" + SNomDoc + "'";
                DtDat = db.GetQuery(SSql);
                if (DtDat == null || DtDat.Rows.Count <= 0) { return 0; }
                IReg = int.Parse(DtDat.Rows[0]["LastId"].ToString());

            }
            catch (Exception ex)
            {

            }
            return IReg;
        }

        public static Respuesta getCompetencias()
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT Id_Competencia AS Clave, 
	                                    RTRIM(LTRIM(NombreCompetencia)) AS Valor 
                                FROM tc_Competencia Order by 2");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getCompetenciasTabla()
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT Id_Competencia AS Clave, 
	                                    RTRIM(LTRIM(NombreCompetencia)) AS NombreCompetencia, RazonSocialCompetencia as RazonSocial, RFC 
                                FROM tc_Competencia Order by 2");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getInfoReporte(string suc)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT
	                                (SELECT TOP 1 des FROM comsuc WHERE suc = '{suc}') AS Sucursal,
	                                (SELECT TOP 1 cve AS Alm FROM invsas WHERE alm = '{suc}' and SUBSTRING(cve, 4, 1) = 'V') AS Alm_cve,
                                    (SELECT TOP 1 des AS Alm_des FROM invsas WHERE alm = '{suc}' and SUBSTRING(cve, 4, 1) = 'V') AS Alm_des,
	                                (SELECT TOP 1 RTRIM(Calle)+', '+ RTRIM(NumeroExterior)+', '+  RTRIM(Municipio)+', '+ RTRIM(Estado) FROM bocfdsucursal WHERE Sucursal = '{suc}') AS Alm_dir");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getSucCompetencia(string id_competencia)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT Id_SucursalCompetencia AS Clave, 
	                                   RTRIM(LTRIM(NombreSucursal)) AS Valor 
                                FROM tc_SucursalCompetencia
                                       WHERE Id_Competencia = {id_competencia}");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getSucursalesCompetenciaTabla(string id_competencia)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"Select * from tc_sucursalcompetencia WHERE Id_Competencia = {id_competencia}");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getCompetenciaExist(string id_competencia)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"select RFC from tc_Competencia WHERE Id_Competencia = {id_competencia}");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta addComprasPlaza(string alm, string proveedor, string id_sucComp, string tipoComp,
                                                string noComprobante, string ext_archivo, string usuario, List<VW_Tabla> lista,
                                                decimal DPorDescuento)
        {
            Respuesta res = new Respuesta();

            StringBuilder sqlHdr = new StringBuilder();
            StringBuilder sqlDet = new StringBuilder();

            int r_par = 0;
            foreach (VW_Tabla i in lista)
            {
                string empaque = "";
                if (i.Empaque == "Pieza")
                    empaque = "PZA";
                else
                    empaque = "CJA";

                //Modificacion by JC 17/01/2024
                sqlDet.Append($@"
                    INSERT INTO TD_ComprasPlaza(IdCompra,Alm,art,TipoCompra,EmpaqueCompra,
							CantidadComprada,PrecioUnitario,ImporteIeps,ImporteIva,ImporteTotal,EstatusArtCompra,TipoImpuesto,r_par, p_des_pro_adi0, p_des_pro_adi1, p_des_pro_adi2, p_des_pro_adi3)
					VALUES (@ID_COMPRA,'{alm}','{i.Clave}','{i.TipoCompra[0]}','{empaque}',{i.Comprado},{i.PrecioUniSin},
                            {i.Ieps},{i.Iva},{i.Total},'A','{i.TipoImpuesto}',{r_par}, {i.p_des_pro_adi0}, {i.p_des_pro_adi1}, {i.p_des_pro_adi2}, {i.p_des_pro_adi3})
                    ");
                r_par++;
            }

            sqlHdr.Append($@"
                        BEGIN TRANSACTION
                        BEGIN TRY

                            DECLARE @ID_COMPRA INT

                            INSERT INTO TH_ComprasPlaza(Alm,Proveedor,Id_SucursalCompetencia,
                                                        TipoComprobanteCompra,NoComprobanteCompra,ArchivoEvidenciaCompra,
                                                        UsuarioRegistroCompra,FechaRegistroCompra,EstatusCompra, DescuentoTotal) 
					                            VALUES ('{alm}','{proveedor}',{id_sucComp},
                                                        '{tipoComp}','{noComprobante}','',
                                                        '{usuario}',GETDATE(),'AL', '{DPorDescuento}')

                            SET @ID_COMPRA = (SELECT IDENT_CURRENT('TH_ComprasPlaza'))

                            UPDATE TH_ComprasPlaza 
                                SET ArchivoEvidenciaCompra = (select '{alm}' +'_'+ CONVERT(varchar(10), @ID_COMPRA) +'_'+ '{noComprobante}'+'{ext_archivo}')
                            WHERE IdCompra = @ID_COMPRA

                            {sqlDet}

                            SELECT '1|' + cast(@ID_COMPRA as varchar)
    
                            COMMIT
                        END TRY
                        BEGIN CATCH
                            ROLLBACK
                            SELECT 'Error|' + ERROR_MESSAGE()
                        END CATCH
                        ");

            res = connectService.SelectEscalar(sqlHdr.ToString());

            return res;
        }

        public static DataSet addMerksys(string folio, string alm, string proveedor,
                                           string user_cve, string usuario, string tipoDocumento, string noDocumento, List<VW_Tabla> lista)
        {
            // 2024-10-10 -- Modificación por Fernando Villalba - Se unifica todo el proceso de Orden de Compra, Recepción de Compra, y Movimiento al inventario en un solo SP
            DataSet res = new DataSet();

            StringBuilder sql = new StringBuilder();

            decimal totalSin = 0;
            decimal total = 0;

            decimal totalIva = 0;
            decimal totalIeps = 0;

            decimal totalImpuestos = 0;

            foreach (VW_Tabla t in lista)
            {
                //adecuacion para solo cajas se vayan a la orden de compra by JC
                if (t.Empaque == "Caja")
                {
                    total += t.Total;
                    totalSin += (t.Total - t.Ieps - t.Iva);

                    totalIva += t.Iva;
                    totalIeps += t.Ieps;
                }
            }

            totalImpuestos = totalIva + totalIeps;

            //Datos para la cuenta por pagar
            String strFacturaRemision = "REMI";
            if (tipoDocumento == "F")
                strFacturaRemision = "FACT";
            else
                tipoDocumento = "R";


            sql.Append($@"
EXEC sp_cp_registraDatos {folio}, '{user_cve}', '{usuario}', '{noDocumento}', {total}, {totalSin}, {totalIva}, {totalIeps}, {totalImpuestos}, '{tipoDocumento}', '{strFacturaRemision}', 0.00, 0.00
                        ");
            SqlParameter[] sqlParametros = new SqlParameter[0];
            res = connectService.fillConsultaSQL_(sql.ToString(), "", sqlParametros);

            return res;
        }

        public static Respuesta addMerksys_2(string folio, string alm, string proveedor,
                                           string user_cve, string usuario, string tipoDocumento, string noDocumento, List<VW_Tabla> lista)
        {
            Respuesta res = new Respuesta();

            StringBuilder sql = new StringBuilder();

            decimal totalSin = 0;
            decimal total = 0;

            decimal totalIva = 0;
            decimal totalIeps = 0;

            decimal totalImpuestos = 0;

            foreach (VW_Tabla t in lista)
            {
                //adecuacion para solo cajas se vayan a la orden de compra by JC
                if (t.Empaque == "Caja")
                {
                    total += t.Total;
                    totalSin += (t.Total - t.Ieps - t.Iva);

                    totalIva += t.Iva;
                    totalIeps += t.Ieps;
                }
            }

            totalImpuestos = totalIva + totalIeps;

            //Datos para la cuenta por pagar
            String strFacturaRemision = "REMI";
            if (tipoDocumento == "F")
                strFacturaRemision = "FACT";
            else
                tipoDocumento = "R";


            sql.Append($@"
                        BEGIN TRANSACTION
                        BEGIN TRY

                                --SACAMOS EL SIGUIENTE FOLIO
                                Declare @Folio INT
                                Declare @FolioOrden char(10)
                                Declare @FolioRecepcion char(6)
                                Declare @Almacen varchar(3)
                                Declare @Descri varchar(30)
                                Declare @Espacios int
                                Declare @FolioRecepcionInt INT

                                Set @Almacen = '{alm}'

                                --****************REGISTRO LA ORDEN COMPRA
                                Set @Folio = (select isnull(max(folio_cpr0), 0) + 1 as SiguienteFolio from compcr where cia = 'GZA')
                                Set @FolioOrden = @Almacen + '-' + Convert(Varchar, @Folio)
                                Set @Espacios = (10 - len(@FolioOrden)) 
                                Set @FolioOrden = space(@Espacios) + @FolioOrden

                                --REGISTRAMOS EL ENCABEZADO de la ORDEN DE COMPRA
                                EXEC sp_RegEnc_OrdCompraDirecta
                                        'GZA',		    --GZA valor fijo
                                        @FolioOrden,	--folio generado @FolioOrden
                                        '{alm}',		--ALMACEN
                                        '{alm}V',		--ALMACEN DE VENTA
                                        '{proveedor}',  --CLAVE DEL PROVEEDOR CAPTURADO
                                        '{noDocumento}',   --es el numero de documento	
                                        '{user_cve}',	--USUARIO LOGEADO - CLAVE CORTA
                                        '{usuario}',	--USUARIO LOGEADO - NOMBRE
                                        {total},		--IMPORTE CON IMPUESTOS
                                        {totalSin}		--IMPORTE SIN IMPUESTOS		

                                --REGISTRAMOS EL DETALLE DE LA ORDEN DE COMPRA
                                exec sp_RegDet_OrdCompraDirecta 
                                {folio},		--FOLIO DE LA COMPRA
                                'GZA',		--GZA - VALOR FIJO
                                @FolioOrden, 	--folio generado @FolioOrden
                                '{alm}',		--ALMACEN
                                '{alm}V'		--ALMACEN DE VENTA se le adiciona la V en duro

                                --actualizamos el folio generado de orden compra
                                update compcr set folio_cpr0 = @Folio where cia = 'GZA'

                                --****************REGISTRO DE RECEPCION DE COMPRA
                                Set @FolioRecepcionInt = (select isnull(max(folio_cpr1), 0) + 1 as SiguienteFolio from compcr where cia = 'GZA')
                                Set @FolioRecepcion = str(@FolioRecepcionInt, 6) -- le damos los espacios a la izquierda

                                --REGISTRAMOS EL ENCABEZADO de la recepcion
                                exec sp_RegEnc_RecepcionCompraDirecta
		                                'GZA',			--GZA - valor fijo
                                        @FolioOrden,	--Folio de la recepcion de 
                                        @FolioRecepcion,--folio generado dela recepcion
                                        '{alm}',		--ALMACEN
                                        '{alm}V',		--ALMACEN DE VENTA
                                        '{proveedor}',	--CLAVE DEL PROVEEDOR CAPTURADO
                                        '{tipoDocumento}',  --referencia de si fue Factura, Tcket o Remision
		                                '{noDocumento}',    --No. de Factura, Tcket o Remision
                                        '{user_cve}',	--USUARIO LOGEADO - CLAVE CORTA
        
                                        {totalImpuestos},	--IMPORTE IMPUESTOS
                                        {total}		        --IMPORTE CON IMPUESTOS		

                                --REGISTRAMOS EL DETALLE de la recepcion	
                                exec sp_RegDet_RecepcionCompraDirecta  
	                                {folio},			--FOLIO DE LA COMPRA DIRECTA
	                                'GZA',				--GZA  - valor fijo
	                                @FolioOrden, 		--folio generado @FolioOrden
	                                @FolioRecepcion, 	--folio generado @FolioOrden
	                                '{alm}'				--ALMACEN

                                --actualizamos el folio generado de recepcion de compra
                                update compcr set folio_cpr1 = @FolioRecepcionInt where cia = 'GZA'

                                --****************REGISTRAMOS LA CXP
                                set @Descri = 'OCD:' + @FolioOrden + ' Rec:' + @FolioRecepcion
                                exec sp_RegEnc_CXPCompraDirecta  
	                                'GZA',  --GZA   
									'{alm}',  --ALMACEN    
									'{proveedor}',	--CLAVE DEL PROVEEDOR    
									'{strFacturaRemision}',   --Referencia de factura = FACT o remision = REMI   

									'{noDocumento}',	--No de factura o remision    *****verificar correctamente
  
								  @Descri,	            --Concatenar la OCD. Y Rec.
								  @FolioOrden,	        --Orden de compra generado  
								  @FolioRecepcion,		--Recepcion generada    
    
								  '{user_cve}', --USUARIO CLAVE CORTA    
      
								  {total},	    --Monto de compra incluidos descuentos y totales    
								  {totalIva},	--Iva total    
								  {total},	    --Igual al monto
  
								  {totalIeps},	--Ieps Totales
								  0.00,  --verificar estos totales 
								  0.00	 --verificar estos totales


                                --Actualizamos en tablas de compra directa los folios generados 
                                UPDATE th_comprasplaza SET c_ord = @FolioOrden, c_recep = @FolioRecepcion where idCompra = {folio}

                            SELECT '1|' + cast(@FolioOrden as varchar)
    
                            COMMIT
                        END TRY
                        BEGIN CATCH
                            ROLLBACK
                            SELECT 'Error|' + ERROR_MESSAGE()
                        END CATCH
                        ");

            res = connectService.SelectEscalar(sql.ToString());

            return res;
        }

        public static Respuesta addEvidenciaServidor(string file64, string nombre, string id_compra, string almacen, string no_comprobante)
        {
            Respuesta res = new Respuesta();
            WS_EvidenciasTienda.WS_EvidenciasTiendaSoapClient ws_evidencias = new WS_EvidenciasTienda.WS_EvidenciasTiendaSoapClient();
            try
            {
                string jsonWS = ws_evidencias.AddEvidencia(file64, nombre, id_compra, almacen, no_comprobante);

                Respuesta resWS = JsonConvert.DeserializeObject<Respuesta>(jsonWS);

                return resWS;

            }
            catch (Exception e)
            {
                string strUrl = "";
                try { strUrl = ws_evidencias.Endpoint.Address.ToString(); } catch { }
                res.estatus = Estatus.Error;
                res.mensaje = e.Message;
                getData.InsertaLog("Agrega Evidencia", e.Message.ToString().Replace("'", "") + " - " + strUrl.Replace("'", ""));
            }

            return res;
        }

        public static Respuesta getComprasHdr(string proveedor, string fecha, String fecha2)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                if (proveedor.Trim() == "")
                {
                    proveedor = "NULL";
                }
                else
                {
                    proveedor = "'" + proveedor + "'";
                }

                strCon.Append($@"DECLARE @Alm Char(3)
                    Declare @Prov Char(10)
                    Set @Prov = {proveedor}

                    SELECT CP.IdCompra AS ID,
	                        CP.Alm AS Sucursal,
	                        PR.proveedor AS Proveedor_cve,
	                        PR.Nom AS Proveedor_des,
	                        Case 
		                        When PR.proveedor = '000000102' Then 'Efectivo'
		                        Else 'Tarjeta'
	                        End AS Forma_pago,
	                        CONVERT(VARCHAR(10), CP.FechaRegistroCompra, 103) AS Fecha,
	                        CP.UsuarioRegistroCompra AS Usuario,
		                    ArchivoEvidenciaCompra AS NombreArchivo,
                            NoComprobanteCompra AS NoComprobante,
                            CASE WHEN CP.EstatusCompra = 'AL' THEN 'Alta' 
                                WHEN CP.EstatusCompra = 'SA' THEN 'Pendiente Autorizar Devolución'
                                WHEN CP.EstatusCompra = 'DE' THEN 'Devuelta'
                                WHEN CP.EstatusCompra = 'AD' THEN 'Devolución Autorizada'
                                WHEN CP.EstatusCompra = 'ND' THEN 'No Procede Devolución'
                                WHEN CP.EstatusCompra = 'CC' THEN 'Conciliada la compra'
                                WHEN CP.EstatusCompra = 'ER' THEN 'Compra no Afectada'
                            END AS Estatus,
                            c_ord AS Orden,
		                    consec_orig,
		                    SUM(CD.ImporteTotal) AS Total_Compra
                    FROM TH_ComprasPlaza CP
                    INNER JOIN TD_ComprasPlaza CD ON CP.IdCompra = CD.IdCompra AND CP.Alm = CD.Alm
                    INNER JOIN cprprv PR ON CP.Proveedor = PR.Proveedor
		                    WHERE CP.FechaRegistroCompra BETWEEN '{fecha}' AND '{fecha2} 23:59'
		                        AND PR.proveedor = isnull(@Prov, PR.proveedor) 				
                    group by CP.IdCompra, CP.Alm, PR.proveedor, PR.Nom, CONVERT(VARCHAR(10), CP.FechaRegistroCompra, 103), 
                                            CP.UsuarioRegistroCompra, ArchivoEvidenciaCompra, NoComprobanteCompra, CP.EstatusCompra, c_ord, consec_orig
                    ORDER BY CP.IdCompra");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getComprasHdrApi(string id)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"  SELECT 
							    CP.IdCompra,
							    CP.Alm,
							    CP.Proveedor,
							    CP.Id_SucursalCompetencia,
							    CP.TipoComprobanteCompra,
							    CP.NoComprobanteCompra,
							    CP.ArchivoEvidenciaCompra,
							    CP.UsuarioRegistroCompra,
							    CP.FechaRegistroCompra,
							    CP.EstatusCompra,
							    CP.c_ord,
							    CP.c_recep,
							    CP.consec_orig,
							    TCC.RFC
							FROM TH_ComprasPlaza AS CP
							INNER JOIN tc_Competencia AS TCC 
							    ON CP.Id_SucursalCompetencia = TCC.Id_Competencia
							WHERE CP.IdCompra = {id}");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public DataTable getAfiliacionSuc(string SSuc)
        {
            DataTable DtDat = new DataTable();
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"select tes_afiliacion, tes_razon_social from tc_tes_afiliacion_transaccion where tes_sucursal = '{SSuc}'");

                DtDat = db.GetQueryOf(strCon.ToString());
            }
            catch (Exception ex)
            {
               
            }

            return DtDat;
        }


        public static Respuesta getComprasDet(string id)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT IdCompra AS ID,
	                                   Alm AS Sucursal,
	                                   INV.cve_lar AS Codigo,
	                                   CP.art AS Art_cve,
	                                   des1 AS Art_des,
	                                   CASE WHEN EmpaqueCompra = 'CJA' THEN 'Caja'
			                                WHEN EmpaqueCompra = 'PZA' THEN 'Pieza'
	                                   END AS Empaque,
	                                   CASE WHEN TipoCompra = 'C' THEN 'Chequeo'
			                                WHEN TipoCompra = 'F' THEN 'Faltante'
		                                END AS TipoCompra,
		                                CantidadComprada AS Comprado,
		                                PrecioUnitario AS PrecioUniSin,
		                                ImporteIeps AS Ieps,
		                                ImporteIva AS Iva,
		                                (ImporteTotal / CantidadComprada) AS PrecioUniCon,
		                                ImporteTotal AS Total
                                FROM TD_ComprasPlaza CP
	                                INNER JOIN inviar INV ON INV.art = CP.art
                                WHERE CP.IdCompra={id}");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getComprasDetApi(string id)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT IdCompra
                                        ,Alm
                                        ,art
                                        ,TipoCompra
                                        ,EmpaqueCompra
                                        ,CantidadComprada
                                        ,PrecioUnitario
                                        ,ImporteIeps
                                        ,ImporteIva
                                        ,ImporteTotal
                                        ,EstatusArtCompra
                                        ,TipoImpuesto
                                        ,r_par,p_des_pro_adi0
                                        ,p_des_pro_adi1
                                        ,p_des_pro_adi2
                                        ,p_des_pro_adi3
                                FROM TD_ComprasPlaza CP
                                WHERE CP.IdCompra={id}");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta PostCompra(object ObjJson)
        {
            Respuesta res = new Respuesta();

            string api = ConfigurationManager.AppSettings["API"].ToString();
            string controller = "PostCompra";
            string url = api + controller;

            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";


                string json = JsonConvert.SerializeObject(ObjJson);
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                        {
                            res.estatus = Estatus.Error;
                            res.mensaje = "Error al consumir API";
                        }
                        else
                        {
                            using (StreamReader objReader = new StreamReader(strReader))
                            {
                                string responseBody = objReader.ReadToEnd();
                                // Do something with responseBody
                                Console.WriteLine(responseBody);
                                res = JsonConvert.DeserializeObject<Respuesta>(responseBody);
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                getData.InsertaLog("Envia registro a Central", ex.Message.ToString() + "-" + url);
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }


            return res;
        }

        public static Respuesta postDevolucion(string id, string alm, string prov, string usrSol, string estatus, string motivoDevolucion)
        {
            Respuesta res = new Respuesta();

            StringBuilder sql = new StringBuilder();

            sql.Append($@"
                        BEGIN TRANSACTION
                        BEGIN TRY
                            BEGIN

                                DECLARE @IdDevCom INT
								SET @IdDevCom = (SELECT ISNULL(MAX(IdDevolucionCompra), 0) + 1 FROM tb_DevolucionesCompras) 

                                INSERT INTO tb_DevolucionesCompras (IdDevolucionCompra, IdCompra, Alm, Proveedor, FecSolicitudDevo, UsuarioRegistraDevo,  EstatusDevolucion, MotivoDevo)
	                            VALUES (@IdDevCom,'{id}','{alm}','{prov}', GETDATE(), '{usrSol}','{estatus}', '{motivoDevolucion}') 

                                UPDATE TH_ComprasPlaza
	                                SET EstatusCompra = '{estatus}'
	                                WHERE IdCompra = {id} 
	                                AND Alm = '{alm}'

                                SELECT '1'    
                            END
                            COMMIT
                        END TRY
                        BEGIN CATCH
                            ROLLBACK
                            SELECT ERROR_MESSAGE()
                        END CATCH
                        ");


            res = connectService.SelectEscalar(sql.ToString());

            return res;
        }

        public static Respuesta updateDevolucion(string id, string alm, string estatus)
        {
            Respuesta res = new Respuesta();

            StringBuilder sql = new StringBuilder();

            sql.Append($@"
                        BEGIN TRANSACTION
                        BEGIN TRY
                            BEGIN

                                UPDATE  tb_DevolucionesCompras 
	                                SET EstatusDevolucion = '{estatus}'
                                    WHERE IdCompra = {id}
                                    AND Alm = '{alm}'

                                UPDATE TH_ComprasPlaza
	                                SET EstatusCompra = '{estatus}'
	                                WHERE IdCompra = {id} 
	                                AND Alm = '{alm}'

                                SELECT '1'    
                            END
                            COMMIT
                        END TRY
                        BEGIN CATCH
                            ROLLBACK
                            SELECT ERROR_MESSAGE()
                        END CATCH
                        ");


            res = connectService.SelectEscalar(sql.ToString());

            return res;
        }

        public static Respuesta getDevolucion(string id, string alm)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT IdDevolucionCompra
                                    , IdCompra
                                    , Alm
                                    , Proveedor
                                    , FecSolicitudDevo
                                    , FecRegistroDevo
                                    , UsuarioRegistraDevo
                                    , UsuarioAutorizaDevo
                                    , EstatusDevolucion
                                    , MotivoDevo
                                    , Recepcion_Devolucion
                                    , consec_devolucion
	                                FROM tb_DevolucionesCompras DC
	                                WHERE DC.IdCompra = {id}
	                                AND DC.Alm = '{alm}'");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta addMerksysDevolucionCja(string folio, string alm, string proveedor, string user, string strEstatus, string strMotivoDevolucion)
        {
            Respuesta res = new Respuesta();
            StringBuilder sql = new StringBuilder();

            string strConsulta_Tabla_DevolucionesCompras = "\n";

            if (strMotivoDevolucion.Trim() != "")
            {
                strConsulta_Tabla_DevolucionesCompras = "\n" +
                "                                INSERT INTO tb_DevolucionesCompras (IdDevolucionCompra, IdCompra, Alm, Proveedor, FecSolicitudDevo, UsuarioRegistraDevo,  EstatusDevolucion, MotivoDevo)\n" +
                "	                            VALUES (@IdDevCom,'" + folio + "','" + alm + "','" + proveedor + "', GETDATE(), '" + user + "','" + strEstatus + "', '" + strMotivoDevolucion + "') \n" +
                "\n";
            }

            sql.Append($@"
BEGIN TRANSACTION
BEGIN TRY
        DECLARE @IdDevCom INT
		SET @IdDevCom = (SELECT ISNULL(MAX(IdDevolucionCompra), 0) + 1 FROM tb_DevolucionesCompras)
        DECLARE @FolioRecepcion CHAR(6), @consec_orig_pza CHAR(8), @ESTATUS_FIN CHAR(1)
        SET @ESTATUS_FIN = '1'
                                
        {strConsulta_Tabla_DevolucionesCompras}

        EXEC spu_RegDevolucion_CP 
	        {folio}, 
	        'GZA',
	        '{alm}', 
	        '{alm}V', 
	        '{proveedor}', 
	        '{user}'
                                
        SET @FolioRecepcion = ( SELECT ISNULL( (SELECT Recepcion_Devolucion FROM tb_DevolucionesCompras WHERE IdCompra = {folio} AND Alm = '{alm}'),'') )
        SET @consec_orig_pza = ( SELECT ISNULL( (SELECT consec_devolucion FROM tb_DevolucionesCompras WHERE IdCompra = {folio} AND Alm = '{alm}'),'') )                                
                                
        IF LTRIM(RTRIM(@FolioRecepcion)) = '' AND LTRIM(RTRIM(@consec_orig_pza)) = ''
        BEGIN
            SET @ESTATUS_FIN = 'Error'
        END
        ELSE
        BEGIN
            UPDATE TH_ComprasPlaza
	            SET EstatusCompra = '{strEstatus}'
	            WHERE IdCompra = {folio} 
	            AND Alm = '{alm}'
        END

    SELECT @ESTATUS_FIN + '|' + cast(@FolioRecepcion as varchar) + '|' + cast(@consec_orig_pza as varchar)
    
    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error|' + ERROR_MESSAGE()
    INSERT INTO tb_Error_Log (e_fecha, e_hora, e_sistema, e_proceso, e_mensaje) VALUES ( CONVERT(VARCHAR(8),GETDATE(),112), (REPLACE(CONVERT(VARCHAR(8),GETDATE(), 108), ':', '')), 'ComprasPlaza', 'Generación de Devolución', 'Error|' + ERROR_MESSAGE() )
END CATCH
                        ");

            res = connectService.SelectEscalar(sql.ToString());

            return res;
        }


        public static Respuesta addMerksysDevolucionPza(string folio, string alm, string user)
        {
            Respuesta res = new Respuesta();

            StringBuilder sql = new StringBuilder();

            sql.Append($@"
                        BEGIN TRANSACTION
                        BEGIN TRY

                                Declare @folio_Consec int,  
                                @consec_orig CHAR(8)  

                                --GENERAMOS EL SIGUIENTE CONSECUTIVO DE LA INVSAS   
                                 UPDATE invsas SET con_tra=con_tra+1, @folio_Consec=con_tra+1 WHERE cia = 'GZA' and alm = '{alm}' and cve = '{alm}V'  
                                 Set @consec_orig = space(8 - len(@folio_Consec)) + Convert(Char, @folio_Consec)      

                                EXEC spu_RegDevolucionPZA_CP 
	                                {folio}, 
	                                'GZA', 
	                                @consec_orig, 
	                                '{alm}', 
	                                '{alm}V',  
	                                '{user}'

                                --******IMPORTANTE****** Actualizamos en tablas de compra directa los folios generados 
                                update tb_DevolucionesCompras set FecRegistroDevo = getdate(), consec_devolucion = @consec_orig where IdCompra = {folio}

                            SELECT '1|' + cast(@consec_orig as varchar)
    
                            COMMIT
                        END TRY
                        BEGIN CATCH
                            ROLLBACK
                            SELECT 'Error|' + ERROR_MESSAGE()
                        END CATCH
                        ");

            res = connectService.SelectEscalar(sql.ToString());

            return res;
        }

        public static Respuesta PostDevolucionApi(object ObjJson)
        {
            Respuesta res = new Respuesta();

            try
            {
                string api = ConfigurationManager.AppSettings["API"].ToString();
                string controller = "PostDevolucion";

                string url = api + controller;

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";


                string json = JsonConvert.SerializeObject(ObjJson);
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                        {
                            res.estatus = Estatus.Error;
                            res.mensaje = "Error al consumir API";
                        }
                        else
                        {
                            using (StreamReader objReader = new StreamReader(strReader))
                            {
                                string responseBody = objReader.ReadToEnd();
                                // Do something with responseBody
                                Console.WriteLine(responseBody);
                                res = JsonConvert.DeserializeObject<Respuesta>(responseBody);
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }


            return res;
        }

        public static Respuesta UpdateDevolucionApi(object ObjJson)
        {
            Respuesta res = new Respuesta();

            try
            {
                string api = ConfigurationManager.AppSettings["API"].ToString();
                string controller = "UpdateDevolucion";

                string url = api + controller;

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";


                string json = JsonConvert.SerializeObject(ObjJson);
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                        {
                            res.estatus = Estatus.Error;
                            res.mensaje = "Error al consumir API";
                        }
                        else
                        {
                            using (StreamReader objReader = new StreamReader(strReader))
                            {
                                string responseBody = objReader.ReadToEnd();
                                // Do something with responseBody
                                Console.WriteLine(responseBody);
                                res = JsonConvert.DeserializeObject<Respuesta>(responseBody);
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }


            return res;
        }

        public static Respuesta getSucursales()
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"SELECT DISTINCT RTRIM(LTRIM(suc)) AS Clave,
				                                des AS Valor
                                FROM comsuc");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getFolioProveedor(string Sucursal, string Folio, String Proveedor, String Tipo)
        {
            Respuesta res = new Respuesta();

            try
            {
                if (Tipo == "F")
                    Tipo = "FACT";
                else
                    Tipo = "REMI";

                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"select COUNT(*) AS ENCONTRADOS
                from cxpcmv
                where cia = 'GZA' and cve_tra = '{Tipo}' AND suc = '{Sucursal}' 
                AND folio = '{Folio}' AND prv = '{Proveedor}'");

                res = connectService.SelectEscalar(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta addCompetencia(string strNombre, string strRazon, string strRFC)
        {
            Respuesta res = new Respuesta();

            StringBuilder sql = new StringBuilder();

            sql.Append($@"
                        BEGIN TRANSACTION
                        BEGIN TRY

                            IF(SELECT COUNT(1) FROM tc_Competencia WHERE NombreCompetencia='{strNombre}' OR RFC =  '{strRFC}') = 0  
                            BEGIN  

                                INSERT INTO tc_Competencia (NombreCompetencia, RazonSocialCompetencia, Tipo, Formato, Clave, FechaRegistro, Id_UsuarioRegistro, Estatus, RFC)  
                                VALUES('{strNombre}', '{strRazon}', 1, 'Mayoreo', 'XXXX', GETDATE(), 1, 1, '{strRFC}' )  
                                SELECT '1|Competencia agregada correctamente.'  
                            END                          
                            ELSE  
                            BEGIN  
                               SELECT 'Error|La competencia ya existe.'  
                            END  
    
                            COMMIT
                        END TRY
                        BEGIN CATCH
                            ROLLBACK
                            SELECT 'Error|' + ERROR_MESSAGE()
                        END CATCH
                        ");


            res = connectService.SelectEscalar(sql.ToString());

            return res;
        }

        public static Respuesta addSucursalCompetencia(string NombreSucursal, string IdCompetencia, string Direccion, string CP, string Telefono, string Ciudad)
        {
            Respuesta res = new Respuesta();

            StringBuilder sql = new StringBuilder();


            sql.Append($@"
                        BEGIN TRANSACTION
                        BEGIN TRY

                            IF(SELECT COUNT(1) FROM tc_SucursalCompetencia WHERE NombreSucursal='{NombreSucursal}' AND Id_Competencia = {IdCompetencia}) = 0  
                            BEGIN  

                                INSERT INTO tc_SucursalCompetencia (Id_Competencia,NombreSucursal,DireccionSucursal,CPsucursal,    
                                TelefonoSucursal,CiudadSucursal,EstadoSucursal,FechaRegistro,Id_UsuarioRegistro, Estatus,Latitud,longitud,TipoChequeo)    
                                VALUES({IdCompetencia},'{NombreSucursal}','{Direccion}','{CP}','{Telefono}','Ciudad','MEX', getdate(), 1, 1, NULL,NULL,'V')      
                                
                                SELECT '1|Sucursal agregada correctamente.'  

                            END                          
                            ELSE  
                            BEGIN  
                               SELECT 'Error|La sucursal de esta competencia ya existe.'  
                            END  
    
                            COMMIT
                        END TRY
                        BEGIN CATCH
                            ROLLBACK
                            SELECT 'Error|' + ERROR_MESSAGE()
                        END CATCH
                        ");

            res = connectService.SelectEscalar(sql.ToString());

            return res;
        }

        public int EnviaCorreo(string sUser, string sNombre, string SMsj, string SAsunto, string SPathDoc, string SRepNom,
            string SCorreoCC1, string SCorreoCC2)
        {
            int iSend = 0;
            try
            {
                MailAddress fromAddress = new MailAddress("admin@prueba.com", "ZA");
                MailAddress toAddress = new MailAddress(sUser, sNombre);

                MailMessage message = new MailMessage(fromAddress, toAddress);


                if (!string.IsNullOrEmpty(SCorreoCC1))
                {
                    MailAddress toAddressCC1 = new MailAddress(SCorreoCC1, SCorreoCC1);
                    message.CC.Add(toAddressCC1);
                }

                if (!string.IsNullOrEmpty(SCorreoCC2))
                {
                    MailAddress toAddressCC2 = new MailAddress(SCorreoCC2, SCorreoCC2);
                    message.CC.Add(toAddressCC2);
                }

                const string sFromPass = "12345678";
                string sSubject = SAsunto;

                string sBody = "";
                sBody += "<html>";
                sBody += "  <head>";
                sBody += "      <title>Zorro abarrotero";
                sBody += "      </title>";
                sBody += "  <style type='text / css'>";
                sBody += "  .head{background - color: #4bc6ca; color: white; text - align: center; } ";
                sBody += "  div{border: 1px solid gray; padding: 8px; font-family: 'Arial' }";
                sBody += "  .FColor{color: red;}";
                sBody += "  </style>";
                sBody += "  </head>";
                sBody += "  <body>";
                sBody += "      <div>";
                sBody += "          <h1 class='head'>Compras plaza - Devolución</h1>";
                sBody += "          <br>";
                sBody += "          <p class='FColor'>" + SMsj.Trim() + "</p>";
                sBody += "          <br><br><br>";
                sBody += "          <br>";
                sBody += "      </div>";
                sBody += "  </body>";
                sBody += "</html>";

                if (System.IO.File.Exists(SPathDoc + ".pdf"))
                {
                    byte[] pdf = System.IO.File.ReadAllBytes(SPathDoc + ".pdf");
                    System.IO.MemoryStream StreamPDF = new System.IO.MemoryStream(pdf);
                    System.IO.StreamWriter streamWriterPDF = new System.IO.StreamWriter(StreamPDF);
                    streamWriterPDF.Flush();
                    StreamPDF.Position = 0;
                    System.Net.Mail.Attachment archivoPDF = new System.Net.Mail.Attachment(StreamPDF, SPathDoc);
                    archivoPDF.ContentDisposition.FileName = SRepNom.Trim() + ".pdf";
                    message.Attachments.Add(archivoPDF);
                }

                SmtpClient smtpClient = new SmtpClient();
                smtpClient.Host = "0.0.0.0";
                smtpClient.Port = 25;
                smtpClient.EnableSsl = false;
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(fromAddress.Address, sFromPass);

                message.Subject = sSubject;
                message.Body = sBody;
                message.IsBodyHtml = true;
                smtpClient.Send(message);
                iSend = 1;
            }
            catch (Exception ex)
            {
                iSend = 0;
            }
            return iSend;
        }

        public int InsPromocion(int INumFol, string SDesAlm, string SDesPro, int ICanPro, int ICatPro, string SCvePro)
        {
            int IReg = 0;
            string SSql = "";
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                SSql = "exec CP_InsPromocion " + INumFol.ToString() + ", '" + SDesAlm + "', '" + SDesPro + "', " + ICanPro.ToString() + ", " + ICatPro + ", '" + SCvePro + "'";
                IReg = db.ExecuteCommand(SSql);
            }
            catch (Exception ex)
            {

            }
            return IReg;
        }

        public bool GetIndicadorDevCompra(int IIdCom)
        {
            DataTable DtDat = new DataTable();
            bool BIndLiberada = false;
            Cls_DBHelper db = new Cls_DBHelper();
            string SSql = "";
            try
            {
                SSql = "exec CP_GetIndicadorDevCompra " + IIdCom.ToString() + "";
                DtDat = db.GetQuery(SSql);
                if (DtDat == null || DtDat.Rows.Count <= 0) { return false; }

                string SInd = DtDat.Rows[0]["ind_dev"].ToString().Trim();

                if (SInd == "1") { BIndLiberada = true; }
            }
            catch(Exception ex)
            {

            }
            return BIndLiberada;
        }

        public int InsEvidenciaCom(int ILoc, int IIdCom, string SSuc, string SArc)
        {
            int IReg = 0;
            string SSql = "";
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                SSql = "exec CP_InsRegEvidencia " + IIdCom.ToString() + ", '" + SSuc + "', '" + SArc + "'";
                if (ILoc == 1)
                {
                    IReg = db.ExecuteCommand(SSql);
                }
                else
                {
                    IReg = db.ExecuteCommandOf(SSql);
                }
                
            }
            catch (Exception ex)
            {

            }
            return IReg;
        }

        public int InsTitularCompra(int ILocal, int IIdTit, string SNomTit, int IIdCom, string SSuc)
        {
            int IReg = 0;
            string SSql = "";
            Cls_DBHelper db = new Cls_DBHelper();
            try
            {
                SSql = "exec CP_InsertaCpTitular " + IIdTit.ToString() + ", '" + SNomTit + "', " + IIdCom.ToString() + ", '" + SSuc + "'";
                if (ILocal == 1)
                {
                    IReg = db.ExecuteCommand(SSql);
                }
                else
                {
                    IReg = db.ExecuteCommandOf(SSql);
                }
            }
            catch(Exception ex){
                
            }
            return IReg;
        }

        #region ConexionVizor

        public static Respuesta ValidarChequeo(string id_chequeo)
        {
            Respuesta res = new Respuesta();

            try
            {
                string api = ConfigurationManager.AppSettings["API_VIZOR"].ToString();
                res = ApiClient.Request(api, "ComprasPlaza", "ValidarChequeo", new string[] { id_chequeo }, null, ApiClient.METHOD.GET);
            }
            catch(Exception e)
            {
                res.estatus = Estatus.Error;
                res.mensaje = e.Message;
            }

            return res;
        }

        public static Respuesta DescargarChequeo(string id_chequeo)
        {
            Respuesta res = new Respuesta();

            try
            {
                string api = ConfigurationManager.AppSettings["API_VIZOR"].ToString();
                res = ApiClient.Request(api, "ComprasPlaza", "DescargarChequeo", new string[] { id_chequeo }, null, ApiClient.METHOD.GET);
            }
            catch (Exception e)
            {
                res.estatus = Estatus.Error;
                res.mensaje = e.Message;
            }

            return res;
        }

        public static Respuesta AgregaChequeo(string id_chequeo, DataSet dataSet)
        {
            Respuesta res = new Respuesta();

            try
            {
                connectService sc = new connectService();

                using (SqlConnection destinationConn = new SqlConnection(sc.GetConnectionString()))
                {
                    destinationConn.Open();
                    SqlTransaction destinationTransaction = destinationConn.BeginTransaction();

                    try
                    {
                        //Borrar los datos del chequeo si es que ya habia sido descargado
                        using (SqlCommand deleteCommand = new SqlCommand(
                            "DELETE FROM td_Chequeo WHERE id_chequeo = @id_chequeo; " +
                            "DELETE FROM th_Chequeo WHERE id_chequeo = @id_chequeo;", destinationConn, destinationTransaction))
                        {
                            deleteCommand.Parameters.AddWithValue("@id_chequeo", id_chequeo);
                            deleteCommand.ExecuteNonQuery();
                        }

                        //Insertar en th_Chequeo
                        using (SqlBulkCopy bulkCopy1 = new SqlBulkCopy(destinationConn, SqlBulkCopyOptions.Default, destinationTransaction))
                        {
                            bulkCopy1.DestinationTableName = "th_Chequeo";
                            bulkCopy1.WriteToServer(dataSet.Tables[0]);
                        }

                        //Insertar en td_Chequeo
                        using (SqlBulkCopy bulkCopy2 = new SqlBulkCopy(destinationConn, SqlBulkCopyOptions.Default, destinationTransaction))
                        {
                            bulkCopy2.DestinationTableName = "td_Chequeo";
                            bulkCopy2.WriteToServer(dataSet.Tables[1]);
                        }

                        //Confirmamos la transacción de inserción
                        destinationTransaction.Commit();

                        res.estatus = Estatus.Correcto;
                        res.mensaje = "1";
                    }
                    catch (Exception ex)
                    {
                        res.estatus = Estatus.Error;
                        res.mensaje = ex.Message;
                    }
                }
            }
            catch (Exception e)
            {
                res.estatus = Estatus.Error;
                res.mensaje = e.Message;
            }

            return res;
        }

        public static Respuesta UpdateChequeo(string jsonValues)
        {
            Respuesta res = new Respuesta();

            try
            {
                string api = ConfigurationManager.AppSettings["API_VIZOR"].ToString();
                res = ApiClient.Request(api, "ComprasPlaza", "UpdateChequeo", null, jsonValues, ApiClient.METHOD.POST);
            }
            catch (Exception e)
            {
                res.estatus = Estatus.Error;
                res.mensaje = e.Message;
            }

            return res;
        }

        public static Respuesta UpdateChequeoLocal(string id_chequeo, string folio, string almacen, List<VW_Tabla> articulos)
        {
            Respuesta res = new Respuesta();

            try
            {
                connectService sc = new connectService();
                string connectionString = sc.GetConnectionString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // 1. Actualizar la tabla Header
                        string updateHeaderQuery = @"
                                                        UPDATE th_Chequeo
                                                        SET Comision_Nombre = @Folio,
                                                            Folio_CP = @Folio,
                                                            ALM_CP = @Almacen
                                                        WHERE Id_Chequeo = @IdChequeo";

                        using (SqlCommand cmd = new SqlCommand(updateHeaderQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@IdChequeo", id_chequeo);
                            cmd.Parameters.AddWithValue("@Folio", folio);
                            cmd.Parameters.AddWithValue("@Almacen", almacen);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Actualizar la tabla Detalle
                        string updateDetalleQuery = @"
                                                        UPDATE td_chequeo
                                                        SET Ingreso_CP = @Cantidad
                                                        WHERE Id_Chequeo = @IdChequeo 
                                                              AND ClaveArticulo = @ClaveArticulo";

                        using (SqlCommand cmd = new SqlCommand(updateDetalleQuery, conn, transaction))
                        {
                            // Se agregan los parámetros solo una vez
                            cmd.Parameters.Add("@IdChequeo", SqlDbType.Int).Value = id_chequeo;
                            cmd.Parameters.Add("@ClaveArticulo", SqlDbType.VarChar);
                            cmd.Parameters.Add("@Cantidad", SqlDbType.Decimal);

                            foreach (var articulo in articulos)
                            {
                                // Solo actualizamos los valores de los parámetros
                                cmd.Parameters["@ClaveArticulo"].Value = articulo.Clave;
                                cmd.Parameters["@Cantidad"].Value = articulo.Comprado;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Confirmar la transacción si todo está bien
                        transaction.Commit();
                        res.estatus = Estatus.Correcto;
                        res.mensaje = "1";
                    }
                    catch (Exception ex)
                    {
                        // Revertir la transacción en caso de error
                        transaction.Rollback();

                        res.estatus = Estatus.Error;
                        res.mensaje = ex.Message;
                    }
                }

            }
            catch (Exception e)
            {
                res.estatus = Estatus.Error;
                res.mensaje = e.Message;
            }

            return res;
        }

        public static Respuesta getComprasHdrVizor(string proveedor, string fecha, String fecha2)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                if (proveedor.Trim() == "")
                {
                    proveedor = "NULL";
                }
                else
                {
                    proveedor = "'" + proveedor + "'";
                }

                strCon.Append($@"DECLARE @Alm Char(3)
                    Declare @Prov Char(10)
                    Set @Prov = {proveedor}

                    SELECT CP.IdCompra AS ID,
	                        CP.Alm AS Sucursal,
	                        PR.proveedor AS Proveedor_cve,
	                        PR.Nom AS Proveedor_des,
	                        Case 
		                        When PR.proveedor = '000000102' Then 'Efectivo'
		                        Else 'Tarjeta'
	                        End AS Forma_pago,
	                        CONVERT(VARCHAR(10), CP.FechaRegistroCompra, 103) AS Fecha,
	                        CP.UsuarioRegistroCompra AS Usuario,
		                    ArchivoEvidenciaCompra AS NombreArchivo,
                            NoComprobanteCompra AS NoComprobante,
                            CASE WHEN CP.EstatusCompra = 'AL' THEN 'Alta' 
                                WHEN CP.EstatusCompra = 'SA' THEN 'Pendiente Autorizar Devolución'
                                WHEN CP.EstatusCompra = 'DE' THEN 'Devuelta'
                                WHEN CP.EstatusCompra = 'AD' THEN 'Devolución Autorizada'
                                WHEN CP.EstatusCompra = 'ND' THEN 'No Procede Devolución'
                                WHEN CP.EstatusCompra = 'CC' THEN 'Conciliada la compra'
                                WHEN CP.EstatusCompra = 'ER' THEN 'Compra no Afectada'
                            END AS Estatus,
                            c_ord AS Orden,
		                    consec_orig,
		                    SUM(CD.ImporteTotal) AS Total_Compra
                    FROM TH_ComprasPlaza CP
                    INNER JOIN TD_ComprasPlaza CD ON CP.IdCompra = CD.IdCompra AND CP.Alm = CD.Alm
                    INNER JOIN cprprv PR ON CP.Proveedor = PR.Proveedor
                    INNER JOIN th_chequeo TC ON TC.Folio_CP = CP.IdCompra AND TC.ALM_CP= CP.Alm
		                    WHERE CP.FechaRegistroCompra BETWEEN '{fecha}' AND '{fecha2} 23:59'
		                        AND PR.proveedor = isnull(@Prov, PR.proveedor) 				
                    group by CP.IdCompra, CP.Alm, PR.proveedor, PR.Nom, CONVERT(VARCHAR(10), CP.FechaRegistroCompra, 103), 
                                            CP.UsuarioRegistroCompra, ArchivoEvidenciaCompra, NoComprobanteCompra, CP.EstatusCompra, c_ord, consec_orig
                    ORDER BY CP.IdCompra");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public static Respuesta getComprasDetVizor(string id,string suc)
        {
            Respuesta res = new Respuesta();

            try
            {
                StringBuilder strCon = new StringBuilder();

                strCon.Append($@"


                    SELECT 
	                    ID,
                        Sucursal,
                        CodigoFinal AS Codigo,
                        Art_cve,
	                    Art_desFinal AS Art_des,
                        EmpaqueFinal AS Empaque,
                        TipoCompraFinal AS TipoCompra,
                        CompradoFinal AS Comprado,
                        PrecioUniSinFinal AS PrecioUniSin,
                        IepsFinal AS Ieps,
                        IvaFinal AS Iva,
                        PrecioUniConFinal AS PrecioUniCon,
                        TotalFinal AS Total,
                        Estatus
                    FROM (
                        SELECT 
		                    ID,
                            Art_cve,
                            Sucursal,

                            -- Estatus según reglas
                            CASE 
                                WHEN A_Existe = 1 AND B_Existe = 1 AND Empaque_A = Empaque_B AND Cantidad_A = Cantidad_B THEN 1
                                WHEN A_Existe = 1 AND B_Existe = 1 THEN 2
                                WHEN A_Existe = 1 AND B_Existe = 0 THEN 3
                                WHEN A_Existe = 0 AND B_Existe = 1 THEN 4
                            END AS Estatus,

                            -- Solo mostrar datos de A si existe, si no los de B
                            CASE WHEN A_Existe = 1 THEN Codigo_A ELSE Codigo_B END AS CodigoFinal,
                            CASE WHEN A_Existe = 1 THEN Art_des_A ELSE Art_des_B END AS Art_desFinal,
                            CASE WHEN A_Existe = 1 THEN Empaque_A ELSE Empaque_B END AS EmpaqueFinal,
                            CASE WHEN A_Existe = 1 THEN TipoCompra ELSE '' END AS TipoCompraFinal,
                            CASE WHEN A_Existe = 1 THEN Cantidad_A ELSE Cantidad_B END AS CompradoFinal,
                            CASE WHEN A_Existe = 1 THEN PrecioUniSin ELSE PrecioUniSin_B END AS PrecioUniSinFinal,
                            CASE WHEN A_Existe = 1 THEN Ieps ELSE 0 END AS IepsFinal,
                            CASE WHEN A_Existe = 1 THEN Iva ELSE 0 END AS IvaFinal,
                            CASE WHEN A_Existe = 1 THEN PrecioUniCon ELSE 0 END AS PrecioUniConFinal,
                            CASE WHEN A_Existe = 1 THEN Total ELSE PrecioUniSin_B END AS TotalFinal,

                            -- Para lógica interna
                            A_Existe, B_Existe, Empaque_A, Empaque_B, Cantidad_A, Cantidad_B

                        FROM (
                            -- Subconsulta con todos los datos combinados
                            SELECT 
			                    ID,
                                Art_cve,
                                Sucursal,

                                -- Datos de A
                                MAX(CASE WHEN Origen = 'A' THEN Codigo END) AS Codigo_A,
                                MAX(CASE WHEN Origen = 'A' THEN Art_des END) AS Art_des_A,
                                MAX(CASE WHEN Origen = 'A' THEN Empaque END) AS Empaque_A,
                                MAX(CASE WHEN Origen = 'A' THEN TipoCompra END) AS TipoCompra,
                                MAX(CASE WHEN Origen = 'A' THEN Comprado END) AS Cantidad_A,
                                MAX(CASE WHEN Origen = 'A' THEN PrecioUniSin END) AS PrecioUniSin,
                                MAX(CASE WHEN Origen = 'A' THEN Ieps END) AS Ieps,
                                MAX(CASE WHEN Origen = 'A' THEN Iva END) AS Iva,
                                MAX(CASE WHEN Origen = 'A' THEN PrecioUniCon END) AS PrecioUniCon,
                                MAX(CASE WHEN Origen = 'A' THEN Total END) AS Total,
                                MAX(CASE WHEN Origen = 'A' THEN 1 ELSE 0 END) AS A_Existe,

                                -- Datos de B
                                MAX(CASE WHEN Origen = 'B' THEN Codigo END) AS Codigo_B,
                                MAX(CASE WHEN Origen = 'B' THEN Art_des END) AS Art_des_B,
                                MAX(CASE WHEN Origen = 'B' THEN Empaque END) AS Empaque_B,
                                MAX(CASE WHEN Origen = 'B' THEN Comprado END) AS Cantidad_B,
                                MAX(CASE WHEN Origen = 'B' THEN PrecioUniSin END) AS PrecioUniSin_B,
                                MAX(CASE WHEN Origen = 'B' THEN 1 ELSE 0 END) AS B_Existe

                            FROM (
                                -- Consulta A
                                SELECT 
				                    CP.IdCompra AS ID,
                                    CP.art AS Art_cve,
                                    CP.Alm AS Sucursal,
                                    INV.cve_lar AS Codigo,
                                    INV.des1 AS Art_des,
                                    CASE WHEN CP.EmpaqueCompra = 'CJA' THEN 'Caja'
                                         WHEN CP.EmpaqueCompra = 'PZA' THEN 'Pieza'
                                    END AS Empaque,
                                    CASE WHEN CP.TipoCompra = 'C' THEN 'Chequeo'
                                         WHEN CP.TipoCompra = 'F' THEN 'Faltante'
                                    END AS TipoCompra,
                                    CP.CantidadComprada AS Comprado,
                                    CP.PrecioUnitario AS PrecioUniSin,
                                    CP.ImporteIeps AS Ieps,
                                    CP.ImporteIva AS Iva,
                                    (CP.ImporteTotal / CP.CantidadComprada) AS PrecioUniCon,
                                    CP.ImporteTotal AS Total,
                                    'A' AS Origen
                                FROM TD_ComprasPlaza CP
                                INNER JOIN inviar INV ON INV.art = CP.art
                                WHERE CP.IdCompra = '{id}' AND CP.Alm = '{suc}'

                                UNION ALL

                                -- Consulta B
                                SELECT 
				                    HC.Folio_CP AS ID,
                                    DC.ClaveArticulo AS Art_cve,
                                    HC.ALM_CP AS Sucursal,
                                    INV.cve_lar AS Codigo,
                                    INV.des1 AS Art_des,
                                    CASE WHEN DC.TipoEmpaqueComprado = 'E' THEN 'Pieza' ELSE 'Caja' END AS Empaque,
                                    '' AS TipoCompra,
                                    DC.Cantidad AS Comprado,
                                    DC.PrecioRegistrado AS PrecioUniSin,
                                    0 AS Ieps,
                                    0 AS Iva,
                                    0 AS PrecioUniCon,
                                    DC.PrecioRegistrado AS Total,
                                    'B' AS Origen
                                FROM td_chequeo DC
                                INNER JOIN th_chequeo HC ON HC.ID_CHEQUEO = DC.ID_CHEQUEO
                                INNER JOIN inviar INV ON INV.art = DC.ClaveArticulo
                                WHERE HC.Folio_CP = '{id}' AND HC.ALM_CP = '{suc}'
                            ) AS UnionAB
                            GROUP BY ID,Art_cve, Sucursal
                        ) AS DatosAgrupados
                    ) AS ResultadoFinal

                ");

                res = connectService.Select(strCon.ToString());
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        #endregion

    }

    public class Respuesta
    {
        public Respuesta()
        {
            estatus = Estatus.Error;
            mensaje = "";
        }

        public Respuesta(int estatus, string mensaje)
        {
            this.estatus = estatus;
            this.mensaje = mensaje;
        }

        public int estatus { get; set; }
        public string mensaje { get; set; }
    }

    public class Estatus
    {
        public static int Error = 0;
        public static int Correcto = 1;
        public static int NoDatos = 2;
    }

    

}