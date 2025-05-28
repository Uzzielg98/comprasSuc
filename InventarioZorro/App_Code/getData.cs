using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;


class getData
{
    #region UsoGeneral

    private static String strFiltroTransaccion = "'ENTEME','SALEME','SCHECA','SGRANE','SMRC','SMRS','SMRP','SMRCO','SMDACL','SMRMTO','SMRI','SMRTAR','SAMEVE','SATRMA','ETRAMA','SACAFI','EMECON','SMECON','SMEREC','SSISTE','ESISTE','ENTRCO','SATRCO','1SAUIN','SALMAB','SAMCRE','SAMCOM','SMELOG','SMECAD','EOLVID','SOLVID','EDICED','SDICED','ENFACE','SAFACE','EPROMO','SPROMO','SREGAL','SADECO','SMDQ','SCOCZO','ECOCZO','SAPOIC','ENPOIC','SMERMA','EMERMA','DVSREF','SMDL','EPCHI','SPCHI','EFCRCD','SFCRCD','SPERSO','EDICFV','SDICFV','EECHI','SECHI','EMSEM','SMSEM','SFMCC','COBFAL','COBMER','ENAJCO','SMDJ','SMROBO','COMPZA','SDJAM','SVMERM','SMCC','SAFARD','SMCOAS','SMPC','SAVETA','SDPT'";

    public static Boolean ValidaConexion()
    {
        Boolean conexion = false;

        connectService sc = new connectService();
        try
        {
            if (sc.conectado())
            {
                conexion = true;
            }
            else
            { conexion = false; }
        }
        catch (Exception er)
        { String Error = er.Message; sc = null; conexion = false; }
        finally
        { sc = null; }

        return conexion;
    }

    public static Boolean validarDataSet(DataSet ds)
    {
        Boolean result = false;

        if (ds.Tables.Count > 0)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                result = true;
            }
        }

        return result;
    }

    public static Boolean validarDataTable(DataTable dt)
    {
        Boolean result = false;

        if (dt.Rows.Count > 0)
        {
            result = true;
        }

        return result;
    }

    public static Boolean validarDataSetMultiple(DataSet ds)
    {
        Boolean result = false;

        foreach (DataTable dt in ds.Tables)
        {
            if (dt.Rows.Count > 0)
            {
                result = true;
                break;
            }
        }

        return result;
    }

    public static String RecuperarFecha(String strTipo)
    {
        StringBuilder sb = new StringBuilder();

        #region Consulta

        if (strTipo.Equals("1"))
            sb.Append($@"select CONVERT(VARCHAR(8), GETDATE(), 112)");
        else
            sb.Append($@"declare @date date set @date = CONVERT(VARCHAR(8), GETDATE(), 112) select CONVERT(varchar(10), @date, 103)");

        #endregion

        return ConsultaString(sb);
    }

    public static String RecuperarAlmacenServerName()
    {
        StringBuilder sb = new StringBuilder();

        #region Consulta

        sb.Append($@"
select CASE
    WHEN LEN(substring(@@servername,4,3)) = 3
        then substring(@@servername,4,3)
    WHEN LEN(substring(@@servername,4,3)) = 2
        then 'Z' + substring(@@servername,4,3)
END
");
        #endregion

        return ConsultaString(sb);
    }

    public static String RecuperarAlmacenCompar()
    {
        StringBuilder sb = new StringBuilder();

        #region Consulta

        sb.Append($@"
SELECT alm_princ FROM compar (index= compar2) WHERE cia  =  'GZA'
");
        #endregion

        return ConsultaString(sb);
    }

    public static String RecuperarHora()
    {
        StringBuilder sb = new StringBuilder();

        #region Consulta

        sb.Append($@"select REPLACE(CONVERT(VARCHAR(8), GETDATE(), 108),':','')");

        #endregion

        return ConsultaString(sb);
    }

    public static DataSet ConsultaDataSet(StringBuilder sb)
    {
        DataSet resultado = new DataSet();
        connectService sc = new connectService();
        try
        {
            if (sc.conectado())
            {
                SqlParameter[] misparametros = new SqlParameter[0];
                resultado = sc.fillConsultaSQL(sb.ToString(), "", misparametros);
            }
        }
        catch (Exception er)
        { String Error = er.Message; sc = null; }
        finally
        { sc = null; }
        return resultado;
    }

    public static String ConsultaString(StringBuilder sb)
    {
        String resultado = "";
        connectService sc = new connectService();
        try
        {
            if (sc.conectado())
            {
                SqlParameter[] misparametros = new SqlParameter[0];

                Object obj = sc.ejecutaConsultaEscalar(sb.ToString(), misparametros);

                if(obj!=null)
                    resultado = obj.ToString();
            }
        }
        catch (Exception er)
        {
            String Error = er.Message; 
            sc = null; 
        }
        finally
        {
            sc = null; 
        }

        return resultado;
    }

    public static int ConsultaInt(StringBuilder sb)
    {
        int resultado = 0;
        connectService sc = new connectService();
        try
        {
            if (sc.conectado())
            {
                SqlParameter[] misparametros = new SqlParameter[0];
                resultado = int.Parse(sc.ejecutaConsultaEscalar(sb.ToString(), misparametros).ToString());
            }
        }
        catch (Exception er)
        {
            String Error = er.Message; 
            sc = null; 
        }
        finally
        {
            sc = null; 
        }
        return resultado;
    }

    public static String ConsultaURL()
    {
        string respuesta = "";

        respuesta = "https://web.asezor.com/API_RegistroVersion/";

        return respuesta;
    }

    public static String ConsultaKey()
    {
        string respuesta = "";

        respuesta = "yskVS6rCH5E9q39PEn7KFWkWfvuWwJSBY46uaV6NfJo=";

        return respuesta;
    }

    public static Mensaje obtenerMensaje(string strEntrada)
    {
        Mensaje objeto = new Mensaje();

        objeto.Resultado = strEntrada;

        return objeto;
    }

    public static MensajeError obtenerMensajeError(int ErrorNumber, string ErrorMessage, int ErrorLine, string ErrorProcedure)
    {
        MensajeError objeto = new MensajeError();

        objeto.ErrorNumber = ErrorNumber;
        objeto.ErrorMessage = ErrorMessage;
        objeto.ErrorLine = ErrorLine;
        objeto.ErrorProcedure = ErrorProcedure;

        return objeto;
    }

    #endregion

    #region Login

    public static DataSet LoginUsuario(String strUser, String strPwd)
    {
        StringBuilder sb = new StringBuilder();
        strUser = strUser.ToUpper();

        sb.Append($@"
                    SELECT 
                        nombre_lar Nombre, nom_cto, puesto Puesto, dep_acc_3 DepAcce, ((select CASE WHEN LEN(substring(@@servername,4,3)) = 3 then substring(@@servername,4,3) WHEN LEN(substring(@@servername,4,3)) = 2 then 'Z' + substring(@@servername,4,3) END)) Alm,nombre AS UsuarioClave
                    FROM 
                        tcausr 
                    WHERE  
                        puesto in ('SUPERVISGE','SISTEMAS')
                        AND nombre = '{strUser}' AND pwd = '{strPwd}'
                    ");

        return ConsultaDataSet(sb);
    }

    #endregion

    #region Seguridad

    public static DataSet Seguridad_TCALOCK_revision(String StrPrograma, String strUsr)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
SELECT fec_lock, hra_lock, computadora, seg2, prog FROM tcalok where usr = '{strUsr}' and prog = '{StrPrograma}'
");

        return ConsultaDataSet(sb);
    }

    public static String Seguridad_TCALOCK_InsertaPrograma(String strMaquina, String StrPrograma, String strUsr)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
BEGIN TRANSACTION
BEGIN TRY
    INSERT INTO tcalok
    (ibuff, tabla_y_seg1, seg2, seg3, seg4, seg5, seg6, computadora, fec_lock, hra_lock, cia, area, dep, usr, prog, id_prog, st_lock, buffer)
    VALUES
    ('     ', 'mov_inv', 'mov_inv', '', '', '', '', '{strMaquina}', CONVERT(VARCHAR,GETDATE(),112), (REPLACE(CONVERT(VARCHAR(8),GETDATE(), 108), ':', '')), 'GZA', '', '', '{strUsr}', '{StrPrograma}', 1, 0, '          ' )
    SELECT 'Elemento agregado a tcalock'

    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error: ' + ERROR_MESSAGE()
END CATCH
");

        return ConsultaString(sb);
    }

    public static String Seguridad_TCALOCK_EliminaPrograma(String strMaquina, String StrPrograma)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
BEGIN TRANSACTION
BEGIN TRY
    DELETE FROM tcalok WHERE computadora = '{strMaquina}' AND prog='{StrPrograma}'
    SELECT 'Elemento agregado a tcalock'

    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error: ' + ERROR_MESSAGE()
END CATCH
");

        return ConsultaString(sb);
    }

    #endregion Seguridad

    #region Limpieza

    public static String Limpieza_Limpia_Transacciones_Incompletas()
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
BEGIN TRANSACTION
BEGIN TRY
    delete from td_mov_inv_articulos where fecha < CONVERT(VARCHAR(8),GETDATE()-2,112)
    SELECT 'Limpieza generada'

    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error: ' + ERROR_MESSAGE()
END CATCH
");

        return ConsultaString(sb);
    }

    #endregion Limpieza

    #region Almacén

    #region Movimiento Inventario por Piezas
    
    public static String Recupera_AlmacenSuc()
    {
        DataSet dsRespuesta = new DataSet();
        String strRespuesta = "";
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";

        strQuery += "declare @suc char(3)\n" +
                    "set @suc = (select CASE WHEN LEN(substring(@@servername, 4, 3)) = 3 then substring(@@servername,4,3) WHEN LEN(substring(@@servername,4,3)) = 2 then 'Z' + substring(@@servername, 4, 3) END)\n" +
                    "select @suc Sucursal";

        sb.Append($@"{strQuery}");

        dsRespuesta = ConsultaDataSet(sb);

        if (validarDataSet(dsRespuesta))
        {
            dtRespuesta = dsRespuesta.Tables[0];
            if (validarDataTable(dtRespuesta))
                strRespuesta = dtRespuesta.Rows[0][0].ToString().ToUpper().Trim();
        }

        return strRespuesta;
    }

    public static DataSet Recuperar_movimientos_Consec_orig(string strConsecOrig)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select
