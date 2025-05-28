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
    public partial class frm_consultaCompras : Form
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
        List<VW_CompraDet> _list_det;
        string _SCveProSel = "";
        string _SDesProSel = "";
        string _SId = "";
        string _SNoComprobante = "";
        string _file64 = "";
        string _fileName = "";
        string _fileExtension = "";
        bool _validaEvidencia = false;
        string _SAlm = "";
        int _IdCom = 0;
        string _SFecCom = "";
        string _SUsuReg = "";
        private int SegundosEspera = 3000;

        String Gid = "";
        String Galm = "";
        String Gprov = "";
        String Grecepcion = "";
        String Gusr = "";
        String Gfecha = "";
        String Gestatus = "";
        Boolean bDevolRegistraMersyst = false;
        Form FrmCorreo = new Form();
        public frm_consultaCompras()
        {
            InitializeComponent();
        }

        private void frm_consultaCompras_Load(object sender, EventArgs e)
        {

            _list_hdr = new List<VW_CompraHdr>();
            var bindHdr = new SortableBindingList<VW_CompraHdr>(_list_hdr);
            dgv_header.DataSource = bindHdr;

            _list_det = new List<VW_CompraDet>();
            var bindDet = new SortableBindingList<VW_CompraDet>(_list_det);
            dgv_detalle.DataSource = bindDet;


            redondearBordes();
            aparienciaTablas();
            ComboTipoGasto();

            getSucursales();
            getProveedores();
            getTipoComprobante();

            cb_proveedor.SelectedIndex = 0;
            cb_tipo.SelectedIndex = 0;

            this.KeyPreview = true;

            Controls.Add(PnlEvidencia);
            PnlEvidencia.BringToFront();
            PnlEvidencia.Visible = false;

            Controls.Add(PnlRegistro);
            PnlRegistro.BringToFront();
            PnlRegistro.Visible = false;

            Controls.Add(PnlCorreo);
            PnlCorreo.BringToFront();
            PnlCorreo.Visible = false;

            List<VW_ClaveValor> comprobantes = new List<VW_ClaveValor>();

            comprobantes.Add(new VW_ClaveValor("T", "Ticket"));
            comprobantes.Add(new VW_ClaveValor("F", "Factura"));
            comprobantes.Add(new VW_ClaveValor("R", "Remisión"));

            cb_comprobante.DataSource = comprobantes;
            cb_comprobante.ValueMember = "Clave";
            cb_comprobante.DisplayMember = "Valor";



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

            Respuesta res = Repository.getComprasHdr(proveedor, fecha, fecha2);

            _list_hdr.Clear();

            var _bindHdr = new SortableBindingList<VW_CompraHdr>(_list_hdr);
            dgv_header.Columns.Clear();
            dgv_header.DataSource = _bindHdr;

            dgv_header.Columns["Proveedor_cve"].SortMode = DataGridViewColumnSortMode.Automatic;

            _list_det.Clear();
            var _bindDet = new SortableBindingList<VW_CompraDet>(_list_det);

            dgv_detalle.Columns.Clear();
            dgv_detalle.DataSource = _bindDet;

            aparienciaTablas();

            if (res.estatus == Estatus.Correcto)
            {
                _list_hdr = JsonConvert.DeserializeObject<List<VW_CompraHdr>>(res.mensaje);

                var bindHdr = new SortableBindingList<VW_CompraHdr>(_list_hdr);

                dgv_header.DataSource = bindHdr;

                DataGridViewImageColumn columnaEditar = new DataGridViewImageColumn();
                columnaEditar.Image = Properties.Resources.imprimir;
                columnaEditar.HeaderText = "Ver evidencia";
                columnaEditar.Name = "Evidencia";
                columnaEditar.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgv_header.Columns.Add(columnaEditar);


                DataGridViewImageColumn columnaDevoluciones = new DataGridViewImageColumn();
                columnaDevoluciones.Image = Properties.Resources.Terminar;
                columnaDevoluciones.HeaderText = "Devoluciones";
                columnaDevoluciones.Name = "Devoluciones";
                columnaDevoluciones.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgv_header.Columns.Add(columnaDevoluciones);

                DataGridViewButtonColumn buttonColumn = new DataGridViewButtonColumn();
                buttonColumn.HeaderText = "Agrega evidencia";
                buttonColumn.Name = "AgregaEvidencia";
                buttonColumn.Text = "Agrega evidencia";
                buttonColumn.UseColumnTextForButtonValue = true;
                dgv_header.Columns.Add(buttonColumn);
                dgv_header.Columns["AgregaEvidencia"].Width = 110;

                DataGridViewButtonColumn btnRegGasto = new DataGridViewButtonColumn();
                btnRegGasto.HeaderText = "Gastos Generados";
                btnRegGasto.Name = "RegGastos";
                btnRegGasto.Text = "Gastos Generados";
                btnRegGasto.UseColumnTextForButtonValue = true;
                dgv_header.Columns.Add(btnRegGasto);
                dgv_header.Columns["RegGastos"].Width = 90;

            }

        }

        public string claveMostrada = "";

        private void dgv_header_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            int index = (int)e.RowIndex;
            DataGridViewRow selectedRow = dgv_header.Rows[index];
            string clave = selectedRow.Cells["ID"].Value.ToString();


            claveMostrada = clave;

            Respuesta res = Repository.getComprasDet(clave);

            _list_det = new List<VW_CompraDet>();

            if (res.estatus == Estatus.Correcto)
            {
                _list_det = JsonConvert.DeserializeObject<List<VW_CompraDet>>(res.mensaje);
                var bindDet = new SortableBindingList<VW_CompraDet>(_list_det);
                dgv_detalle.DataSource = bindDet;
            }

            aparienciaTablas();
            dgv_detalle.ClearSelection();


        }

        private void dgv_header_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _SAlm = "";
            _IdCom = 0;
            _SFecCom = "";
            _SUsuReg = "";
            if (e.RowIndex <= -1 | e.ColumnIndex <= -1) { return; }

            if (dgv_header.Columns[e.ColumnIndex].Name == "Evidencia")
            {
                try
                {
                    string id = dgv_header.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                    string alm = dgv_header.Rows[e.RowIndex].Cells["Sucursal"].Value.ToString();
                    string prov = dgv_header.Rows[e.RowIndex].Cells["Proveedor_cve"].Value.ToString();
                    string usr = Datos_Usuario_Login.NomUsuario;

                    string folder = Application.StartupPath + "\\Evidencias\\";
                    string nombre = dgv_header.Rows[e.RowIndex].Cells["NombreArchivo"].Value.ToString();
                    string rutaArchivo = folder + "\\" + nombre;
                    int contadorArchivos = 0;
                    int existenArchivos = 0;
                    if (Directory.Exists(folder))
                    {
                        DirectoryInfo di = new DirectoryInfo(folder);

                        foreach (FileInfo fi in di.GetFiles())
                        {
                            string Archivo = fi.Name;
                            string strNameSuc = (alm.Trim() + "_" + id).Trim().ToUpper();
                            string subArchivo = "";
                            try { subArchivo = Archivo.Substring(0, strNameSuc.Length).ToUpper(); } catch { }
                            if (subArchivo == strNameSuc)
                            {
                                rutaArchivo = folder + "\\" + Archivo;
                                existenArchivos = 1;
                                if (File.Exists(rutaArchivo))
                                {
                                    Thread.Sleep(1000);
                                    Process.Start(rutaArchivo);
                                }
                                contadorArchivos++;
                            }
                        }
                    }

                    if (existenArchivos == 1 && contadorArchivos == 0)
                    {
                        MessageBox.Show("El archivo no existe en la ruta especificada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (existenArchivos == 0)
                    {
                        MessageBox.Show("No se encontraron archivos relacionados a la ID " + id, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception exp)
                {
                    MessageBox.Show("Ocurrio un error al cargar la evidencia localmente: " + exp.Message);
                }
            }
            else if (dgv_header.Columns[e.ColumnIndex].Name == "AgregaEvidencia")
            {
                _SCveProSel = dgv_header.Rows[e.RowIndex].Cells["Proveedor_cve"].Value.ToString();
                _SDesProSel = dgv_header.Rows[e.RowIndex].Cells["Proveedor_des"].Value.ToString();
                _SId = dgv_header.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                _SNoComprobante = dgv_header.Rows[e.RowIndex].Cells["NoComprobante"].Value.ToString();

                dgv_header.Enabled = false;

                PnlEvidencia.BringToFront();
                PnlEvidencia.Visible = true;
            }
            else if (dgv_header.Columns[e.ColumnIndex].Name == "Devoluciones")
            {
                //***IMPORTANTE JC 170724
                //MessageBox.Show("Modulo devoluciones pendientes de liberar", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //return;
                try
                {
                    string id = dgv_header.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                    string alm = dgv_header.Rows[e.RowIndex].Cells["Sucursal"].Value.ToString();
                    string prov = dgv_header.Rows[e.RowIndex].Cells["Proveedor_cve"].Value.ToString();
                    string usr = Datos_Usuario_Login.NomUsuario;

                    DataTable dtDatosCompra = getData.Recupera_CompraPlaza(id);

                    string recepcion = "";

                    try { recepcion = dtDatosCompra.Rows[0]["c_recep"].ToString().ToUpper().Trim(); } catch { }

                    Grecepcion = "";
                    Gfecha = "";

                    string fechaString = dgv_header.Rows[e.RowIndex].Cells["Fecha"].Value.ToString();
                    string estatusUno = dgv_header.Rows[e.RowIndex].Cells["Estatus"].Value.ToString();

                    Gfecha = fechaString;

                    if (estatusUno == "Alta" || estatusUno == "Devolución Autorizada")
                    {
                        if (DateTime.TryParseExact(fechaString, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime fecha))
                        {
                            // Comparar la fecha con la fecha actual
                            DateTime fechaActual = DateTime.Now;

                            if (fecha.Date < fechaActual.Date && estatusUno == "Alta")
                            {
                                if (MessageBox.Show("Se requiere autorización para realizar la devolución de la compra: " + id + "¿Desea solicitarla?", "Tesorería.", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    Gid = id;
                                    Galm = alm;
                                    Gprov = prov;
                                    Gusr = usr;
                                    Gestatus = "SA";
                                    Gfecha = fechaString;
                                    Grecepcion = recepcion;
                                    bDevolRegistraMersyst = false;
                                    dgv_header.Enabled = false;
                                    panelMotivo.BringToFront();
                                    panelMotivo.Visible = true;
                                }
                            }
                            else if (fecha.Date < fechaActual.Date && estatusUno == "Devolución Autorizada")
                            {
                                //****SE LE AUTORIZO LA DEVOLUCION VALIDAR LA FECHA
                                //****APLICAR LA DEVOLUCION MERSYST
                                string estatus = "DE";

                                DataTable dtNegativos = getData.dt_DatosComprasPlaza_DevolucionNegaticos(id);

                                if (getData.validarDataTable(dtNegativos))
                                {
                                    string strArticulosNegativos = "";

                                    foreach (DataRow DR in dtNegativos.Rows)
                                    {
                                        strArticulosNegativos += DR["art"].ToString().Trim() + " - " + DR["des1"].ToString().ToUpper().Trim() + "\n";
                                    }

                                    MessageBox.Show("No se puede dejar el inventario en negativo, por lo cual no se puede realizar la devolución.\n" + strArticulosNegativos, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                if (MessageBox.Show("¿Desea realizar la devolución de la compra: " + id + "?", "Consulta Compras", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    string strMensaje_MB_Ok = "";
                                    string strMensaje_MB_Er = "";

                                    //Registramos la devolucion en Mersyst de Piezas
                                    //if (getData.ExisteUnidadesCompra_Plza(id, "PZA"))
                                    //{
                                    //    Respuesta resMersysPza = Repository.addMerksysDevolucionPza(id, alm.Trim(), ControlInterfaz.UsuarioNomCto.Trim());
                                    //    string[] ingresado = resMersysPza.mensaje.Split('|');
                                    //    if (ingresado[0] == "1")
                                    //        strMensaje_MB_Ok += "Se genero el folio de la devolución por piezas: " + ingresado[1].Trim() + ". ";
                                    //    else
                                    //        strMensaje_MB_Er += "Ocurrio un error al guardar en Mersyst la devolución de las piezas: " + resMersysPza.mensaje + ". ";
                                    //}

                                    //Registramos la devolucion en Mersyst de Cajas
                                    Respuesta resMersystCaja = Repository.addMerksysDevolucionCja(id, alm.Trim(), prov, ControlInterfaz.UsuarioNomCto.Trim(), estatus, "");
                                    string[] ingresado = resMersystCaja.mensaje.Split('|');
                                    if (ingresado[0] == "1")
                                    {
                                        if (ingresado[1].Trim() != "")
                                            strMensaje_MB_Ok += "Se genero el folio de la devolución por caja: " + ingresado[1].Trim() + ". ";
                                        if (ingresado[2].Trim() != "")
                                            strMensaje_MB_Ok += "Se genero el folio de la devolución por piezas: " + ingresado[2].Trim() + ". ";
                                    }
                                    else
                                    {
                                        strMensaje_MB_Er += "Ocurrio un error al guardar en Mersyst la devolución: " + resMersystCaja.mensaje + ". ";
                                    }

                                    if (strMensaje_MB_Er.Trim() != "")
                                        MessageBox.Show(strMensaje_MB_Er, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    if (strMensaje_MB_Ok.Trim() != "")
                                    {
                                        MessageBox.Show(strMensaje_MB_Ok, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        impresionPDF_Devolucion();

                                        //Actualizamos el registro de la devolucion en Tienda y en Interlomas
                                        Respuesta res = Repository.updateDevolucion(id, alm, estatus);
                                        if (res.mensaje == "1" && res.estatus == 1)
                                        {
                                            Respuesta resGet = Repository.getDevolucion(id, alm);
                                            string jsonDevolucion = resGet.mensaje;

                                            object jJson = new
                                            {
                                                jsonDev = jsonDevolucion
                                            };

                                            Respuesta resApi = Repository.UpdateDevolucionApi(jJson);

                                            string[] ingresadoApi = resApi.mensaje.Split('|');
                                            if (ingresadoApi[0] != "1")
                                                MessageBox.Show("Ocurrio un error al actualizar la informacion en INTERLOMAS, favor de reportar", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            else
                                                getComprasHdr();

                                        }
                                        else
                                        {
                                            MessageBox.Show("Ocurrio un error al actualizar el registro de la devolución: " + res.mensaje, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // La fecha en la celda es igual a la fecha actual NO requiere autorización
                                if (MessageBox.Show("¿Desea realizar la devolución de la compra: " + id + "?", "Tesorería", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                {
                                    Gid = id;
                                    Galm = alm;
                                    Gprov = prov;
                                    Grecepcion = recepcion;
                                    Gusr = usr;
                                    Gestatus = "DE";
                                    bDevolRegistraMersyst = true;
                                    dgv_header.Enabled = false;
                                    panelMotivo.BringToFront();
                                    panelMotivo.Visible = true;
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Ocurrio un error al obtener la fecha", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Para hacer una devolución el estatus debe ser alta o autorizado para devolución", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }
                catch (Exception exp)
                {
                    MessageBox.Show("Ocurrio un error: " + exp.Message, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (dgv_header.Columns[e.ColumnIndex].Name == "RegGastos")
            {

                PnlRegistro.BringToFront();
                dgv_header.Enabled = false;
                PnlRegistro.Visible = true;

                _SAlm = dgv_header.Rows[e.RowIndex].Cells["Sucursal"].Value.ToString().Trim();
                _IdCom = int.Parse(dgv_header.Rows[e.RowIndex].Cells["ID"].Value.ToString().Trim());
                _SFecCom = dgv_header.Rows[e.RowIndex].Cells["Fecha"].Value.ToString().Trim();
                _SUsuReg = Datos_Usuario_Login.NomUsuario;
                CargaEvidencia(_IdCom);

            }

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

                        foreach (VW_CompraDet d in _list_det)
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

                        foreach (VW_CompraDet d in _list_det)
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

        private void button5_Click(object sender, EventArgs e)
        {
            _SCveProSel = "";
            _SDesProSel = "";
            _SId = "";
            _SNoComprobante = "";
            dgv_header.Enabled = true;
            PnlEvidencia.Visible = false;
            //tb_no_comprobante.Text = "";
            //cb_comprobante.SelectedIndex = 1;
        }

        private void bt_adjuntar_Click(object sender, EventArgs e)
        {
            string almacen = ControlInterfaz.Almacen.ToString().Trim();

            //Aqui necesitamos validar
            if (_SDesProSel == null || _SDesProSel == "")
            {
                MessageBox.Show("Favor de seleccionar el proveedor", "Compra directa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cb_comprobante.SelectedIndex <= -1)
            {
                MessageBox.Show("Debe seleccionar el tipo de comprobante.");
                return;
            }
            if (string.IsNullOrEmpty(_SNoComprobante))
            {
                MessageBox.Show("No fue posible obtener el número de comprobante.");
                return;
            }

            string proveedor = _SCveProSel;
            string proveedorDesc = _SDesProSel;

            string comprobante = cb_comprobante.SelectedValue.ToString();
            string numero = _SNoComprobante;

            Respuesta res = Repository.getFolioProveedor(almacen, numero, proveedor, comprobante);

            if (res.estatus == Estatus.Correcto)
            {
                int folio = int.Parse(res.mensaje);
                if (folio > 0)
                {
                    MessageBox.Show("El comprobante " + numero + " del proveedor: " + proveedorDesc + " ya se encuentra registrado", "Compra directa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Error al guardar el registro: " + res.mensaje);
                return;
            }


            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.BMP;*.JPG;*.JPEG;*.PNG|PDF Files|*.pdf";

            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                string file = openFileDialog1.FileName;
                try
                {
                    Byte[] bytes = File.ReadAllBytes(file);
                    _file64 = Convert.ToBase64String(bytes);

                    _fileName = Path.GetFileName(file);
                    _fileExtension = Path.GetExtension(file);

                    lb_adjuntar.Text = _fileName;
                    _validaEvidencia = true;

                }
                catch (Exception exc)
                {
                    MessageBox.Show("Error al adjuntar archivo: " + exc.Message);
                    _file64 = "";
                    lb_adjuntar.Text = "Adjuntar archivo";
                }
            }


        }

        private void guardarEvidencia(string id_compra, string almacen, string no_comprobante)
        {
            try
            {
                string folder = ConfigurationManager.AppSettings["RUTA_EVIDENCIAS"].ToString();
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string rutaArchivo = ConfigurationManager.AppSettings["RUTA_EVIDENCIAS"].ToString() + "\\" + almacen + "_" + id_compra + "_" + _fileName;

                // Intentar guardar el archivo hasta que exista en la ruta
                bool archivoGuardado = false;
                int intentos = 0;
                int maxIntentos = 5; // Número máximo de intentos

                while (!archivoGuardado && intentos < maxIntentos)
                {
                    try
                    {
                        File.WriteAllBytes(rutaArchivo, Convert.FromBase64String(_file64));
                        archivoGuardado = File.Exists(rutaArchivo); // Verificar si el archivo existe
                        if (archivoGuardado)
                        {
                            break; // Salir del bucle si el archivo se guardó correctamente
                        }
                    }
                    catch
                    {
                        intentos++;
                        if (intentos >= maxIntentos)
                        {
                            MessageBox.Show("No se pudo guardar el archivo después de varios intentos.");
                            return;
                        }
                    }
                }

                if (!archivoGuardado)
                {
                    MessageBox.Show("No se pudo guardar el archivo después de varios intentos.");
                    return;
                }

                Respuesta resServidor = Repository.addEvidenciaServidor(_file64, almacen + "_" + id_compra + "_" + _fileName, id_compra, almacen, no_comprobante);

                if (resServidor.estatus != Estatus.Correcto)
                {
                    MessageBox.Show("Ocurrió un error al guardar la evidencia en oficina: " + resServidor.mensaje);
                }
                else
                {
                    cb_comprobante.SelectedIndex = 0;
                    lb_adjuntar.Text = "Adjuntar archivo";

                    try
                    {
                        String strRutaServer = Application.StartupPath + "\\Evidencias\\" + almacen + "_" + id_compra + "_" + _fileName;

                        // Intentar copiar el archivo al servidor
                        bool archivoCopiado = false;
                        intentos = 0;

                        while (!archivoCopiado && intentos < maxIntentos)
                        {
                            try
                            {
                                File.Copy(rutaArchivo, strRutaServer);
                                archivoCopiado = File.Exists(strRutaServer); // Verificar si el archivo existe en el servidor
                                if (archivoCopiado)
                                {
                                    break; // Salir del bucle si el archivo se copió correctamente
                                }
                            }
                            catch
                            {
                                intentos++;
                                if (intentos >= maxIntentos)
                                {
                                    MessageBox.Show("No se pudo copiar el archivo al servidor después de varios intentos.");
                                    return;
                                }
                            }
                        }

                        if (!archivoCopiado)
                        {
                            MessageBox.Show("No se pudo copiar el archivo al servidor después de varios intentos.");
                            return;
                        }
                    }
                    catch { }

                    MessageBox.Show(resServidor.mensaje);
                    PnlEvidencia.Visible = false;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Ocurrió un error al guardar la evidencia localmente: " + e.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (!_validaEvidencia) { return; }
            if (string.IsNullOrEmpty(_SId.Trim()))
            {
                MessageBox.Show("No fue posible obtener el ID de la compra.");
                return;
            }
            guardarEvidencia(_SId.Trim(), ControlInterfaz.Almacen.ToString().Trim(), _SNoComprobante.Trim());
        }

        private void btnCierraPanelDev_Click(object sender, EventArgs e)
        {
            Gid = "";
            Galm = "";
            Gprov = "";
            Gusr = "";
            Gestatus = "";
            bDevolRegistraMersyst = false;
            dgv_header.Enabled = true;
            panelMotivo.Visible = false;

        }

        private void btnAceptarMotivo_Click(object sender, EventArgs e)
        {
            if (cboMotivo.SelectedIndex.ToString() == "-1")
            {
                MessageBox.Show("Favor de seleccionar un motivo para devolver", "Tesoreria", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DataTable dtNegativos = getData.dt_DatosComprasPlaza_DevolucionNegaticos(Gid);

                if (getData.validarDataTable(dtNegativos))
                {
                    string strArticulosNegativos = "";

                    foreach (DataRow DR in dtNegativos.Rows)
                    {
                        strArticulosNegativos += DR["art"].ToString().Trim() + " - " + DR["des1"].ToString().ToUpper().Trim() + "\n";
                    }

                    MessageBox.Show("No se puede dejar el inventario en negativo, por lo cual no se puede realizar la devolución.\n" + strArticulosNegativos, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string motivoDevolucion = cboMotivo.Text.Trim();

                if (bDevolRegistraMersyst)
                {
                    string strMensaje_MB_Ok = "";
                    string strMensaje_MB_Er = "";

                    //Registramos la devolucion en Mersyst de Piezas
                    //if (getData.ExisteUnidadesCompra_Plza(Gid, "PZA"))
                    //{
                    //    res = Repository.addMerksysDevolucionPza(Gid, Galm.Trim(), ControlInterfaz.UsuarioNomCto.Trim());
                    //    string[] ingresado = res.mensaje.Split('|');
                    //    if (ingresado[0] == "1")
                    //        strMensaje_MB_Ok += "Se genero el folio de la devolución por piezas: " + ingresado[1].Trim() + ". ";
                    //    else
                    //        strMensaje_MB_Er += "Ocurrio un error al guardar en Mersyst la devolución de  las piezas: " + res.mensaje + ". ";
                    //}

                    Respuesta res = Repository.addMerksysDevolucionCja(Gid, Galm.Trim(), Gprov, ControlInterfaz.UsuarioNomCto.Trim(), Gestatus, motivoDevolucion);
                    string[] ingresado = res.mensaje.Split('|');
                    if (ingresado[0] == "1")
                    {
                        if (ingresado[1].Trim() != "")
                            strMensaje_MB_Ok += "Se genero el folio de la devolución por caja: " + ingresado[1].Trim() + ". ";
                        if (ingresado[2].Trim() != "")
                            strMensaje_MB_Ok += "Se genero el folio de la devolución por piezas: " + ingresado[2].Trim() + ". ";
                    }
                    else
                    {
                        strMensaje_MB_Er += "Ocurrio un error al guardar en Mersyst la devolución: " + res.mensaje + ". ";
                    }

                    if (strMensaje_MB_Er.Trim() != "")
                        MessageBox.Show(strMensaje_MB_Er, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    if (strMensaje_MB_Ok.Trim() != "")
                    {
                        MessageBox.Show(strMensaje_MB_Ok, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cls_EnvioCorreo envioCorreo = new cls_EnvioCorreo();
                        envioCorreo.EnvioCorreo_Devolucion(Gid, Gfecha, Galm, Gprov, Grecepcion, motivoDevolucion, 1);

                        impresionPDF_Devolucion();

                        Respuesta resGet = Repository.getDevolucion(Gid, Galm);
                        string jsonDevolucion = resGet.mensaje;

                        object jJson = new
                        {
                            jsonDev = jsonDevolucion
                        };

                        Respuesta resApi = Repository.PostDevolucionApi(jJson);
                        string[] ingresadoApi = resApi.mensaje.Split('|');
                        if (ingresadoApi[0] != "1")
                            MessageBox.Show("Ocurrio un error al guardar la informacion en INTERLOMAS, favor de reportar", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                        {
                            if (!bDevolRegistraMersyst)
                                MessageBox.Show("Se registró la solicitud para autorizar la devolución.", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                    }
                }
                else
                {
                    Respuesta resPostDevolucion = Repository.postDevolucion(Gid, Galm, Gprov, ControlInterfaz.UsuarioNomCto, "SA", motivoDevolucion);

                    Respuesta resGet = Repository.getDevolucion(Gid, Galm);
                    string jsonDevolucion = resGet.mensaje;

                    object jJson = new
                    {
                        jsonDev = jsonDevolucion
                    };

                    Respuesta resApi = Repository.PostDevolucionApi(jJson);
                    string[] ingresadoApi = resApi.mensaje.Split('|');
                    if (ingresadoApi[0] != "1")
                    {
                        MessageBox.Show("Ocurrio un error al guardar la informacion en INTERLOMAS, favor de reportar", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        if (!bDevolRegistraMersyst)
                            MessageBox.Show("Se registró la solicitud para autorizar la devolución.", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        cls_EnvioCorreo envioCorreo = new cls_EnvioCorreo();
                        envioCorreo.EnvioCorreo_Devolucion(Gid, Gfecha, Galm, Gprov, Grecepcion, motivoDevolucion, 2);
                    }
                }
                //Caragmos el grid y cerramos el panel
                Gid = "";
                Galm = "";
                Gprov = "";
                Gusr = "";
                Gestatus = "";
                getComprasHdr();
                bDevolRegistraMersyst = false;
                panelMotivo.Visible = false;
                dgv_header.Enabled = true;

            }

        }

        private void btnCancelarMotivo_Click(object sender, EventArgs e)
        {
            Gid = "";
            Galm = "";
            Gprov = "";
            Gusr = "";
            Gestatus = "";
            bDevolRegistraMersyst = false;
            panelMotivo.Visible = false;
        }

        private void TxtImporte_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allows 0-9, backspace, and decimal
            if (((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 46))
            {
                e.Handled = true;
                return;
            }

            // checks to make sure only 1 decimal is allowed
            if (e.KeyChar == 46)
            {
                if ((sender as TextBox).Text.IndexOf(e.KeyChar) != -1)
                    e.Handled = true;
            }
        }

        private void RegistraGasto()
        {
            if (CbTipoGasto.SelectedIndex <= -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de gasto.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(TxtImporte.Text.Trim()))
            {
                MessageBox.Show("Debe capturar el importe.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(TxtEvidencia.Text.Trim()))
            {
                MessageBox.Show("Debe adjuntar la evidencia.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Repository rp = new Repository();
            string SCveTipo = CbTipoGasto.SelectedValue.ToString().Trim();
            decimal DImpGas = decimal.Parse(TxtImporte.Text.Trim());
            string SEvidencia = TxtEvidencia.Text.Trim();
            int IFol = 0;
            string SNombreArchivo = "";
            string SDocExt = Path.GetExtension(TxtEvidencia.Text.Trim()).ToString();
            SNombreArchivo = _SAlm + _IdCom.ToString() + IFol + "Gastos";

            IFol = rp.InsGasto(_SAlm, _IdCom, DateTime.Parse(_SFecCom).ToString("yyyy/MM/dd"), _SUsuReg, DImpGas, "1", SCveTipo, SNombreArchivo + SDocExt);

            if (IFol <= 0)
            {
                MessageBox.Show("No fue posible registrar el gasto.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            int doc = subeImagen(TxtEvidencia.Text, SNombreArchivo);

            if (doc <= 0)
            {
                MessageBox.Show("No fue posible registrar la evidencia.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LimpiaPanelGastos();
            MessageBox.Show("Se registró de forma CORRECTA el gasto.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargaEvidencia(_IdCom);
        }

        private void ComboTipoGasto()
        {
            DataTable DtDat = new DataTable();
            Repository rp = new Repository();

            DtDat = rp.GetTipoGasto();
            if (DtDat != null && DtDat.Rows.Count > 0)
            {
                CbTipoGasto.DataSource = DtDat;
                CbTipoGasto.DisplayMember = "COMPUESTO";
                CbTipoGasto.ValueMember = "Clave";
                CbTipoGasto.SelectedIndex = -1;
            }
        }

        private void BtnCerrarRegistro_Click(object sender, EventArgs e)
        {
            dgv_header.Enabled = true;
            PnlRegistro.Visible = false;
            CbTipoGasto.SelectedIndex = -1;
            TxtImporte.Text = "";
            TxtEvidencia.Text = "";
        }

        private void BtnAdjuntarEv_Click(object sender, EventArgs e)
        {
            try
            {
                ofdEvidencia.FileName = "";
                ofdEvidencia.Title = "Carga evidencia";
                DialogResult Respuesta = new DialogResult();
                Respuesta = ofdEvidencia.ShowDialog();
                TxtEvidencia.Text = "";
                if (Respuesta == System.Windows.Forms.DialogResult.OK)
                {
                    string rutaArchivo = ofdEvidencia.FileName;

                    // Obtener el tamaño del archivo en bytes
                    FileInfo fileInfo = new FileInfo(rutaArchivo);
                    long tamanioArchivoEnBytes = fileInfo.Length;

                    // Convertir a megabytes
                    double tamanioArchivoEnMB = tamanioArchivoEnBytes / (1024.0 * 1024.0);
                    if (tamanioArchivoEnMB > 3)
                    {
                        MessageBox.Show("El archivo excede el límite de 3 MB. Por favor, selecciona un archivo más pequeño.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try { } catch { }

                    TxtEvidencia.Text = ofdEvidencia.FileName;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim());
            }
        }

        private void BtnRegGasto_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                RegistraGasto();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim(), "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private int subeImagen(string psArchivoOrigen, string psNombreArchivo)
        {
            int i = 0;
            try
            {
                psNombreArchivo += Path.GetExtension(TxtEvidencia.Text.Trim()).ToString();
                string rutaDestino = System.IO.Directory.GetCurrentDirectory();
                rutaDestino += "/Evidencias";
                string archivoDestino = System.IO.Path.Combine(rutaDestino, psNombreArchivo);
                FileSystem.FileCopy(psArchivoOrigen, archivoDestino);
                i = 1;
                try
                {
                    String strRutaServer = Application.StartupPath + "\\Evidencias\\" + psNombreArchivo;
                    File.Copy(psArchivoOrigen, strRutaServer);
                }
                catch { }
            }
            catch (Exception ex)
            {
                i = 0;

            }
            return i;
        }

        private void LimpiaPanelGastos()
        {
            CbTipoGasto.SelectedIndex = -1;
            TxtImporte.Text = "";
            TxtEvidencia.Text = "";
        }

        private void CargaEvidencia(int IIdCompra)
        {
            Repository rp = new Repository();
            DataTable DtDat = new DataTable();
            GrdGastos.DataSource = null;
            DtDat = rp.GetEvidenciaGasto(IIdCompra);

            if (DtDat == null || DtDat.Rows.Count <= 0)
            {
                return;
            }

            GrdGastos.DataSource = DtDat;

            if (GrdGastos.Columns.Contains("Ver"))
            {
                GrdGastos.Columns.Remove("Ver");
            }

            DataGridViewButtonColumn btnEvidencia = new DataGridViewButtonColumn();
            btnEvidencia.HeaderText = "Ver";
            btnEvidencia.Name = "Ver";
            btnEvidencia.Text = "Ver";
            btnEvidencia.UseColumnTextForButtonValue = true;
            GrdGastos.Columns.Add(btnEvidencia);
            GrdGastos.Columns["Ver"].Width = 50;

            GrdGastos.AllowUserToAddRows = false;
            GrdGastos.AllowUserToDeleteRows = false;
            GrdGastos.ReadOnly = true;

            GrdGastos.Columns["Descripcion"].HeaderText = "Descripción";
            GrdGastos.Columns["ImporteGasto"].HeaderText = "Importe";
            GrdGastos.Columns["NomDoc"].Visible = false;

            GrdGastos.Columns["Descripcion"].Width = 150;
            GrdGastos.Columns["ImporteGasto"].Width = 80;

            GrdGastos.Columns["ImporteGasto"].DefaultCellStyle.Format = "C2";
        }

        private void GrdGastos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1 | e.ColumnIndex <= -1) { return; }
            try
            {
                Cursor = Cursors.WaitCursor;
                if (GrdGastos.Columns[e.ColumnIndex].Name.ToString() == "Ver")
                {
                    string rutaDestino = Application.StartupPath;
                    string SFile = GrdGastos.Rows[e.RowIndex].Cells["NomDoc"].Value.ToString().Trim();
                    rutaDestino += "/Evidencias/" + SFile;
                    if (File.Exists(rutaDestino))
                        Process.Start(rutaDestino);
                    else
                        MessageBox.Show("No se encuentra el archivo " + SFile + " en la ruta: " + Application.StartupPath + "\\Evidencias");
                }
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

        private void MuestraPanelCorreo()
        {
            TxtCorreo1.Text = "";
            TxtCorreo2.Text = "";
            TxtCorreo3.Text = "";


            //FrmCorreo.Width = 289;
            //FrmCorreo.Height = 243;
            //FrmCorreo.Controls.Add(PnlCorreo);
            //PnlCorreo.Dock = DockStyle.Fill;
            //FrmCorreo.ShowDialog();

            PnlCorreo.BringToFront();
            PnlCorreo.Visible = true;
        }

        private void BtnGuardaCorreo_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                if (string.IsNullOrEmpty(TxtCorreo1.Text.Trim()))
                {
                    MessageBox.Show("Debe ingresar al menos el correo 1.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                FrmCorreo.Close();
                FrmCorreo.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim(), "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnCerrarPnlCorreo_Click(object sender, EventArgs e)
        {
            TxtCorreo1.Text = "";
            TxtCorreo2.Text = "";
            TxtCorreo3.Text = "";
            PnlCorreo.Visible = false;
        }

    }
}