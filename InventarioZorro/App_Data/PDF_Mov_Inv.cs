using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;
using System.Globalization;

namespace ComprasPlaza
{
    class PDF_Mov_Inv
    {
        private static string nombreCarpeta = "Reportes_Mov_Inv";

        private float[] CabecerasEncabezado = { 25, 50, 25 };
        private float[] CabecerasDatos_01 = { 15, 34.5F, 1, 15, 34.5F };
        private float[] CabecerasComentarios_01 = { 15, 85 };
        private float[] CabecerasGridDetalle = { 9.888F, 8.888F, 18.112F, 7.888F, 7.888F, 7.888F, 7.888F, 7.888F, 7.888F, 7.888F, 7.888F };
        private float[] CabecerasPie = { 10, 30, 10, 10, 30, 10 };
        private int tamanioFuenteGridDetalleEncabezado = 8;
        private int tamanioFuenteGridDetalleContenido = 7;
        private int tamanioFuenteGridDetalleContenidoMovimiento = 6;
        private Double dbCantidad = 0, dbSubTotal = 0, dbIVA = 0, dbIEPS = 0, dbTotal = 0;
        private int intContador = 0;
        private string _copia;

        public void ExportarPDF(String strConsec_orig, String strCia, String strAlm, String strSalm, string strProveedor = "", string copia = "")
        {
            _copia = copia;
            if (strConsec_orig.Trim() != "" && strCia.Trim() != "" && strAlm.Trim() != "" && strSalm.Trim() != "")
            {
                DataSet dsReporte = getData.Reporte_mov_inv(strConsec_orig, strCia, strAlm, strSalm);
                string strTpoTra = "", strAutoriza = "";

                if (dsReporte.Tables.Count > 0)
                {
                    try
                    {
                        verificacionCarpeta();

                        #region Variables DataSet

                        String strEncNomEmp = "", strEncNomSuc = "", strEncNomTra = "";

                        strEncNomEmp = dsReporte.Tables[5].Rows[0]["nom"].ToString().Trim();
                        strEncNomSuc = dsReporte.Tables[8].Rows[0]["des"].ToString().Trim();
                        strEncNomTra = dsReporte.Tables[3].Rows[0]["nom_tra"].ToString().Trim();
                        strTpoTra = dsReporte.Tables[0].Rows[0]["tpo_tra"].ToString().ToUpper().Trim();

                        try { strAutoriza = dsReporte.Tables[9].Rows[0]["jefe_categoria"].ToString().ToUpper().Trim(); } catch { }

                        #endregion Variables DataSet

                        String strNombreArchivo = "", strRutaArchivo = "";
                        strNombreArchivo = "Mov_Inv_" + strConsec_orig.Trim() + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                        strRutaArchivo = "C:\\" + nombreCarpeta + "\\" + strNombreArchivo;
                        // Creamos el archivo lógico, en horizontal.

                        Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
                        Paragraph saltoDeLinea = new Paragraph("\n");
                        Chunk linea = new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(1f, 100f, BaseColor.BLACK, Element.ALIGN_CENTER, 0f));
                        PdfPTable PDF_LayoutEncabezado = new PdfPTable(CabecerasEncabezado.Length);
                        PdfPTable PDF_LayoutDatos01 = new PdfPTable(CabecerasDatos_01.Length);
                        PdfPTable PDF_LayoutDatos02 = new PdfPTable(CabecerasComentarios_01.Length);
                        PdfPTable PDF_LayoutDetalle = new PdfPTable(CabecerasGridDetalle.Length);
                        PdfPTable PDF_LayoutSumas = new PdfPTable(CabecerasGridDetalle.Length);
                        PdfPTable PDF_LayoutPiePafina = new PdfPTable(CabecerasPie.Length);
                        PdfWriter.GetInstance(doc, new FileStream(strRutaArchivo, FileMode.Create));

                        doc.Open();

                        doc.Add(PDF_Agregar_Encabezados(PDF_LayoutEncabezado, 100, strEncNomEmp, strEncNomSuc, strEncNomTra));
                        doc.Add(saltoDeLinea);
                        doc.Add(PDF_Agregar_Datos_Consecutivo(PDF_LayoutDatos01, 100, dsReporte, strAutoriza, strProveedor)); // Se agregará el contenido del detalle
                        doc.Add(saltoDeLinea);
                        doc.Add(PDF_Agregar_Datos_Comentarios(PDF_LayoutDatos02, 100, dsReporte)); // Se agregan los comentarios
                        doc.Add(saltoDeLinea);
                        dbCantidad = 0;
                        dbSubTotal = 0;
                        dbIVA = 0;
                        dbIEPS = 0;
                        dbTotal = 0;
                        intContador = 0;
                        doc.Add(PDF_Agregar_Detalle_Grid(PDF_LayoutDetalle, 100, dsReporte.Tables[1], dsReporte.Tables[2], dsReporte.Tables[7])); // Se agregará el contenido del detalle
                        doc.Add(linea);
                        doc.Add(PDF_Agregar_Sumas(PDF_LayoutSumas, 100));
                        doc.Add(saltoDeLinea);
                        doc.Add(saltoDeLinea);
                        doc.Add(saltoDeLinea);
                        doc.Add(PDF_Agregar_PiePagina(PDF_LayoutPiePafina, 100)); // Se agregará el contenido del pie de página
                        doc.Close();

                        Process.Start(strRutaArchivo);
                    }
                    catch(Exception er) { }
                }
            }

        }