H.consec_orig, H.cia, AA.alm_dest alm, AA.salm_dest salm, H.tpo_tra, T.nom_tra, T.ent_sal
, (SUBSTRING(H.f_alt,1,4) + '/' + SUBSTRING(H.f_alt,5,2) + '/' + SUBSTRING(H.f_alt,7,2)) fecha
, (SUBSTRING(H.h_alt,1,2) + ':' + SUBSTRING(H.h_alt,3,2) + ':' + SUBSTRING(H.h_alt,5,2)) hora
, H.departamento, H.referencia, T2.contra_trf
, CASE WHEN AA.tpo_tra = 'SATRMA' THEN 'ENTRADA DE SUB-ALMACEN ' + AA.salm + ' A SUB-ALMACEN ' + AA.salm_dest ELSE ISNULL(M.com1, '') END com1
, ISNULL(M.com2, '') com2
from invmhd H (nolock)
inner join tc_mov_inv_folio_consec_ref AA (NOLOCK) ON (H.consec_orig = AA.consec_orig or H.consec_orig = AA.consec_dest) and (H.alm = AA.alm or H.alm = AA.alm_dest)
left join tpotra T ON H.tpo_tra = T.cve
left join tc_mov_inv_orig_tpo_tra T2 ON H.tpo_tra = T2.tpo_tra
left join invmsg M ON H.consec_orig = M.consec_orig
where H.consec_orig = '{strConsecOrig.Trim().PadLeft(8, ' ')}'
order by H.consec_orig desc, H.alm desc, H.f_alt, H.h_alt
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarAlmacenes(string strAlmacenes)
    {
        StringBuilder sb = new StringBuilder();

        string strAlm;
        //if (!ControlInterfaz.Almacen.Equals("CED") && !ControlInterfaz.Almacen.Equals("CEF"))
        //    strAlm = "'" + ControlInterfaz.Almacen + "', 'CED', 'CEF'";
        //else
        //    strAlm = ControlInterfaz.Almacen;
        strAlm = "'" + ControlInterfaz.Almacen + "'";

        sb.Append($@"
SELECT '0' Id, 'Seleccione el Almacén' Descripcion
UNION
SELECT 
    cve Id, des Descripcion
FROM
    invsas
WHERE 
    cve IN ({strAlmacenes})
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarAlmacenes_esp(string strTpoTra, string strSubAlmacen)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
declare @alm varchar(3), @salm varchar(4), @tpoTra varchar(6)
set @alm = '{ControlInterfaz.Almacen}'
set @salm = '{strSubAlmacen}'
set @tpoTra = '{strTpoTra}'

IF @tpoTra = 'SATRMA'
	BEGIN
		IF @alm = 'CED'
			BEGIN
				IF @salm like '%V'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE alm in ('CED')
						and (cve like '%X' or cve like '%R')
					END
				ELSE IF @salm like '%X'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE alm in ('CED')
						and (cve like '%V' or cve like '%R')
					END
				ELSE IF @salm like '%R'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE (alm in ('CED')
						and (cve like '%V' or cve like '%X')) or
						(alm not in ('CCD','CDC','CDF','CDN','CE2','CED','CEF','ZFV','CMO','FCD','FX2','INF','INS','NTX','PCD','PNA','PS2','SAA','Z4A','ZAJ','ZCY','ZGR','ZLR','ZMA','ZME','ZSP','ZTF','ZTO','CCA','CNA','PSU','FAX','ZXO',@alm)
						and (cve like '%V'))
					END
				ELSE
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
					END
			END
		ELSE IF @alm = 'CEF'
			BEGIN
				IF @salm like '%V'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE alm in ('CEF')
						and (cve like '%X' or cve like '%R')
					END
				ELSE IF @salm like '%X'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE alm in ('CEF')
						and (cve like '%V' or cve like '%R')
					END
				ELSE IF @salm like '%R'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE (alm in ('CEF')
						and (cve like '%V' or cve like '%X')) or
						(alm not in ('CCD','CDC','CDF','CDN','CE2','CED','CEF','ZFV','CMO','FCD','FX2','INF','INS','NTX','PCD','PNA','PS2','SAA','Z4A','ZAJ','ZCY','ZGR','ZLR','ZMA','ZME','ZSP','ZTF','ZTO','CCA','CNA','PSU','FAX','ZXO',@alm)
						and (cve like '%V'))
					END
				ELSE
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
					END
			END
		ELSE
			BEGIN
				IF @salm like '%V'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE alm not in ('CCD','CDC','CDF','CDN','CE2','CMO','FCD','FX2','INF','INS','NTX','PCD','PNA','PS2','SAA','Z4A','ZAJ','ZCY','ZGR','ZLR','ZMA','ZME','ZSP','ZTF','ZTO','CCA','CNA','PSU','FAX','ZXO',@alm)
						and (cve like '%V')
					END
				ELSE IF @salm like '%X'
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
						UNION
						SELECT cve Id, des Descripcion FROM invsas
						WHERE alm in ('CED')
						and (cve like '%X')
					END
				ELSE
					BEGIN
						SELECT '0' Id, 'Seleccione el Almacén' Descripcion
					END
			END
	END
ELSE
	BEGIN
		SELECT '0' Id, 'Seleccione el Almacén' Descripcion
	END
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarAlmacenes_Todos()
    {
        StringBuilder sb = new StringBuilder();

        string strAlm;
        strAlm = "'" + ControlInterfaz.Almacen + "'";

        sb.Append($@"
SELECT '0' Id, 'Seleccione el Almacén' Descripcion
UNION
SELECT 
    cve Id, (cve + ' - ' + des) Descripcion
FROM
    invsas
WHERE 
    alm IN ({strAlm})
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarTransacciones()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append($@"
SELECT 0 orden, 0 traspaso, '0' Id, 'Seleccione Transaccion' Descripcion
UNION
SELECT 
B.id orden, traspaso, A.cve id, (A.cve + ' - ' + LTRIM(RTRIM(A.nom_tra))) Descripcion 
FROM 
tpotra A
inner join tc_mov_inv_orig_tpo_tra B on A.cve = B.tpo_tra
WHERE
A.ban_tra_cia != '0'
AND A.st != '10' 
and A.cve in ({strFiltroTransaccion})
order by orden, traspaso
");

        return ConsultaDataSet(sb);
    }

    public static DataTable RecuperarTransacciones_Filtro(string strFiltro)
    {
        DataTable dtRespuesta = new DataTable();
        DataSet dsRespuesta = new DataSet();
        StringBuilder sb = new StringBuilder();
        sb.Append($@"
SELECT 
B.id orden, traspaso, A.cve id, (LTRIM(RTRIM(A.cve)) + ' - ' + LTRIM(RTRIM(A.nom_tra))) Descripcion
FROM 
tpotra A
inner join tc_mov_inv_orig_tpo_tra B on A.cve = B.tpo_tra
WHERE
A.ban_tra_cia != '0'
AND A.st != '10' 
AND A.cve IN ({strFiltroTransaccion})
AND (a.cve like '%{strFiltro}%' or a.nom_tra like '%{strFiltro}%')
ORDER BY orden, traspaso
");

        dsRespuesta = ConsultaDataSet(sb);

        try
        {
            if (dsRespuesta.Tables.Count > 0)
                dtRespuesta = dsRespuesta.Tables[0];
        }
        catch { }

        return dtRespuesta;
    }

    public static String RecuperarTipoTransaccion(string strCve)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select ent_sal from tpotra where cve = '{strCve}'
");

        return ConsultaString(sb);
    }

    public static DataSet Recupera_Validacion_Transaccion_Traspaso(String strTpoTra)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tc_mov_inv_orig_tpo_tra where tpo_tra = '{strTpoTra}' --and mov_x_transaccion = 1
");

        return ConsultaDataSet(sb);
    }

    public static DataSet Recupera_Validacion_Transaccion_Traspaso_DOble(String strTpoTra)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tc_mov_inv_orig_tpo_tra where tpo_tra = '{strTpoTra}' and mov_x_transaccion = 2
");

        return ConsultaDataSet(sb);
    }

    public static DataSet Recupera_Contrapartida(String strTpoTra)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tc_mov_inv_orig_tpo_tra where tpo_tra = '{strTpoTra}'
");

        return ConsultaDataSet(sb);
    }

    public static String Recupera_AlmacenesTpoTra(String strTpoTra)
    {
        StringBuilder sb = new StringBuilder();
        string strRespuesta = "";

        sb.Append($@"
select sub_alm from tc_mov_inv_tpotra_vs_subalm where tpo_tra = '{strTpoTra}'
");

        return ConsultaString(sb);
    }

    public static DataSet Recupera_Validacion_Transaccion_Traspaso_Disponible(String strTpoTra, String strConsecOrig, String strReferencia)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select *, CASE WHEN consec_dest = '' THEN '' ELSE consec_dest END destino from tc_mov_inv_folio_consec_ref where tpo_tra = '{strTpoTra}' and (consec_orig = '{strConsecOrig.Trim().PadLeft(8, ' ')}' or referencia = '{strReferencia.Trim()}') and tpo_tra not in ('SACAFI','ENCAFI')
union
select *, CASE WHEN cancelacion = 0 THEN '' ELSE consec_dest END destino from tc_mov_inv_folio_consec_ref where tpo_tra = '{strTpoTra}' and (consec_orig = '{strConsecOrig.Trim().PadLeft(8, ' ')}' or referencia = '{strReferencia.Trim()}') and tpo_tra in ('SACAFI','ENCAFI') and cancelacion = 0
");

        return ConsultaDataSet(sb);
    }

    public static DataSet Recupera_Validacion_Transaccion_ContraPartida(String strConsecOrig)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tc_mov_inv_folio_consec_ref where consec_orig = '{strConsecOrig.Trim().PadLeft(8, ' ')}' or consec_dest = '{strConsecOrig.Trim().PadLeft(8, ' ')}'
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarDatosAlmacen(string strCve)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
DECLARE @alm char(3)
select @alm=alm from invsas where cve = '{strCve}'
SELECT 
(SELECT depto FROM comdep WHERE almacen = @alm) Departamento,
(SELECT des FROM invalm WHERE cia = 'GZA' AND cve = @alm) Zona
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarArticulos(string strCadena, string strAlm, string strTipoMov, string strProveedor = "")
    {
        string strCadenaFiltro = "";
        string strCadenaFiltroProveedor = "";

        if (strTipoMov == "SGRANE")
            strCadenaFiltro = "AND A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "EGRANE")
            strCadenaFiltro = "AND A.art in (select art_contra from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "ECHECA")
            strCadenaFiltro = "AND A.art not in (select art_base from tc_mov_inv_art_contr A (NOLOCK) where A.tpotra = 'SCHECA' and estatus = 1) and A.s_lin not in (select cve from invsli where cve in ('105 ','1380'))";
        else if (strTipoMov == "SCHECA")
            strCadenaFiltro = "AND A.art not in (select art_contra from tc_mov_inv_art_contr A (NOLOCK) where A.tpotra = 'SCHECA' and estatus = 1) and A.s_lin not in (select cve from invsli where cve in ('105 ','1380'))";
        else if (strTipoMov == "SAMEVE")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('30 '))";
        else if (strTipoMov == "EMECON")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where (lin = '27  ' and s_lin = '1190' and fam = '8139') or (des1 like '%reja%' and lin in ('18','36')))";
        else if (strTipoMov == "1SAUIN")
            strCadenaFiltro = "AND (A.art in (select art from inviar (NOLOCK) where (lin = '36  ' and s_lin not in ('0204') and fam not in ('6924','6926') and des1 not like '%reja%' and art not like 'U%' and art not like 'IBOT%' and des1 not like '%tarjeta%') or art in ('0000399','0000400','0000406','0000408','INS1029')) or A.art in (select art_base from tc_mov_inv_art_contr where (tpotra = @tpotra or contra_trf = @tpotra)))";
        //else if (strTipoMov == "SMRC" || strTipoMov == "EMRC")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMRS" || strTipoMov == "EMRS")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMRP" || strTipoMov == "EMRP")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMRCO" || strTipoMov == "EMRCO")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        ////else if (strTipoMov == "SMDACL" || strTipoMov == "EMDACL")
        ////    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMRMTO" || strTipoMov == "EMRMTO")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMRI" || strTipoMov == "EMRI")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMRTAR" || strTipoMov == "EMRTAR")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMELOG" || strTipoMov == "EMELOG")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "SMECAD" || strTipoMov == "EMECAD")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        //else if (strTipoMov == "EMERMA" || strTipoMov == "SMERMA")
        //    strCadenaFiltro = "AND A.art not in (select art from inviar (NOLOCK) where lin in ('30 '))";
        else if (strTipoMov == "SMEREC")
            strCadenaFiltro = "AND A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "EMEREC")
            strCadenaFiltro = "AND A.art in (select art_contra from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "SALMAB")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin not in ('03  '))";
        else if (strTipoMov == "SAMCRE")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('03  '))";
        else if (strTipoMov == "SAMCOM")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('03  '))";
        else if (strTipoMov == "SADECO")
            strCadenaFiltro = "AND A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "SAPOIC" || strTipoMov == "ENPOIC")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('03  ') and controlado = 'P')";
        else if (strTipoMov == "SMDQ")
            strCadenaFiltro = "AND A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "SMDL")
            strCadenaFiltro = "AND A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "SMDJ")
            strCadenaFiltro = "AND A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "EPCHI" || strTipoMov == "SPCHI")
            strCadenaFiltro = "AND A.art in (select art from inviar where lin in ('28  ','22  ') and controlado = 'P')";
        else if (strTipoMov == "EFCRCD" || strTipoMov == "SFCRCD")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('03  ') and controlado = 'P')";
        else if (strTipoMov == "SPERSO")
            strCadenaFiltro = "AND A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra))";
        else if (strTipoMov == "SCOCZO" || strTipoMov == "ECOCZO")
            strCadenaFiltro = "AND (A.art in (select art_base from tc_mov_inv_art_contr (NOLOCK) where estatus = 1 and (tpotra = @tpotra or contra_trf = @tpotra)) or (A.des1 like '%1era%' and A.lin = '30  '))";
        else if (strTipoMov == "EDICFV" || strTipoMov == "SDICFV")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('30  '))";
        else if (strTipoMov == "EECHI" || strTipoMov == "SECHI")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('22  ','28  ') and controlado = 'P')";
        else if (strTipoMov == "EMSEM" || strTipoMov == "SMSEM")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('22  ','28  ') and controlado = 'P')";
        else if (strTipoMov == "SFMCC")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin not in ('30  '))";
        else if (strTipoMov == "SDJAM" || strTipoMov == "EDJAM")
            strCadenaFiltro = "AND A.art in ('0230131','9201252')";
        else if (strTipoMov == "SVMERM")
            strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin not in ('30  ','03  '))";
        //else if (strTipoMov == "SMCC" || strTipoMov == "EMCC")
        //    strCadenaFiltro = "AND A.art in (select art from inviar (NOLOCK) where lin in ('01  ','15  ','16  ','17  ','19  '))";

        if (strProveedor.Trim() != "")
            strCadenaFiltroProveedor = "AND C.cve_pro = '" + strProveedor + "'";

        StringBuilder sb = new StringBuilder();

        sb.Append($@"
declare @articulo varchar(60), @tpotra varchar(6), @alm varchar(3), @salm varchar(4)
set @articulo = '{strCadena}'
set @tpotra = '{strTipoMov}'
set @alm = '{strAlm.Substring(0, 3)}'
set @salm = '{strAlm}'
SELECT
	LTRIM(RTRIM(A.art)) Id, LTRIM(RTRIM(A.art)) + ' - ' + LTRIM(RTRIM(A.des1)) Descripcion
FROM
	inviar A (NOLOCK)
    INNER JOIN invars B (NOLOCK) ON A.art = B.cve_art AND B.sub_alm = @salm
    INNER JOIN invart C (NOLOCK) ON A.art = C.art AND C.alm = @alm
WHERE 
	A.status = '00'
	AND (A.art LIKE '%' + @articulo + '%' OR A.cve_lar LIKE '%' + @articulo + '%' OR A.des1 LIKE '%' + @articulo + '%')
    {strCadenaFiltro}
    {strCadenaFiltroProveedor}
order by 2
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarProveedores()
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select '000000000' proveedor, 'Seleccione' nom union
select LTRIM(RTRIM(proveedor)) proveedor, (LTRIM(RTRIM(proveedor)) + ' - ' + LTRIM(RTRIM(nom))) nom from cprprv
order by proveedor
");

        return ConsultaDataSet(sb);
    }

    public static DataTable Recupera_Proveedor_Busqueda(string strCadena)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
declare @cadena varchar(80)
set @cadena = '{strCadena}'
select LTRIM(RTRIM(proveedor)) proveedor, (LTRIM(RTRIM(proveedor)) + ' - ' + LTRIM(RTRIM(nom))) nom  from cprprv where proveedor like '%' + @cadena + '%' or nom like '%' + @cadena + '%'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static string RecuperarArticulo_contra(string strTpoTra, string strArt)
    {
        string strSalida = "";

        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select art_contra from tc_mov_inv_art_contr where tpoTra = '{strTpoTra}' and art_base = '{strArt}'
");

        DataSet dsDato = ConsultaDataSet(sb);

        if (dsDato.Tables.Count > 0)
        {
            if (dsDato.Tables[0].Rows.Count > 0)
            {
                strSalida = dsDato.Tables[0].Rows[0][0].ToString().Trim();
            }
        }

        return strSalida;
    }

    public static DataSet RecuperarDatosArticulo(string strCveArt, string strSubAlm)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
SELECT 
	A.fac_ent_sal Factor, A.fac_minimo FactorMin, A.existencia Existenca, A.cto_prom Costo,
	C.moneda Moneda, 'PZA' Empaque, C.controlado Controlado
	, (D.imp1 /100) IVA, C.des1
	, CASE WHEN C.lin = '03  ' THEN 1.00 ELSE CASE WHEN LTRIM(RTRIM(C.uds_cont)) in ('GR','GRS','GRA','GRS,','GRS.','GMS','GRAG','GR}}','MIL','ML','ML.','ML}},') THEN (C.contenido/1000) WHEN C.contenido = 0.00 THEN 1.00 ELSE C.contenido END END contenido
	, CASE
		WHEN LTRIM(RTRIM(C.uds_cont)) in ('GR','GRS','GRA','GRS,','GRS.','GMS','GRAG','GR}}') THEN 'KG'
		WHEN LTRIM(RTRIM(C.uds_cont)) in ('MIL','ML','ML.','ML}},') THEN 'LT'
		ELSE C.uds_cont END uds_cont
FROM invars A (index= invars2)
INNER JOIN invart B (index= invart2) ON A.cia = B.cia AND A.alm = B.alm AND A.cve_art = B.art
INNER JOIN inviar C (index= inviar2) ON A.cve_art = C.art
INNER JOIN comimp D ON B.imp1 = D.clave and D.modulo = 'C'
WHERE 
	A.cia  =  'GZA' 
	AND A.alm  =  '{ControlInterfaz.Almacen}' 
	AND A.sub_alm  =  '{strSubAlm}'
	AND A.cve_art  =  '{strCveArt}'
");

        return ConsultaDataSet(sb);
    }

    public static DataSet RecuperarMotivos(string strCadena)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select
	codigo Id, LTRIM(RTRIM(codigo)) + ' - ' + LTRIM(RTRIM(des)) Descripcion
FROM
	invcve 
WHERE
	(codigo LIKE '%{strCadena}%' OR des LIKE '%{strCadena}%')
");

        return ConsultaDataSet(sb);
    }

    public static String RecuperarString(String strAlm, String strTipoTra, List<Articulos> list)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
BEGIN TRANSACTION
BEGIN TRY

    INSERT INTO 
    ");
    
        foreach(Articulos art in list)
        {
            sb.Append($@"INSERT INTO {art.Clave}");
        }

        sb.Append($@"
    COMMIT
    SELECT 'Movimineto agregado'
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error: ' + ERROR_MESSAGE()
END CATCH


");

        return ConsultaString(sb);
    }

    public static String EliminaDetalleTemporal(String strTipoTra, String strUsuario)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
BEGIN TRANSACTION
BEGIN TRY


    DECLARE @fecha varchar(8), @tpo_tra varchar(6), @usuario varchar(10), @llave varchar(25)
    SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))
    SET @tpo_tra = '{strTipoTra.Trim()}'
    SET @usuario = '{strUsuario.Trim()}'
    SET @llave = @fecha + @tpo_tra + @usuario
    DELETE FROM td_mov_inv_articulos WHERE llave = @llave
    
    SELECT 'BORRADO OK'
    
    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error: ' + ERROR_MESSAGE()
END CATCH
");

        return ConsultaString(sb);
    }

    public static String InsertarDetalleTemporal(String strTipoTra, String strUsuario, String intNumPar, String strArticulo, String strDes1, String intCantidad, String strEmpaque, String strCosto, String strMotivoMov)
    {
        StringBuilder sb = new StringBuilder();

        intNumPar = intNumPar.Trim().PadLeft(3, ' ');

        sb.Append($@"
BEGIN TRANSACTION
BEGIN TRY


    DECLARE @fecha varchar(8), @llave varchar(25), @tpo_tra varchar(6), @usuario varchar(10), @num_par int, @art varchar(15), @des1 varchar(60), @cantidad money, @empaque varchar(10), @costo money, @MotivoMov varchar(2)
    SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))
    SET @tpo_tra = '{strTipoTra.Trim()}'
    SET @usuario = '{strUsuario.Trim()}'
    SET @num_par = '{intNumPar}'
    SET @art = '{strArticulo.Trim()}'
    SET @des1 = '{strDes1.Trim()}'
    SET @cantidad = {intCantidad.Trim()}
    SET @empaque = '{strEmpaque.Trim()}'
    SET @costo = {strCosto.Trim()}
    SET @MotivoMov = '{strMotivoMov.Trim()}'
    SET @llave = @fecha + @tpo_tra + @usuario
    INSERT INTO td_mov_inv_articulos
    (fecha, llave, tpo_tra, usuario, num_par, art, des1, cantidad, empaque, costo, MotivoMov)
    VALUES
    (@fecha, @llave, @tpo_tra, @usuario, @num_par, @art, @des1, @cantidad, @empaque, @costo, @MotivoMov)
    SELECT 'Elemento agregado a temporal'

    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error: ' + ERROR_MESSAGE()
END CATCH
");

        return ConsultaString(sb);
    }

    public static String ObtieneConsecutivo_invmhd(String strCia, String strAlm, String strSalm)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
exec Consecutivo_ALM @cia='{strCia}',@alm='{strAlm}',@salm='{strSalm}'
");

        return ConsultaString(sb);
    }

    public static DataSet EjecutaAltaProceso(String consec_orig, String cia, String alm, String salm, String usuario, String tpo_tra, String tpo_tra_ent_sal, String traspaso, String cia_des, String alm_des, String salm_des, String consec_orig_des, String strComentEnt_01, String strComentEnt_02, String strAutorizacion)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
