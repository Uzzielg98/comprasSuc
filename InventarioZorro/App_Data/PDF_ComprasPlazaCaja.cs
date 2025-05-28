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
using ComprasPlaza.Modals;
using ComprasPlaza.App_Code;
using Newtonsoft.Json;
using System.Configuration;

namespace ComprasPlaza.App_Data
{
    class PDF_ComprasPlazaCaja
    {
        private static string nombreCarpeta = "Reportes_Mov_Inv";

        private float[] CabecerasEncabezado = { 25, 50, 25 };
        private float[] CabecerasDatos_01 = { 20, 29.5F, 1, 15, 34.5F };
        private float[] CabecerasComentarios_01 = { 15, 85 };
        private float[] CabecerasGridDetalle = { 9.888F, 8.888F, 26, 7.888F, 7.888F, 7.888F, 7.888F, 7.888F, 7.888F, 7.888F };
        private float[] CabecerasPie = { 10, 30, 10, 10, 30, 10 };
        private float[] CabecerasPieLeyenda = { 100 };
        private int tamanioFuenteGridDetalleEncabezado = 8;
        private int tamanioFuenteGridDetalleContenido = 7;

        private decimal can_empaques = 0, can_partidas = 0, subtotal = 0,total_iva,total_ieps;

        private string _folio;
        private string _proveedor_cve;
        private string _proveedor_des;
        private string _numeroOrden;
        private string _copia;
        private string _fechaMov;
        private string _orden;
        private string _Leyendaorden;
        private bool devolucion = false;

        public void ExportarPDF(string folio,string proveedor_cve,string proveedor_des,string numeroOrden,string copia,string fechaMov,List<VW_Tabla>  datos,string orden)
        {
            try
            {
                verificacionCarpeta();

                _folio = folio;
                _proveedor_cve = proveedor_cve;
                _proveedor_des = proveedor_des;
                _numeroOrden = numeroOrden;
                _copia = copia;
                _fechaMov = fechaMov;
                _orden = orden;
                devolucion = false;
                String strNombreArchivo = "", strRutaArchivo = "";
                strNombreArchivo = "ComprasPlaza_Caja_" + folio + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

                string folder = ConfigurationManager.AppSettings["RUTA_REPORTES_CP"].ToString();
                strRutaArchivo = folder + "\\" + strNombreArchivo;



                //Obtenemos la información del reporte

                Respuesta res = Repository.getInfoReporte(ControlInterfaz.Almacen);
                VW_InfoReporte infoReporte = null;

                if (res.estatus == Estatus.Correcto)
                {
                    List<VW_InfoReporte> list_info = JsonConvert.DeserializeObject<List<VW_InfoReporte>>(res.mensaje);
                    infoReporte = list_info[0];
                }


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
                PdfPTable PDF_LayoutPieLeyenda = new PdfPTable(CabecerasPieLeyenda.Length);

                PdfWriter.GetInstance(doc, new FileStream(strRutaArchivo, FileMode.Create));

                doc.Open();

                doc.Add(PDF_Agregar_Encabezados(PDF_LayoutEncabezado, 100, datos));
                doc.Add(saltoDeLinea);
                doc.Add(PDF_Agregar_Datos_Consecutivo(PDF_LayoutDatos01, 100, infoReporte)); // Se agregará el contenido del detalle
                doc.Add(saltoDeLinea);
                doc.Add(PDF_Agregar_Detalle_Grid(PDF_LayoutDetalle, 100, datos )); // Se agregará el contenido del detalle
                doc.Add(linea);
                doc.Add(PDF_Agregar_Sumas(PDF_LayoutSumas, 100));
                doc.Add(saltoDeLinea);
                doc.Add(saltoDeLinea);
                doc.Add(saltoDeLinea);
                doc.Add(PDF_Agregar_PiePagina(PDF_LayoutPiePafina, 100)); // Se agregará el contenido del pie de página
                doc.Add(saltoDeLinea);
                doc.Add(PDF_Agregar_PieLeyenda(PDF_LayoutPieLeyenda, 100)); // Se agregará el contenido del pie de página
                doc.Close();

                Process.Start(strRutaArchivo);
            }
            catch (Exception er) 
            {

            }
        }