        private void verificacionCarpeta()
        {
            string carpeta = "C:\\" + nombreCarpeta.Trim();
            //Montamos la carpeta y el fichero temporal con el

            try
            {
                //si no existe la carpeta temporal la creamos
                if (!(Directory.Exists(carpeta)))
                {
                    Directory.CreateDirectory(carpeta);
                }
            }
            catch (Exception errorC)
            {
                
            }
        }

        private PdfPTable PDF_Agregar_Encabezados(PdfPTable tableLayout, int intPorcentajeAnchoTabla, String strEmpresa, String strNombreSucursal, String strNombreTraspaso)
        {
            cls_Color color = new cls_Color();
            string strMensaje = "";

            tableLayout.SetWidths(CabecerasEncabezado); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            strMensaje = "";
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = strEmpresa;
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = _copia == "1" ? "*** COPIA ***" : "";
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = "";
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = strNombreSucursal;
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = "";
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = "";
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = "";
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            strMensaje = strNombreTraspaso;
            PDF_GenerarCelda_SinBorde(tableLayout, strMensaje, 8, 1, 1, color.negro(), color.blanco(), 1);

            return tableLayout;
        }

        private PdfPTable PDF_Agregar_Datos_Consecutivo(PdfPTable tableLayout, int intPorcentajeAnchoTabla, DataSet dsTabla, string strAutoriza, string strProveedor = "")
        {
            cls_Color color = new cls_Color();
            string strMensaje = "";
            string strFolioMov = "", strElaboro = "", strAlmacen = "", strFechaMov = "", strDireccion = "", strReferencia = "", strRS_RFC = "", strRS_Nombre = "";
            string strTpoTra = "";

            if (dsTabla.Tables[0].Rows.Count > 0)
            {
                strFolioMov = dsTabla.Tables[0].Rows[0]["consec_orig"].ToString().Trim();
                strAlmacen = dsTabla.Tables[0].Rows[0]["salm"].ToString().Trim() + "    " + dsTabla.Tables[0].Rows[0]["des"].ToString().Trim();
                strFechaMov = dsTabla.Tables[0].Rows[0]["fec"].ToString().Trim();
                strDireccion = dsTabla.Tables[0].Rows[0]["Direccion"].ToString().Trim();
                strReferencia = dsTabla.Tables[0].Rows[0]["referencia"].ToString().Trim();
                //strRS_RFC = dsTabla.Tables[0].Rows[0]["RS_RFC"].ToString().Trim();
                strRS_Nombre = dsTabla.Tables[0].Rows[0]["RS_Nombre"].ToString().Trim();
                strRS_Nombre = strProveedor;
                strTpoTra = dsTabla.Tables[0].Rows[0]["tpo_tra"].ToString().Trim();
            }
            if (dsTabla.Tables[6].Rows.Count > 0)
            {
                strElaboro = dsTabla.Tables[6].Rows[0]["nombre_lar"].ToString().Trim();
            }

            tableLayout.SetWidths(CabecerasDatos_01); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            PDF_GenerarCelda_Borde(tableLayout, "FOLIO MOV", 7, 0, 1, color.negro(), color.blanco(), 0, 5);
            PDF_GenerarCelda_Borde(tableLayout, strFolioMov, 7, 1, 1, color.negro(), color.blanco(), 0, 9);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            PDF_GenerarCelda_Borde(tableLayout, "ELABORO", 7, 0, 1, color.negro(), color.blanco(), 0, 5);
            PDF_GenerarCelda_Borde(tableLayout, strElaboro, 7, 1, 1, color.negro(), color.blanco(), 0, 9);

            /****************************************************************************************************************/
            /****************************************************************************************************************/

            PDF_GenerarCelda_Borde(tableLayout, "ALMACEN", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
            PDF_GenerarCelda_Borde(tableLayout, strAlmacen, 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            PDF_GenerarCelda_Borde(tableLayout, "FECHA MOV.", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
            PDF_GenerarCelda_Borde(tableLayout, strFechaMov, 7, 1, 1, color.negro(), color.blanco(), 0, 8);

            /****************************************************************************************************************/
            /****************************************************************************************************************/

            PDF_GenerarCelda_Borde(tableLayout, "DIRECCIÓN", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
            PDF_GenerarCelda_Borde(tableLayout, strDireccion, 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            PDF_GenerarCelda_Borde(tableLayout, "REFERENCIA", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
            PDF_GenerarCelda_Borde(tableLayout, strReferencia, 7, 1, 1, color.negro(), color.blanco(), 0, 8);

            /****************************************************************************************************************/
            /****************************************************************************************************************/

            PDF_GenerarCelda_Borde(tableLayout, "RAZÓN SOCIAL", 7, 0, 1, color.negro(), color.blanco(), 0, 6);
            PDF_GenerarCelda_Borde(tableLayout, strRS_Nombre, 7, 1, 1, color.negro(), color.blanco(), 0, 10);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            if (strAutoriza.Trim() != "")
            {
                try { strAutoriza = dsTabla.Tables[9].Rows[0]["proveedor"].ToString().Trim(); } catch { }
                if (strTpoTra == "SACAFI" || strTpoTra == "ENCAFI")
                    PDF_GenerarCelda_Borde(tableLayout, "PROVEEDOR", 7, 0, 1, color.negro(), color.blanco(), 0, 6);
                else
                    PDF_GenerarCelda_Borde(tableLayout, "AUTORIZA", 7, 0, 1, color.negro(), color.blanco(), 0, 6);

                PDF_GenerarCelda_Borde(tableLayout, strAutoriza, 7, 1, 1, color.negro(), color.blanco(), 0, 10);
            }
            else
            {
                PDF_GenerarCelda_Borde(tableLayout, "".Trim(), 7, 0, 1, color.negro(), color.blanco(), 0, 6);
                PDF_GenerarCelda_Borde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 0, 10);
            }

            return tableLayout;
        }

        private PdfPTable PDF_Agregar_Datos_Comentarios(PdfPTable tableLayout, int intPorcentajeAnchoTabla, DataSet dsTabla)
        {
            cls_Color color = new cls_Color();
            string strComentario01 = "", strComentario02 = "";

            if (dsTabla.Tables[4].Rows.Count > 0)
            {
                strComentario01 = dsTabla.Tables[4].Rows[0]["com1"].ToString().ToUpper().Trim();
                strComentario02 = dsTabla.Tables[4].Rows[0]["com2"].ToString().ToUpper().Trim();
            }

            tableLayout.SetWidths(CabecerasComentarios_01); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            PDF_GenerarCelda_Borde(tableLayout, "COMENTARIOS:", 7, 0, 1, color.negro(), color.blanco(), 0, 5);
            PDF_GenerarCelda_Borde(tableLayout, strComentario01, 7, 0, 1, color.negro(), color.blanco(), 0, 9);

            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 6);
            PDF_GenerarCelda_Borde(tableLayout, strComentario02, 7, 0, 1, color.negro(), color.blanco(), 0, 10);

            return tableLayout;
        }

        private PdfPTable PDF_Agregar_Detalle_Grid(PdfPTable tableLayout, int intPorcentajeAnchoTabla, DataTable dtDetalle1, DataTable dtDetalle2, DataTable dtDetalle3)
        {
            cls_Color color = new cls_Color();

            tableLayout.SetWidths(CabecerasGridDetalle); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            PDF_GenerarCelda_SinBorde(tableLayout, "C.BARRAS", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "ART", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "DESCRIPCION", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "C.UNIT\nC/IVA", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "CANT", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "EMP", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "C. UNIT", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "SUBT", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IVA", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IEPS", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "TOTAL", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);

            foreach (DataRow DR in dtDetalle2.Rows)
            {
                string strIVA = "", strIEPS = "", strCostoUnitarioSIVA = "", strCostoUnitarioCIVA = "", strSubTotal = "", strTotal = "", strGridUnid = "";

                strGridUnid = double.Parse(dtDetalle1.Rows[intContador]["unid"].ToString().Trim()).ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strCostoUnitarioSIVA = double.Parse(dtDetalle1.Rows[intContador]["costo"].ToString().Trim()).ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strCostoUnitarioCIVA = double.Parse(dtDetalle1.Rows[intContador]["costo_cIVA"].ToString().Trim()).ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strIEPS = double.Parse(dtDetalle1.Rows[intContador]["IEPS"].ToString().Trim()).ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strIVA = double.Parse(dtDetalle1.Rows[intContador]["IVA"].ToString().Trim()).ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strSubTotal = double.Parse(dtDetalle1.Rows[intContador]["importe"].ToString().Trim()).ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strTotal = double.Parse(dtDetalle1.Rows[intContador]["total"].ToString().Trim()).ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();

                PDF_GenerarCelda_SinBorde(tableLayout, DR["cve_lar"].ToString().Trim(), tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 0);
                PDF_GenerarCelda_SinBorde(tableLayout, DR["cve_art"].ToString().Trim(), tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, DR["des1"].ToString().Trim(), tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 0);
                PDF_GenerarCelda_SinBorde(tableLayout, strCostoUnitarioCIVA, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strGridUnid, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, dtDetalle1.Rows[intContador]["emp_ori"].ToString().Trim(), tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 1);
                PDF_GenerarCelda_SinBorde(tableLayout, strCostoUnitarioSIVA, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strSubTotal, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strIVA, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strIEPS, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strTotal, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                
                if(dtDetalle3.Rows.Count > 0)
                {
                    PDF_GenerarCelda_SinBorde(tableLayout, "", tamanioFuenteGridDetalleContenidoMovimiento, 1, 2, color.negro(), color.blanco(), 1);
                    PDF_GenerarCelda_SinBorde(tableLayout, "**" + dtDetalle3.Rows[intContador]["des"].ToString().Trim() + "**", tamanioFuenteGridDetalleContenidoMovimiento, 2, 1, color.negro(), color.blanco(), 0);
                    PDF_GenerarCelda_SinBorde(tableLayout, "", tamanioFuenteGridDetalleContenidoMovimiento, 1, 7, color.negro(), color.blanco(), 1);
                }

                dbCantidad += Double.Parse(dtDetalle1.Rows[intContador]["unid"].ToString().Trim());

                dbSubTotal += Double.Parse(dtDetalle1.Rows[intContador]["importe"].ToString());
                dbIVA += Double.Parse(dtDetalle1.Rows[intContador]["IVA"].ToString());
                dbIEPS += Double.Parse(dtDetalle1.Rows[intContador]["IEPS"].ToString());
                //dbIEPS = 0
                dbTotal += Double.Parse(dtDetalle1.Rows[intContador]["total"].ToString());
                intContador++;
            }

            return tableLayout;
        }

        private PdfPTable PDF_Agregar_Sumas(PdfPTable tableLayout, int intPorcentajeAnchoTabla)
        {
            cls_Color color = new cls_Color();
            
            tableLayout.SetWidths(CabecerasGridDetalle); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            PDF_GenerarCelda_SinBorde(tableLayout, "EMPAQUES:", 7, 1, 1, color.negro(), color.blanco(), 0);
            PDF_GenerarCelda_SinBorde(tableLayout, dbCantidad.ToString(), 7, 1, 1, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "SUBTOTAL:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, dbSubTotal.ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);

            PDF_GenerarCelda_SinBorde(tableLayout, "ARTICULOS:", 7, 1, 1, color.negro(), color.blanco(), 0);
            PDF_GenerarCelda_SinBorde(tableLayout, intContador.ToString(), 7, 1, 1, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IVA:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, dbIVA.ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);

            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IEPS:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, dbIEPS.ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);

            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "TOTAL:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, dbTotal.ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);

            return tableLayout;
        }

        private PdfPTable PDF_Agregar_PiePagina(PdfPTable tableLayout, int intPorcentajeAnchoTabla)
        {
            cls_Color color = new cls_Color();
            string strLinea = "___________________________________";

            tableLayout.SetWidths(CabecerasPie); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, strLinea, 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, strLinea, 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);

            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "ELABORÓ:", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "AUTORIZÓ:", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);

            return tableLayout;
        }

        private static void PDF_GenerarCelda_SinBorde(PdfPTable tableLayout, string strTextoCelda, int intTamnio, int intEstilo, int intColspan, ColorPersonal CeldaColorTexto, ColorPersonal CeldaColorFondo, int alineacion)
        {
            // 0 - Element.ALIGN_LEFT
            // 1 - Element.ALIGN_CENTER
            // 2 - Element.ALIGN_RIGHT
            tableLayout.AddCell(new PdfPCell(new Phrase(strTextoCelda, new Font(Font.FontFamily.TIMES_ROMAN, intTamnio, intEstilo, new iTextSharp.text.BaseColor(CeldaColorTexto.R, CeldaColorTexto.G, CeldaColorTexto.B))))
            {
                Border = 0,
                Colspan = intColspan,
                HorizontalAlignment = alineacion,
                Padding = 3,
                BackgroundColor = new iTextSharp.text.BaseColor(CeldaColorFondo.R, CeldaColorFondo.G, CeldaColorFondo.B)
            });
        }

        private static void PDF_GenerarCelda_Borde(PdfPTable tableLayout, string strTextoCelda, int intTamnio, int intEstilo, int intColspan, ColorPersonal CeldaColorTexto, ColorPersonal CeldaColorFondo, int alineacion, int borde)
        {
            // 0 - Element.ALIGN_LEFT
            // 1 - Element.ALIGN_CENTER
            // 2 - Element.ALIGN_RIGHT
            tableLayout.AddCell(new PdfPCell(new Phrase(strTextoCelda, new Font(Font.FontFamily.TIMES_ROMAN, intTamnio, intEstilo, new iTextSharp.text.BaseColor(CeldaColorTexto.R, CeldaColorTexto.G, CeldaColorTexto.B))))
            {
                Border = borde,
                BorderWidth = 1,
                Colspan = intColspan,
                HorizontalAlignment = alineacion,
                Padding = 3,
                BackgroundColor = new iTextSharp.text.BaseColor(CeldaColorFondo.R, CeldaColorFondo.G, CeldaColorFondo.B)
            });
        }

    }
}