EXEC sp_inv_mov_registra_mov '{consec_orig}', '{cia}', '{alm}', '{salm}', '{usuario}', '{tpo_tra}', '{tpo_tra_ent_sal}', '{traspaso}', '{cia_des}', '{alm_des}', '{salm_des}', '{consec_orig_des.Trim().PadLeft(8,' ')}', '{strComentEnt_01}', '{strComentEnt_02}', '{strAutorizacion}'
");

        return ConsultaDataSet(sb);
    }

    public static DataSet EjecutaAltaMovInvCompra(String strFolio, string strConsecutivo, String cia, String alm, String strUsrCto, string strUnidad, string strTransaccion)
    {
        StringBuilder sb = new StringBuilder();

        strConsecutivo = strConsecutivo.Trim().PadLeft(8, ' ');

        sb.Append($@"
EXEC sp_comp_plaza_afecta_inv '{strConsecutivo}', '{cia}', '{alm}','', '{strUsrCto}', '{strTransaccion}', 0, 1, '', '', '', '', '', '', '', {strFolio}, '{strUnidad}'
");

        return ConsultaDataSet(sb);
    }

    public static DataSet EjecutaAltaProceso_2Mov(String consec_orig_mov_01, String consec_orig_mov_02, String cia, String alm, String salm, String cia_des, String alm_des, String salm_des, string str_salm_mov_2, String tpo_tra_mov_01, String tpo_tra_mov_02, String tpo_tra_ent_sal_mov_01, String tpo_tra_ent_sal_mov_02, String usuario, String strComentEnt_01, String strComentEnt_02, String strAutorizacion)
    {
        StringBuilder sb = new StringBuilder();

        if (!bl_ValidaExisteObjeto("sp_inv_mov_registra_mov_doble"))
        {
            sb.Append($@"
EXEC sp_inv_mov_registra_mov '{consec_orig_mov_01}', '{cia}', '{alm}', '{salm}', '{usuario}', '{tpo_tra_mov_01}', '{tpo_tra_ent_sal_mov_01}', '1', '{cia_des}', '{alm_des}', '{salm_des}', '', '{strComentEnt_01}', '{strComentEnt_02}', '{strAutorizacion}';
EXEC sp_inv_mov_registra_mov '{consec_orig_mov_02}', '{cia}', '{alm}', '{str_salm_mov_2}', '{usuario}', '{tpo_tra_mov_02}', '{tpo_tra_ent_sal_mov_02}', '2', '{cia_des}', '{alm_des}', '{salm_des}', '{consec_orig_mov_01.Trim().PadLeft(8, ' ')}', '{strComentEnt_01}', '{strComentEnt_02}', '{strAutorizacion}';
            ");
        }
        else
        {
            sb.Append($@"
EXEC sp_inv_mov_registra_mov_doble '{consec_orig_mov_01}', '{cia}', '{alm}', '{salm}', '{tpo_tra_mov_01}', '{tpo_tra_ent_sal_mov_01}','{consec_orig_mov_02}', '{cia}', '{alm}', '{str_salm_mov_2}', '{tpo_tra_mov_02}', '{tpo_tra_ent_sal_mov_02}', '{usuario}', '{strComentEnt_01}', '{strComentEnt_02}', '{strAutorizacion}';
");

        }

        return ConsultaDataSet(sb);
    }

    public static DataSet Recupera_Validacion_ENTEME(String strConsec_orig, String strTpoTra, String strUsuario)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
DECLARE @fecha varchar(8), @llave varchar(25), @tpo_tra varchar(6), @usuario varchar(10), @consec_orig varchar(8), @tpo_tra_contra char(6)
SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))
SET @consec_orig = '{strConsec_orig.PadLeft(8, ' ')}'
SET @tpo_tra = '{strTpoTra}'
SET @tpo_tra_contra = (select contra_trf from tc_mov_inv_orig_tpo_tra where tpo_tra = @tpo_tra)
SET @usuario = '{strUsuario}'
SET @llave = @fecha + @tpo_tra + @usuario
with tabla_mov as (
select
H.consec_orig, H.alm, H.salm, H.tpo_tra
, D.cve_art, D.unid, D.des_art, D.costo
from invmhd H (nolock)
inner join invmdt D (nolock) on H.consec_orig = D.consec_orig and H.alm = D.alm and H.salm = D.salm
where H.consec_orig = @consec_orig)
, tabla_temp as (
select * from td_mov_inv_articulos where llave = @llave)
, tabla_diferencia_01 as (
select cve_art from tabla_mov
union
select art cve_art from tabla_temp
)
, tabla_diferencia_02 as (
select A.cve_art
, CASE WHEN B.unid is null THEN 'No existe el artículo en el movimiento ' + @tpo_tra_contra WHEN C.cantidad is null THEN 'No existe el artículo en el movimiento actual' ELSE 'Artículo OK' END as Mensaje
, ISNULL(B.unid,0) inv_unid, ISNULL(B.costo,0) inv_costo, ISNULL(C.cantidad,0) tmp_cantidad, ISNULL(C.costo,0) tmp_costo
from tabla_diferencia_01 A
left join tabla_mov B on A.cve_art = B.cve_art
left join tabla_temp C on A.cve_art = C.art
)
, tabla_diferencia_03 as (
select cve_art
WHEN inv_unid <> tmp_cantidad and (1- ( CASE WHEN inv_costo = 0 AND tmp_costo = 0 THEN 0 WHEN (inv_costo = 0 and tmp_costo <> 0) OR (inv_costo <> 0 and tmp_costo = 0) THEN 1 WHEN inv_costo > tmp_costo THEN tmp_costo/inv_costo WHEN inv_costo < tmp_costo THEN inv_costo/tmp_costo ELSE 1 END)) > 0.15  THEN 'Cantidad y Costo Diferente en Artículo'
	   WHEN inv_unid <> tmp_cantidad and inv_costo = tmp_costo THEN 'Cantidad Diferente en Artículo'
	   WHEN inv_unid = tmp_cantidad and (1- ( CASE WHEN inv_costo = 0 AND tmp_costo = 0 THEN 0 WHEN (inv_costo = 0 and tmp_costo <> 0) OR (inv_costo <> 0 and tmp_costo = 0) THEN 1 WHEN inv_costo > tmp_costo THEN tmp_costo/inv_costo WHEN inv_costo < tmp_costo THEN inv_costo/tmp_costo ELSE 1 END)) > 0.15 THEN 'Costo Diferente en Artículo'
	   WHEN inv_unid = tmp_cantidad and inv_costo = tmp_costo THEN 'Artículo OK' END Mensaje
, inv_unid, tmp_cantidad, inv_costo, tmp_costo
from tabla_diferencia_02 where Mensaje = 'Artículo OK'
union 
select * from tabla_diferencia_02 where Mensaje like '%No existe el artículo%'
)
select
LTRIM(RTRIM(cve_art)) cve_art, LTRIM(RTRIM(Mensaje)) Mensaje, inv_unid, tmp_cantidad, inv_costo, tmp_costo
from tabla_diferencia_03
where Mensaje <> 'Artículo OK'
");

        return ConsultaDataSet(sb);
    }

    private static string Query_Mov_especiales(String strTpoTra_mov_01, String strTpoTra_mov_02, String strUsuario, String strAlmacen)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
DECLARE @fecha varchar(8), @llave_mov01 varchar(25), @llave_mov02 varchar(25), @tpo_tra_mov01 varchar(6), @tpo_tra_mov02 varchar(6), @usuario varchar(10), @alm varchar(3)
SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))
SET @tpo_tra_mov01 = '{strTpoTra_mov_01}'
SET @tpo_tra_mov02 = '{strTpoTra_mov_02}'
SET @usuario = '{strUsuario}'
SET @alm = '{strAlmacen}'
SET @llave_mov01 = @fecha + @tpo_tra_mov01 + @usuario
SET @llave_mov02 = @fecha + @tpo_tra_mov02 + @usuario