        private void verificacionCarpeta()
        {
            string carpeta = ConfigurationManager.AppSettings["RUTA_REPORTES_CP"].ToString();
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

        private PdfPTable PDF_Agregar_Encabezados(PdfPTable tableLayout, int intPorcentajeAnchoTabla, List<VW_Tabla> datos)
        {
            cls_Color color = new cls_Color();
            string strMensaje = "";

            string strEmpresa = "GRUPO ZORRO ABARROTERO";
            string strNombreTraspaso = "CONTRARECIBO";
            _Leyendaorden = "RECEPCIÓN";
            if (datos.Count > 0)
            {
                if (datos[0].Total < 0)
                {
                    devolucion = true;
                    strNombreTraspaso = "DEVOLUCIÓN CAJAS";
                    _Leyendaorden = "FOLIO DEVOLUCIÓN";
                }
            }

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

            strMensaje = "";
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

        private PdfPTable PDF_Agregar_Datos_Consecutivo(PdfPTable tableLayout, int intPorcentajeAnchoTabla, VW_InfoReporte infoReporte)
        {
            cls_Color color = new cls_Color();

            string strFolioMov = _folio;
            string strElaboro = ControlInterfaz.UsuarioNombre;
            string strAlmacen = "";
            string strFechaMov = _fechaMov;
            string strSucursal = "";
            string strProveedor = "";
            string strProveedorDes = "";
            string strNoRecepcion = "";

            if (infoReporte!=null)
            {
                strAlmacen = infoReporte.Alm_cve + " " + infoReporte.Alm_des;
                strSucursal = ControlInterfaz.Almacen;
            }

            DataTable ds_DatosRecepcion = getData.dt_DatosComprasPlaza(strFolioMov);
            if (getData.validarDataTable(ds_DatosRecepcion))
            {
                strNoRecepcion = ds_DatosRecepcion.Rows[0]["c_recep"].ToString().ToUpper().Trim();
                strProveedor = ds_DatosRecepcion.Rows[0]["Proveedor"].ToString().ToUpper().Trim();
            }

            tableLayout.SetWidths(CabecerasDatos_01); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            PDF_GenerarCelda_Borde(tableLayout, "FOLIO", 7, 0, 1, color.negro(), color.blanco(), 0, 5);
            PDF_GenerarCelda_Borde(tableLayout, strFolioMov, 7, 1, 1, color.negro(), color.blanco(), 0, 9);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            PDF_GenerarCelda_Borde(tableLayout, "ALMACEN", 7, 0, 1, color.negro(), color.blanco(), 0, 5);
            PDF_GenerarCelda_Borde(tableLayout, strAlmacen, 7, 1, 1, color.negro(), color.blanco(), 0, 9);

            /****************************************************************************************************************/
            /****************************************************************************************************************/

            PDF_GenerarCelda_Borde(tableLayout, "FECHA DE RECEPCIÓN", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
            PDF_GenerarCelda_Borde(tableLayout, strFechaMov, 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            if (!devolucion)
            {
                PDF_GenerarCelda_Borde(tableLayout, "FACT/REMIS", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
                PDF_GenerarCelda_Borde(tableLayout, _numeroOrden, 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            }
            else
            {
                PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
                PDF_GenerarCelda_Borde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            }

            /****************************************************************************************************************/
            /****************************************************************************************************************/

            PDF_GenerarCelda_Borde(tableLayout, "SUCURSAL DE RECEPCIÓN", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
            PDF_GenerarCelda_Borde(tableLayout, strSucursal, 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            if (!devolucion)
            {
                PDF_GenerarCelda_Borde(tableLayout, "NO. ORDEN", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
                PDF_GenerarCelda_Borde(tableLayout, _orden, 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            }
            else
            {
                PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 4);
                PDF_GenerarCelda_Borde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 0, 8);
            }

            /****************************************************************************************************************/
            /****************************************************************************************************************/

            DataTable dt_Datos_Proveedor = getData.Recupera_Proveedor_Busqueda(strProveedor);

            if (getData.validarDataTable(dt_Datos_Proveedor))
                strProveedorDes = dt_Datos_Proveedor.Rows[0]["nom"].ToString().ToUpper().Trim();

            PDF_GenerarCelda_Borde(tableLayout, "PROVEEDOR", 7, 0, 1, color.negro(), color.blanco(), 0, 6);
            PDF_GenerarCelda_Borde(tableLayout, strProveedorDes.Replace("-", " "), 7, 1, 1, color.negro(), color.blanco(), 0, 10);
            PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 0);

            if (!devolucion)
            {
                if (strNoRecepcion.Trim() == "")
                {
                    PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 6);
                    PDF_GenerarCelda_Borde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 0, 10);
                }
                else
                {
                    PDF_GenerarCelda_Borde(tableLayout, "RECEPCIÓN", 7, 0, 1, color.negro(), color.blanco(), 0, 6);
                    PDF_GenerarCelda_Borde(tableLayout, strNoRecepcion, 7, 1, 1, color.negro(), color.blanco(), 0, 10);
                }
            }
            else
            {
                if (_orden.Trim() == "")
                {
                    PDF_GenerarCelda_Borde(tableLayout, "", 7, 0, 1, color.negro(), color.blanco(), 0, 6);
                    PDF_GenerarCelda_Borde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 0, 10);
                }
                else
                {
                    PDF_GenerarCelda_Borde(tableLayout, _Leyendaorden, 7, 0, 1, color.negro(), color.blanco(), 0, 6);
                    PDF_GenerarCelda_Borde(tableLayout, _orden, 7, 1, 1, color.negro(), color.blanco(), 0, 10);
                }
            }

            return tableLayout;
        }

        private PdfPTable PDF_Agregar_Detalle_Grid(PdfPTable tableLayout, int intPorcentajeAnchoTabla, List<VW_Tabla> datos)
        {
            cls_Color color = new cls_Color();

            tableLayout.SetWidths(CabecerasGridDetalle); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            PDF_GenerarCelda_SinBorde(tableLayout, "C.BARRAS", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "ART", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "DESCRIPCION", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "EMP", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);

            PDF_GenerarCelda_SinBorde(tableLayout, "CANT", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "P.UNIT\nS/IMP", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IEPS", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IVA", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "P.UNIT\nC/IMP", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "TOTAL", tamanioFuenteGridDetalleEncabezado, 1, 1, color.negro(), color.blanco(), 1);

            foreach (VW_Tabla dat in datos)
            {
                string strIVA = "", strCostoUnitarioCImp = "", strCostoUnitarioSImp = "", strTotal = "", strGridUnid = "";
                string strIEPS="";

                strGridUnid = dat.Comprado.ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strCostoUnitarioSImp = dat.PrecioUniSin.ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strIEPS = dat.Ieps.ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strIVA = dat.Iva.ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strCostoUnitarioCImp = dat.PrecioUniCon.ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();
                strTotal = dat.Total.ToString("C", CultureInfo.GetCultureInfo("en-us")).Replace("$", "").Trim();

                PDF_GenerarCelda_SinBorde(tableLayout, dat.Codigo, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 0);
                PDF_GenerarCelda_SinBorde(tableLayout, dat.Clave, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, dat.Descripcion, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 0);
                PDF_GenerarCelda_SinBorde(tableLayout, dat.Empaque.ToUpper(), tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strGridUnid, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strCostoUnitarioSImp, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 1);
                PDF_GenerarCelda_SinBorde(tableLayout, strIEPS, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strIVA, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strCostoUnitarioCImp, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);
                PDF_GenerarCelda_SinBorde(tableLayout, strTotal, tamanioFuenteGridDetalleContenido, 0, 1, color.negro(), color.blanco(), 2);

                can_empaques += dat.Comprado;
                can_partidas = datos.Count;

                total_iva += dat.Iva;
                total_ieps += dat.Ieps;
                subtotal += dat.Total;
            }

            return tableLayout;
        }

        private PdfPTable PDF_Agregar_Sumas(PdfPTable tableLayout, int intPorcentajeAnchoTabla)
        {
            cls_Color color = new cls_Color();

            tableLayout.SetWidths(CabecerasGridDetalle); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja


            PDF_GenerarCelda_SinBorde(tableLayout, "PARTIDAS:", 7, 1, 1, color.negro(), color.blanco(), 0);
            PDF_GenerarCelda_SinBorde(tableLayout, Decimal.Parse(can_partidas.ToString()).ToString(), 7, 1, 1, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "SUBTOTAL:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, (subtotal-total_iva-total_ieps).ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);

            PDF_GenerarCelda_SinBorde(tableLayout, "EMPAQUES:", 7, 1, 1, color.negro(), color.blanco(), 0);
            PDF_GenerarCelda_SinBorde(tableLayout, Decimal.Parse(can_empaques.ToString()).ToString(), 7, 1, 1, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IVA:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, total_iva.ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);

            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "IEPS:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, total_ieps.ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);


            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 1, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "", 7, 1, 2, color.negro(), color.blanco(), 1);
            PDF_GenerarCelda_SinBorde(tableLayout, "TOTAL:", 7, 1, 2, color.negro(), color.blanco(), 2);
            PDF_GenerarCelda_SinBorde(tableLayout, subtotal.ToString("C", CultureInfo.GetCultureInfo("en-us")), 7, 1, 2, color.negro(), color.blanco(), 2);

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

        private PdfPTable PDF_Agregar_PieLeyenda(PdfPTable tableLayout, int intPorcentajeAnchoTabla)
        {
            cls_Color color = new cls_Color();
            string strLinea = "___________________________________";

            tableLayout.SetWidths(CabecerasPieLeyenda); //Aignamos los porcentajes que tendrá cada columna
            tableLayout.WidthPercentage = intPorcentajeAnchoTabla; //Asignamos el tamaño en porcentaje con respecto a la hoja

            StringBuilder str = new StringBuilder();

            str.Append($@" ESTIMADO PROVEEDOR/SOCIO COMERCIAL:

LE RECORDAMOS QUE LA FECHA PROBABLE DE PAGO ESTÁ SUJETA A VARIOS FACTORES (DESCUENTOS POR PRONTO PAGO, DÍAS ADICIONALES DE CRÉDITO, CONTAR CON SU FACTURA YA QUE CON ESTA SE PROGRAMA A PAGO, SI SUS PAGOS SON LOS DÍAS MARTES, ETC.) POR LO QUE ESTA FECHA NO GENERA UN COMPROMISO DE PAGO EN ESE DIA QUE SE INDICA EN CONTRA RECIBO POR PARTE DE GRUPO ZORRO YA QUE SE TIENEN QUE TOMAR EN CUENTA TODAS LAS CONSIDERACIONES ANTES MENCIONADAS.

LE INFORMAMOS QUE ESTE FOLIO DE RECEPCIÓN ES EL QUE TOMAREMOS EN CUENTA PARA EL CÁLCULO DE SU PAGO BASADO EN LA MERCANCÍA RECIBIDA Y LOS COSTOS DE LA ORDEN DE COMPRA, LA FACTURA SÓLO LA CONSIDERAMOS PARA ASPECTOS FISCALES.

PARA CUALQUIER TEMA QUE TENGA QUE VER CON SUS PAGOS LE RECORDAMOS QUE LA ÚNICA ÁREA AUTORIZADA PARA REVISAR ESTO Y DARLE UNA RESPUESTA ES EL DEPARTAMENTO DE ACLARACIONES. <aclaracion.proveedores@asezor.com> tel: 52-45-27-38

PONEMOS A SU DISPOSICIÓN LA LÍNEA ÉTICA DE ZORRO 
TEL: 01800 84 50 07 5. 
https://tulineaetica.kpmg.com.mx/LineaEtica/zorro 
E-mail: lineaeticazorro.kpmg.com.mx");

            PDF_GenerarCelda_SinBorde(tableLayout, str.ToString(), 7, 1, 1, color.negro(), color.blanco(), 0);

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
