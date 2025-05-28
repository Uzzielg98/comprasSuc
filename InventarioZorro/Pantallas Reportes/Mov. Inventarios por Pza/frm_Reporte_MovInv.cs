using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
    public partial class frm_Reporte_MovInv : Form
    {
        public frm_Reporte_MovInv()
        {
            InitializeComponent();
        }

        private int revisionEvento = 0;
        private string nombreCarpeta = "Reportes_Mov_Inv";

        private DataSet dsDatosBusqueda;

        private void frm_Reporte_MovInv_Load(object sender, EventArgs e)
        {
            inicio();
        }

        private void inicio()
        {
            revisionEvento = 0;
            btnExportar.Visible = false;
            lbl_num_registros_busqueda.Text = "";
            chk_Busqueda_ConsecOrig.Checked = true;
            chk_Busqueda_ConsecOrig_Contrapartida.Checked = false;
            chk_Busqueda_Filtros.Checked = false;

            DataSet dsDatos = getData.RecuperarTransacciones();
            cbo_Busqueda_Filtros_TpoTra.DataSource = null;
            if (getData.validarDataSetMultiple(dsDatos))
            {
                cbo_Busqueda_Filtros_TpoTra.DataSource = dsDatos.Tables[0];
                cbo_Busqueda_Filtros_TpoTra.DisplayMember = "Descripcion";
                cbo_Busqueda_Filtros_TpoTra.ValueMember = "id";
                cbo_Busqueda_Filtros_TpoTra.SelectedIndex = 0;
            }
            cbo_Busqueda_Filtros_TpoTra.Refresh();
            seleccionCheck();
            txt_Busqueda_ConsecOrig_ConsecOrig.Focus();
        }

        private void chk_Busqueda_ConsecOrig_CheckedChanged(object sender, EventArgs e)
        {
            chk_Busqueda_Filtros.Checked = !chk_Busqueda_ConsecOrig.Checked;
            seleccionCheck();
            txt_Busqueda_ConsecOrig_ConsecOrig.Focus();
        }

        private void chk_Busqueda_Filtros_CheckedChanged(object sender, EventArgs e)
        {
            chk_Busqueda_ConsecOrig.Checked = !chk_Busqueda_Filtros.Checked;
            seleccionCheck();
            cbo_Busqueda_Filtros_TpoTra.Focus();
        }

        private void seleccionCheck()
        {
            btnExportar.Visible = false;
            lbl_num_registros_busqueda.Text = "";
            gb_Busqueda_ConsecOrig.Enabled = false;
            gb_Busqueda_Filtros.Enabled = false;

            txt_Busqueda_ConsecOrig_ConsecOrig.Text = "";
            chk_Busqueda_ConsecOrig_Contrapartida.Checked = false;
            try { cbo_Busqueda_Filtros_TpoTra.SelectedIndex = 0; } catch { }

            gb_Busqueda_ConsecOrig.Enabled = chk_Busqueda_ConsecOrig.Checked;
            gb_Busqueda_Filtros.Enabled = !chk_Busqueda_ConsecOrig.Checked;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F8)
            {
                // Búsqueda
                btnExportar.Visible = false;
                lbl_num_registros_busqueda.Text = "";
                buscar();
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

        private void buscar()
        {
            string strConsecOrig = "", strFecIni = "", strFecFin = "", strTpoTra = "";
            int intChkConsecOrig = 0;
            string strQuery = "";
            if (chk_Busqueda_ConsecOrig.Checked)
            {
                strConsecOrig = txt_Busqueda_ConsecOrig_ConsecOrig.Text.Trim();
                if (chk_Busqueda_ConsecOrig_Contrapartida.Checked)
                    intChkConsecOrig = 1;

                if(strConsecOrig == "")
                {
                    MessageBox.Show("No ha ingresado un Consec de búsqueda.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                strQuery += "select\n" +
                            "c.cia [CIA], a.alm [ALM], a.salm [SAML], a.consec_orig [CONSEC ORIG], a.tpo_tra [TPO TRA], a.referencia [REFERENCIA], a.consec_dest [CONSEC DEST], c.nombre_lar [USUARIO ALTA], a.f_alt [FECHA ALTA], b.cve_art [CLAVE], b.des_art [ARTÍCULO],\n" +
                            "(case when b.ent_sal = '0' then 'ENTRADA' ELSE 'SALIDA' END )AS [ENT/SAL], B.UNID [UNID], b.costo [COSTO], b.importe [IMPORTE], imp_nor [IMP NOR], imp_esp [IMP ESP], b.cod_ajus [COD AJUS], d.des [DES], b.emp_ori [EMP ORI], b.saldo [SALDO]\n" +
                            "from invmhd a(nolock)\n" +
                            "inner join invmdt b(nolock)\n" +
                            "on a.consec_orig = b.consec_orig\n" +
                            "inner join tcausr c on a.usr_alt = c.nom_cto\n" +
                            "inner join invcve d on d.codigo = b.cod_ajus\n" +
                            "where a.cia = 'GZA'\n";
                if(intChkConsecOrig == 1)
                {
                    strQuery += "and (a.consec_orig = '" + strConsecOrig.PadLeft(8, ' ') + "'\n" +
                                "or a.consec_orig in (select c.consec_orig from tc_mov_inv_folio_consec_ref c (nolock) where c.consec_orig = '" + strConsecOrig.PadLeft(8, ' ') + "' or c.consec_dest = '" + strConsecOrig.PadLeft(8, ' ') + "')\n" +
                                "or a.consec_orig in (select d.consec_dest from tc_mov_inv_folio_consec_ref d(nolock) where d.consec_orig = '" + strConsecOrig.PadLeft(8, ' ') + "' or d.consec_dest = '" + strConsecOrig.PadLeft(8, ' ') + "'))\n";
                }
                else
                {
                    strQuery += "and a.consec_orig = '" + strConsecOrig.PadLeft(8, ' ') + "'";
                }

                strQuery += "order by a.f_alt, a.h_alt, a.consec_orig\n";
                
                dsDatosBusqueda = getData.Reporte_mov_inv_excel_filtros(strQuery);
            }
            else if (chk_Busqueda_Filtros.Checked)
            {
                strFecIni = obtenFecha(dtp_Busqueda_Filtros_Fechas_FecIni);
                strFecFin = obtenFecha(dtp_Busqueda_Filtros_Fechas_FecFin);

                if (cbo_Busqueda_Filtros_TpoTra.SelectedIndex > 0)
                    strTpoTra = cbo_Busqueda_Filtros_TpoTra.SelectedValue.ToString();

                strQuery += "select\n" +
                            "c.cia [CIA], a.alm [ALM], a.salm [SAML], a.consec_orig [CONSEC ORIG], a.tpo_tra [TPO TRA], a.referencia [REFERENCIA], a.consec_dest [CONSEC DEST], c.nombre_lar [USUARIO ALTA], a.f_alt [FECHA ALTA], b.cve_art [CLAVE], b.des_art [ARTÍCULO],\n" +
                            "(case when b.ent_sal = '0' then 'ENTRADA' ELSE 'SALIDA' END )AS [ENT/SAL], B.UNID [UNID], b.costo [COSTO], b.importe [IMPORTE], imp_nor [IMP NOR], imp_esp [IMP ESP], b.cod_ajus [COD AJUS], d.des [DES], b.emp_ori [EMP ORI], b.saldo [SALDO]\n" +
                            ", a.h_alt [HORA ALTA]\n" +
                            "from invmhd a(nolock)\n" +
                            "inner join invmdt b(nolock)\n" +
                            "on a.consec_orig = b.consec_orig\n" +
                            "inner join tcausr c on a.usr_alt = c.nom_cto\n" +
                            "inner join invcve d on d.codigo = b.cod_ajus\n" +
                            "where a.cia = 'GZA'\n" +
                            "and a.f_alt between '" + strFecIni + "' and '" + strFecFin + "'\n";

                if (strTpoTra.Trim() != "")
                    strQuery += "and a.tpo_tra = '" + strTpoTra + "'\n";

                strQuery += "order by a.f_alt, a.h_alt, a.consec_orig\n";

                dsDatosBusqueda = getData.Reporte_mov_inv_excel_filtros(strQuery);
            }

            if (dsDatosBusqueda != null)
            {
                if (dsDatosBusqueda.Tables.Count > 0)
                {
                    if (dsDatosBusqueda.Tables[0].Rows.Count > 0)
                    {
                        btnExportar.Visible = true;
                        lbl_num_registros_busqueda.Text = "Número de registros encontrados: " + dsDatosBusqueda.Tables[0].Rows.Count;
                    }
                    else
                    {
                        MessageBox.Show("No se han encontrado resultados.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("No se han encontrado resultados.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                MessageBox.Show("No se han encontrado resultados.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

        }

        private void exportar()
        {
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

                if (dsDatosBusqueda.Tables.Count > 0)
                {
                    var sheet = workbook.CreateSheet(strNombreHoja);
                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);

                    row = sheet.CreateRow(rowIndex);
                    foreach (DataColumn columna in dsDatosBusqueda.Tables[0].Columns)
                    {
                        row.CreateCell(intColumna).SetCellValue(columna.ColumnName.ToString().ToUpper().Trim());
                        intColumna++;
                    }
                    rowIndex++;

                    for (int i = 0; i < intColumna; i++)
                    {
                        row.Cells[i].CellStyle = estiloEncabezado;
                    }

                    foreach (DataRow DR in dsDatosBusqueda.Tables[0].Rows)
                    {
                        row = sheet.CreateRow(rowIndex);

                        for (int i = 0; i < intColumna; i++)
                        {
                            if (i == 12 || i == 20)
                            {
                                row.CreateCell(i).SetCellValue(double.Parse(DR[i].ToString().Trim()));
                                row.Cells[i].CellStyle = estiloContenidoGrid_numero;
                            }
                            else if (i == 13 || i == 14 || i == 15 || i == 16)
                            {
                                row.CreateCell(i).SetCellValue(double.Parse(DR[i].ToString().Trim()));
                                row.Cells[i].CellStyle = estiloContenidoGrid_pesos;
                            }
                            else
                            {
                                row.CreateCell(i).SetCellValue(DR[i].ToString().Trim());
                                if (i == 7 || i == 10 || i == 18)
                                    row.Cells[i].CellStyle = estiloContenidoGrid_izq;
                                else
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

            }
            catch (Exception er) { MessageBox.Show(er.Message.ToString()); }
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

        private string obtenFecha(DateTimePicker objeto)
        {
            string strRespuesta = "";

            strRespuesta = objeto.Value.ToString("yyyyMMdd");

            return strRespuesta;
        }

        private void salirEvento()
        {
            btnExportar.Visible = false;
            lbl_num_registros_busqueda.Text = "";
            revisionEvento = 0;
            inicio();
            if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnESCTerminar_Click(object sender, EventArgs e)
        {
            salirEvento();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            buscar();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            exportar();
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

    }
}