WITH tabla_mov01 as (
    select
    A.*, (LTRIM(RTRIM(B.fac_ent_sal0)) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.lin))) ) fac_ent_sal0, B.contenido, B.uds_cont
    from td_mov_inv_articulos A
    inner join inviar B (nolock) on A.art = B.art
    inner join invart C (NOLOCK) on A.art = C.art and C.alm = @alm
    where A.llave = @llave_mov01
    and A.art not in (select E.art from tc_mov_inv_art_checador E (NOLOCK))
    union
    select
    A.*, ( (CASE WHEN D.lin = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.lin))) ELSE '' END) + (CASE WHEN D.s_lin = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.s_lin))) ELSE '' END) + (CASE WHEN D.fam = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.fam))) ELSE '' END) + (CASE WHEN D.s_fam = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.s_fam))) ELSE '' END) + (CASE WHEN D.marca = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.marca))) ELSE '' END) ) fac_ent_sal0
    , B.contenido, B.uds_cont
    from td_mov_inv_articulos A
    inner join inviar B (nolock) on A.art = B.art
    inner join invart C (NOLOCK) on A.art = C.art and C.alm = @alm
    inner join tc_mov_inv_art_checador D (NOLOCK) on A.art = D.art
    where A.llave = @llave_mov01
)
, tabla_mov02 as (
    select
    A.*, (LTRIM(RTRIM(B.fac_ent_sal0)) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.lin))) ) fac_ent_sal0, B.contenido, B.uds_cont
    from td_mov_inv_articulos A
    inner join inviar B (nolock) on A.art = B.art
    inner join invart C (NOLOCK) on A.art = C.art and C.alm = @alm
    where A.llave = @llave_mov02
    and A.art not in (select E.art from tc_mov_inv_art_checador E (NOLOCK))
    union
    select
    A.*, ( (CASE WHEN D.lin = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.lin))) ELSE '' END) + (CASE WHEN D.s_lin = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.s_lin))) ELSE '' END) + (CASE WHEN D.fam = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.fam))) ELSE '' END) + (CASE WHEN D.s_fam = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.s_fam))) ELSE '' END) + (CASE WHEN D.marca = 1 THEN '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B.marca))) ELSE '' END) ) fac_ent_sal0
    , B.contenido, B.uds_cont
    from td_mov_inv_articulos A
    inner join inviar B (nolock) on A.art = B.art
    inner join invart C (NOLOCK) on A.art = C.art and C.alm = @alm
    inner join tc_mov_inv_art_checador D (NOLOCK) on A.art = D.art
    where A.llave = @llave_mov02
)
, tabla_fact_distintos as (
    select distinct fac_ent_sal0 from tabla_mov01 union
    select distinct fac_ent_sal0 from tabla_mov02
)
, tabla_suma_total_mov01 as (
    select fac_ent_sal0, SUM(cantidad) cantidad from tabla_mov01 group by fac_ent_sal0
)
, tabla_suma_total_mov02 as (
    select fac_ent_sal0, SUM(cantidad) cantidad from tabla_mov02 group by fac_ent_sal0
)
, tabla_cantidades_totales as (
    select
    A.fac_ent_sal0, isnull(B.cantidad,0) cantidad_mov_01, isnull(C.cantidad,0) cantidad_mov_02
    , ( isnull(B.cantidad,0) - isnull(C.cantidad,0) ) diferencia
    from tabla_fact_distintos A
    left join tabla_suma_total_mov01 B on A.fac_ent_sal0 = B.fac_ent_sal0
    left join tabla_suma_total_mov02 C on A.fac_ent_sal0 = C.fac_ent_sal0
)
, tabla_pre_todos_articulos as (
    select
    A.fac_ent_sal0
    ,isnull(B.tpo_tra,@tpo_tra_mov01) tpo_tra_01, isnull(B.art,'---------------') art_01, isnull(B.des1,'---------------') art_des_01
    , isnull(B.cantidad,0) cantidad_01, isnull(B.costo,0) costo_01, isnull(B.contenido,0) contenido_01, isnull(B.uds_cont,'---') uds_cont_01
    ,isnull(C.tpo_tra,@tpo_tra_mov02) tpo_tra_02, isnull(C.art,'---------------') art_02, isnull(C.des1,'---------------') art_des_02
    , isnull(C.cantidad,0) cantidad_02, isnull(C.costo,0) costo_02, isnull(C.contenido,0) contenido_02, isnull(C.uds_cont,'---') uds_cont_02
    from tabla_fact_distintos A
    left join tabla_mov01 B ON A.fac_ent_sal0 = B.fac_ent_sal0 and B.art not in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1) and B.art not in (select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)
    left join tabla_mov02 C ON A.fac_ent_sal0 = C.fac_ent_sal0 and C.art not in (select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1) and C.art not in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)
    union
    select
    (LTRIM(RTRIM(CONVERT(VARCHAR,B11.cve_pro))) + '-' +  LTRIM(RTRIM(CONVERT(VARCHAR,B1.lin))) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B1.s_lin))) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B1.s_fam)))) fac_ent_sal0
    , @tpo_tra_mov01 tpo_tra_01, A.art_base art_01, B1.des1 art_des_01, ISNULL((B1.Contenido * C1.cantidad),0) cantidad_01, ISNULL(C1.costo,0) costo_01, B1.contenido contenido_01, B1.uds_cont uds_cont_01
    , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_02, B2.des1 art_des_02, ISNULL((B2.Contenido * C2.cantidad),0) cantidad_02, ISNULL(C2.costo,0) costo_02, B2.contenido contenido_02, B2.uds_cont uds_cont_02
    from tc_mov_inv_art_contr A (NOLOCK)
    left join inviar B1 (NOLOCK) on A.art_base = B1.art
    inner join invart B11 (NOLOCK) on B1.art = B11.art and B11.alm = @alm
    left join tabla_mov01 C1 (NOLOCK) on A.art_base = C1.art
    left join inviar B2 (NOLOCK) on A.art_contra = B2.art
    inner join invart B21 (NOLOCK) on B2.art = B21.art and B21.alm = @alm
    left join tabla_mov02 C2 (NOLOCK) on A.art_contra = C2.art
    where A.tpotra = 'SCHECA' and A.estatus = 1
    union
    select
    (LTRIM(RTRIM(CONVERT(VARCHAR,B11.cve_pro))) + '-' +  LTRIM(RTRIM(CONVERT(VARCHAR,B1.lin))) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B1.s_lin))) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B1.s_fam)))) fac_ent_sal0
    , @tpo_tra_mov01 tpo_tra_01, A.art_base art_01, B1.des1 art_des_01, ISNULL((B1.Contenido * C1.cantidad),0) cantidad_01, ISNULL(C1.costo,0) costo_01, B1.contenido contenido_01, B1.uds_cont uds_cont_01
    , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_02, B2.des1 art_des_02, ISNULL((B2.Contenido * C2.cantidad),0) cantidad_02, ISNULL(C2.costo,0) costo_02, B2.contenido contenido_02, B2.uds_cont uds_cont_02
    from tc_mov_inv_art_contr A (NOLOCK)
    inner join inviar B1 (NOLOCK) on A.art_base = B1.art
    inner join invart B11 (NOLOCK) on B1.art = B11.art and B11.alm = @alm
    inner join tabla_mov01 C1 (NOLOCK) on A.art_base = C1.art
    inner join inviar B2 (NOLOCK) on A.art_contra = B2.art
    inner join invart B21 (NOLOCK) on B2.art = B21.art and B21.alm = @alm
    left join tabla_mov02 C2 (NOLOCK) on A.art_contra = C2.art
    where A.tpotra = 'SCHECA' and A.estatus = 1
    union
    select
    (LTRIM(RTRIM(CONVERT(VARCHAR,B11.cve_pro))) + '-' +  LTRIM(RTRIM(CONVERT(VARCHAR,B1.lin))) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B1.s_lin))) + '-' + LTRIM(RTRIM(CONVERT(VARCHAR,B1.s_fam)))) fac_ent_sal0
    , @tpo_tra_mov01 tpo_tra_01, A.art_base art_01, B1.des1 art_des_01, ISNULL((B1.Contenido * C1.cantidad),0) cantidad_01, ISNULL(C1.costo,0) costo_01, B1.contenido contenido_01, B1.uds_cont uds_cont_01
    , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_02, B2.des1 art_des_02, ISNULL((B2.Contenido * C2.cantidad),0) cantidad_02, ISNULL(C2.costo,0) costo_02, B2.contenido contenido_02, B2.uds_cont uds_cont_02
    from tc_mov_inv_art_contr A (NOLOCK)
    inner join inviar B1 (NOLOCK) on A.art_base = B1.art
    inner join invart B11 (NOLOCK) on B1.art = B11.art and B11.alm = @alm
    left join tabla_mov01 C1 (NOLOCK) on A.art_base = C1.art
    inner join inviar B2 (NOLOCK) on A.art_contra = B2.art
    inner join invart B21 (NOLOCK) on B2.art = B21.art and B21.alm = @alm
    inner join tabla_mov02 C2 (NOLOCK) on A.art_contra = C2.art
    where A.tpotra = 'SCHECA' and A.estatus = 1
)
, tabla_todos_articulos as (
    select * from tabla_pre_todos_articulos
    where
    ((cantidad_01 is not NULL and cantidad_02 is not null)
    or (cantidad_01 is NULL and cantidad_02 is not null)
    or (cantidad_01 is not NULL and cantidad_02 is null))
    and
    ((art_01 <> '---------------' and art_02 <> '---------------')
    or (art_01 = '---------------' and art_02 <> '---------------')
    or (art_01 <> '---------------' and art_02 = '---------------'))
)
, tabla_errores_costo as (
    select
    A.*
    , 1 - CASE WHEN costo_02 = 0 THEN 1
	    ELSE
		    CASE
			    WHEN costo_01 = 0 THEN 1
			    ELSE 
				    CASE WHEN costo_02 > costo_01 THEN (costo_01 / costo_02)
				    ELSE (costo_02 / costo_01) END
		    END
     END diferencia
    from tabla_todos_articulos A
)
");

        return sb.ToString();
    }

    public static string str_Recupera_Porcentaje()
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        string strRespuesta = "0.15";

        sb.Append($@"select * from ThUsuarioAplicacion where aplicacion = 'MOVINV_PORC'");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            strRespuesta = dsRespuesta.Tables[0].Rows[0]["nivel"].ToString().Trim();

        return strRespuesta;
    }

    public static DataTable Recupera_Validacion_Mov_especiales(String strTpoTra_mov_01, String strTpoTra_mov_02, String strUsuario, String strAlmacen, int tipo)
    {
        // tipo == 0 -- Cantidad
        // tipo == 1 -- Costo
        // tipo == 2 -- Contenido

        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";
        string strPorcentajeMov = str_Recupera_Porcentaje();

        if (strTpoTra_mov_01 == "SCHECA")
        {
            strQuery = Query_Mov_especiales(strTpoTra_mov_01, strTpoTra_mov_02, strUsuario, strAlmacen);

            if (tipo == 0)
            {
                strQuery += ", tabla_errores_cantidad as (\n" +
                            "   select\n" +
                            "   'Error en cantidad' as error\n" +
                            "   , A.diferencia, A.fac_ent_sal0, B.tpo_tra_01, B.art_01, B.art_des_01, B.cantidad_01, B.tpo_tra_02, B.art_02, B.art_des_02, B.cantidad_02\n" +
                            "   from tabla_cantidades_totales A\n" +
                            "   inner join tabla_todos_articulos B on A.fac_ent_sal0 = B.fac_ent_sal0\n" +
                            "   where A.diferencia <> 0\n" +
                            "   and B.art_01 not in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   and B.art_02 not in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   union\n" +
                            "   select\n" +
                            "   'Error en cantidad' as error\n" +
                            "   , ABS(ABS(A.cantidad_01) - ABS(A.cantidad_02)) diferencia, A.fac_ent_sal0, A.tpo_tra_01, A.art_01, A.art_des_01, A.cantidad_01, A.tpo_tra_02, A.art_02, A.art_des_02, A.cantidad_02\n" +
                            "   from tabla_todos_articulos A\n" +
                            "   where\n" +
                            "   (ABS(ABS(A.cantidad_01) - ABS(A.cantidad_02))) <> 0\n" +
                            "   and A.art_01 in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   and A.art_02 in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   union\n" +
                            "   select\n" +
                            "   'Error en cantidad' as error\n" +
                            "   , ABS(ABS(A.cantidad_01) - ABS(A.cantidad_02)) diferencia, A.fac_ent_sal0, A.tpo_tra_01, A.art_01, A.art_des_01, A.cantidad_01, A.tpo_tra_02, A.art_02, A.art_des_02, A.cantidad_02\n" +
                            "   from tabla_todos_articulos A\n" +
                            "   where\n" +
                            "   (ABS(ABS(A.cantidad_01) - ABS(A.cantidad_02))) <> 0\n" +
                            "   and A.art_01 in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   and A.art_02 in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   and (A.cantidad_01 is null or A.cantidad_02 is null or A.costo_01 is null or A.costo_02 is null)\n" +
                            ")\n" +
                            ", tabla_errores as (\n" +
                            "	select * from tabla_errores_cantidad\n" +
                            "	where art_02 not in (select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and contra_trf = 'ECHECA' group by art_contra HAVING COUNT(art_contra) > 1)\n" +
                            ")\n" +
                            "select * from tabla_errores";
            }
            else if (tipo == 1)
            {
                strQuery += ", tabla_errores as (\n" +
                            "   select\n" +
                            "   'Error en costo' as error, diferencia, @tpo_tra_mov01 mov_01, art_01, art_des_01, costo_01, @tpo_tra_mov02 mov_02, art_02, art_des_02, costo_02\n" +
                            "   , CASE WHEN art_01 in ('1402002', '1402050', '1402048', '1402032', '1402003', '1402046', '1402031') and art_02 in ('1402004', '1402052', '1402013', '1402037')\n" +
                            "   	THEN 1\n" +
                            "   	WHEN art_02 in ('1402002', '1402050', '1402048', '1402032', '1402003', '1402046', '1402031') and art_01 in ('1402004', '1402052', '1402013', '1402037')\n" +
                            "   	THEN 1 ELSE 0\n" +
                            "   	END Articulos_Excluidos\n" +
                            "   from tabla_errores_costo\n" +
                            "   where\n" +
                            "   diferencia > " + strPorcentajeMov + "\n" +
                            "   and art_01 not in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA')\n" +
                            "   and art_02 not in (select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA')\n" +
                            ")\n" +
                            "select error, diferencia, mov_01, art_01, art_des_01, costo_01, mov_02, art_02, art_des_02, costo_02 from tabla_errores where Articulos_Excluidos = 0";
            }
            else if (tipo == 2)
            {
                strQuery += ", tabla_errores as (\n" +
                            "   select\n" +
                            "   'Error en contenido' as error\n" +
                            "   , @tpo_tra_mov01 mov_01, art_01, art_des_01, (CONVERT(varchar,contenido_01) + ' ' + uds_cont_01) contenido_01\n" +
                            "   , @tpo_tra_mov02 mov_02, art_02, art_des_02, (CONVERT(varchar,contenido_02) + ' ' + uds_cont_02) contenido_02\n" +
                            "   from tabla_errores_costo \n" +
                            "   where\n" +
                            "   (contenido_01<> contenido_02 or uds_cont_01 <> uds_cont_02) and art_01 <> '' and art_02 <> ''\n" +
                            "   and art_01 not in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   and art_02 not in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            ")\n" +
                            "select * from tabla_errores";
            }
            else if (tipo == 3)
            {
                strQuery += ", tabla_errores_cantidad as (\n" +
                            "   select\n" +
                            "   'Error en cantidad' as error\n" +
                            "   , ABS(ABS(A.cantidad_01) - ABS(A.cantidad_02)) diferencia, A.fac_ent_sal0, A.tpo_tra_01, A.art_01, A.art_des_01, A.cantidad_01, A.tpo_tra_02, A.art_02, A.art_des_02, A.cantidad_02\n" +
                            "   from tabla_todos_articulos A\n" +
                            "   where\n" +
                            "   A.art_01 in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   and A.art_02 in (select art_base from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1 union select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and estatus = 1)\n" +
                            "   and A.art_02 in (select art_contra from tc_mov_inv_art_contr where tpotra = 'SCHECA' and contra_trf = 'ECHECA' group by art_contra HAVING COUNT(art_contra) > 1)\n" +
                            ")\n" +
                            ", tabla_errores as (\n" +
                            "	select * from tabla_errores_cantidad \n" +
                            ")\n" +
                            "select * from tabla_errores";
            }
        }
        else if (strTpoTra_mov_01 == "SGRANE")
        {
            if (tipo == 0)
            {
                strQuery = "DECLARE @fecha varchar(8), @llave_mov01 varchar(25), @llave_mov02 varchar(25), @tpo_tra_mov01 char(6), @tpo_tra_mov02 char(6), @usuario varchar(10)\n" +
                        "SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))\n" +
                        "SET @tpo_tra_mov01 = '" + strTpoTra_mov_01 + "'\n" +
                        "SET @tpo_tra_mov02 = '" + strTpoTra_mov_02 + "'\n" +
                        "SET @usuario = '" + strUsuario + "'\n" +
                        "SET @llave_mov01 = @fecha + @tpo_tra_mov01 + @usuario\n" +
                        "SET @llave_mov02 = @fecha + @tpo_tra_mov02 + @usuario\n" +
                        "\n" +
                        "WITH tabla_mov01 as (\n" +
                        "   select\n" +
                        "   A.*, B.fac_ent_sal0, CASE WHEN B.lin = '03  ' THEN 1.00 ELSE CASE WHEN B.contenido = 0 THEN 1 ELSE B.Contenido END END Contenido, B.uds_cont\n" +
                        "   , ((A.cantidad*(CASE WHEN B.lin = '03  ' THEN 1.00 ELSE CASE WHEN B.contenido = 0 THEN 1 ELSE B.Contenido END END)) / (CASE WHEN B.lin = '03  ' THEN 1.00 ELSE CASE B.uds_cont WHEN 'GR  ' THEN 1000 WHEN 'GRS ' THEN 1000 WHEN 'GRS.' THEN 1000 WHEN 'GMS ' THEN 1000 WHEN 'GR. ' THEN 1000 WHEN 'GRA ' THEN 1000 WHEN 'GR} ' THEN 1000 WHEN 'ML  ' THEN 1000 WHEN 'MIL ' THEN 1000 WHEN 'KG  ' THEN 1 WHEN 'LT. ' THEN 1 WHEN 'LTS ' THEN 1 WHEN 'LT  ' THEN 1 WHEN 'L   ' THEN 1 WHEN ' L  ' THEN 1 ELSE 1 END END ) ) contenido_total, 'KG  ' uds_total\n" +
                        "   from td_mov_inv_articulos A\n" +
                        "   inner join inviar B (nolock) on A.art = B.art\n" +
                        "   where A.llave = @llave_mov01\n" +
                        ")\n" +
                        ", tabla_mov02 as (\n" +
                        "   select\n" +
                        "   A.*, B.fac_ent_sal0, CASE WHEN B.contenido = 0 THEN 1 ELSE B.Contenido END Contenido, B.uds_cont\n" +
                        "   , ((A.cantidad*(CASE WHEN B.contenido = 0 THEN 1 ELSE B.Contenido END)) / (CASE B.uds_cont WHEN 'GR  ' THEN 1000 WHEN 'GRS ' THEN 1000 WHEN 'GRS.' THEN 1000 WHEN 'GMS ' THEN 1000 WHEN 'GR. ' THEN 1000 WHEN 'GRA ' THEN 1000 WHEN 'GR} ' THEN 1000 WHEN 'ML  ' THEN 1000 WHEN 'MIL ' THEN 1000 WHEN 'KG  ' THEN 1 WHEN 'LT. ' THEN 1 WHEN 'LTS ' THEN 1 WHEN 'LT  ' THEN 1 WHEN 'L   ' THEN 1 WHEN ' L  ' THEN 1 ELSE 1 END ) ) contenido_total, 'KG  ' uds_total\n" +
                        "   from td_mov_inv_articulos A\n" +
                        "   inner join inviar B (nolock) on A.art = B.art\n" +
                        "   where\n" +
                        "   A.llave = @llave_mov02\n" +
                        ")\n" +
                        ", tabla_total_articulos as (\n" +
                        "   select\n" +
                        "   @tpo_tra_mov01 tpo_tra_01, C.art art_base, C.des1 articulo_base, C.fac_ent_sal0 fac_ent_sal0_base, C.cantidad cantidad_base, C.costo costo_base, C.contenido_total contenido_total_base, B.uds_total uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, B.art art_contra, B.des1 articulo_contra, B.fac_ent_sal0 fac_ent_sal0_contra, B.cantidad cantidad_contra, B.costo costo_contra, B.contenido_total contenido_total_contra, B.uds_total uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   right join tabla_mov02 B on A.art_contra = B.art\n" +
                        "   right join tabla_mov01 C on A.art_base = C.art\n" +
                        "   where\n" +
                        "   A.estatus = 1\n" +
                        "   union\n" +
                        "   select\n" +
                        "   @tpo_tra_mov01 tpo_tra_01, B.art art_base, B.des1 articulo_base, B.fac_ent_sal0 fac_ent_sal0_base, B.cantidad cantidad_base, B.costo costo_base, B.contenido_total contenido_total_base, B.uds_total uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_contra, C.des1 articulo_contra, 0 fac_ent_sal0_contra, 0 cantidad_contra, 0 costo_contra, 0 contenido_total_contra, 'KG' uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   inner join tabla_mov01 B on A.art_base = B.art and A.art_contra not in (select art from tabla_mov02)\n" +
                        "   inner join inviar C (nolock) on A.art_contra = C.art\n" +
                        "   where\n" +
                        "   A.estatus = 1\n" +
                        "   union\n" +
                        "   select\n" +
                        "   distinct @tpo_tra_mov01 tpo_tra_01, '' art_base, '' articulo_base, 0 fac_ent_sal0_base, 0 cantidad_base, 0 costo_base, 0 contenido_total_base, 'KG' uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_contra, B.des1 articulo_contra, B.fac_ent_sal0 fac_ent_sal0_contra, B.cantidad cantidad_contra, B.costo costo_contra, B.contenido_total contenido_total_contra, 'KG' uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   inner join tabla_mov02 B on A.art_contra = B.art and A.art_contra not in (select D.art_contra from tabla_mov01 C inner join tc_mov_inv_art_contr D on C.art = D.art_base)\n" +
                        "   where\n" +
                        "   A.estatus = 1\n" +
                        ")\n" +
                        ", tabla_cantidades_totales as (\n" +
                        "   select\n" +
                        "   art_contra, SUM(contenido_total_base) contenido_total_base, contenido_total_contra\n" +
                        "   from tabla_total_articulos\n" +
                        "   group by art_contra, contenido_total_contra)\n" +
                        ", tabla_errores as (\n" +
                        "   select\n" +
                        "   'Error en cantidad' as error\n" +
                        "   , ABS(A.contenido_total_base - A.contenido_total_contra) diferencia\n" +
                        "   , B.fac_ent_sal0_contra fac_ent_sal0\n" +
                        "   , B.tpo_tra_01, B.art_base art_01, B.articulo_base art_des_01, B.contenido_total_base cantidad_01\n" +
                        "   , B.tpo_tra_02, B.art_contra art_02, B.articulo_contra art_des_02, B.contenido_total_contra cantidad_02\n" +
                        "   from tabla_cantidades_totales A\n" +
                        "   inner join tabla_total_articulos B ON B.art_contra = A.art_contra\n" +
                        "   where\n" +
                        "   A.contenido_total_base <> A.contenido_total_contra and ABS(A.contenido_total_base - A.contenido_total_contra) >= 0.01\n" +
                        ")\n" +
                        "select * from tabla_errores\n";
            }
            else if (tipo == 1)
            {
                strQuery = "DECLARE @fecha varchar(8), @llave_mov01 varchar(25), @llave_mov02 varchar(25), @tpo_tra_mov01 char(6), @tpo_tra_mov02 char(6), @usuario varchar(10)\n" +
                        "SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))\n" +
                        "SET @tpo_tra_mov01 = '" + strTpoTra_mov_01 + "'\n" +
                        "SET @tpo_tra_mov02 = '" + strTpoTra_mov_02 + "'\n" +
                        "SET @usuario = '" + strUsuario + "'\n" +
                        "SET @llave_mov01 = @fecha + @tpo_tra_mov01 + @usuario\n" +
                        "SET @llave_mov02 = @fecha + @tpo_tra_mov02 + @usuario\n" +
                        "\n" +
                        "WITH tabla_mov01 as (\n" +
                        "   select\n" +
                        "   A.*, B.fac_ent_sal0, B.contenido, B.uds_cont\n" +
                        "   , ((A.cantidad*B.contenido) / (CASE B.uds_cont WHEN 'GR  ' THEN 1000 WHEN 'GRS ' THEN 1000 WHEN 'KG  ' THEN 1 ELSE 1 END ) ) contenido_total, 'KG  ' uds_total\n" +
                        "   from td_mov_inv_articulos A\n" +
                        "   inner join inviar B (nolock) on A.art = B.art\n" +
                        "   where A.llave = @llave_mov01\n" +
                        ")\n" +
                        ", tabla_mov02 as (\n" +
                        "   select\n" +
                        "   A.*, B.fac_ent_sal0, B.contenido, B.uds_cont\n" +
                        "   , ((A.cantidad*B.contenido) / (CASE B.uds_cont WHEN 'GR  ' THEN 1000 WHEN 'GRS ' THEN 1000 WHEN 'KG  ' THEN 1 ELSE 1 END ) ) contenido_total, 'KG  ' uds_total\n" +
                        "   from td_mov_inv_articulos A\n" +
                        "   inner join inviar B (nolock) on A.art = B.art\n" +
                        "   where\n" +
                        "   A.llave = @llave_mov02\n" +
                        ")\n" +
                        ", tabla_total_articulos as (\n" +
                        "   select\n" +
                        "   @tpo_tra_mov01 tpo_tra_01, C.art art_base, C.des1 articulo_base, C.fac_ent_sal0 fac_ent_sal0_base, C.cantidad cantidad_base, C.costo costo_base, C.contenido_total contenido_total_base, B.uds_total uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, B.art art_contra, B.des1 articulo_contra, B.fac_ent_sal0 fac_ent_sal0_contra, B.cantidad cantidad_contra, B.costo costo_contra, B.contenido_total contenido_total_contra, B.uds_total uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   right join tabla_mov02 B on A.art_contra = B.art\n" +
                        "   right join tabla_mov01 C on A.art_base = C.art\n" +
                        "   where A.estatus = 1\n" +
                        "   union\n" +
                        "   select\n" +
                        "   @tpo_tra_mov01 tpo_tra_01, B.art art_base, B.des1 articulo_base, B.fac_ent_sal0 fac_ent_sal0_base, B.cantidad cantidad_base, B.costo costo_base, B.contenido_total contenido_total_base, B.uds_total uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_contra, C.des1 articulo_contra, 0 fac_ent_sal0_contra, 0 cantidad_contra, 0 costo_contra, 0 contenido_total_contra, 'KG' uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   inner join tabla_mov01 B on A.art_base = B.art and A.art_contra not in (select art from tabla_mov02)\n" +
                        "   inner join inviar C (nolock) on A.art_contra = C.art\n" +
                        "   where A.estatus = 1\n" +
                        "   union\n" +
                        "   select\n" +
                        "   distinct @tpo_tra_mov01 tpo_tra_01, '' art_base, '' articulo_base, 0 fac_ent_sal0_base, 0 cantidad_base, 0 costo_base, 0 contenido_total_base, 'KG' uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_contra, B.des1 articulo_contra, B.fac_ent_sal0 fac_ent_sal0_contra, B.cantidad cantidad_contra, B.costo costo_contra, B.contenido_total contenido_total_contra, 'KG' uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   inner join tabla_mov02 B on A.art_contra = B.art and A.art_contra not in (select D.art_contra from tabla_mov01 C inner join tc_mov_inv_art_contr D on C.art = D.art_base)\n" +
                        "   where A.estatus = 1\n" +
                        ")\n" +
                        ", tabla_errores as (\n" +
                        "	select\n" +
                        "	'Error en costo' as error, 0 diferencia\n" +
                        "	, @tpo_tra_mov01 mov_01, art_base art_01, articulo_base art_des_01, costo_base costo_01\n" +
                        "	, @tpo_tra_mov02 mov_02, art_contra art_02, articulo_contra art_des_02, costo_contra costo_02\n" +
                        "	from tabla_total_articulos where costo_base = 0 or costo_contra = 0\n" +
                        ")\n" +
                        "select * from tabla_errores\n";
            }
        }
        else if ((strTpoTra_mov_01 == "SMEREC") && tipo == 0)
        {
            strQuery = "DECLARE @fecha varchar(8), @llave_mov01 varchar(25), @llave_mov02 varchar(25), @tpo_tra_mov01 char(6), @tpo_tra_mov02 char(6), @usuario varchar(10)\n" +
                        "SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))\n" +
                        "SET @tpo_tra_mov01 = '" + strTpoTra_mov_01 + "'\n" +
                        "SET @tpo_tra_mov02 = '" + strTpoTra_mov_02 + "'\n" +
                        "SET @usuario = '" + strUsuario + "'\n" +
                        "SET @llave_mov01 = @fecha + @tpo_tra_mov01 + @usuario\n" +
                        "SET @llave_mov02 = @fecha + @tpo_tra_mov02 + @usuario\n" +
                        "\n" +
                        "WITH tabla_mov01 as (\n" +
                        "   select\n" +
                        "   A.*, B.fac_ent_sal0, B.contenido, B.uds_cont\n" +
                        "   , ((A.cantidad*B.contenido) / (CASE B.uds_cont WHEN 'GR  ' THEN 1000 WHEN 'GRS ' THEN 1000 WHEN 'KG  ' THEN 1 ELSE 1 END ) ) contenido_total, 'KG  ' uds_total\n" +
                        "   from td_mov_inv_articulos A\n" +
                        "   inner join inviar B (nolock) on A.art = B.art\n" +
                        "   where\n" +
                        "   A.llave = @llave_mov01\n" +
                        ")\n" +
                        ", tabla_mov02 as (\n" +
                        "   select\n" +
                        "   A.*, B.fac_ent_sal0, B.contenido, B.uds_cont\n" +
                        "   , A.cantidad contenido_total, 'KG  ' uds_total\n" +
                        "   from td_mov_inv_articulos A\n" +
                        "   inner join inviar B (nolock) on A.art = B.art\n" +
                        "   where\n" +
                        "   A.llave = @llave_mov02\n" +
                        ")\n" +
                        ", tabla_total_articulos as (\n" +
                        "   select\n" +
                        "   @tpo_tra_mov01 tpo_tra_01, C.art art_base, C.des1 articulo_base, C.fac_ent_sal0 fac_ent_sal0_base, C.cantidad cantidad_base, C.costo costo_base, C.contenido_total contenido_total_base, B.uds_total uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, B.art art_contra, B.des1 articulo_contra, B.fac_ent_sal0 fac_ent_sal0_contra, B.cantidad cantidad_contra, B.costo costo_contra, B.contenido_total contenido_total_contra, B.uds_total uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   right join tabla_mov02 B on A.art_contra = B.art\n" +
                        "   right join tabla_mov01 C on A.art_base = C.art\n" +
                        "   where A.estatus = 1\n" +
                        "   union\n" +
                        "   select\n" +
                        "   @tpo_tra_mov01 tpo_tra_01, B.art art_base, B.des1 articulo_base, B.fac_ent_sal0 fac_ent_sal0_base, B.cantidad cantidad_base, B.costo costo_base, B.contenido_total contenido_total_base, B.uds_total uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_contra, C.des1 articulo_contra, 0 fac_ent_sal0_contra, 0 cantidad_contra, 0 costo_contra, 0 contenido_total_contra, 'KG' uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   inner join tabla_mov01 B on A.art_base = B.art and A.art_contra not in (select art from tabla_mov02)\n" +
                        "   inner join inviar C (nolock) on A.art_contra = C.art\n" +
                        "   where A.estatus = 1\n" +
                        "   union\n" +
                        "   select\n" +
                        "   distinct @tpo_tra_mov01 tpo_tra_01, '' art_base, '' articulo_base, 0 fac_ent_sal0_base, 0 cantidad_base, 0 costo_base, 0 contenido_total_base, 'KG' uds_total_base\n" +
                        "   , @tpo_tra_mov02 tpo_tra_02, A.art_contra art_contra, B.des1 articulo_contra, B.fac_ent_sal0 fac_ent_sal0_contra, B.cantidad cantidad_contra, B.costo costo_contra, B.contenido_total contenido_total_contra, 'KG' uds_total_contra\n" +
                        "   from tc_mov_inv_art_contr A\n" +
                        "   inner join tabla_mov02 B on A.art_contra = B.art and A.art_contra not in (select D.art_contra from tabla_mov01 C inner join tc_mov_inv_art_contr D on C.art = D.art_base)\n" +
                        "   where A.estatus = 1\n" +
                        ")\n" +
                        ", tabla_cantidades_totales as (\n" +
                        "   select\n" +
                        "   art_contra, SUM(cantidad_base) contenido_total_base, cantidad_contra contenido_total_contra\n" +
                        "   from tabla_total_articulos\n" +
                        "   group by art_contra, contenido_total_contra, cantidad_contra)\n" +
                        ", tabla_errores as (\n" +
                        "   select\n" +
                        "   'Error en cantidad' as error\n" +
                        "   , ABS(A.contenido_total_base - A.contenido_total_contra) diferencia\n" +
                        "   , B.fac_ent_sal0_contra fac_ent_sal0\n" +
                        "   , B.tpo_tra_01, B.art_base art_01, B.articulo_base art_des_01, B.contenido_total_base cantidad_01\n" +
                        "   , B.tpo_tra_02, B.art_contra art_02, B.articulo_contra art_des_02, B.contenido_total_contra cantidad_02\n" +
                        "   from tabla_cantidades_totales A\n" +
                        "   inner join tabla_total_articulos B ON B.art_contra = A.art_contra\n" +
                        "   where A.contenido_total_base <> A.contenido_total_contra\n" +
                        ")\n" +
                        "select * from tabla_errores";
        }
        else if ((strTpoTra_mov_01 == "SMRC" || strTpoTra_mov_01 == "SMRS" || strTpoTra_mov_01 == "SMRP" || strTpoTra_mov_01 == "SMRCO" || strTpoTra_mov_01 == "SMDACL" || strTpoTra_mov_01 == "SMRMTO" || strTpoTra_mov_01 == "SMRI" || strTpoTra_mov_01 == "SMRTAR" || strTpoTra_mov_01 == "SAMEVE" || strTpoTra_mov_01 == "SMELOG" || strTpoTra_mov_01 == "SMECAD" || strTpoTra_mov_01 == "SACAFI" || strTpoTra_mov_01 == "ENCAFI" || strTpoTra_mov_01 == "SMERMA" || strTpoTra_mov_01 == "EMERMA"))
        {
            if (strTpoTra_mov_01 != "SACAFI" && strTpoTra_mov_01 != "ENCAFI")
                strPorcentajeMov = "0.0001";
            if (tipo == 1)
            {
                strQuery += "DECLARE @fecha varchar(8), @llave_mov01 varchar(25), @llave_mov02 varchar(25), @tpo_tra_mov01 varchar(6), @tpo_tra_mov02 varchar(6), @usuario varchar(10)\n" + 
                            "SET @fecha = (SELECT CONVERT(VARCHAR(8),GETDATE(),112))\n" +
                            "SET @tpo_tra_mov01 = '" + strTpoTra_mov_01 + "'\n" +
                            "SET @tpo_tra_mov02 = '" + strTpoTra_mov_02 + "'\n" +
                            "SET @usuario = '" + strUsuario + "'\n" +
                            "SET @llave_mov01 = @fecha + @tpo_tra_mov01 + @usuario\n" +
                            "SET @llave_mov02 = @fecha + @tpo_tra_mov02 + @usuario\n" +

                            "WITH tabla_mov01 as (\n" +
                            "   select\n" +
                            "   A.*, B.fac_ent_sal0, B.contenido, B.uds_cont\n" +
                            "   from td_mov_inv_articulos A\n" +
                            "   inner join inviar B (nolock) on A.art = B.art\n" +
                            "   where A.llave = @llave_mov01\n" +
                            ")\n" +
                            ", tabla_mov02 as (\n" +
                            "   select\n" +
                            "   A.*, B.fac_ent_sal0, B.contenido, B.uds_cont\n" +
                            "   from td_mov_inv_articulos A\n" +
                            "   inner join inviar B (nolock) on A.art = B.art\n" +
                            "   where A.llave = @llave_mov02\n" +
                            ")\n" +
                            ", tablaCostos as (\n" +
                            "   select\n" +
                            "   A.art, A.des1, A.cantidad, A.empaque, A.costo costo_01, B.costo costo_02\n" +
                            "   , CASE WHEN A.costo > B.costo THEN B.costo/A.costo WHEN B.costo > A.costo THEN A.costo/B.costo WHEN A.costo = B.costo and A.costo = 0 THEN 0 WHEN A.costo = B.costo and A.costo <> 0 THEN 1 END porcentaje\n" +
                            "   from tabla_mov01 A\n" +
                            "   inner join tabla_mov02 B ON A.art = B.art\n" +
                            ")\n" +
                            "select\n" +
                            "'Error en costo' as error, (1-porcentaje) diferencia, @tpo_tra_mov01 mov_01, art art_01, des1 art_des_01, costo_01\n" +
                            ", @tpo_tra_mov02 mov_02, art art_02, des1 art_des_02, costo_02\n" +
                            "from tablaCostos\n" +
                            "where (1-porcentaje) > " + strPorcentajeMov + "\n";
            }
        }

        sb.Append($@"{strQuery}");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataSet Recupera_Articulo_INVMDT(String strCia, String strAlm, String strSAlm, String strConsec_orig)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select
