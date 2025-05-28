using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using NPOI.XSSF.Model;
using NPOI.POIFS.FileSystem;
using NPOI.HPSF;
using System.Diagnostics;

namespace ComprasPlaza
{
    public partial class frm_Kardex : Form
    {
        public frm_Kardex()
        {
            InitializeComponent();
        }

        private static string strEventoSalida = "";
        private string nombreCarpeta = "Reportes_Mov_Inv";

        private void frm_Kardex_Load(object sender, EventArgs e)
        {
            txt_alm.Text = ControlInterfaz.Almacen;
            llenarCombo();
            bloquearCampos(true);
            btnExportar.Visible = false;
            strEventoSalida = "0";
            cboAlmacen.Focus();
        }

        private void llenarCombo()
        {
            DataSet dtAlmacenes = getData.RecuperarAlmacenes_Todos();

            if (getData.validarDataSetMultiple(dtAlmacenes))
            {
                cboAlmacen.DataSource = dtAlmacenes.Tables[0];
                cboAlmacen.DisplayMember = "Descripcion";
                cboAlmacen.ValueMember = "id";

                cboAlmacen.SelectedIndex = 0;
            }
        }

        private bool recuperaNombreArticulo()
        {
            string strArt = "";

            txt_art_des.Text = "";

            strArt = txt_art.Text.Trim();

            if (strArt == "")
            {
                MessageBox.Show("No ha ingresado un número de artículo.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            DataTable dtArticulo = getData.Recupera_Nombre_Articulo(strArt);

            if (dtArticulo.Rows.Count == 0)
            {
                MessageBox.Show("No existe el artículo.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (dtArticulo.Rows.Count > 0)
                txt_art_des.Text = dtArticulo.Rows[0]["des1"].ToString().ToUpper().Trim();

            Refresh();

            return true;
        }

        private DataTable procesoLlenaGrid()
        {
            string strAlm = "", strSubAlm = "", strArt = "", strFecIni = "", strFecFin = "";
            DataTable dtSalida = new DataTable();

            dtSalida = llenaGrid("", "", "", "", "");
            btnExportar.Visible = false;
            Refresh();

            if (!recuperaNombreArticulo())
            {
                return dtSalida;
            }

            strAlm = txt_alm.Text.Trim();

            if (cboAlmacen.SelectedIndex > 0)
                strSubAlm = cboAlmacen.SelectedValue.ToString();

            strFecIni = obtenFecha(dtp_Busqueda_Filtros_Fechas_FecIni);
            strFecFin = obtenFecha(dtp_Busqueda_Filtros_Fechas_FecFin);

            strArt = txt_art.Text.Trim();

            if (strAlm == "" || strSubAlm == "" || strArt == "" || strFecIni == "" || strFecFin == "")
            {
                MessageBox.Show("Se deben llenar todos los campos.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return dtSalida;
            }

            dtSalida = llenaGrid(strAlm, strSubAlm, strArt, strFecIni, strFecFin);

            return dtSalida;
        }

        private DataTable llenaGrid(string strAlm, string strSubAlm, string strArt, string strFecIni, string strFecFin)
        {
            DataTable dtDatosArt = getData.Recupera_Kardex_Articulo(strAlm, strSubAlm, strFecIni, strFecFin, strArt);
            dgv_kardex_art.DataSource = dtDatosArt;

            if (strAlm != "" && strSubAlm != "" && strArt != "" && strFecIni != "" && strFecFin != "")
            {
                if (dtDatosArt.Rows.Count > 0)
                {
                    btnExportar.Visible = true;
                    strEventoSalida = "1";
                    bloquearCampos(false);
                }
                else
                {
                    MessageBox.Show("No se encontró información.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }

            return dtDatosArt;
        }

        private string obtenFecha(DateTimePicker objeto)
        {
            string strRespuesta = "";

            strRespuesta = objeto.Value.ToString("yyyyMMdd");

            return strRespuesta;
        }

        private void limpiar()
        {
            txt_art.Text = "";
            txt_art_des.Text = "";
            cboAlmacen.SelectedIndex = 0;
        }

        private void bloquearCampos(bool blBloqueo)
        {
            txt_art.Enabled = blBloqueo;
            cboAlmacen.Enabled = blBloqueo;
            dtp_Busqueda_Filtros_Fechas_FecIni.Enabled = blBloqueo;
            dtp_Busqueda_Filtros_Fechas_FecFin.Enabled = blBloqueo;
        }

        private void salirEvento()
        {
            if (strEventoSalida == "1")
            {
                btnExportar.Visible = false;
                limpiar();
                bloquearCampos(true);
                llenaGrid("", "", "", "", "");
                cboAlmacen.Focus();
                strEventoSalida = "0";
            }
            else if (strEventoSalida == "0")
            {
                if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            }

        }

        private void exportar()
        {
            DataTable dsDatosBusqueda = procesoLlenaGrid();

            var workbook = new XSSFWorkbook();
            string nombreArchivo = "Reporte_Mov_Inv", strNombreHoja = "Reporte_Mov", strfechaHoraHoy = "";
            int intColumna = 0;
            verificacionCarpeta();
            try
            {
                ICellStyle estiloEncabezado = cls_NPOI.fnEstiloEncabezado(workbook);
                ICellStyle estiloEncabezado_green = cls_NPOI.fnEstiloEncabezado_green(workbook);
                ICellStyle estiloContenidoGrid_cen = cls_NPOI.fnEstiloContenidoGrid_cen(workbook);
                ICellStyle estiloContenidoGrid_izq = cls_NPOI.fnEstiloContenidoGrid_izq(workbook);
                ICellStyle estiloContenidoGrid_der = cls_NPOI.fnEstiloContenidoGrid_der(workbook);
                ICellStyle estiloContenidoGrid_numero = cls_NPOI.fnEstiloContenidoGrid_numero(workbook);
                ICellStyle estiloContenidoGrid_pesos = cls_NPOI.fnEstiloContenidoGrid_pesos(workbook);
                ICellStyle estiloContenidoGrid_fecha = cls_NPOI.fnEstiloContenidoGrid_fecha(workbook);
                ICellStyle estiloContenidoGrid_hora = cls_NPOI.fnEstiloContenidoGrid_hora(workbook);

                var sheet = workbook.CreateSheet(strNombreHoja);
                var rowIndex = 0;
                var row = sheet.CreateRow(rowIndex);

                row = sheet.CreateRow(rowIndex);
                foreach (DataColumn columna in dsDatosBusqueda.Columns)
                {
                    row.CreateCell(intColumna).SetCellValue(columna.ColumnName.ToString().ToUpper().Trim());
                    intColumna++;
                }
                rowIndex++;

                for (int i = 0; i < intColumna; i++)
                {
                    row.Cells[i].CellStyle = estiloEncabezado;
                }

                foreach (DataRow DR in dsDatosBusqueda.Rows)
                {
                    row = sheet.CreateRow(rowIndex);

                    for (int i = 0; i < intColumna; i++)
                    {
                        if (i == 0)
                        {
                            try { row.CreateCell(i).SetCellValue(DateTime.Parse(DR[i].ToString().Trim())); } catch { row.CreateCell(i).SetCellValue(double.Parse(DR[i].ToString().Trim())); }
                            row.Cells[i].CellStyle = estiloContenidoGrid_fecha;
                        }
                        else if (i == 9)
                        {
                            row.CreateCell(i).SetCellValue(double.Parse(DR[i].ToString().Trim()));
                            row.Cells[i].CellStyle = estiloContenidoGrid_numero;
                        }
                        else if (i == 7 || i == 8)
                        {
                            row.CreateCell(i).SetCellValue(DR[i].ToString().Trim());
                            row.Cells[i].CellStyle = estiloContenidoGrid_der;
                        }
                        else if (i == 11 || i == 12 || i == 13 || i == 14)
                        {
                            row.CreateCell(i).SetCellValue(double.Parse(DR[i].ToString().Trim()));
                            row.Cells[i].CellStyle = estiloContenidoGrid_pesos;
                        }
                        else
                        {
                            row.CreateCell(i).SetCellValue(DR[i].ToString().Trim());
                            row.Cells[i].CellStyle = estiloContenidoGrid_cen;
                        }

                    }

                    rowIndex++;
                }

                for (int i = 0; i < intColumna; i++)
                {
                    sheet.AutoSizeColumn(i);
                }

                strfechaHoraHoy = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                generaExcel(workbook, nombreArchivo, strfechaHoraHoy);
            }
            catch (Exception er) { MessageBox.Show(er.Message.ToString()); }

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
                MessageBox.Show("Ha habido un error al intentar " +
                         "crear la carpeta " +
                         Environment.NewLine + Environment.NewLine +
                         carpeta + Environment.NewLine +
                         Environment.NewLine + errorC.Message,
                         "Error al crear la carpeta",
                         MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void generaExcel(XSSFWorkbook libro, string strNombreArchivo, string strFecha)
        {
            string saveAsFileName = "", rutaCompleta = "";

            var exportData = new MemoryStream();
            libro.Write(exportData);

            saveAsFileName = string.Format(strNombreArchivo + "_" + strFecha + ".xlsx");
            rutaCompleta = "C:/" + nombreCarpeta.Trim() + "/" + saveAsFileName;

            using (var fs = new FileStream(rutaCompleta, FileMode.Create, FileAccess.Write))
            {
                libro.Write(fs);

                MessageBox.Show("Proceso terminado.", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);

                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = "EXCEL.EXE";
                    startInfo.Arguments = rutaCompleta;
                    Process.Start(startInfo);
                }
                catch (Exception er)
                {
                    MessageBox.Show("Validar que el archivo exista o verificar con el área de Sistemas que este equipo cuenta con paquetería de Office instalada.", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2)
            {
                // Búsqueda
                if (strEventoSalida == "0")
                {
                    procesoLlenaGrid();
                }
            }
            else if (keyData == Keys.F9)
            {
                // Exportación
                if (btnExportar.Visible)
                    exportar();
            }
            else if (keyData == Keys.Escape)
            {
                // Salir
                salirEvento();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnESCTerminar_Click(object sender, EventArgs e)
        {
            salirEvento();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (strEventoSalida == "0")
            {
                procesoLlenaGrid();
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            // Exportación
            if (btnExportar.Visible)
                exportar();
        }
    }
}
