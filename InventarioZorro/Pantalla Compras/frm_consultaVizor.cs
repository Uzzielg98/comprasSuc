using ComprasPlaza.App_Code;
using ComprasPlaza.App_Data;
using ComprasPlaza.Enums;
using ComprasPlaza.Modals;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.Util;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComprasPlaza.Pantalla_Compras
{
    public partial class frm_consultaVizor : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        List<VW_CompraHdr> _list_hdr;
        List<VW_CompraDetVizor> _list_det;

        private int SegundosEspera = 3000;


        Form FrmCorreo = new Form();
        public frm_consultaVizor()
        {
            InitializeComponent();
        }

        private void frm_consultaCompras_Load(object sender, EventArgs e)
        {

            _list_hdr = new List<VW_CompraHdr>();
            var bindHdr = new SortableBindingList<VW_CompraHdr>(_list_hdr);
            dgv_header.DataSource = bindHdr;

            _list_det = new List<VW_CompraDetVizor>();
            var bindDet = new SortableBindingList<VW_CompraDetVizor>(_list_det);
            dgv_detalle.DataSource = bindDet;


            redondearBordes();
            aparienciaTablas();

            getSucursales();
            getProveedores();
            getTipoComprobante();

            cb_proveedor.SelectedIndex = 0;
            cb_tipo.SelectedIndex = 0;

            this.KeyPreview = true;


            List<VW_ClaveValor> comprobantes = new List<VW_ClaveValor>();

            comprobantes.Add(new VW_ClaveValor("T", "Ticket"));
            comprobantes.Add(new VW_ClaveValor("F", "Factura"));
            comprobantes.Add(new VW_ClaveValor("R", "Remisión"));


        }

        private void aparienciaTablas()
        {
            //Diseño de headers
            if (dgv_header.Columns.Contains("ID")) { dgv_header.Columns["ID"].Width = 60; }
            if (dgv_header.Columns.Contains("Sucursal")) { dgv_header.Columns["Sucursal"].Width = 60; }
            if (dgv_header.Columns.Contains("Fecha")) { dgv_header.Columns["Fecha"].Width = 90; }

            dgv_header.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgv_header.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_header.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.0F, FontStyle.Bold);
            dgv_header.EnableHeadersVisualStyles = false;

            //Diseño de headers
            dgv_detalle.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgv_detalle.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_detalle.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.0F, FontStyle.Bold);
            dgv_detalle.EnableHeadersVisualStyles = false;


            //Nombres titulos
            dgv_header.Columns["Proveedor_cve"].HeaderText = "Clave proveedor";
            dgv_header.Columns["Proveedor_des"].HeaderText = "Proveedor";
            dgv_header.Columns["Suc_competencia"].HeaderText = "Suc. Competencia";
            dgv_header.Columns["Forma_pago"].HeaderText = "Forma Pago";
            dgv_header.Columns["NombreArchivo"].Visible = false;
            dgv_header.Columns["Suc_competencia"].Visible = false;
            //dgv_header.Columns["Estatus"].HeaderText = "Estatus";
            dgv_header.Columns["Orden"].HeaderText = "O.C.";
            dgv_header.Columns["consec_orig"].HeaderText = "Fol. Inventario";
            dgv_header.Columns["Total_Compra"].HeaderText = "Importe Total";
            dgv_header.Columns["Total_Compra"].DefaultCellStyle.Format = "N2";
            dgv_header.Columns["Total_Compra"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv_detalle.Columns["Art_cve"].HeaderText = "Artículo";
            dgv_detalle.Columns["Art_des"].HeaderText = "Descripción";
            dgv_detalle.Columns["TipoCompra"].HeaderText = "Tipo de Compra";
            dgv_detalle.Columns["PrecioUniSin"].HeaderText = "Pre. Unitario Sin Impuestos";
            dgv_detalle.Columns["PrecioUniCon"].HeaderText = "Pre. Unitario Con Impuestos";

            //Formato de numeros

            dgv_detalle.Columns["PrecioUniCon"].ValueType = typeof(decimal);

            dgv_detalle.Columns["PrecioUniCon"].DefaultCellStyle.Format = "N2";
            dgv_detalle.Columns["PrecioUniSin"].DefaultCellStyle.Format = "N2";
            dgv_detalle.Columns["Ieps"].DefaultCellStyle.Format = "N2";
            dgv_detalle.Columns["Iva"].DefaultCellStyle.Format = "N2";
            dgv_detalle.Columns["Total"].DefaultCellStyle.Format = "N2";

            dgv_detalle.Columns["PrecioUniCon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_detalle.Columns["PrecioUniSin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_detalle.Columns["Ieps"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_detalle.Columns["Iva"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_detalle.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv_detalle.Columns["Estatus"].Visible = false;

        }

        private void redondearBordes()
        {
            tableLayoutPanel2.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tableLayoutPanel2.Width, tableLayoutPanel2.Height, 15, 15));
            tableLayoutPanel3.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tableLayoutPanel3.Width, tableLayoutPanel3.Height, 15, 15));

            dgv_header.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, dgv_header.Width, dgv_header.Height, 15, 15));
            dgv_detalle.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, dgv_detalle.Width, dgv_detalle.Height, 15, 15));

            tlp_fechas.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_fechas.Width, tlp_fechas.Height, 15, 15));
        }

        private void getTipoComprobante()
        {
            List<VW_ClaveValor> comprobantes = new List<VW_ClaveValor>();

            comprobantes.Add(new VW_ClaveValor("", "Selecciona un tipo"));
            comprobantes.Add(new VW_ClaveValor("T", "Ticket"));
            comprobantes.Add(new VW_ClaveValor("F", "Factura"));
            comprobantes.Add(new VW_ClaveValor("R", "Remisión"));

            cb_tipo.DataSource = comprobantes;
            cb_tipo.ValueMember = "Clave";
            cb_tipo.DisplayMember = "Valor";
        }

        private void getSucursales()
        {
            /*
            cb_sucursal.Items.Add(ControlInterfaz.Almacen);

            cb_sucursal.Enabled = false;
            cb_sucursal.SelectedItem = 0;
            */
            Respuesta res = Repository.getSucursales();

            List<VW_ClaveValor> sucursales = new List<VW_ClaveValor>();

            if (res.estatus == Estatus.Correcto)
            {
                sucursales = JsonConvert.DeserializeObject<List<VW_ClaveValor>>(res.mensaje);

                VW_ClaveValor item = new VW_ClaveValor("", "Selecciona una sucursal");
                sucursales.Insert(0, item);

                cb_sucursal.DataSource = sucursales;
                cb_sucursal.ValueMember = "Clave";
                cb_sucursal.DisplayMember = "Valor";

                cb_sucursal.SelectedValue = ControlInterfaz.Almacen.Trim();
                cb_sucursal.Enabled = false;

            }

        }

        private void getProveedores()
        {
            Respuesta res = Repository.getProveedores();

            List<VW_ClaveValor> proveedores = new List<VW_ClaveValor>();

            if (res.estatus == Estatus.Correcto)
            {
                proveedores = JsonConvert.DeserializeObject<List<VW_ClaveValor>>(res.mensaje);

                VW_ClaveValor item = new VW_ClaveValor("", "Selecciona un proveedor");
                proveedores.Insert(0, item);

                cb_proveedor.DataSource = proveedores;
                cb_proveedor.ValueMember = "Clave";
                cb_proveedor.DisplayMember = "Valor";
            }
        }

        private void getComprasHdr()
        {
            string proveedor = "";
            if (cb_proveedor.SelectedIndex > -1)
                proveedor = cb_proveedor.SelectedValue.ToString();
            string fecha = dateTimePicker1.Value.ToString("yyyyMMdd");
            string fecha2 = dateTimePicker2.Value.ToString("yyyyMMdd");

            Respuesta res = Repository.getComprasHdrVizor(proveedor, fecha, fecha2);

            _list_hdr.Clear();

            var _bindHdr = new SortableBindingList<VW_CompraHdr>(_list_hdr);
            dgv_header.Columns.Clear();
            dgv_header.DataSource = _bindHdr;

            dgv_header.Columns["Proveedor_cve"].SortMode = DataGridViewColumnSortMode.Automatic;

            _list_det.Clear();
            var _bindDet = new SortableBindingList<VW_CompraDetVizor>(_list_det);

            dgv_detalle.Columns.Clear();
            dgv_detalle.DataSource = _bindDet;

            aparienciaTablas();

            if (res.estatus == Estatus.Correcto)
            {
                _list_hdr = JsonConvert.DeserializeObject<List<VW_CompraHdr>>(res.mensaje);

                var bindHdr = new SortableBindingList<VW_CompraHdr>(_list_hdr);

                dgv_header.DataSource = bindHdr;

            }

        }

        public string claveMostrada = "";

        private void dgv_header_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            int index = (int)e.RowIndex;
            DataGridViewRow selectedRow = dgv_header.Rows[index];
            string clave = selectedRow.Cells["ID"].Value.ToString();


            claveMostrada = clave;

            string suc = cb_sucursal.SelectedValue.ToString();

            Respuesta res = Repository.getComprasDetVizor(clave,suc);

            _list_det = new List<VW_CompraDetVizor>();

            if (res.estatus == Estatus.Correcto)
            {
                _list_det = JsonConvert.DeserializeObject<List<VW_CompraDetVizor>>(res.mensaje);
                var bindDet = new SortableBindingList<VW_CompraDetVizor>(_list_det);
                dgv_detalle.DataSource = bindDet;
            }

            aparienciaTablas();
            dgv_detalle.ClearSelection();


        }

        private void bt_buscar_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                getComprasHdr();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim());
            }
            finally
            {
                Cursor = Cursors.Default;
            }


        }

        static bool ValidarFecha(string fecha)
        {
            // Intentar convertir la cadena a un objeto DateTime

            if (fecha == "" || fecha.Length == 0)
            {
                return true;
            }
            else
            if (DateTime.TryParseExact(fecha, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out _))
            {
                return true; // La cadena es una fecha válida con el formato especificado
            }
            else
            {
                return false; // La cadena no es una fecha válida o no tiene el formato correcto
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_list_hdr.Count > 0)
            {
                try
                {
                    int currentRow = dgv_header.CurrentCell.RowIndex;
                    string id = dgv_header.Rows[currentRow].Cells["ID"].Value.ToString();

                    exportar(id);
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Ocurrio un error al intentar exportar: " + exc.Message);
                }

            }
            else
                MessageBox.Show("No hay información para exportar");
        }

        private void exportar(string id)
        {
            try
            {
                string folder = ConfigurationManager.AppSettings["RUTA_REPORTES_CP"].ToString();
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string rutaFinal = folder + "\\" + "Reporte_compras_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                if (_list_hdr.Count > 0)
                {
                    if (File.Exists(rutaFinal))
                        File.Delete(rutaFinal);

                    var excel = new XSSFWorkbook();

                    ICellStyle estilo = excel.CreateCellStyle();
                    estilo.FillForegroundColor = IndexedColors.PaleBlue.Index;
                    estilo.FillPattern = FillPattern.SolidForeground;


                    //CREAR HOJA DE REPORTE1
                    var sheet = excel.CreateSheet("ComprasPlaza");

                    //ENCABEZADO
                    string[] header = new[] { "ID", "Sucursal", "Clave proveedor", "Proveedor", "Suc. Competencia", "Forma Pago", "Fecha", "Usuario", "Comprobante", "Estatus", "O.C.", "Folio Inventario", "Importe Total" };
                    var headerRow = sheet.CreateRow(0);
                    for (int i = 0; i < header.Length; i++)
                    {
                        var cell = headerRow.CreateCell(i);
                        cell.SetCellValue(header[i]);
                        cell.CellStyle = estilo;
                    }


                    //LLENAR TABLA
                    for (int j = 0; j < _list_hdr.Count; j++)
                    {

                        if (id == "")
                        {
                            var row = sheet.CreateRow(j + 1);

                            row.CreateCell(0).SetCellValue(_list_hdr[j].ID);
                            row.CreateCell(1).SetCellValue(_list_hdr[j].Sucursal);
                            row.CreateCell(2).SetCellValue(_list_hdr[j].Proveedor_cve);
                            row.CreateCell(3).SetCellValue(_list_hdr[j].Proveedor_des);
                            row.CreateCell(4).SetCellValue(_list_hdr[j].Suc_competencia);
                            row.CreateCell(5).SetCellValue(_list_hdr[j].Forma_pago);
                            row.CreateCell(6).SetCellValue(_list_hdr[j].Fecha);
                            row.CreateCell(7).SetCellValue(_list_hdr[j].Usuario);
                            row.CreateCell(8).SetCellValue(_list_hdr[j].NoComprobante);
                            row.CreateCell(9).SetCellValue(_list_hdr[j].Estatus);
                            row.CreateCell(10).SetCellValue(_list_hdr[j].Orden);
                            row.CreateCell(11).SetCellValue(_list_hdr[j].Consec_orig);
                            row.CreateCell(12).SetCellValue(_list_hdr[j].Total_Compra.ToString());
                        }
                        else
                        {
                            if (_list_hdr[j].ID.Trim() == id)
                            {
                                int fila = 1;

                                var row = sheet.CreateRow(fila);

                                row.CreateCell(0).SetCellValue(_list_hdr[j].ID);
                                row.CreateCell(1).SetCellValue(_list_hdr[j].Sucursal);
                                row.CreateCell(2).SetCellValue(_list_hdr[j].Proveedor_cve);
                                row.CreateCell(3).SetCellValue(_list_hdr[j].Proveedor_des);
                                row.CreateCell(4).SetCellValue(_list_hdr[j].Suc_competencia);
                                row.CreateCell(5).SetCellValue(_list_hdr[j].Forma_pago);
                                row.CreateCell(6).SetCellValue(_list_hdr[j].Fecha);
                                row.CreateCell(7).SetCellValue(_list_hdr[j].Usuario);
                                row.CreateCell(8).SetCellValue(_list_hdr[j].NoComprobante);
                                row.CreateCell(9).SetCellValue(_list_hdr[j].Estatus);
                                row.CreateCell(10).SetCellValue(_list_hdr[j].Orden);
                                row.CreateCell(11).SetCellValue(_list_hdr[j].Consec_orig);
                                row.CreateCell(12).SetCellValue(_list_hdr[j].Total_Compra.ToString());

                                fila++;

                                //ENCABEZADO
                                string[] headerDet = new[] { "Código", "Artículo", "Descripción", "Empaque", "Tipo Compra", "Comprado", "Precio Uni S/I", "IEPS", "IVA", "Precio Uni C/I", "Total" };
                                var headerRowDet = sheet.CreateRow(fila);
                                for (int i = 0; i < headerDet.Length; i++)
                                {
                                    var cell = headerRowDet.CreateCell(i);
                                    cell.SetCellValue(headerDet[i]);
                                    cell.CellStyle = estilo;
                                }

                                fila++;


                                for (int i = 0; i < _list_det.Count; i++)
                                {
                                    var rowDet = sheet.CreateRow(fila);

                                    rowDet.CreateCell(0).SetCellValue(_list_det[i].Codigo);
                                    rowDet.CreateCell(1).SetCellValue(_list_det[i].Art_cve);
                                    rowDet.CreateCell(2).SetCellValue(_list_det[i].Art_des);
                                    rowDet.CreateCell(3).SetCellValue(_list_det[i].Empaque);
                                    rowDet.CreateCell(4).SetCellValue(_list_det[i].TipoCompra);
                                    rowDet.CreateCell(5).SetCellValue(_list_det[i].Comprado);
                                    rowDet.CreateCell(6).SetCellValue(_list_det[i].PrecioUniSin.ToString());
                                    rowDet.CreateCell(7).SetCellValue(_list_det[i].Ieps.ToString());
                                    rowDet.CreateCell(8).SetCellValue(_list_det[i].Iva.ToString());
                                    rowDet.CreateCell(9).SetCellValue(_list_det[i].PrecioUniCon.ToString());
                                    rowDet.CreateCell(10).SetCellValue(_list_det[i].Total.ToString());

                                    fila++;

                                }

                                break;
                            }
                        }


                    }

                    sheet.AutoSizeColumn(0);
                    sheet.AutoSizeColumn(1);
                    sheet.AutoSizeColumn(2);
                    sheet.AutoSizeColumn(3);
                    sheet.AutoSizeColumn(4);
                    sheet.AutoSizeColumn(5);
                    sheet.AutoSizeColumn(6);
                    sheet.AutoSizeColumn(7);
                    sheet.AutoSizeColumn(8);
                    sheet.AutoSizeColumn(9);


                    //ESCRIBIR ARCHIVO
                    using (var outputStream = new FileStream(rutaFinal, FileMode.Create, FileAccess.Write))
                    {
                        excel.Write(outputStream);
                    }


                    try
                    {
                        ProcessStartInfo startInfo = new ProcessStartInfo();
                        startInfo.FileName = "EXCEL.EXE";
                        startInfo.Arguments = rutaFinal;
                        Process.Start(startInfo);
                    }
                    catch (Exception er)
                    {
                        MessageBox.Show("Validar que el archivo exista o verificar con el área de Sistemas que este equipo cuenta con paquetería de Office instalada.", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }


                }

            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
            }
        }

        private void frm_consultaCompras_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_consultaCompras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void bt_limpiar_Click(object sender, EventArgs e)
        {
            cb_proveedor.SelectedIndex = 0;
            cb_tipo.SelectedIndex = 0;
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;

            getComprasHdr();
        }

        private void dateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            //tb_fecha.Text = dateTimePicker1.Value.ToString("dd/MM/yyyy");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_list_hdr.Count > 0)
            {
                try
                {
                    exportar("");
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Ocurrio un error al intentar exportar: " + exc.Message);
                }

            }
            else
            {
                MessageBox.Show("No hay información para exportar");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_list_hdr.Count > 0)
            {
                try
                {
                    int currentRow = dgv_header.CurrentCell.RowIndex;
                    string id_hdr = dgv_header.Rows[currentRow].Cells["ID"].Value.ToString();
                    string strEstatus = dgv_header.Rows[currentRow].Cells["Estatus"].Value.ToString();
                    string alm = dgv_header.Rows[currentRow].Cells["Sucursal"].Value.ToString();

                    VW_CompraHdr hdr = null;

                    for (int j = 0; j < _list_hdr.Count; j++)
                    {
                        if (id_hdr == _list_hdr[j].ID)
                            hdr = _list_hdr[j];
                    }

                    if (hdr != null)
                    {
                        List<VW_Tabla> list_cajas = new List<VW_Tabla>();
                        List<VW_Tabla> list_piezas = new List<VW_Tabla>();

                        foreach (VW_CompraDetVizor d in _list_det)
                        {
                            VW_Tabla temp = new VW_Tabla()
                            {
                                Codigo = d.Codigo,
                                Clave = d.Art_cve,
                                Descripcion = d.Art_des,
                                Empaque = d.Empaque,
                                TipoCompra = d.TipoCompra,
                                Comprado = decimal.Parse(d.Comprado),
                                PrecioUniSin = d.PrecioUniSin,
                                Ieps = d.Ieps,
                                Iva = d.Iva,
                                PrecioUniCon = d.PrecioUniCon,
                                Total = d.Total,
                            };

                            if (temp.Empaque == "Caja")
                                list_cajas.Add(temp);
                            else
                                list_piezas.Add(temp);
                        }

                        if (list_piezas.Count > 0)
                        {
                            Thread.Sleep(SegundosEspera);
                            PDF_ComprasPlaza PDFexp = new PDF_ComprasPlaza();
                            PDFexp.ExportarPDF(hdr.ID, "1", hdr.Fecha, list_piezas, hdr.Orden, hdr.Forma_pago, hdr.Proveedor_cve + "-" + hdr.Proveedor_des);
                        }

                        if (list_cajas.Count > 0)
                        {
                            Thread.Sleep(SegundosEspera);
                            PDF_ComprasPlazaCaja PDFcaja = new PDF_ComprasPlazaCaja();
                            PDFcaja.ExportarPDF(hdr.ID, hdr.Proveedor_cve, hdr.Proveedor_des, hdr.NoComprobante, "1", hdr.Fecha, list_cajas, hdr.Orden);
                        }

                        string strConsecutivoRef = "", strConsecutivoEpromo = "";

                        if (hdr.Consec_orig.Trim().Length > 8)
                        {
                            strConsecutivoRef = hdr.Consec_orig.Substring(hdr.Consec_orig.Trim().Length - 8, 8);
                            strConsecutivoEpromo = getData.Recupera_Consecutivo_EPROMO(strConsecutivoRef, hdr.Sucursal.Trim());
                            //Mandamos impresiones de EPROMO
                            if (strConsecutivoEpromo.Trim() != "")
                            {
                                Thread.Sleep(SegundosEspera);
                                PDF_Mov_Inv pDF_Mov_Inv = new PDF_Mov_Inv();
                                pDF_Mov_Inv.ExportarPDF(strConsecutivoEpromo.Trim(), "GZA", hdr.Sucursal.Trim(), hdr.Sucursal.Trim() + "V", hdr.Proveedor_des, "1");
                            }

                        }

                        if (strEstatus.Trim().ToUpper() == "DEVUELTA")
                        {
                            impresionPDF_Devolucion("1");
                        }
                    }
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Ocurrio un error al intentar exportar: " + exc.Message);
                }

            }
            else
                MessageBox.Show("No hay información para exportar");

        }

        private void impresionPDF_Devolucion(string strReimpresion = "")
        {
            if (_list_hdr.Count > 0)
            {
                try
                {
                    int currentRow = dgv_header.CurrentCell.RowIndex;
                    string id_hdr = dgv_header.Rows[currentRow].Cells["ID"].Value.ToString();

                    VW_CompraHdr hdr = null;

                    for (int j = 0; j < _list_hdr.Count; j++)
                    {
                        if (id_hdr == _list_hdr[j].ID)
                            hdr = _list_hdr[j];
                    }

                    if (hdr != null)
                    {
                        List<VW_Tabla> list_cajas = new List<VW_Tabla>();
                        List<VW_Tabla> list_piezas = new List<VW_Tabla>();

                        foreach (VW_CompraDetVizor d in _list_det)
                        {
                            VW_Tabla temp = new VW_Tabla()
                            {
                                Codigo = d.Codigo,
                                Clave = d.Art_cve,
                                Descripcion = d.Art_des,
                                Empaque = d.Empaque,
                                TipoCompra = d.TipoCompra,
                                Comprado = (decimal.Parse(d.Comprado) * (-1)),
                                PrecioUniSin = (d.PrecioUniSin * (-1)),
                                Ieps = (d.Ieps * (-1)),
                                Iva = (d.Iva * (-1)),
                                PrecioUniCon = (d.PrecioUniCon * (-1)),
                                Total = (d.Total * (-1)),
                            };

                            if (temp.Empaque == "Caja")
                                list_cajas.Add(temp);
                            else
                                list_piezas.Add(temp);
                        }

                        if (list_piezas.Count > 0)
                        {
                            Thread.Sleep(SegundosEspera);
                            string strConsecutivo = "";

                            DataTable dtDevolucionDatos = getData.Recupera_Devolucion_CompraPlaza(hdr.ID);
                            if (getData.validarDataTable(dtDevolucionDatos))
                                strConsecutivo = dtDevolucionDatos.Rows[0]["consec_devolucion"].ToString().Trim();
                            PDF_ComprasPlazaPza PDFexp = new PDF_ComprasPlazaPza();
                            PDFexp.ExportarPDF(strConsecutivo, strReimpresion, hdr.Fecha, list_piezas, hdr.Orden, hdr.Forma_pago, hdr.Proveedor_des, hdr.ID);
                        }

                        if (list_cajas.Count > 0)
                        {
                            DataTable dt_Devolu = getData.Recupera_RecepcionDevol(hdr.ID);

                            string strRecepcion = "";

                            if (getData.validarDataTable(dt_Devolu))
                                strRecepcion = dt_Devolu.Rows[0]["Recepcion_Devolucion"].ToString();

                            Thread.Sleep(SegundosEspera);
                            PDF_ComprasPlazaCaja PDFcaja = new PDF_ComprasPlazaCaja();
                            PDFcaja.ExportarPDF(hdr.ID, hdr.Proveedor_cve, hdr.Proveedor_des, "", strReimpresion, hdr.Fecha, list_cajas, strRecepcion);
                        }

                    }
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Ocurrio un error al intentar exportar: " + exc.Message);
                }

            }
            else
                MessageBox.Show("No hay información para exportar");

        }

        private void dgv_detalle_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Ejecuta esto solo una vez por fila (por ejemplo en la primera columna visible)
            if (e.ColumnIndex == 0)
            {
                var row = dgv_detalle.Rows[e.RowIndex];

                if (row.Cells["Estatus"].Value != null)
                {
                    if (int.TryParse(row.Cells["Estatus"].Value.ToString(), out int estatus))
                    {
                        Color color = dgv_detalle.DefaultCellStyle.BackColor; // color original por defecto

                        switch (estatus)
                        {
                            /*case 2:
                                color = Color.LightYellow;
                                break;
                            case 3:
                                color = Color.LightSalmon;
                                break;*/
                            case 4:
                                color = Color.FromArgb(255, 105, 97);
                                break;
                                // case 1: no cambia, se queda con el color por defecto
                        }

                        row.DefaultCellStyle.BackColor = color;
                    }
                }
            }
        }

    }
}