A.cve_art, A.des_art, A.emp_ori, A.fac_ori, B.existencia, B.cto_prom costo, A.cve_mon, A.unid, A.cod_ajus, C.des, A.p_imp1 IVA, (B.cto_prom * (A.p_imp1/100)) costoIVA, A.imp_nor costoIVAPzas
, referencia2
from invmdt A (nolock)
inner join tc_mov_inv_folio_consec_ref FR ON FR.consec_orig = A.Consec_orig and A.alm = FR.alm and A.salm = FR.salm and FR.salm_dest = '{strSAlm}'
inner join invars B (nolock) ON A.cve_art = B.cve_art and FR.alm_dest = B.alm and B.sub_alm = FR.salm_dest
inner join invcve C (nolock) ON A.cod_ajus = C.codigo
where A.cia = '{strCia}' and A.consec_orig = '{strConsec_orig.Trim().PadLeft(8, ' ')}' order by A.num_par
");

        return ConsultaDataSet(sb);
    }

    public static DataSet Recupera_Folios_Pendientes()
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select
A.consec_orig, A.tpo_tra, B.alm, B.salm, A.alm_dest, A.salm_dest, A.referencia
, SUBSTRING(B.f_alt,1,4) + '/' + SUBSTRING(B.f_alt,5,2) + '/' + SUBSTRING(B.f_alt,7,2) f_alt
, SUBSTRING(B.h_alt,1,2) + ':' + SUBSTRING(B.h_alt,3,2) + ':' + SUBSTRING(B.h_alt,5,2) h_alt
, B.usr_alt
from tc_mov_inv_folio_consec_ref A (nolock)
inner join invmhd B (NOLOCK) on A.consec_orig = B.consec_orig
where A.consec_dest = ''
and A.alm_dest = (select CASE WHEN LEN(substring(@@servername,4,3)) = 3 then substring(@@servername,4,3) WHEN LEN(substring(@@servername,4,3)) = 2 then 'Z' + substring(@@servername,4,3) END)
and A.tpo_tra not in (select C.tpo_tra from tc_mov_inv_orig_tpo_tra C where C.contra_trf = '')
--and B.f_alt >= CONVERT(VARCHAR(8),GETDATE(),112)
union
select
A.consec_orig, A.tpo_tra, B.alm, B.salm, A.alm_dest, A.salm_dest, A.referencia
, SUBSTRING(B.f_alt,1,4) + '/' + SUBSTRING(B.f_alt,5,2) + '/' + SUBSTRING(B.f_alt,7,2) f_alt
, SUBSTRING(B.h_alt,1,2) + ':' + SUBSTRING(B.h_alt,3,2) + ':' + SUBSTRING(B.h_alt,5,2) h_alt
, B.usr_alt
from tc_mov_inv_folio_consec_ref A (nolock)
inner join invmhd B (NOLOCK) on A.consec_orig = B.consec_orig
where A.consec_dest <> ''
and A.alm_dest = (select CASE WHEN LEN(substring(@@servername,4,3)) = 3 then substring(@@servername,4,3) WHEN LEN(substring(@@servername,4,3)) = 2 then 'Z' + substring(@@servername,4,3) END)
and A.tpo_tra in ('SACAFI','ENCAFI')
and A.cancelacion = 0
--and B.f_alt >= CONVERT(VARCHAR(8),GETDATE(),112)
order by B.f_alt desc, B.h_alt desc
");

        return ConsultaDataSet(sb);
    }

    public static DataTable Recupera_Mov_Por_Cancelar_Merma(string strConsecOrig = "")
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";

        strQuery += "select\n" +
                    "A.consec_orig, A.referencia, A.Tpo_Tra, AT1.nom_tra nom_tra_01, A.alm, A.salm, (SUBSTRING(B.f_alt,1,4) + '/' + SUBSTRING(B.f_alt,5,2) + '/' + SUBSTRING(B.f_alt,7,2)) f_alt\n" +
                    ", ( SUBSTRING(B.h_alt,1,2) + ':' + SUBSTRING(B.h_alt,3,2) + ':' + SUBSTRING(B.h_alt,5,2)) h_alt, LTRIM(RTRIM(B1.nombre_lar)) usr_alt, A.consec_dest, A.Tpo_Tra_dest, AT2.nom_tra nom_tra_02, A.alm_dest, A.salm_dest\n" +
                    "from tc_mov_inv_folio_consec_ref A (NOLOCK)\n" +
                    "inner join invmhd B (nolock) ON A.consec_orig = B.consec_orig and A.alm = B.alm and A.salm = B.salm and B.status = 1 and A.Tpo_Tra in ('SMRC','SMRS','SMRP','SMRCO','SMDACL','SMRMTO','SMRI','SMRTAR','SAMEVE','SMELOG','SMECAD','SACAFI','ENCAFI','SMERMA','EMERMA')\n" +
                    "left join tpotra AT1 ON A.Tpo_Tra = AT1.cve\n" +
                    "left join tpotra AT2 ON A.Tpo_Tra_dest = AT2.cve\n" +
                    "left join tcausr B1 ON B.usr_alt = B1.nom_cto\n" +
                    "inner join invmhd C (nolock) ON A.consec_dest = C.consec_orig and A.alm_dest = C.alm and A.salm_dest = C.salm and C.status = 1 and A.Tpo_Tra_dest in ('EMRC','EMRS','EMRP','EMRCO','EMDACL','EMRMTO','EMRI','EMRTAR','ENMEVE','EMELOG','EMECAD','SACAFI','ENCAFI','SMERMA','EMERMA')\n" +
                    "where\n" +
                    "A.cancelacion = 0\n" +
                    "--and B.f_alt >= CONVERT(VARCHAR(8),GETDATE()-1,112) \n";

        if (strConsecOrig.Trim() != "")
        {
            strQuery += "and A.consec_orig = '" + strConsecOrig.Trim().PadLeft(8, ' ') + "'";
        }

        sb.Append($@"{strQuery}");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_Mov_Por_Cancelar_Unitarios(string strConsecOrig = "")
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";

        if (strConsecOrig.Trim() != "")
        {
            strQuery += "and A.consec_orig = '" + strConsecOrig.Trim().PadLeft(8, ' ') + "'";
        }

        sb.Append($@"
select
A.consec_orig, A.referencia, A.Tpo_Tra, AT1.nom_tra nom_tra_01, A.alm, A.salm, (SUBSTRING(B.f_alt,1,4) + '/' + SUBSTRING(B.f_alt,5,2) + '/' + SUBSTRING(B.f_alt,7,2)) f_alt
, ( SUBSTRING(B.h_alt,1,2) + ':' + SUBSTRING(B.h_alt,3,2) + ':' + SUBSTRING(B.h_alt,5,2)) h_alt, LTRIM(RTRIM(B1.nombre_lar)) usr_alt
from tc_mov_inv_folio_consec_ref A (NOLOCK)
inner join invmhd B (nolock) ON A.consec_orig = B.consec_orig and A.alm = B.alm and A.salm = B.salm and B.status = 1 and A.Tpo_Tra in ('SCOCZO','ECOCZO','SAPOIC','ENPOIC')
left join tpotra AT1 ON A.Tpo_Tra = AT1.cve
left join tcausr B1 ON B.usr_alt = B1.nom_cto
where
A.cancelacion = 0
{strQuery}
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_Mov_Por_Cancelar_Desueros(string strConsecOrig = "")
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";

        if (strConsecOrig.Trim() != "")
        {
            strQuery += "and A.consec_orig = '" + strConsecOrig.Trim().PadLeft(8, ' ') + "'";
        }

        sb.Append($@"
select
A.consec_orig, A.referencia, A.Tpo_Tra, AT1.nom_tra nom_tra_01, A.alm, A.salm, (SUBSTRING(B.f_alt,1,4) + '/' + SUBSTRING(B.f_alt,5,2) + '/' + SUBSTRING(B.f_alt,7,2)) f_alt
, ( SUBSTRING(B.h_alt,1,2) + ':' + SUBSTRING(B.h_alt,3,2) + ':' + SUBSTRING(B.h_alt,5,2)) h_alt, LTRIM(RTRIM(B1.nombre_lar)) usr_alt
from tc_mov_inv_folio_consec_ref A (NOLOCK)
inner join invmhd B (nolock) ON A.consec_orig = B.consec_orig and A.alm = B.alm and A.salm = B.salm and B.status = 1 and A.Tpo_Tra in ('SMROBO','SAMEVE','COMPZA','SMDJ','SMDL','SMDQ','SDJAM','SAVETA','SMCC','SMCOAS','SMPC','SDPT')
left join tpotra AT1 ON A.Tpo_Tra = AT1.cve
left join tcausr B1 ON B.usr_alt = B1.nom_cto
where
A.cancelacion = 0
{strQuery}
order by B.f_alt desc, B.h_alt desc
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_Mov_Por_Cancelar_Merma_Detalle(string strConsecOrig)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";

        strQuery += "select\n" +
                    "LTRIM(RTRIM(D.alm)) alm, LTRIM(RTRIM(D.cve_art)) cve_art, LTRIM(RTRIM(D.des_art)) des_art, D.unid, D.costo, D.importe\n" +
                    "from invmhd H (NOLOCK)\n" +
                    "inner join invmdt D (NOLOCK) ON H.consec_orig = D.consec_orig and H.alm = D.alm and H.salm = D.salm\n" +
                    "where\n" +
                    "H.consec_orig = '" + strConsecOrig.Trim().PadLeft(8, ' ') + "'";

        sb.Append($@"{strQuery}");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_Mov_Por_Cancelar_Granel(string strConsecOrig = "")
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";

        strQuery += "select\n" +
                    "A.consec_orig, A.referencia, A.Tpo_Tra, AT1.nom_tra nom_tra_01, A.alm, A.salm, (SUBSTRING(B.f_alt,1,4) + '/' + SUBSTRING(B.f_alt,5,2) + '/' + SUBSTRING(B.f_alt,7,2)) f_alt\n" +
                    ", ( SUBSTRING(B.h_alt,1,2) + ':' + SUBSTRING(B.h_alt,3,2) + ':' + SUBSTRING(B.h_alt,5,2)) h_alt, LTRIM(RTRIM(B1.nombre_lar)) usr_alt, A.consec_dest, A.Tpo_Tra_dest, AT2.nom_tra nom_tra_02, A.alm_dest, A.salm_dest\n" +
                    "from tc_mov_inv_folio_consec_ref A (NOLOCK)\n" +
                    "inner join invmhd B (nolock) ON A.consec_orig = B.consec_orig and A.alm = B.alm and A.salm = B.salm and B.status = 1 and A.Tpo_Tra in ('SGRANE')\n" +
                    "left join tpotra AT1 ON A.Tpo_Tra = AT1.cve\n" +
                    "left join tpotra AT2 ON A.Tpo_Tra_dest = AT2.cve\n" +
                    "left join tcausr B1 ON B.usr_alt = B1.nom_cto\n" +
                    "inner join invmhd C (nolock) ON A.consec_dest = C.consec_orig and A.alm_dest = C.alm and A.salm_dest = C.salm and C.status = 1 and A.Tpo_Tra_dest in ('EGRANE')\n" +
                    "where\n" +
                    "A.cancelacion = 0\n" +
                    "--and B.f_alt >= CONVERT(VARCHAR(8),GETDATE()-1,112)\n";

        if (strConsecOrig.Trim() != "")
        {
            strQuery += "and A.consec_orig = '" + strConsecOrig.Trim().PadLeft(8, ' ') + "'";
        }

        sb.Append($@"{strQuery}");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_Mov_Por_Cancelar_Pedaceria(string strConsecOrig = "")
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        string strQuery = "";

        strQuery += "select\n" +
                    "A.consec_orig, A.referencia, A.Tpo_Tra, AT1.nom_tra nom_tra_01, A.alm, A.salm, (SUBSTRING(B.f_alt,1,4) + '/' + SUBSTRING(B.f_alt,5,2) + '/' + SUBSTRING(B.f_alt,7,2)) f_alt\n" +
                    ", ( SUBSTRING(B.h_alt,1,2) + ':' + SUBSTRING(B.h_alt,3,2) + ':' + SUBSTRING(B.h_alt,5,2)) h_alt, LTRIM(RTRIM(B1.nombre_lar)) usr_alt, A.consec_dest, A.Tpo_Tra_dest, AT2.nom_tra nom_tra_02, A.alm_dest, A.salm_dest\n" +
                    "from tc_mov_inv_folio_consec_ref A (NOLOCK)\n" +
                    "inner join invmhd B (nolock) ON A.consec_orig = B.consec_orig and A.alm = B.alm and A.salm = B.salm and B.status = 1 and A.Tpo_Tra in ('SMEREC')\n" +
                    "left join tpotra AT1 ON A.Tpo_Tra = AT1.cve\n" +
                    "left join tpotra AT2 ON A.Tpo_Tra_dest = AT2.cve\n" +
                    "left join tcausr B1 ON B.usr_alt = B1.nom_cto\n" +
                    "inner join invmhd C (nolock) ON A.consec_dest = C.consec_orig and A.alm_dest = C.alm and A.salm_dest = C.salm and C.status = 1 and A.Tpo_Tra_dest in ('EMEREC')\n" +
                    "where\n" +
                    "A.cancelacion = 0\n" +
                    "--and B.f_alt >= CONVERT(VARCHAR(8),GETDATE()-1,112) \n";

        if (strConsecOrig.Trim() != "")
        {
            strQuery += "and A.consec_orig = '" + strConsecOrig.Trim().PadLeft(8, ' ') + "'";
        }

        sb.Append($@"{strQuery}");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataSet EjecutaCancelacionProceso_2Mov(String consec_orig_mov_01, String consec_orig_mov_02, String cia, String strTpoTra_mov_01, String strTpoTra_mov_02, String strAlm_mov_01, String strAlm_mov_02, String strSAlm_mov_01, String strSAlm_mov_02, String strConsec_new_mov01, String strConsec_new_mov02, String strUsuario)
    {
        StringBuilder sb = new StringBuilder();

        if (!bl_ValidaExisteObjeto("sp_inv_mov_registra_cancelacion_mov_doble"))
        {
            sb.Append($@"
EXEC sp_inv_mov_registra_cancelacion_pza '{consec_orig_mov_01}', '{cia}', '{strAlm_mov_01}', '{strSAlm_mov_01}', '{strTpoTra_mov_01}', '{strTpoTra_mov_02}', '{strConsec_new_mov01}', '{strConsec_new_mov02}', '{strUsuario}', '1';
EXEC sp_inv_mov_registra_cancelacion_pza '{consec_orig_mov_02}', '{cia}', '{strAlm_mov_02}', '{strSAlm_mov_02}', '{strTpoTra_mov_02}', '{strTpoTra_mov_01}', '{strConsec_new_mov02}', '{strConsec_new_mov01}', '{strUsuario}', '2';
            ");
        }
        else
        {
            sb.Append($@"
EXEC sp_inv_mov_registra_cancelacion_mov_doble '{consec_orig_mov_01}', '{strConsec_new_mov01}', '{cia}', '{strAlm_mov_01}', '{strSAlm_mov_01}', '{strTpoTra_mov_01}', '{consec_orig_mov_02}', '{strConsec_new_mov02}', '{cia}', '{strAlm_mov_02}', '{strSAlm_mov_02}', '{strTpoTra_mov_02}', '{strUsuario}'
");
        }

        return ConsultaDataSet(sb);
    }

    public static DataSet EjecutaCancelacionProceso_1Mov(String cia, String strAlm_mov_01, String strSAlm_mov_01, String strTpoTra_mov_01, String strConsec_new_mov01, String strConsec_ant_mov01, String strUsuario)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
EXEC sp_inv_mov_registra_cancelacion_pza_unitario '{cia}', '{strAlm_mov_01}', '{strSAlm_mov_01}', '{strTpoTra_mov_01}', '{strConsec_new_mov01}', '{strConsec_ant_mov01}', '{strUsuario}'
");
        return ConsultaDataSet(sb);
    }

    public static DataSet EjecutaCancelacionProceso_Desuero(String cia, String strAlm_mov_01, String strSAlm_mov_01, String strTpoTra_mov_01, String strConsec_new_mov01, String strConsec_ant_mov01, String strUsuario)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
EXEC sp_inv_mov_registra_cancelacion_pza_desuero '{cia}', '{strAlm_mov_01}', '{strSAlm_mov_01}', '{strTpoTra_mov_01}', '{strConsec_new_mov01}', '{strConsec_ant_mov01}', '{strUsuario}'
");
        return ConsultaDataSet(sb);
    }

    public static DataTable Recupera_Kardex_Articulo(string strAlm, string strSubAlm, string strFecIni, string strFecFin, string strArt)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select
(SUBSTRING(d.fec_tra,1,4) + '/' + SUBSTRING(d.fec_tra,5,2) + '/' + SUBSTRING(d.fec_tra,7,2)) [Fecha]
, h.tpo_tra [Concep], LTRIM(RTRIM(h.num_pedido)) [Referencia], LTRIM(RTRIM(h.cliente)) [Clie_Prov], LTRIM(RTRIM(h.referencia)) [Factura], '' [N_rec], d.consec_orig [Con_alm]
, CASE d.ent_sal WHEN '0' THEN CONVERT(VARCHAR,d.unid) ELSE '' END [Entradas]
, CASE d.ent_sal WHEN '1' THEN CONVERT(VARCHAR,d.unid) ELSE '' END [Salidas]
, d.saldo [Saldo], h.departamento [Depto], d.costo [Costo], d.importe [Valor], d.costo_prom [Cto_prom]
, (d.saldo * d.costo) [Valor_inven], d.num_par [Num_par]
from
invmhd h (NOLOCK)
inner join invmdt d (NOLOCK) ON h.consec_orig = d.consec_orig and h.alm = d.alm and h.salm = d.salm
inner join invars s (NOLOCK) ON d.cia = s.cia and d.alm = s.alm and d.salm = s.sub_alm and d.cve_art = s.cve_art
inner join inviar i (NOLOCK) ON i.art = s.cve_art
where
d.cia ='GZA' and d.alm ='{strAlm}' and d.salm ='{strSubAlm}' and d.cve_art ='{strArt}'
and d.fec_tra between '{strFecIni}' and '{strFecFin}'
order by d.fec_tra, d.consec_orig, d.num_par
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_Nombre_Articulo(string strArt)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select des1 from inviar (NOLOCK) where art = '{strArt}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable ValidaMovimientoSalida(string strTransaccion)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tpotra where cve = '{strTransaccion}' and ent_sal = 1
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static string RegresaDatosTipoTra(string strTransaccion)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        string strRespuesta = "";
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tpotra where cve = '{strTransaccion}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            strRespuesta = dsRespuesta.Tables[0].Rows[0]["nom_tra"].ToString().Trim();

        return strRespuesta;
    }

    public static DataTable RecuperaValidaExistencia(string strArt, string strAlm, string strCantMov)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select (ISNULL((select existencia from invars (NOLOCK) where cve_art = '{strArt}' and sub_alm = '{strAlm}'),0)-{strCantMov}) existencia
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static String Actualizar_Costo(String strArt, String strTpoTra, String strAlm, string strPrecioAntes, string strPrecioDespues, string strUsuario)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
declare @art varchar(15), @tpo_tra char(6), @alm char(3), @sub_alm char(4), @precio_ant money, @precio_dsp money, @fec_alt varchar(8), @hra_alt varchar(6), @usr_alt varchar(10), @usr_cto varchar(3)

BEGIN TRANSACTION
BEGIN TRY
    
    set @art = '{strArt}'
    set @tpo_tra = '{strTpoTra}'
    set @alm = '{strAlm.Substring(0, 3)}'
    set @sub_alm = '{strAlm}'
    set @precio_ant = {strPrecioAntes}
    set @precio_dsp = {strPrecioDespues}
    set @fec_alt = (select CONVERT(VARCHAR(8),GETDATE(),112))
    set @hra_alt = (select (REPLACE(CONVERT(VARCHAR(8),GETDATE(), 108), ':', '')))
    set @usr_alt = '{strUsuario}'
    set @usr_cto = (select nom_cto from tcausr where nombre = @usr_alt)

    insert into tc_mov_inv_cambio_precio (art, tpo_tra, alm, sub_alm, precio_ant, precio_dsp, fec_alt, hra_alt, usr_alt) values (@art, @tpo_tra, @alm, @sub_alm, @precio_ant, @precio_dsp, @fec_alt, @hra_alt, @usr_alt);
    update invars set cto_prom = @precio_dsp, f_mod = @fec_alt, h_mod = @hra_alt, usr_mod = @usr_cto where cve_art = @art and alm = @alm and sub_alm = @sub_alm;

    select 'OK' Afectacion, art from tc_mov_inv_cambio_precio where art = @art and tpo_tra = @tpo_tra and alm = @alm and sub_alm = @sub_alm and fec_alt = @fec_alt and hra_alt = @hra_alt
    
    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    SELECT 'Error: ' + ERROR_MESSAGE()
END CATCH
");

        return ConsultaString(sb);
    }

    public static bool bl_validacionTransaccionCostoCero(string strCostoCero)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = true;

        sb.Append($@"
select * from tc_mov_inv_orig_tpo_tra where tpo_tra = '{strCostoCero}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        if (dtRespuesta.Rows.Count > 0)
        {
            try
            {
                if (int.Parse(dtRespuesta.Rows[0]["val_costo0"].ToString().Trim()) == 0)
                    blRespuesta = false;
                else if (int.Parse(dtRespuesta.Rows[0]["val_costo0"].ToString().Trim()) == 1)
                    blRespuesta = true;
                else
                    blRespuesta = true;
            }
            catch { }
        }

        return blRespuesta;
    }

    public static DataTable dt_validacionArticulo_ENTEME_Abierto(string strArticulo)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = true;

        sb.Append($@"
select
CR.consec_orig, CR.referencia, D.alm, D.cve_art, D.des_art
from tc_mov_inv_folio_consec_ref CR (NOLOCK)
inner join invmdt D (NOLOCK) ON CR.consec_orig = D.consec_orig and D.alm = CR.alm and D.salm = CR.salm
where
CR.tpo_tra = 'ENTEME' and CR.consec_dest = ''
and D.cve_art = '{strArticulo}'
order by CR.referencia, CR.consec_orig
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable dt_validacionArticulo_Transaccion_Hoy(string strTpoTra, string strArticulo)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = true;

        sb.Append($@"
declare @tpoTra varchar(6), @articulo varchar(15)
set @tpoTra = '{strTpoTra}'
set @articulo = '{strArticulo}'

select
CR.consec_orig, CR.referencia, D.alm, D.cve_art, D.des_art
from tc_mov_inv_folio_consec_ref CR (NOLOCK)
inner join invmhd H (NOLOCK) ON CR.consec_orig = H.consec_orig and H.alm = CR.alm and H.salm = CR.salm
inner join invmdt D (NOLOCK) ON CR.consec_orig = D.consec_orig and D.alm = CR.alm and D.salm = CR.salm
where
H.f_alt = CONVERT(VARCHAR(8),GETDATE(),112)
and CR.tpo_tra = @tpoTra
and D.cve_art = @articulo
order by CR.referencia, CR.consec_orig
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static bool bl_validacion_Fecha_Inicio_Fin()
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = false;

        sb.Append($@"
declare @diaActual datetime, @mesActual varchar(2), @diaFinal varchar(2), @residuo int
set @diaActual = (select GETDATE())
set @residuo = (select (CONVERT(INT,YEAR(@diaActual)))%4)
set @mesActual = (select SUBSTRING(CONVERT(VARCHAR(8),@diaActual,112),5,2))
set @diaFinal = (select CASE WHEN @mesActual in ('01','03','05','07','08','10','12') THEN '31' WHEN @mesActual in ('04','06','09','11') THEN '30' WHEN @mesActual = '02' THEN CASE WHEN @residuo = 0 THEN '29' ELSE '28' END END)

WITH tabla_Fechas as (
select (SUBSTRING(CONVERT(VARCHAR(8),@diaActual,112),1,4) + @mesActual + '01') dia
union
select (SUBSTRING(CONVERT(VARCHAR(8),@diaActual,112),1,4) + @mesActual + '15') dia
union
select (SUBSTRING(CONVERT(VARCHAR(8),@diaActual,112),1,4) + @mesActual + '16') dia
union
select (SUBSTRING(CONVERT(VARCHAR(8),@diaActual,112),1,4) + @mesActual + @diaFinal) dia)
select * from tabla_Fechas where dia = CONVERT(VARCHAR(8),@diaActual,112)
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        if (validarDataTable(dtRespuesta))
            blRespuesta = true;

        return blRespuesta;
    }

    public static DataTable dt_articulosNegativos_Cancelacion(string strConsecOrig, string strAlm, string strSAlm)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = true;

        sb.Append($@"
declare @consec_orig varchar(8), @alm varchar(3), @salm varchar(4)
set @alm = '{strAlm}'
set @salm = '{strSAlm}'
set @consec_orig = '{strConsecOrig}'

select
H.alm, H.salm, H.consec_orig, H.f_alt, H.h_alt, H.traspaso, D.num_par, D.cve_art, D.des_art, D.ent_sal, D.unid, B1.existencia existencia_actual, (B1.existencia - D.unid) existencia_despues
from invmhd H (NOLOCK)
inner join invmdt D (NOLOCK) ON H.consec_orig = D.consec_orig and H.alm = D.alm and H.salm = D.salm
inner join invars B1 (NOLOCK) ON D.cve_art = B1.cve_art and B1.alm = H.alm and B1.sub_alm = H.salm
where
H.alm = @alm and H.salm = @salm
AND H.consec_orig = @consec_orig
AND D.ent_sal = '0'
AND (B1.existencia - D.unid) < 0
order by D.num_par
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static bool bl_ValidaExisteObjeto(string strNombreObjeto)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = false;

        sb.Append($@"
select COUNT(*) from sys.objects where name = '{strNombreObjeto}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
        {
            if (dsRespuesta.Tables[0].Rows.Count > 0)
            {
                try
                {
                    if (int.Parse(dsRespuesta.Tables[0].Rows[0][0].ToString().Trim()) > 0)
                    {
                        blRespuesta = true;
                    }
                }
                catch { }
            }
        }

        return blRespuesta;
    }

    public static DataTable dt_versionSistema()
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = true;

        sb.Append($@"
select * from Th_VersionSis where NomSist = 'SISTEMA COMP PLAZA' order by NumVer desc
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static bool ExisteUnidadesCompra_Plza(string intFolioCompra, string strUnidades)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        bool blRespuesta = false;
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from td_ComprasPlaza where idCompra = {intFolioCompra} and EmpaqueCompra = '{strUnidades}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        if(dtRespuesta.Rows.Count > 0)
        {
            blRespuesta = true;
        }

        return blRespuesta;
    }

    public static DataTable dt_DatosComprasPlaza(string strIdCompra)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = true;

        sb.Append($@"
select * from th_comprasPlaza where idCompra = {strIdCompra}
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable dt_DatosComprasPlaza_DevolucionNegaticos(string strIdCompra)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        bool blRespuesta = true;

        sb.Append($@"
declare @idCompra int, @alm varchar(3), @salm varchar(4)
set @alm = (select distinct cve_suc from invsas where alm_local = 'S')
set @salm = @alm + 'V'
set @idCompra = {strIdCompra}

select
H.alm, H.idCompra, H.fechaRegistroCompra, D.art, A.des1, D.CantidadComprada, B1.existencia existencia_actual
, (B1.existencia - (D.CantidadComprada * (CASE WHEN D.EmpaqueCompra = 'PZA' THEN 1 WHEN D.EmpaqueCompra = 'CJA' THEN B1.fac_ent_sal ELSE 1 END) ) ) existencia_despues
from th_comprasPlaza H (NOLOCK)
inner join td_comprasPlaza D (NOLOCK) ON H.idCompra = D.idCompra and H.alm = @alm
inner join inviar A (NOLOCK) ON D.art = A.art
inner join invars B1 (NOLOCK) ON D.art = B1.cve_art and B1.alm = H.alm and B1.sub_alm = @salm
where
H.IdCompra = @idCompra
and (B1.existencia - (D.CantidadComprada * (CASE WHEN D.EmpaqueCompra = 'PZA' THEN 1 WHEN D.EmpaqueCompra = 'CJA' THEN B1.fac_ent_sal ELSE 1 END) ) ) < 0
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    #endregion

    #region Reporte PDF

    public static DataSet Reporte_mov_inv(String strConsec_orig, String strCia, String strAlm, String strSalm)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
declare @consec_orig varchar(8), @cia varchar(3), @alm varchar(3), @salm varchar(4)
set @consec_orig = '{strConsec_orig.Trim().PadLeft(8, ' ')}'
set @cia = '{strCia}'
set @alm = '{strAlm}'
set @salm = '{strSalm}'

SELECT invmhd.ibuff, invmhd.cia, invmhd.alm, 
invmhd.salm, invmhd.consec_orig, 
invmhd.fec, invmhd.tpo_tra, 
invmhd.traspaso, invmhd.referencia, 
invmhd.proveedor, invmhd.cliente, 
invmhd.compra_completa, 
invmhd.departamento, invmhd.cia_des, 
invmhd.alm_des, invmhd.salm_des, 
invmhd.usr_alt, invmhd.f_alt, 
invmhd.h_alt, invmhd.usr_mod, 
invmhd.f_mod, invmhd.h_mod, 
invmhd.usr_sur, invmhd.f_sur, 
invmhd.h_sur, invmhd.usr_can, 
invmhd.f_can, invmhd.h_can, 
invmhd.usr_rec, invmhd.f_rec, 
invmhd.h_rec, invmhd.num_tra_can, 
invmhd.num_pedido, invmhd.status, 
invmhd.turno_prod, invmhd.proyecto, 
invmhd.consec_dest, invmhd.referencia2, 
invmhd.lote, invmhd.consec_afecta, 
invmhd.buffer, invsas.des, invsas.dir1, 
invsas.dir2, invsas.ciudad, invsas.estado, 
invsas.pais, invsas.cp, invsas.tel1, 
invsas.tel2,
(LTRIM(RTRIM(BSuc.Calle)) + ' ' + LTRIM(RTRIM(BSuc.NumeroExterior)) + ', ' + LTRIM(RTRIM(BSuc.Municipio)) + ', CP:' + LTRIM(RTRIM(BSuc.CodigoPostal)) + ', ' + LTRIM(RTRIM(BSuc.Estado)) + ', ' + LTRIM(RTRIM(BSuc.Pais)) ) Direccion,
ISNULL(LTRIM(RTRIM(BCert.Nombre)),'') RS_Nombre, ISNULL(LTRIM(RTRIM(BCert.RFC)),'') RS_RFC
FROM dbo.invmhd invmhd (nolock)
INNER JOIN invsas invsas ON (invsas.cia = invmhd.cia) AND (invsas.alm = invmhd.alm) AND (invsas.cve = invmhd.salm)
LEFT JOIN BoCfdSucursal BSuc (NOLOCK) ON BSuc.Sucursal = @alm
LEFT JOIN bocfdcertificado BCert (NOLOCK) ON BCert.Empresa = @cia
WHERE ( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig )
order by BCert.fec_fin desc

SELECT invmhd.alm alm_2, invmhd.cia cia_2, 
invmhd.salm salm_2, 
invmhd.consec_orig consec_orig_2, 
invmdt.ibuff, invmdt.cia, invmdt.alm, 
invmdt.salm, invmdt.consec_orig, 
invmdt.num_par, invmdt.cve_art, 
invmdt.cve_mon, invmdt.des_art, 
invmdt.ent_sal, invmdt.unid, invmdt.costo, 
invmdt.importe, invmdt.imp_nor, 
invmdt.imp_esp, invmdt.sub_alm, 
invmdt.sur, invmdt.status, 
invmdt.costo_prom, invmdt.costo_ueps, 
invmdt.valor_prom, invmdt.cod_ajus, 
invmdt.emp_ori, invmdt.emp_des, 
invmdt.fac_ori, invmdt.fac_des, 
invmdt.descuento, invmdt.saldo, 
invmdt.fec_tra, invmdt.buf, invart.imp1
, (comimp.imp1/100) imp1_porc
, (invmdt.costo + (invmdt.costo * (comimp.imp1/100) )) costo_cIVA
, ( ((invmdt.unid * invmdt.costo) + ((invmdt.unid * invmdt.costo) * (comimp.imp2/100))) * (comimp.imp1/100) ) IVA
, (invmdt.importe * (comimp.imp2/100)) IEPS
, (invmdt.importe + ( ((invmdt.unid * invmdt.costo) + ((invmdt.unid * invmdt.costo) * (comimp.imp2/100))) * (comimp.imp1/100) ) + (invmdt.importe * (comimp.imp2/100)) ) total
FROM dbo.invmhd invmhd (nolock)
INNER JOIN invsas invsas ON 
(invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm)
INNER JOIN dbo.invmdt invmdt (nolock) ON 
(invmdt.alm = invmhd.alm)
AND (invmdt.cia = invmhd.cia)
AND (invmdt.salm = invmhd.salm)
AND (invmdt.consec_orig = invmhd.consec_orig)
INNER JOIN invart invart (nolock) ON 
(invart.cia = invmdt.cia)
AND (invart.alm = invmdt.alm)
AND (invart.art = invmdt.cve_art)
INNER JOIN comimp comimp ON
invart.cia = comimp.cia AND invart.imp1 = comimp.clave AND comimp.modulo = 'C'
WHERE ( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig )
ORDER BY invmdt.alm, invmdt.cia, invmdt.salm, 
invmdt.consec_orig, invmdt.num_par

SELECT invmhd.alm, invmhd.cia, invmhd.salm, 
invmhd.consec_orig, invmdt.cve_art, 
invmdt.alm alm_2, invmdt.cia cia_2, 
invmdt.salm salm_2, 
invmdt.consec_orig consec_orig_2, 
invmdt.num_par, inviar.ibuff, inviar.art, 
inviar.lin, inviar.s_lin, inviar.fam, 
inviar.s_fam, inviar.cve_lar, 
inviar.cve_cta, inviar.tem1, inviar.tem2, 
inviar.des1, inviar.des2, inviar.des_cta1, 
inviar.des_cta2, inviar.des_cta3, 
inviar.uds_ent0, inviar.uds_ent1, 
inviar.uds_ent2, inviar.uds_sal0, 
inviar.uds_sal1, inviar.uds_sal2, 
inviar.fac_ent_sal0, inviar.fac_ent_sal1, 
inviar.fac_ent_sal2, inviar.contenido, 
inviar.marca, inviar.uds_min, 
inviar.uds_cont, inviar.moneda, 
inviar.man_col_tal, inviar.controlado, 
inviar.art_ser, inviar.status, 
inviar.linea_dsc, inviar.tipo_articulo, 
inviar.carac
FROM dbo.invmhd invmhd (nolock), invsas invsas
, dbo.invmdt invmdt (nolock), invart invart (nolock)
, dbo.inviar inviar (nolock)
WHERE (invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm) AND 
(invmdt.alm = invmhd.alm)
AND (invmdt.cia = invmhd.cia)
AND (invmdt.salm = invmhd.salm)
AND (invmdt.consec_orig = invmhd.consec_orig)
AND (invart.cia = invmdt.cia)
AND (invart.alm = invmdt.alm)
AND (invart.art = invmdt.cve_art) AND 
(inviar.art = invmdt.cve_art) AND (
( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig ))
ORDER BY invmdt.alm, invmdt.cia, invmdt.salm, 
invmdt.consec_orig, invmdt.num_par, 
inviar.art

SELECT invmhd.tpo_tra, TPOTRA.cve, 
TPOTRA.nom_tra, TPOTRA.ent_sal, 
TPOTRA.ban_dev_pro, TPOTRA.ban_dev_cli, 
TPOTRA.ban_tra_alm, TPOTRA.ban_tra_cia, 
TPOTRA.ban_merma, TPOTRA.ban_aju, 
TPOTRA.afe_cpr, TPOTRA.afe_vta, 
TPOTRA.trf_cve, TPOTRA.cuenta_con1, 
TPOTRA.cuenta_con2, TPOTRA.cuenta_con3, 
TPOTRA.cuenta_con4, TPOTRA.cuenta_con5, 
TPOTRA.gen_impresion, TPOTRA.formato, 
TPOTRA.llama_pedido, TPOTRA.contra_trf
FROM dbo.invmhd invmhd (nolock), invsas invsas
, dbo.TPOTRA TPOTRA
WHERE (invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm) AND 
(TPOTRA.cve = invmhd.tpo_tra) AND (
( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig ))
ORDER BY TPOTRA.cve

SELECT invmhd.cia cia_2, invmhd.alm alm_2, 
invmhd.salm salm_2, 
invmhd.consec_orig consec_orig_2, 
invmsg.ibuff, invmsg.cia, invmsg.alm, 
invmsg.salm, invmsg.consec_orig, 
invmsg.com1, invmsg.com2, invmsg.buffer
FROM dbo.invmhd invmhd (nolock), invsas invsas
, dbo.invmsg invmsg (nolock)
WHERE (invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm) AND 
(invmsg.cia = invmhd.cia)
AND (invmsg.alm = invmhd.alm)
AND (invmsg.salm = invmhd.salm)
AND (invmsg.consec_orig = invmhd.consec_orig)
AND (( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig ))
ORDER BY invmsg.cia, invmsg.alm, invmsg.salm, 
invmsg.consec_orig

SELECT invmhd.alm, invmhd.cia cia_3, invmhd.salm, 
invmhd.consec_orig, invmdt.alm alm_2, 
invmdt.cia cia_2, invmdt.salm salm_2, 
invmdt.consec_orig consec_orig_2, 
invmdt.num_par, comsuc.RazonSocial, 
comsuc.suc, compar.ibuff, compar.cia, 
compar.nom, compar.dir, compar.col, 
compar.ciu, compar.edo, compar.pos, 
compar.pai, compar.tel, compar.tlx, 
compar.come, compar.alm_princ, compar.rfc, 
compar.reg_edo, compar.reg_cam_nal, 
compar.buffer
FROM dbo.invmhd invmhd (nolock), invsas invsas
, dbo.invmdt invmdt (nolock), invart invart (nolock)
, comsuc comsuc, dbo.compar compar
WHERE (invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm) AND 
(invmdt.alm = invmhd.alm)
AND (invmdt.cia = invmhd.cia)
AND (invmdt.salm = invmhd.salm)
AND (invmdt.consec_orig = invmhd.consec_orig)
AND (invart.cia = invmdt.cia)
AND (invart.alm = invmdt.alm)
AND (invart.art = invmdt.cve_art) AND 
(comsuc.suc = invmdt.alm) AND 
(compar.cia = comsuc.RazonSocial) AND (
( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig ))
ORDER BY invmdt.alm, invmdt.cia, invmdt.salm, 
invmdt.consec_orig, invmdt.num_par, 
compar.cia

SELECT invmhd.usr_alt, tcausr.nombre, 
tcausr.nom_cto, tcausr.pwd, 
tcausr.cve_sql, tcausr.pwd_sql, 
tcausr.nombre_lar, tcausr.puesto, 
tcausr.perfil, tcausr.f_ult_acc, 
tcausr.h_ult_acc, tcausr.f_alt, 
tcausr.h_alt, tcausr.u_alt, tcausr.f_mod, 
tcausr.h_mod, tcausr.u_mod, 
tcausr.acceso_0, tcausr.acceso_1, 
tcausr.acceso_2, tcausr.acceso_3, 
tcausr.acceso_4, tcausr.acceso_5, 
tcausr.acceso_6, tcausr.acceso_7, 
tcausr.acceso_8, tcausr.acceso_9, 
tcausr.acceso_10, tcausr.acceso_11, 
tcausr.acceso_12, tcausr.acceso_13, 
tcausr.acceso_14, tcausr.acceso_15, 
tcausr.acceso_16, tcausr.acceso_17, 
tcausr.acceso_18, tcausr.acceso_19, 
tcausr.acceso_20, tcausr.acceso_21, 
tcausr.acceso_22, tcausr.acceso_23, 
tcausr.acceso_24, tcausr.acceso_25, 
tcausr.acceso_26, tcausr.acceso_27, 
tcausr.acceso_28, tcausr.acceso_29, 
tcausr.acceso_30, tcausr.acceso_31, 
tcausr.acceso_32, tcausr.acceso_33, 
tcausr.acceso_34, tcausr.acceso_35, 
tcausr.acceso_36, tcausr.acceso_37, 
tcausr.acceso_38, tcausr.acceso_39, 
tcausr.acceso_40, tcausr.acceso_41, 
tcausr.acceso_42, tcausr.acceso_43, 
tcausr.acceso_44, tcausr.acceso_45, 
tcausr.acceso_46, tcausr.acceso_47, 
tcausr.acceso_48, tcausr.acceso_49, 
tcausr.acceso_50, tcausr.acceso_51, 
tcausr.acceso_52, tcausr.acceso_53, 
tcausr.acceso_54, tcausr.acceso_55, 
tcausr.acceso_56, tcausr.acceso_57, 
tcausr.acceso_58, tcausr.acceso_59, 
tcausr.acceso_60, tcausr.acceso_61, 
tcausr.acceso_62, tcausr.acceso_63, 
tcausr.acceso_64, tcausr.acceso_65, 
tcausr.acceso_66, tcausr.acceso_67, 
tcausr.acceso_68, tcausr.acceso_69, 
tcausr.acceso_70, tcausr.acceso_71, 
tcausr.acceso_72, tcausr.acceso_73, 
tcausr.acceso_74, tcausr.acceso_75, 
tcausr.acceso_76, tcausr.acceso_77, 
tcausr.acceso_78, tcausr.acceso_79, 
tcausr.monto_autoriza, tcausr.proveedor, 
tcausr.num_sistema, tcausr.super_conta, 
tcausr.aut, tcausr.cia, tcausr.depto, 
tcausr.agente, tcausr.cia_ventas, 
tcausr.dep_acc_0, tcausr.dep_acc_1, 
tcausr.dep_acc_2, tcausr.dep_acc_3, 
tcausr.dep_acc_4, tcausr.dep_acc_5, 
tcausr.dep_acc_6, tcausr.dep_acc_7, 
tcausr.dep_acc_8, tcausr.dep_acc_9, 
tcausr.dep_acc_10, tcausr.dep_acc_11, 
tcausr.dep_acc_12, tcausr.dep_acc_13, 
tcausr.dep_acc_14, tcausr.dep_acc_15, 
tcausr.dep_acc_16, tcausr.dep_acc_17, 
tcausr.dep_acc_18, tcausr.dep_acc_19
FROM dbo.invmhd invmhd (nolock)
INNER JOIN invsas invsas ON 
(invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm)
INNER JOIN tcausr tcausr ON 
(tcausr.nom_cto = invmhd.usr_alt)
WHERE ( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig )
ORDER BY tcausr.nom_cto

SELECT invmhd.alm, invmhd.cia, invmhd.salm, 
invmhd.consec_orig, invmdt.cod_ajus, 
invmdt.alm alm_2, invmdt.cia cia_2, 
invmdt.salm salm_2, 
invmdt.consec_orig consec_orig_2, 
invmdt.num_par, invcve.ibuff, 
invcve.codigo, invcve.des, invcve.f_mod, 
invcve.h_mod, invcve.u_mod, invcve.st
FROM dbo.invmhd invmhd (nolock)
INNER JOIN invsas invsas ON 
(invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm)
INNER JOIN dbo.invmdt invmdt (nolock) ON 
(invmdt.alm = invmhd.alm)
AND (invmdt.cia = invmhd.cia)
AND (invmdt.salm = invmhd.salm)
AND (invmdt.consec_orig = invmhd.consec_orig)
INNER JOIN invart invart (nolock) ON 
(invart.cia = invmdt.cia)
AND (invart.alm = invmdt.alm)
AND (invart.art = invmdt.cve_art)
INNER JOIN invcve invcve (nolock) ON 
(invcve.codigo = invmdt.cod_ajus)
WHERE ( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig )
ORDER BY invmdt.alm, invmdt.cia, invmdt.salm, 
invmdt.consec_orig, invmdt.num_par, 
invcve.codigo

SELECT invmhd.alm alm_3, invmhd.cia cia_3, 
invmhd.salm, invmhd.consec_orig, 
invmdt.alm alm_2, invmdt.cia cia_2, 
invmdt.salm salm_2, 
invmdt.consec_orig consec_orig_2, 
invmdt.num_par, comsuc.ibuff, comsuc.cia, 
comsuc.suc, comsuc.des, comsuc.contacto, 
comsuc.tel1, comsuc.tel2, comsuc.fax, 
comsuc.dir1, comsuc.dir2, comsuc.cp, 
comsuc.alm_princ, comsuc.folio_fac0, 
comsuc.folio_fac1, comsuc.folio_fac2, 
comsuc.folio_dev0, comsuc.folio_dev1, 
comsuc.folio_dev2, comsuc.folio_ped0, 
comsuc.folio_ped1, comsuc.folio_ped2, 
comsuc.folio_can0, comsuc.folio_can1, 
comsuc.folio_can2, comsuc.folio_cpr0, 
comsuc.folio_cpr1, comsuc.folio_cpr2, 
comsuc.folio_inv0, comsuc.folio_inv1, 
comsuc.folio_inv2, comsuc.folio_nota_cre, 
comsuc.folio_nota_car, comsuc.RazonSocial, 
comsuc.Region, comsuc.SubRegion, 
comsuc.alm, comsuc.f_mod, comsuc.h_mod, 
comsuc.u_mod, comsuc.suc_num
FROM dbo.invmhd invmhd (nolock)
INNER JOIN invsas invsas ON 
(invsas.cia = invmhd.cia)
AND (invsas.alm = invmhd.alm)
AND (invsas.cve = invmhd.salm)
INNER JOIN dbo.invmdt invmdt (nolock) ON 
(invmdt.alm = invmhd.alm)
AND (invmdt.cia = invmhd.cia)
AND (invmdt.salm = invmhd.salm)
AND (invmdt.consec_orig = invmhd.consec_orig)
INNER JOIN invart invart (nolock) ON 
(invart.cia = invmdt.cia)
AND (invart.alm = invmdt.alm)
AND (invart.art = invmdt.cve_art)
INNER JOIN comsuc comsuc ON 
(comsuc.suc = invmdt.alm)
WHERE ( invmhd.cia = @cia )
AND ( invmhd.alm = @alm )
AND ( invmhd.salm = @salm )
AND ( invmhd.consec_orig = @consec_orig )
ORDER BY invmdt.alm, invmdt.cia, invmdt.salm, 
invmdt.consec_orig, invmdt.num_par

select A.*, ISNULL((B.proveedor + ' - ' + LTRIM(RTRIM(B.nom))), A.jefe_categoria) proveedor from tc_mov_inv_folio_consec_ref A (NOLOCK) left join cprprv B ON A.jefe_categoria = B.proveedor where A.consec_orig = @consec_orig or A.consec_dest = @consec_orig
");

        return ConsultaDataSet(sb);
    }

    #endregion

    #region Reporte Excel

    public static DataSet Reporte_mov_inv_excel_filtros(String strQuery)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
{strQuery}
");

        return ConsultaDataSet(sb);
    }

    #endregion

    #endregion

    #region ComprasPlaza
    public static DataTable GetArticulosDT(string sAlmacen, string SArt)
    {
        DataTable dtRespuesta = new DataTable();
        StringBuilder SSql = new StringBuilder();
        string SCondicion = "";
        try
        {
            //Separamos la cadena en palabras
            string[] SDesArt = SArt.Split(' ');
            for (int IArr = 0; IArr <= SDesArt.Length - 1; IArr++)
            {
                SCondicion += "I.des1 like '%" + SDesArt[IArr].ToString().Trim() + "%' AND ";
            }
            //Quitamos el ultimo and
            SCondicion = SCondicion.Substring(0, SCondicion.Length - 4);

            SSql.Append($@"
            SELECT RTRIM(LTRIM(I.cve_lar)) AS Codigo, 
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

            INNER JOIN invart A ON I.art = A.art 
            INNER JOIN INVARS V ON I.art = V.CVE_ART 

            INNER JOIN comimp_sat S ON A.imp1 = S.clave 
            where I.status = '00' AND A.status = '00' AND A.ALM =  '{sAlmacen}' and sub_alm = '{sAlmacen}V' 
            and Clasif NOT in ('I', 'O') 
            and {SCondicion}");

            DataSet dsRespuesta = ConsultaDataSet(SSql);

            if (dsRespuesta.Tables.Count > 0)
                dtRespuesta = dsRespuesta.Tables[0];

            
        }
        catch (Exception ex)
        {
            dtRespuesta = null;
        }
        return dtRespuesta;
    }

    public static DataTable Recupera_CorreosDestino(string strMotivo)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select correo from td_correos_aplicaciones
where Sistema = 'Compras Plaza' and razon = '{strMotivo}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_CompraPlaza(string idCompra)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from th_comprasPlaza where idCompra = '{idCompra}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_Devolucion_CompraPlaza(string idCompra)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tb_DevolucionesCompras where idCompra = '{idCompra}'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_RecepcionDevol(string idCompra)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from tb_DevolucionesCompras where idCompra = '{idCompra}' and EstatusDevolucion in ('DE','AD')
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static String Recupera_Consecutivo_EPROMO(string strConsecutivo, string strAlm)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();
        string strConsecutivoResp = "";

        strConsecutivo = strConsecutivo.Trim().PadLeft(8, ' ');

        sb.Append($@"
select * from invmhd HH (NOLOCK) where HH.cia = 'GZA' and HH.alm = '{strAlm}' and HH.salm = '{strAlm}V'
and HH.referencia in (select referencia from invmhd H (NOLOCK) where H.cia = 'GZA' and H.alm = '{strAlm}' and H.salm = '{strAlm}V' and H.consec_orig = '{strConsecutivo}')
and HH.tpo_tra = 'EPROMO'

");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        if (validarDataTable(dtRespuesta))
            strConsecutivoResp = dtRespuesta.Rows[0]["consec_orig"].ToString().Trim();

        return strConsecutivoResp;
    }

    public static DataTable Recupera_Gastos_IdCompra(string idCompra)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select * from TB_CP_Gastos where idCompra = {idCompra} order by idCompra
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static DataTable Recupera_ExistenciaFolio(string strFolio, string strProveedor)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select
((select COUNT(*) from TH_ComprasPlaza where NoComprobanteCompra = '{strFolio}' and Proveedor = '{strProveedor}') + 
(select COUNT(*) from cxpcmv C (NOLOCK) where C.cia = 'GZA' and folio = '{strFolio}' and prv = '{strProveedor}'))
suma
");

        dsRespuesta = ConsultaDataSet(sb);

        if (dsRespuesta.Tables.Count > 0)
            dtRespuesta = dsRespuesta.Tables[0];

        return dtRespuesta;
    }

    public static String InsertaLog(String strProceso, string strMensaje)
    {
        StringBuilder sb = new StringBuilder();

        strProceso = strProceso.Replace("'", "");
        strMensaje = strMensaje.Replace("'", "");

        sb.Append($@"
                    INSERT INTO tb_Error_Log
                    SELECT CONVERT(VARCHAR(8),GETDATE(),112), (REPLACE(CONVERT(VARCHAR(8),GETDATE(), 108), ':', '')), 'ComprasPlaza', '{strProceso}', '{strMensaje}'
                    ");

        return ConsultaString(sb);
    }

    public static String InsertaLog(string strSistema,string strProceso, string strMensaje)
    {
        StringBuilder sb = new StringBuilder();

        strProceso = strProceso.Replace("'", "");
        strMensaje = strMensaje.Replace("'", "");

        sb.Append($@"
                    INSERT INTO tb_Error_Log
                    SELECT CONVERT(VARCHAR(8),GETDATE(),112), (REPLACE(CONVERT(VARCHAR(8),GETDATE(), 108), ':', '')), '{strSistema}', '{strProceso}', '{strMensaje}'
                    ");

        return ConsultaString(sb);
    }

    public static bool Validar_Articulo_Gramaje(string strArticulo)
    {
        DataSet dsRespuesta = new DataSet();
        DataTable dtRespuesta = new DataTable();
        bool blRespuesta = false;
        StringBuilder sb = new StringBuilder();

        sb.Append($@"
select
art, des1, controlado, art_ser, uds_cont
from inviar
where
(art = '{strArticulo}' or cve_lar = '{strArticulo}')
and controlado = 'P' and art_ser = 'S'
");

        dsRespuesta = ConsultaDataSet(sb);

        if (validarDataSet(dsRespuesta))
            dtRespuesta = dsRespuesta.Tables[0];

        if(validarDataTable(dtRespuesta))
            blRespuesta = true;

        return blRespuesta;
    }

    #endregion

}

public class Aplicacion
{
    public string Nombre { get; set; }
    public string Version { get; set; }
    public string FechaUltimoUso { get; set; }
    public string Alm { get; set; }
    public string IP { get; set; }
}

public class Recepcion_Aplicacion
{
    public Aplicacion Aplicacion { get; set; }
    public string strLlave { get; set; }
}

public class Mensaje
{
    public string Resultado { get; set; }
}

public class MensajeError
{
    public int ErrorNumber { get; set; }
    public string ErrorMessage { get; set; }
    public int ErrorLine { get; set; }
    public string ErrorProcedure { get; set; }
}