using ComprasPlaza.App_Code;
using ComprasPlaza.App_Data;
using ComprasPlaza.Modals;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    public partial class frm_comprasPlaza : Form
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

        List<VW_Articulos> _list_articulos;
        List<VW_ClaveValor> _list_proveedores;
        List<VW_Tabla> list_tabla;
        List<VW_Tabla> list_cajas;
        List<VW_Tabla> list_piezas;

        string _file64 = "";
        string _fileName = "";
        string _fileExtension = "";
        string _idChequeo = "";
        List<VM_Evidencias> _listEvidencias;

        bool validaEvidencia = false;
        int _IRow = -1;
        int _ICol = -1;
        int _iExsPro = 1;
        int _IFolSel = 0;
        string _SAlmSel = "";
        private int SegundosEspera = 3000;
        bool BEntra = false;
        DataTable _DtTitular = new DataTable();

        bool blPermiteBotonRegistra = false;

        Form _FrmPromo = new Form();


        public frm_comprasPlaza()
        {
            InitializeComponent();
        }

        private void frm_comprasPlaza_Load(object sender, EventArgs e)
        {
            lb_almacen.Text = ControlInterfaz.Almacen;


            redondearBordes();

            tlp_1.Visible = false;
            tlp_2.Visible = false;
            tlp_tablasInferiores.Visible = false;
            bt_aceptar.Visible = false;
            blPermiteBotonRegistra = false;
            bt_cancelar.Visible = false;
            lb_total_des.Visible = false;
            lb_total.Visible = false;
            lbl_TotalIva.Visible = false;
            lb_subtotal.Visible = false;
            lb_subtotalCant.Visible = false;
            lb_Total_IVA.Visible = false;
            lblTotal_Ieps.Visible = false;
            lb_Total_IEPS.Visible = false;
            tlp_acotaciones.Visible = false;
            tlp_cargando.Visible = true;

            _DtTitular.Columns.Add("tes_afiliacion", typeof(string));
            _DtTitular.Columns.Add("tes_razon_social", typeof(string));

            mostrarProveedores();
            mostrarCompetencias();
            mostrarArticulos();
            mostrarArticulosPromocion();
            CargaTitulares(lb_almacen.Text.Trim());

            list_tabla = new List<VW_Tabla>();

            dgv_cajas.DataSource = list_tabla;
            dgv_piezas.DataSource = list_tabla;

            dgv_total_cajas.DataSource = list_tabla;
            dgv_total_piezas.DataSource = list_tabla;


            List<VW_ClaveValor> comprobantes = new List<VW_ClaveValor>();

            comprobantes.Add(new VW_ClaveValor("T", "Ticket"));
            comprobantes.Add(new VW_ClaveValor("F", "Factura"));
            comprobantes.Add(new VW_ClaveValor("R", "Remisión"));

            cb_comprobante.DataSource = comprobantes;
            cb_comprobante.ValueMember = "Clave";
            cb_comprobante.DisplayMember = "Valor";


            aparienciaTablas();

            this.KeyPreview = true;

            Controls.Add(PnlProductos);
            PnlProductos.BringToFront();
            PnlProductos.Visible = false;

            //COMENTADO 18SEP2024
            //tb_Proveedor.Focus();
            CbProveedor.Focus();


            Controls.Add(PnlPromocion);
            PnlPromocion.BringToFront();
            PnlPromocion.Visible = false;

            Controls.Add(PnlTitulares);
            PnlTitulares.BringToFront();
            PnlTitulares.Visible = false;

            _FrmPromo.Width = 558;
            _FrmPromo.Height = 527;
            _FrmPromo.FormBorderStyle = FormBorderStyle.Sizable;
        }

        private void CargaTitulares(string SSuc)
        {
            Repository rp = new Repository();
            DataTable DtDat = new DataTable();

            DtDat = rp.getAfiliacionSuc(SSuc);

            if (DtDat != null && DtDat.Rows.Count > 0)
            {
                CbTitulares.DataSource = DtDat;
                CbTitulares.DisplayMember = "tes_razon_social";
                CbTitulares.ValueMember = "tes_afiliacion";
                CbTitulares.SelectedIndex = 0;
            }
        }


        private void aparienciaTablas()
        {
            //Redondear bordes
            dgv_cajas.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, dgv_cajas.Width, dgv_cajas.Height, 15, 15));
            dgv_piezas.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, dgv_piezas.Width, dgv_piezas.Height, 15, 15));

            //Diseño de headers
            dgv_cajas.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgv_cajas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_cajas.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.0F, FontStyle.Bold);
            dgv_cajas.EnableHeadersVisualStyles = false;

            dgv_cajas.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10);
            //Diseño al seleccionar una fila
            dgv_cajas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_cajas.MultiSelect = false;
            dgv_cajas.RowPrePaint += new DataGridViewRowPrePaintEventHandler(dgv_RowPrePaint);


            //Diseño de headers
            dgv_piezas.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgv_piezas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_piezas.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.0F, FontStyle.Bold);
            dgv_piezas.EnableHeadersVisualStyles = false;

            dgv_piezas.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10);
            //Diseño al seleccionar una fila
            dgv_piezas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_piezas.MultiSelect = false;



            //formato de numeros
            dgv_piezas.Columns["PrecioUniCon"].DefaultCellStyle.Format = "N2";
            dgv_piezas.Columns["PrecioUniSin"].DefaultCellStyle.Format = "N2";
            dgv_piezas.Columns["Ieps"].DefaultCellStyle.Format = "N2";
            dgv_piezas.Columns["Iva"].DefaultCellStyle.Format = "N2";
            dgv_piezas.Columns["Total"].DefaultCellStyle.Format = "N2";

            dgv_piezas.Columns["PrecioUniCon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_piezas.Columns["PrecioUniSin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_piezas.Columns["Ieps"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_piezas.Columns["Iva"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_piezas.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv_cajas.Columns["PrecioUniCon"].DefaultCellStyle.Format = "N2";
            dgv_cajas.Columns["PrecioUniSin"].DefaultCellStyle.Format = "N2";
            dgv_cajas.Columns["Ieps"].DefaultCellStyle.Format = "N2";
            dgv_cajas.Columns["Iva"].DefaultCellStyle.Format = "N2";
            dgv_cajas.Columns["Total"].DefaultCellStyle.Format = "N2";

            dgv_cajas.Columns["PrecioUniCon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_cajas.Columns["PrecioUniSin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_cajas.Columns["Ieps"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_cajas.Columns["Iva"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_cajas.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


            //Nombres titulos
            dgv_piezas.Columns["TipoCompra"].HeaderText = "Tipo de Compra";
            dgv_piezas.Columns["PrecioUniSin"].HeaderText = "Pre. Unitario Sin Impuestos";
            dgv_piezas.Columns["PrecioUniCon"].HeaderText = "Total x Partida";
            dgv_piezas.Columns["Ieps"].HeaderText = "Total IEPS";
            dgv_piezas.Columns["Iva"].HeaderText = "Total IVA";

            dgv_cajas.Columns["TipoCompra"].HeaderText = "Tipo de Compra";
            dgv_cajas.Columns["PrecioUniSin"].HeaderText = "Pre. Unitario Sin Impuestos";
            dgv_cajas.Columns["PrecioUniCon"].HeaderText = "Total x Partida";
            dgv_cajas.Columns["Ieps"].HeaderText = "Total IEPS";
            dgv_cajas.Columns["Iva"].HeaderText = "Total IVA";


            //tamaños
            dgv_piezas.Columns["Codigo"].Visible = false;
            dgv_piezas.Columns["TipoImpuesto"].Visible = false;
            dgv_piezas.Columns["Clave"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_piezas.Columns["Descripcion"].Width = (int)(dgv_piezas.Width * 0.28);
            dgv_piezas.Columns["Empaque"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_piezas.Columns["Comprado"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_piezas.Columns["PrecioUniSin"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_piezas.Columns["Ieps"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_piezas.Columns["Iva"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_piezas.Columns["PrecioUniCon"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_piezas.Columns["Total"].Width = (int)(dgv_piezas.Width * 0.08);

            dgv_cajas.Columns["Codigo"].Visible = false;
            dgv_cajas.Columns["TipoImpuesto"].Visible = false;
            dgv_cajas.Columns["Clave"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_cajas.Columns["Descripcion"].Width = (int)(dgv_piezas.Width * 0.28);
            dgv_cajas.Columns["Empaque"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_cajas.Columns["Comprado"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_cajas.Columns["PrecioUniSin"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_cajas.Columns["Ieps"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_cajas.Columns["Iva"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_cajas.Columns["PrecioUniCon"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_cajas.Columns["Total"].Width = (int)(dgv_piezas.Width * 0.08);

            //TABLAS DE TOTALES

            //redondear bordes
            dgv_total_cajas.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, dgv_total_cajas.Width, dgv_total_cajas.Height, 15, 15));
            dgv_total_piezas.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, dgv_total_piezas.Width, dgv_total_piezas.Height, 15, 15));

            dgv_total_cajas.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10);
            dgv_total_piezas.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10);

            dgv_total_cajas.Columns["Codigo"].Visible = false;
            dgv_total_cajas.Columns["TipoImpuesto"].Visible = false;
            dgv_total_cajas.Columns["Clave"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_cajas.Columns["Descripcion"].Width = (int)(dgv_piezas.Width * 0.28);
            dgv_total_cajas.Columns["Empaque"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_cajas.Columns["Comprado"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_cajas.Columns["PrecioUniSin"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_total_cajas.Columns["Ieps"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_cajas.Columns["Iva"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_cajas.Columns["PrecioUniCon"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_total_cajas.Columns["Total"].Width = (int)(dgv_piezas.Width * 0.08);

            dgv_total_piezas.Columns["Codigo"].Visible = false;
            dgv_total_piezas.Columns["TipoImpuesto"].Visible = false;
            dgv_total_piezas.Columns["Clave"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_piezas.Columns["Descripcion"].Width = (int)(dgv_piezas.Width * 0.28);
            dgv_total_piezas.Columns["Empaque"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_piezas.Columns["Comprado"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_piezas.Columns["PrecioUniSin"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_total_piezas.Columns["Ieps"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_piezas.Columns["Iva"].Width = (int)(dgv_piezas.Width * 0.08);
            dgv_total_piezas.Columns["PrecioUniCon"].Width = (int)(dgv_piezas.Width * 0.12);
            dgv_total_piezas.Columns["Total"].Width = (int)(dgv_piezas.Width * 0.08);

            //formato de numeros
            dgv_total_cajas.Columns["PrecioUniCon"].DefaultCellStyle.Format = "N2";
            dgv_total_cajas.Columns["PrecioUniSin"].DefaultCellStyle.Format = "N2";
            dgv_total_cajas.Columns["Ieps"].DefaultCellStyle.Format = "N2";
            dgv_total_cajas.Columns["Iva"].DefaultCellStyle.Format = "N2";
            dgv_total_cajas.Columns["Total"].DefaultCellStyle.Format = "N2";

            dgv_total_cajas.Columns["PrecioUniCon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_cajas.Columns["PrecioUniSin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_cajas.Columns["Ieps"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_cajas.Columns["Iva"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_cajas.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv_total_piezas.Columns["PrecioUniCon"].DefaultCellStyle.Format = "N2";
            dgv_total_piezas.Columns["PrecioUniSin"].DefaultCellStyle.Format = "N2";
            dgv_total_piezas.Columns["Ieps"].DefaultCellStyle.Format = "N2";
            dgv_total_piezas.Columns["Iva"].DefaultCellStyle.Format = "N2";
            dgv_total_piezas.Columns["Total"].DefaultCellStyle.Format = "N2";

            dgv_total_piezas.Columns["PrecioUniCon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_piezas.Columns["PrecioUniSin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_piezas.Columns["Ieps"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_piezas.Columns["Iva"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_total_piezas.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //Agrego javier 05/02/24
            //Ocultamos las columnas que agregamos
            dgv_piezas.Columns["p_des_pro_adi0"].Visible = false;
            dgv_piezas.Columns["p_des_pro_adi1"].Visible = false;
            dgv_piezas.Columns["p_des_pro_adi2"].Visible = false;
            dgv_piezas.Columns["p_des_pro_adi3"].Visible = false;
            dgv_piezas.Columns["Total"].Visible = false;

            dgv_cajas.Columns["p_des_pro_adi0"].Visible = false;
            dgv_cajas.Columns["p_des_pro_adi1"].Visible = false;
            dgv_cajas.Columns["p_des_pro_adi2"].Visible = false;
            dgv_cajas.Columns["p_des_pro_adi3"].Visible = false;
            dgv_cajas.Columns["Total"].Visible = false;

            dgv_total_piezas.Columns["p_des_pro_adi0"].Visible = false;
            dgv_total_piezas.Columns["p_des_pro_adi1"].Visible = false;
            dgv_total_piezas.Columns["p_des_pro_adi2"].Visible = false;
            dgv_total_piezas.Columns["p_des_pro_adi3"].Visible = false;
            dgv_total_piezas.Columns["Total"].Visible = false;

            dgv_total_cajas.Columns["p_des_pro_adi0"].Visible = false;
            dgv_total_cajas.Columns["p_des_pro_adi1"].Visible = false;
            dgv_total_cajas.Columns["p_des_pro_adi2"].Visible = false;
            dgv_total_cajas.Columns["p_des_pro_adi3"].Visible = false;
            dgv_total_cajas.Columns["Total"].Visible = false;




        }

        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            e.PaintParts &= ~DataGridViewPaintParts.Focus;
        }

        private void redondearBordes()
        {
            tableLayoutPanel2.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tableLayoutPanel2.Width, tableLayoutPanel2.Height, 15, 15));
            tableLayoutPanel1.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tableLayoutPanel1.Width, tableLayoutPanel1.Height, 15, 15));

            tlp_busqueda.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_busqueda.Width, tlp_busqueda.Height, 15, 15));
            tlp_articulo.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_articulo.Width, tlp_articulo.Height, 15, 15));

            tlp_tipoCompra.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_tipoCompra.Width, tlp_tipoCompra.Height, 15, 15));
            tlp_empaque.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_empaque.Width, tlp_empaque.Height, 15, 15));


            tlp_tablas_cajas.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_tablas_cajas.Width, tlp_tablas_cajas.Height, 15, 15));
            tlp_tablas_piezas.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_tablas_piezas.Width, tlp_tablas_piezas.Height, 15, 15));

            tlp_acotaciones.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tlp_acotaciones.Width, tlp_acotaciones.Height, 15, 15));
        }

        private async void mostrarArticulos()
        {
            Task<List<VW_Articulos>> task = new Task<List<VW_Articulos>>(getListArticulos);
            task.Start();

            _list_articulos = await task;

            AutoCompleteStringCollection listaArticulos = new AutoCompleteStringCollection();
            AutoCompleteStringCollection listaClaves = new AutoCompleteStringCollection();
            foreach (VW_Articulos art in _list_articulos)
            {
                listaArticulos.Add(art.Des1);
                listaClaves.Add(art.Art);
            }

            tb_descripcion.AutoCompleteCustomSource = listaArticulos;
            tb_articulo.AutoCompleteCustomSource = listaClaves;

            tlp_1.Visible = true;
            tlp_2.Visible = true;
            tlp_tablasInferiores.Visible = true;
            dgv_cajas.Visible = true;
            dgv_piezas.Visible = true;
            bt_aceptar.Visible = true;
            blPermiteBotonRegistra = true;
            bt_cancelar.Visible = true;
            lb_total_des.Visible = true;
            lb_total.Visible = true;
            lb_subtotal.Visible = true;
            lb_subtotalCant.Visible = true;
            lbl_TotalIva.Visible = true;
            lb_Total_IVA.Visible = true;
            lblTotal_Ieps.Visible = true;
            lb_Total_IEPS.Visible = true;
            tlp_acotaciones.Visible = true;
            tlp_cargando.Visible = false;

            cb_suc_comp.Focus();
        }

        private async void mostrarArticulosPromocion()
        {
            Task<List<VW_Articulos>> task = new Task<List<VW_Articulos>>(getListArticulos);
            task.Start();

            _list_articulos = await task;

            AutoCompleteStringCollection listaArticulos = new AutoCompleteStringCollection();
            AutoCompleteStringCollection listaClaves = new AutoCompleteStringCollection();
            foreach (VW_Articulos art in _list_articulos)
            {
                listaArticulos.Add(art.Des1);
                listaClaves.Add(art.Art);
            }

            TxtDescripcion.AutoCompleteCustomSource = listaArticulos;
            TxtArticulo.AutoCompleteCustomSource = listaClaves;


        }

        private async void mostrarProveedores()
        {
            Task<List<VW_ClaveValor>> task = new Task<List<VW_ClaveValor>>(getListProveedores);
            task.Start();

            //List<VW_ClaveValor> proveedores = await task;

            //cb_proveedor.DataSource = proveedores;
            //cb_proveedor.ValueMember = "Clave";
            //cb_proveedor.DisplayMember = "Valor";

            _list_proveedores = await task;

            AutoCompleteStringCollection listaProveedores = new AutoCompleteStringCollection();
            //AutoCompleteStringCollection listaClaves = new AutoCompleteStringCollection();
            foreach (VW_ClaveValor item in _list_proveedores)
            {

                string result = item.Clave.TrimStart('0');
                listaProveedores.Add(result + "-" + item.Valor);
                //listaClaves.Add(item.Clave);
            }
            //COMENTADO 18SEP2024
            //tb_Proveedor.AutoCompleteCustomSource = listaProveedores;
            //tb_Proveedor.AutoCompleteCustomSource = listaClaves;
            //COMENTADO 18SEP2024
            //tb_Proveedor.Focus();



            List<VW_ClaveValor> proveedores = await task;
            DataTable DtPro = ConvertirListaADataTable(proveedores);

            CbProveedor.DataSource = DtPro;
            CbProveedor.ValueMember = "Clave";
            CbProveedor.DisplayMember = "Valor";
            CbProveedor.SelectedIndex = -1;
        }

        public static DataTable ConvertirListaADataTable(List<VW_ClaveValor> lista)
        {
            DataTable dt = new DataTable();

            // Agregar columnas al DataTable
            dt.Columns.Add("Clave", typeof(int));
            dt.Columns.Add("Valor", typeof(string));

            // Agregar filas con los datos de la lista
            foreach (var item in lista)
            {
                DataRow row = dt.NewRow();
                row["Clave"] = item.Clave;
                row["Valor"] = item.Clave + " - " + item.Valor;
                dt.Rows.Add(row);
            }

            return dt;
        }

        private async void mostrarCompetencias()
        {
            Task<List<VW_ClaveValor>> task = new Task<List<VW_ClaveValor>>(getListCompetencias);
            task.Start();

            List<VW_ClaveValor> competencias = await task;

            cb_competencia.DataSource = competencias;
            cb_competencia.ValueMember = "Clave";
            cb_competencia.DisplayMember = "Valor";
        }

        private List<VW_Articulos> getListArticulos()
        {
            Respuesta res2 = Repository.getArticulos(ControlInterfaz.Almacen);

            List<VW_Articulos> articulos = new List<VW_Articulos>();

            if (res2.estatus == Estatus.Correcto)
            {
                articulos = JsonConvert.DeserializeObject<List<VW_Articulos>>(res2.mensaje);
            }

            return articulos;
        }

        private List<VW_ClaveValor> getListProveedores()
        {
            Respuesta res = Repository.getProveedores();

            List<VW_ClaveValor> proveedores = new List<VW_ClaveValor>();

            if (res.estatus == Estatus.Correcto)
            {
                proveedores = JsonConvert.DeserializeObject<List<VW_ClaveValor>>(res.mensaje);
            }

            return proveedores;
        }

        private List<VW_ClaveValor> getListCompetencias()
        {
            Respuesta res = Repository.getCompetencias();

            List<VW_ClaveValor> competencias = new List<VW_ClaveValor>();

            if (res.estatus == Estatus.Correcto)
            {
                competencias = JsonConvert.DeserializeObject<List<VW_ClaveValor>>(res.mensaje);
            }

            return competencias;
        }

        private List<VW_ClaveValor> getListSucCompetencia(string id_competencia)
        {
            Respuesta res = Repository.getSucCompetencia(id_competencia);

            List<VW_ClaveValor> suc_competencias = new List<VW_ClaveValor>();

            if (res.estatus == Estatus.Correcto)
            {
                suc_competencias = JsonConvert.DeserializeObject<List<VW_ClaveValor>>(res.mensaje);
            }

            return suc_competencias;
        }

        //COMENTADO 18SEP2024
        //private void tb_proveedor_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        SendKeys.Send("{TAB}");
        //    }
        //}

        private void CbProveedor_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cb_competencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            string value = cb_competencia.SelectedValue.ToString();

            List<VW_ClaveValor> sucCompetencia = getListSucCompetencia(value);

            cb_suc_comp.DataSource = sucCompetencia;
            cb_suc_comp.ValueMember = "Clave";
            cb_suc_comp.DisplayMember = "Valor";

        }

        private void tb_cantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == '.')
                {
                    if (!getData.Validar_Articulo_Gramaje(tb_articulo.Text.Trim()))
                        e.Handled = true;
                }
                else
                {
                    // Cancela la entrada si no es válida
                    e.Handled = true;
                }
            }
        }

        private void tb_importe_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // If you want, you can allow decimal (float) numbers
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void tb_articulo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                tb_articulo_buscar("enter");
            }
        }

        private void tb_articulo_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.Tab)
            {
                e.IsInputKey = true;
                tb_articulo_buscar("tab");
            }
        }

        private void tb_articulo_buscar(string keyFrom)
        {
            string clave = tb_articulo.Text;

            VW_Articulos articulo = getArticulo(clave, "clave");

            if (articulo != null)
            {
                tb_descripcion.Text = articulo.Des1;

                rb_chequeo.Checked = true;
                rb_chequeo.Focus();
            }
            else
            {
                tb_descripcion.Text = "";
                if (keyFrom == "tab")
                {
                    tb_descripcion.Focus();
                }
            }
        }

        private void tb_articulo_buscarPromo(string keyFrom)
        {
            _iExsPro = 1;

            string clave = TxtArticulo.Text;

            VW_Articulos articulo = getArticulo(clave, "clave");

            if (articulo != null)
            {
                TxtDescripcion.Text = articulo.Des1;

            }
            else
            {
                _iExsPro = 0;
                //chk_Catalogado.Text = "NO CATALOGADO";
                chk_Catalogado.Checked = false;
                TxtDescripcion.Text = "";
                if (keyFrom == "tab")
                {
                    TxtDescripcion.Focus();
                }
            }
        }

        private VW_Articulos getArticulo(string clave, string tipo)
        {

            VW_Articulos articulo = null;

            if (_list_articulos != null && _list_articulos.Count > 0)
            {
                foreach (VW_Articulos art in _list_articulos)
                {
                    if (tipo == "clave")
                    {
                        //Buscamos por clave
                        if (art.Art.ToUpper().Trim() == clave.ToUpper().Trim())
                        {
                            articulo = art;
                            break;
                        }
                        else
                        {
                            //Buscamos por codigo de barras
                            if (art.Codigo.ToUpper().Trim() == clave.ToUpper().Trim())
                            {
                                articulo = art;
                                break;
                            }
                        }
                    }
                    else
                    if (tipo == "descripcion")
                    {
                        if (art.Des1 == clave)
                        {
                            articulo = art;
                            break;
                        }
                    }
                }
            }

            return articulo;
        }

        private void tb_descripcion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                tb_descripcion_buscar("enter");
            }
        }

        private void tb_descripcion_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.Tab)
            {
                e.IsInputKey = true;
                tb_descripcion_buscar("tab");
            }
        }

        private void tb_descripcion_buscar(string keyFrom)
        {
            string descripcion = tb_descripcion.Text;

            VW_Articulos articulo = getArticulo(descripcion, "descripcion");

            if (articulo != null)
            {
                tb_articulo.Text = articulo.Art;

                rb_chequeo.Checked = true;
                rb_chequeo.Focus();
            }
            else
            {
                tb_articulo.Text = "";
                if (keyFrom == "tab")
                {
                    tb_descripcion.Focus();
                }
                else if (keyFrom == "enter")
                {
                    if (!string.IsNullOrEmpty(tb_descripcion.Text.Trim()))
                    {
                        CargaDatosAlternos(tb_descripcion.Text.Trim());
                    }

                }
            }
        }

        private void tb_descripcion_buscarPromo(string keyFrom)
        {
            _iExsPro = 1;
            string descripcion = TxtDescripcion.Text;

            VW_Articulos articulo = getArticulo(descripcion, "descripcion");

            if (articulo != null)
            {
                TxtArticulo.Text = articulo.Art;


            }
            else
            {
                _iExsPro = 0;
                chk_Catalogado.Checked = false;
                //TxtCatalogado.Text = "NO CATALOGADO";
                TxtArticulo.Text = "";
                if (keyFrom == "tab")
                {
                    TxtDescripcion.Focus();
                }
                else if (keyFrom == "enter")
                {
                    if (!string.IsNullOrEmpty(TxtDescripcion.Text.Trim()))
                    {
                        CargaDatosAlternos(TxtDescripcion.Text.Trim());
                    }

                }


            }
        }

        private void bt_agregar_Click(object sender, EventArgs e)
        {
            if (validaEvidencia)
            {
                List<string[]> datos = new List<string[]>();

                string clave = tb_articulo.Text.ToUpper().Trim();
                string tipoCompra = ValidaTipoCompra();
                string empaque = ValidaEmpaque();
                string cantidad = tb_cantidad.Text;
                string importe = tb_importe.Text;

                datos.Add(new string[] { clave, "Clave Artículo" });
                datos.Add(new string[] { tipoCompra, "Tipo Compra" });
                datos.Add(new string[] { empaque, "Empaque" });
                datos.Add(new string[] { cantidad, "Cantidad" });
                datos.Add(new string[] { importe, "Importe" });

                string datosValidados = ValidarDatos(datos);

                if (datosValidados == "")
                {

                    VW_Articulos articulo = getArticulo(clave, "clave");

                    if (articulo != null)
                    {
                        if (!existeArticulo(clave))
                        {
                            decimal DPreCom = decimal.Parse(tb_importe.Text);
                            decimal ICanCom = decimal.Parse(tb_cantidad.Text);
                            int IFactor = int.Parse(articulo.FacCosto);
                            decimal DCosto = 0;
                            decimal DDifCos = 0;
                            if (rb_caja.Checked)
                            {
                                DCosto = (DPreCom / ICanCom) / IFactor;
                                decimal DPreCaj = decimal.Parse(articulo.PrecioCaja) / IFactor;
                                DDifCos = (1 - (DCosto / DPreCaj)) * 100;
                            }
                            else if (rb_pieza.Checked)
                            {
                                DCosto = DPreCom / ICanCom;
                                decimal DPrePie = decimal.Parse(articulo.PrecioCaja);
                                DDifCos = (1 - (DCosto / DPrePie)) * 100;
                            }

                            if (DDifCos < -6)
                            {
                                MessageBox.Show("El total sobre el factor es mayor que el del zorro.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (DDifCos > 6)
                            {
                                MessageBox.Show("El total sobre el factor es menor que el del zorro.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            VW_Tabla registro = new VW_Tabla();

                            registro.Codigo = articulo.Codigo;
                            registro.Clave = articulo.Art;
                            registro.Descripcion = articulo.Des1;
                            registro.TipoCompra = tipoCompra;
                            registro.Empaque = empaque;
                            registro.Comprado = decimal.Parse(cantidad);
                            //registro.PrecioUniCon = decimal.Parse(importe) / registro.Comprado;
                            registro.PrecioUniCon = decimal.Parse(importe);


                            if (articulo.Imp == "B")
                            {
                                //Para articulos sin impuestos
                                registro.Ieps = 0;
                                registro.Iva = 0;
                                registro.PrecioUniSin = registro.PrecioUniCon / registro.Comprado;
                                registro.TipoImpuesto = "B";
                            }
                            else
                            {
                                //sacamos los valores de los ipuestos
                                decimal iva = decimal.Parse(articulo.c_TasaOCuota_1);
                                decimal ieps = decimal.Parse(articulo.c_TasaOCuota_2);

                                //Validamos si desglosamos o calculamos
                                if (ckConImpuesto.Checked)
                                {
                                    //calular el iva
                                    if (iva > 0)
                                        registro.Iva = registro.PrecioUniCon - (registro.PrecioUniCon / (iva + 1));
                                    else
                                        registro.Iva = 0;
                                    registro.PrecioUniSin = registro.PrecioUniCon - registro.Iva;
                                    //calcular ieps
                                    if (ieps > 0)
                                        registro.Ieps = registro.PrecioUniSin - (registro.PrecioUniSin / (ieps + 1));
                                    else
                                        registro.Ieps = 0;
                                    registro.PrecioUniSin = (registro.PrecioUniSin - registro.Ieps) / registro.Comprado;
                                }
                                else
                                {
                                    //Guardamos el precio sin impuesto
                                    registro.PrecioUniSin = registro.PrecioUniCon / registro.Comprado;

                                    //En este caso primero calculamos ieps
                                    if (ieps > 0)
                                        registro.Ieps = (registro.PrecioUniCon * ieps);
                                    else
                                        registro.Ieps = 0;

                                    registro.PrecioUniCon = registro.PrecioUniCon + registro.Ieps;

                                    //calular el iva
                                    if (iva > 0)
                                        registro.Iva = registro.PrecioUniCon * iva;
                                    else
                                        registro.Iva = 0;


                                    registro.PrecioUniCon = registro.PrecioUniCon + registro.Iva;

                                }

                                //registro.TipoImpuesto = "F"; COMENTO JAVIER 29/12/23
                                registro.TipoImpuesto = articulo.Imp;
                            }



                            //registro.Iva = registro.Iva * registro.Comprado;
                            //registro.Ieps = registro.Ieps * registro.Comprado;

                            registro.Iva = registro.Iva;
                            registro.Ieps = registro.Ieps;

                            //registro.Total = decimal.Parse(importe);
                            registro.Total = registro.PrecioUniCon;

                            //Se agregaron estos registros by JC 17/01/2024
                            registro.p_des_pro_adi0 = articulo.des_pro_adi0;
                            registro.p_des_pro_adi1 = articulo.des_pro_adi1;
                            registro.p_des_pro_adi2 = articulo.des_pro_adi2;
                            registro.p_des_pro_adi3 = articulo.des_pro_adi3;

                            list_tabla.Add(registro);

                            ActualizarTablas();
                        }
                        else
                        {
                            MessageBox.Show("El artículo ingresado ya existe");
                            restablecerBusqueda();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Ingresa una clave de artículo valida.");
                        restablecerBusqueda();
                    }
                }
                else
                {
                    MessageBox.Show("Rellena todos los campos (" + datosValidados + ")");
                }
            }
            else
            {
                MessageBox.Show("Debes agregar una evidencia.");
            }

        }

        public bool existeArticulo(string clave)
        {
            if (list_tabla.Count > 0)
            {
                bool existe = false;
                for (int i = 0; i < list_tabla.Count; i++)
                {
                    if (list_tabla[i].Clave == clave)
                    {
                        existe = true;
                    }
                }

                return existe;
            }
            else
                return false;
        }

        public void ActualizarTablas(string strKeyEntrada = "")
        {
            list_cajas = new List<VW_Tabla>();
            list_piezas = new List<VW_Tabla>();

            VW_Tabla totalCajas = new VW_Tabla();
            VW_Tabla totalPiezas = new VW_Tabla();

            totalPiezas.Descripcion = "Subtotal Piezas";
            totalCajas.Descripcion = "Subtotal Cajas";

            decimal descuento = 0;
            decimal totalGeneral = 0;
            decimal totalIVA = 0;
            decimal totalIEPS = 0;
            decimal subtotal = 0;

            TxtDescuento.Text = TxtDescuento.Text + strKeyEntrada;
            if (TxtDescuento.Text.Trim() == "")
                descuento = 0;

            if (TxtDescuento.Text.Trim() != "")
            {
                try
                {
                    descuento = decimal.Parse(TxtDescuento.Text);
                }
                catch { }
            }

            foreach (VW_Tabla reg in list_tabla)
            {
                if (reg.Empaque == "Pieza")
                {
                    list_piezas.Add(reg);

                    totalPiezas.Comprado += reg.Comprado;
                    totalPiezas.PrecioUniSin += reg.PrecioUniSin;
                    totalPiezas.Ieps += reg.Ieps;
                    totalPiezas.Iva += reg.Iva;
                    totalPiezas.PrecioUniCon += reg.PrecioUniCon;
                    totalPiezas.Total += reg.Total;
                }
                else
                {
                    list_cajas.Add(reg);

                    totalCajas.Comprado += reg.Comprado;
                    totalCajas.PrecioUniSin += reg.PrecioUniSin;
                    totalCajas.Ieps += reg.Ieps;
                    totalCajas.Iva += reg.Iva;
                    totalCajas.PrecioUniCon += reg.PrecioUniCon;
                    totalCajas.Total += reg.Total;
                }

                totalGeneral += reg.Total;
                totalIVA += reg.Iva;
                totalIEPS += reg.Ieps;
            }
            subtotal = totalGeneral - totalIVA - totalIEPS;

            lb_total.Text = String.Format("{0:N2}", (totalGeneral - descuento));
            lb_Total_IVA.Text = String.Format("{0:N2}", totalIVA);
            lb_Total_IEPS.Text = String.Format("{0:N2}", totalIEPS);
            lb_subtotalCant.Text = String.Format("{0:N2}", subtotal);


            var bindCajas = new BindingList<VW_Tabla>(list_cajas);
            var bindPiezas = new BindingList<VW_Tabla>(list_piezas);

            dgv_cajas.DataSource = bindCajas;
            dgv_piezas.DataSource = bindPiezas;


            //ACTUALIZAR TOTALES
            List<VW_Tabla> list_total_cajas = new List<VW_Tabla>();
            List<VW_Tabla> list_total_piezas = new List<VW_Tabla>();

            list_total_cajas.Add(totalCajas);
            list_total_piezas.Add(totalPiezas);

            dgv_total_cajas.DataSource = list_total_cajas;
            dgv_total_piezas.DataSource = list_total_piezas;

            restablecerBusqueda();
        }

        public void restablecerBusqueda()
        {
            tb_importe.Text = "";
            tb_cantidad.Text = "";
            rb_pieza.Checked = false;
            rb_caja.Checked = false;
            rb_faltante.Checked = false;
            rb_chequeo.Checked = false;
            tb_descripcion.Text = "";
            tb_articulo.Text = "";
            tb_descripcion.Focus();


            dgv_cajas.ClearSelection();
            dgv_piezas.ClearSelection();
            dgv_total_cajas.ClearSelection();
            dgv_total_piezas.ClearSelection();

        }

        public string ValidaTipoCompra()
        {
            if (rb_chequeo.Checked == false && rb_faltante.Checked == false)
            {
                return "";
            }
            else
            {
                if (rb_chequeo.Checked)
                    return "Chequeo";
                else
                    return "Faltante";
            }
        }

        public string ValidaEmpaque()
        {
            if (rb_caja.Checked == false && rb_pieza.Checked == false)
            {
                return "";
            }
            else
            {
                if (rb_caja.Checked)
                    return "Caja";
                else
                    return "Pieza";
            }
        }

        public string ValidarDatos(List<string[]> lista)
        {
            string res = "";

            foreach (string[] dato in lista)
            {
                if (dato[0] == null || dato[0] == "")
                {
                    res += dato[1] + ",";
                }
            }

            if (res != "")
                res = res.Substring(0, res.Length - 1);

            return res;
        }

        private void rb_chequeo_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            //Despues de seleccionar el tipo de compra, ponemos el foco en tipo de empaque
            if (e.KeyData == Keys.Tab)
            {
                e.IsInputKey = true;
                rb_caja.Checked = true;
                rb_caja.Focus();
            }
        }

        private void rb_faltante_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            //Despues de seleccionar el tipo de compra, ponemos el foco en tipo de empaque
            if (e.KeyData == Keys.Tab)
            {
                e.IsInputKey = true;
                rb_caja.Checked = true;
                rb_caja.Focus();
            }
        }

        private void frm_comprasPlaza_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode.ToString() == "C")
            {
                if (list_cajas != null && list_cajas.Count > 0)
                {
                    dgv_cajas.Focus();
                }
            }
            if (e.Control && e.KeyCode.ToString() == "P")
            {
                if (list_piezas != null && list_piezas.Count > 0)
                {
                    dgv_piezas.Focus();
                }
            }
            if (e.Control && e.KeyCode.ToString() == "A")
            {
                tb_articulo.Focus();
            }
            if (e.Control && e.KeyCode.ToString() == "R")
            {
                if (blPermiteBotonRegistra)
                {
                    blPermiteBotonRegistra = false;
                    bt_aceptar.Enabled = false;
                    Refresh();
                    try
                    {
                        clickRegistrar();
                    }
                    catch { }
                    bt_aceptar.Enabled = true;
                    blPermiteBotonRegistra = true;
                    Refresh();
                }
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }

        }

        private void dgv_cajas_Leave(object sender, EventArgs e)
        {
            dgv_cajas.ClearSelection();
        }

        private void dgv_piezas_Leave(object sender, EventArgs e)
        {
            dgv_piezas.ClearSelection();
        }

        private void dgv_cajas_Enter(object sender, EventArgs e)
        {
            if (dgv_cajas.Rows.Count > 0)
            {
                dgv_cajas.Rows[0].Selected = true;
                dgv_cajas.CurrentCell = dgv_cajas[1, 0];
            }
        }

        private void dgv_piezas_Enter(object sender, EventArgs e)
        {
            if (dgv_piezas.Rows.Count > 0)
            {
                dgv_piezas.Rows[0].Selected = true;
                dgv_piezas.CurrentCell = dgv_piezas[1, 0];
            }
        }

        private void dgv_cajas_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            int index = (int)e.Row.Index;

            DataGridViewRow selectedRow = dgv_cajas.Rows[index];
            string clave = selectedRow.Cells["Clave"].Value.ToString();

            if (list_tabla.Count > 0)
            {
                int indice = -1;
                for (int i = 0; i < list_tabla.Count; i++)
                {
                    if (list_tabla[i].Clave == clave)
                    {
                        indice = i;
                        break;
                    }
                }

                if (indice != -1)
                {
                    list_tabla.RemoveAt(indice);
                }
            }
        }

        private void dgv_cajas_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            ActualizarTablas();
            tb_articulo.Focus();
        }

        private void dgv_piezas_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            ActualizarTablas();
            tb_articulo.Focus();
        }

        private void dgv_piezas_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            int index = (int)e.Row.Index;

            DataGridViewRow selectedRow = dgv_piezas.Rows[index];
            string clave = selectedRow.Cells["Clave"].Value.ToString();

            if (list_tabla.Count > 0)
            {
                int indice = -1;
                for (int i = 0; i < list_tabla.Count; i++)
                {
                    if (list_tabla[i].Clave == clave)
                    {
                        indice = i;
                        break;
                    }
                }

                if (indice != -1)
                {
                    list_tabla.RemoveAt(indice);
                }
            }
        }

        private void bt_cancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_comprasPlaza_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void bt_aceptar_Click(object sender, EventArgs e)
        {
            if (blPermiteBotonRegistra)
            {
                blPermiteBotonRegistra = false;
                bt_aceptar.Enabled = false;
                Refresh();
                try
                {
                    string STipCom = "";
                    string SProveedor = CbProveedor.Text.Trim().ToUpper();

                    if (SProveedor.Contains("AMBIGUA"))
                    {
                        PnlTitulares.BringToFront();
                        PnlTitulares.Visible = true;
                    }
                    else
                    {
                        clickRegistrar();
                    }

                }
                catch { }
                bt_aceptar.Enabled = true;
                blPermiteBotonRegistra = true;
                Refresh();
            }
        }

        private void clickRegistrar()
        {

            _IFolSel = 0;
            _SAlmSel = "";

            List<string[]> datos = new List<string[]>();
            decimal DPorDescuento = 0;

            this.Cursor = Cursors.WaitCursor;
            //if (validaProveedor(tb_Proveedor.Text))
            if (CbProveedor.SelectedIndex > -1)
            {
                //COMENTADO 18SEP2024
                //string[] prov = tb_Proveedor.Text.Split('-');

                string almacen = lb_almacen.Text;
                //COMENTADO 18SEP2024
                //string proveedor = prov[0].PadLeft(9, '0');
                string proveedor = CbProveedor.SelectedValue.ToString().Trim().PadLeft(9, '0');
                string competencia = cb_competencia.SelectedValue.ToString();
                string suc_competencia = cb_competencia.SelectedValue.ToString();
                string comprobante = cb_comprobante.SelectedValue.ToString();

                string numero = tb_no_comprobante.Text;

                DataTable dt_ExisteFolio = getData.Recupera_ExistenciaFolio(numero.PadLeft(9, '0'), proveedor);
                int intExisteFolio = 0;

                try
                {
                    intExisteFolio = int.Parse(dt_ExisteFolio.Rows[0][0].ToString().Trim());
                }
                catch { }

                if (intExisteFolio > 0)
                {
                    MessageBox.Show("El comprobante " + numero.PadLeft(9, '0') + " del proveedor " + proveedor + " ya se encuentra registrado.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!string.IsNullOrEmpty(TxtDescuento.Text.Trim()))
                {
                    DPorDescuento = decimal.Parse(TxtDescuento.Text.Trim());
                }

                //COMENTADO 18SEP2024
                //string proveedorDes = prov[1];
                string proveedorDes = CbProveedor.Text.Trim();

                datos.Add(new string[] { proveedor, "Proveedor" });
                datos.Add(new string[] { competencia, "Competencia" });
                datos.Add(new string[] { suc_competencia, "Sucursal Competencia" });
                datos.Add(new string[] { comprobante, "Tipo Comprobante" });
                datos.Add(new string[] { numero, "Numero Comprobante" });
                datos.Add(new string[] { _file64, "Evidencia" });

                if (list_tabla != null && list_tabla.Count > 0)
                {
                    string validar = ValidarDatos(datos);

                    if (validar == "")
                    {
                        Respuesta res = Repository.addComprasPlaza(almacen, proveedor, suc_competencia, comprobante, numero, _fileExtension, ControlInterfaz.UsuarioNomCto.Trim(), list_tabla, DPorDescuento);

                        if (res.estatus == Estatus.Correcto)
                        {
                            string[] ingresado = res.mensaje.Split('|');

                            if (ingresado[0] == "1")
                            {
                                _IFolSel = int.Parse(ingresado[1]);
                                _SAlmSel = almacen;

                                DialogResult DResMsj = MessageBox.Show("¿Recibiste algún tipo de promoción?", "Compras plaza", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                                if (DResMsj == DialogResult.Yes)
                                {
                                    if (GrdPromocion.Rows.Count > 0)
                                        GrdPromocion.Rows.Clear();
                                    _FrmPromo.Controls.Add(PnlPromocion);
                                    PnlPromocion.Visible = true;
                                    PnlPromocion.Dock = DockStyle.Fill;
                                    chk_Catalogado.Checked = false;
                                    chk_Catalogado.Text = "No";
                                    TxtDescripcion.Focus();
                                    _FrmPromo.StartPosition = FormStartPosition.CenterScreen;
                                    _FrmPromo.ShowDialog();
                                }

                                DataSet resMerk = new DataSet();

                                //Solo si vienen CAJAS AGREGA O.C. by JC 05062024
                                resMerk = Repository.addMerksys(ingresado[1], almacen, proveedor, ControlInterfaz.UsuarioNomCto.Trim(),
                                                    ControlInterfaz.UsuarioClave.Trim(), comprobante, numero, list_tabla);

                                if (resMerk.Tables.Count > 0)
                                {
                                    if (resMerk.Tables[0].Rows.Count > 0)
                                    {
                                        if (resMerk.Tables[0].Rows[0][0].ToString().Trim().ToUpper().Contains("ERROR DURANTE EL PROCESO"))
                                        {
                                            MessageBox.Show(resMerk.Tables[0].Rows[0][0].ToString().ToUpper(), ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                        else
                                        {
                                            try
                                            {
                                                try
                                                {
                                                    //Mandamos impresiones de EPROMO
                                                    if (resMerk.Tables[0].Rows[0][10].ToString().Trim() != "")
                                                    {
                                                        Thread.Sleep(SegundosEspera);
                                                        PDF_Mov_Inv pDF_Mov_Inv = new PDF_Mov_Inv();
                                                        pDF_Mov_Inv.ExportarPDF(resMerk.Tables[0].Rows[0][10].ToString().Trim(), "GZA", almacen, almacen + "V", proveedorDes);
                                                    }
                                                }
                                                catch (Exception erPDFs_01)
                                                {
                                                    getData.InsertaLog("Genera PDFs EPROMO", erPDFs_01.Message.ToString().Replace("'", ""));
                                                }

                                                try
                                                {
                                                    //Mandamos impresiones de PIEZAS
                                                    if (list_piezas.Count > 0)
                                                    {
                                                        Thread.Sleep(SegundosEspera);
                                                        PDF_ComprasPlazaPza PDFexp = new PDF_ComprasPlazaPza();
                                                        //PDF_ComprasPlaza PDFexp = new PDF_ComprasPlaza();
                                                        PDFexp.ExportarPDF(resMerk.Tables[0].Rows[0][9].ToString().Trim(), "", DateTime.Now.ToString("dd/MM/yyyy"), list_piezas, "", comprobante, proveedorDes, ingresado[1]);
                                                        //PDFexp.ExportarPDF(ingresado[1], "", DateTime.Now.ToString("dd/MM/yyyy"), list_piezas, "", comprobante, proveedor + "-" + proveedorDes);
                                                    }
                                                }
                                                catch (Exception erPDFs_01)
                                                {
                                                    getData.InsertaLog("Genera PDFs PIEZAS", erPDFs_01.Message.ToString().Replace("'", ""));
                                                }

                                                try
                                                {
                                                    //Mandamos impresiones de CAJAS
                                                    if (list_cajas.Count > 0)
                                                    {
                                                        string ingresadoMerk = resMerk.Tables[0].Rows[0][6].ToString().Trim().ToUpper();
                                                        if (ingresadoMerk != "")
                                                        {
                                                            Thread.Sleep(SegundosEspera);
                                                            PDF_ComprasPlazaCaja PDFcaja = new PDF_ComprasPlazaCaja();
                                                            PDFcaja.ExportarPDF(ingresado[1], proveedor, proveedorDes, numero, "", DateTime.Now.ToString("dd/MM/yyyy"), list_cajas, ingresadoMerk);
                                                        }
                                                        else
                                                        {
                                                            MessageBox.Show("Error al guardar el registro en Merksys: " + ingresadoMerk, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        }
                                                    }
                                                }
                                                catch (Exception erPDFs_01)
                                                {
                                                    getData.InsertaLog("Genera PDFs CAJAS", erPDFs_01.Message.ToString().Replace("'", ""));
                                                }

                                                _fileName = almacen + "_" + ingresado[1] + "_" + numero + _fileExtension;

                                                try
                                                {
                                                    guardarEvidencia(ingresado[1], almacen, numero);
                                                }
                                                catch (Exception CargaCentral)
                                                {
                                                    getData.InsertaLog("Guardado de evidencia", CargaCentral.Message.ToString().Replace("'", ""));
                                                }

                                                try
                                                {
                                                    //****IMPORTANTE 2024-06-05 Se inabilito JC envio de informacion a servidor central
                                                    enviarCentralizado(ingresado[1]);
                                                }
                                                catch (Exception CargaCentral)
                                                {
                                                    getData.InsertaLog("Inserción en Central", CargaCentral.Message.ToString().Replace("'", ""));
                                                }
                                            }
                                            catch (Exception erPDFs)
                                            {
                                                getData.InsertaLog("Genera PDFs", erPDFs.Message.ToString().Replace("'", ""));
                                            }
                                            finally
                                            {
                                                finalizar();
                                            }

                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error al guardar la compra: " + ingresado[1], ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Error al guardar la compra: " + res.mensaje, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                        MessageBox.Show("Rellena todos los campos (" + validar + ")", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Debe agregar artículos para poder guardar la información", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("El proveedor no existe.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.Cursor = Cursors.Default;


        }

        private void enviarCentralizado(string idCompra)
        {
            Respuesta resHdr = Repository.getComprasHdrApi(idCompra);
            Respuesta resDet = Repository.getComprasDetApi(idCompra);

            List<VW_Header> header = JsonConvert.DeserializeObject<List<VW_Header>>(resHdr.mensaje);
            //List<VW_Detalle> detalle = JsonConvert.DeserializeObject<List<VW_Detalle>>(resDet.mensaje);

            string jsonHdr = JsonConvert.SerializeObject(header[0]);

            object jJson = new
            {
                jsonHeader = jsonHdr,
                jsonDetalle = resDet.mensaje,
                strArc = _file64
            };

            Respuesta resApi = Repository.PostCompra(jJson);
        }

        private void finalizar()
        {
            if (MessageBox.Show("La información ha sido guardado correctamente", "Confirmar", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
            {

                list_tabla.Clear();
                list_cajas.Clear();
                list_piezas.Clear();

                dgv_cajas.DataSource = list_tabla;
                dgv_piezas.DataSource = list_tabla;

                dgv_total_cajas.DataSource = list_tabla;
                dgv_total_piezas.DataSource = list_tabla;

                tb_importe.Text = "";
                tb_cantidad.Text = "";
                rb_pieza.Checked = false;
                rb_caja.Checked = false;
                rb_faltante.Checked = false;
                rb_chequeo.Checked = false;
                tb_descripcion.Text = "";
                tb_articulo.Text = "";
                tb_no_comprobante.Text = "";
                cb_comprobante.SelectedIndex = 0;
                cb_competencia.SelectedIndex = 0;
                //COMENTADO 18SEP2024
                //tb_Proveedor.Text = "";
                CbProveedor.Text = "";
                CbProveedor.SelectedIndex = -1;

                _file64 = "";
                lb_adjuntar.Text = "Adjuntar archivo";

                dgv_cajas.ClearSelection();
                dgv_piezas.ClearSelection();
                dgv_total_cajas.ClearSelection();
                dgv_total_piezas.ClearSelection();

                lb_total.Text = "0.00";
                lb_Total_IVA.Text = "0.00";
                lb_Total_IEPS.Text = "0.00";
                lb_subtotalCant.Text = "0.00";
                ckConImpuesto.Checked = true;
                //COMENTADO 18SEP2024
                //tb_Proveedor.Focus();

                TxtDescuento.Text = "";
                CbProveedor.Focus();

                PnlTitulares.Visible = false;
                GrdTitulares.Rows.Clear();

                _idChequeo = "";
                rb_chequeo.Enabled = true;
                rb_faltante.Enabled = true;
                _listEvidencias = null;
            }
        }

        private void guardarEvidencia(string id_compra, string almacen, string no_comprobante)
        {
            try
            {
                string folder = ConfigurationManager.AppSettings["RUTA_EVIDENCIAS"].ToString();
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string rutaArchivo = ConfigurationManager.AppSettings["RUTA_EVIDENCIAS"].ToString() + "\\" + _fileName;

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
                            MessageBox.Show("No se pudo guardar el archivo después de varios intentos 1.");
                            return;
                        }
                    }
                }

                if (!archivoGuardado)
                {
                    MessageBox.Show("No se pudo guardar el archivo después de varios intentos 2.");
                    return;
                }

                try
                {
                    String strRutaServer = Application.StartupPath + "\\Evidencias\\" + _fileName;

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

                //QUITAR POR API JC
                Respuesta resServidor = Repository.addEvidenciaServidor(_file64, _fileName, id_compra, almacen, no_comprobante);
                if (resServidor.estatus != Estatus.Correcto)
                {
                    MessageBox.Show("Ocurrió un error al guardar la evidencia en oficina: " + resServidor.mensaje);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Ocurrió un error al guardar la evidencia localmente: " + e.Message);
            }
        }


        public string getProveedor(string descripcion)
        {
            string encontrado = "";
            if (_list_proveedores != null && _list_proveedores.Count > 0)
            {
                foreach (VW_ClaveValor item in _list_proveedores)
                {
                    if (item.Valor == descripcion)
                    {
                        encontrado = item.Clave;
                    }
                }
            }

            return encontrado;
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void bt_adjuntar_Click(object sender, EventArgs e)
        {
            string almacen = lb_almacen.Text;
            //Aqui necesitamos validar
            //COMENTADO 18SEP2024
            //if (tb_Proveedor == null || tb_Proveedor.Text == "")
            //{
            //    MessageBox.Show("Favor de capturar el proveedor", "Compra directa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    tb_Proveedor.Focus();
            //    return;
            //}

            if (CbProveedor.SelectedIndex <= -1)
            {
                MessageBox.Show("Favor de capturar el proveedor", "Compra directa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CbProveedor.Focus();
                return;
            }

            //COMENTADO 18SEP2024
            //string[] prov = tb_Proveedor.Text.Split('-');

            //if (prov.Length == 1)
            //{
            //    MessageBox.Show("Favor de seleccionar el proveedor", "Compra directa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    //COMENTADO 18SEP2024
            //    //tb_Proveedor.Focus();
            //    //tb_Proveedor.SelectAll();

            //    CbProveedor.Focus();
            //    CbProveedor.SelectAll();
            //    return;
            //}

            //COMENTADO 18SEP2024
            //string proveedor = prov[0].PadLeft(9, '0');
            //string proveedorDesc = prov[1];

            string proveedor = CbProveedor.SelectedValue.ToString().Trim().PadLeft(9, '0');
            string proveedorDesc = CbProveedor.Text.Trim();

            //si no han capturado el No. de factura regresamos el focus
            if (tb_no_comprobante.Text.Trim() == "")
            {
                tb_no_comprobante.Focus();
                return;
            }

            //COMENTADO 18SEP2024
            //if (validaProveedor(tb_Proveedor.Text))
            if (CbProveedor.SelectedIndex > -1)
            {
                string comprobante = cb_comprobante.SelectedValue.ToString();
                string numero = tb_no_comprobante.Text;

                Respuesta res = Repository.getFolioProveedor(almacen, numero, proveedor, comprobante);

                if (res.estatus == Estatus.Correcto)
                {
                    int folio = int.Parse(res.mensaje);
                    if (folio > 0)
                    {
                        MessageBox.Show("El comprobante " + numero + " del proveedor: " + proveedorDesc + " ya se encuentra registrado", "Compra directa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tb_no_comprobante.Focus();
                        //COMENTADO 18SEP2024
                        //tb_Proveedor.SelectAll();

                        CbProveedor.SelectAll();
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Error al guardar el registro: " + res.mensaje);
                    return;
                }


                OpenFileDialog openFileDialog1 = new OpenFileDialog();

                //openFileDialog1.Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.BMP;*.JPG;*.JPEG;*.PNG|PDF Files|*.pdf";
                openFileDialog1.Filter = "PDF Files (*.pdf)|*.PDF|Image Files|*.BMP;*.JPG;*.JPEG;*.PNG";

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
                        validaEvidencia = true;

                        tb_descripcion.Focus();

                    }
                    catch (Exception exc)
                    {
                        MessageBox.Show("Error al adjuntar archivo: " + exc.Message);
                        _file64 = "";
                        lb_adjuntar.Text = "Adjuntar archivo";
                    }
                }
            }
            else
            {
                MessageBox.Show("El proveedor no existe.");
                return;
            }


        }

        private bool validaProveedor(string pr)
        {
            string[] prov = pr.Split('-');
            string proveedor = "";
            string proveedorDesc = "";

            if (prov.Length == 2)
            {
                proveedor = prov[0].PadLeft(9, '0');
                proveedorDesc = prov[1];
            }
            else
            {
                proveedor = ""; // Si decides usar todo el string como proveedor
                proveedorDesc = ""; // O asignar un valor predeterminado
            }

            var proveedorExistente = _list_proveedores.FirstOrDefault(p => p.Clave == proveedor && p.Valor == proveedorDesc);

            if (proveedorExistente != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //COMENTADO 18SEP2024
        //private void tb_Proveedor_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode.Equals(Keys.Enter))
        //    {
        //        // Asegúrate de que se ha seleccionado un valor del autocompletado
        //        //COMENTADO 18SEP2024
        //        //if (tb_Proveedor.AutoCompleteCustomSource.Contains(tb_Proveedor.Text))
        //        if (CbProveedor.SelectedIndex > -1)
        //        {
        //            // Aquí puedes realizar la acción que necesitas, como seleccionar un valor en el ComboBox
        //            // o invocar un método asociado al ComboBox
        //            cb_competencia.Focus();  // Enfocar el ComboBox
        //                                     // Puedes invocar el evento Click del ComboBox si es necesario
        //            cb_competencia.DroppedDown = true;  // Desplegar el ComboBox
        //        }
        //    }
        //}

        private void CbProveedor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                // Asegúrate de que se ha seleccionado un valor del autocompletado
                //COMENTADO 18SEP2024
                //if (tb_Proveedor.AutoCompleteCustomSource.Contains(tb_Proveedor.Text))
                if (CbProveedor.SelectedIndex > -1)
                {
                    // Aquí puedes realizar la acción que necesitas, como seleccionar un valor en el ComboBox
                    // o invocar un método asociado al ComboBox
                    cb_competencia.Focus();  // Enfocar el ComboBox
                                             // Puedes invocar el evento Click del ComboBox si es necesario
                    cb_competencia.DroppedDown = true;  // Desplegar el ComboBox
                }
            }
        }

        private void tb_cantidad_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifica si la tecla presionada es Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Enfoca el textbox tb_importe
                tb_importe.Focus();

                // Evita que el sonido de "ding" se reproduzca
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void tb_importe_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifica si la tecla presionada es Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Simula un clic en el botón bt_agregar
                bt_agregar.PerformClick();

                // Evita que el sonido de "ding" se reproduzca
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CargaDatosAlternos(string SDesPro)
        {
            GrdProductos.DataSource = null;
            DataTable DtDat = new DataTable();
            Repository ObjRep = new Repository();

            DtDat = getData.GetArticulosDT(ControlInterfaz.Almacen, SDesPro);

            if (DtDat == null || DtDat.Rows.Count <= 0) { return; }

            DtDat = DtDat.DefaultView.ToTable(true, "Art", "Des1");
            DtDat.DefaultView.Sort = "Art";
            DtDat = DtDat.DefaultView.ToTable();

            GrdProductos.DataSource = DtDat;

            GrdProductos.ReadOnly = true;
            GrdProductos.Columns["Art"].Width = 70;
            GrdProductos.Columns["Des1"].Width = 300;

            PnlProductos.BringToFront();
            PnlProductos.Visible = true;
            GrdProductos.Focus();
        }

        private void GrdProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= -1 | e.ColumnIndex <= -1) { return; }

            tb_descripcion.Text = GrdProductos.Rows[e.RowIndex].Cells["Des1"].Value.ToString().Trim();
            tb_articulo.Text = GrdProductos.Rows[e.RowIndex].Cells["Art"].Value.ToString().Trim();
            button1.PerformClick();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PnlProductos.Visible = false;
        }

        private void GrdProductos_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                _IRow = e.RowIndex;
                _ICol = e.ColumnIndex;
            }
            catch (Exception ex)
            {

            }
        }

        private void GrdProductos_KeyDown(object sender, KeyEventArgs e)
        {
            if (_IRow <= -1 | _ICol <= -1) { return; }

            if (e.KeyCode == Keys.Enter)
            {
                tb_descripcion.Text = GrdProductos.Rows[_IRow].Cells["Des1"].Value.ToString().Trim();
                tb_articulo.Text = GrdProductos.Rows[_IRow].Cells["Art"].Value.ToString().Trim();
                button1.PerformClick();
            }
        }

        private void tb_no_comprobante_Leave(object sender, EventArgs e)
        {
            //Validamos que no pogan 0
            string comprobante = tb_no_comprobante.Text.Trim().PadLeft(9, '0');
            if (comprobante == "000000000")
            { tb_no_comprobante.Text = ""; }
            else
            { tb_no_comprobante.Text = comprobante; }

        }

        private void tb_descripcion_Enter(object sender, EventArgs e)
        {
            if (tb_no_comprobante.Text.Trim() == "")
                tb_no_comprobante.Focus();
        }

        private void tb_articulo_Enter(object sender, EventArgs e)
        {
            if (tb_no_comprobante.Text.Trim() == "")
                tb_no_comprobante.Focus();
        }

        private void TxtDescuento_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtDescripcion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                tb_descripcion_buscarPromo("enter");
            }
        }

        private void TxtDescripcion_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.Tab)
            {
                e.IsInputKey = true;
                tb_descripcion_buscarPromo("tab");
            }
        }

        private void TxtArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                tb_articulo_buscarPromo("enter");
            }
        }

        private void TxtArticulo_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.Tab)
            {
                e.IsInputKey = true;
                tb_articulo_buscarPromo("tab");
            }
        }

        private void TxtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void AgregarPromocion()
        {
            if (string.IsNullOrEmpty(TxtDescripcion.Text))
            {
                MessageBox.Show("Debe capturar una descripción.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TxtDescripcion.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TxtArticulo.Text))
            {
                MessageBox.Show("Debe capturar un artículo.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TxtArticulo.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TxtCantidad.Text))
            {
                MessageBox.Show("Debe capturar una cantidad.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TxtCantidad.Focus();
                return;
            }

            string SDesPro = TxtDescripcion.Text.Trim();
            string SArtPro = TxtArticulo.Text.Trim();
            int ICanPro = int.Parse(TxtCantidad.Text.ToString().Trim());
            int ICatPro = 0;
            string SCatPro = "";

            if (chk_Catalogado.Checked)
                SCatPro = "Si";
            else
                SCatPro = "No";

            GrdPromocion.Rows.Add(SDesPro, SArtPro, ICanPro, SCatPro);

            TxtDescripcion.Text = "";
            TxtArticulo.Text = "";
            TxtCantidad.Text = "";
            chk_Catalogado.Checked = false;
        }

        private void RegistraPromocion(int Folio, string SAlm)
        {
            if (GrdPromocion.Rows.Count <= 0)
            {
                MessageBox.Show("Debe agregar al menos una promoción.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int IReg = 0;
            Repository rp = new Repository();
            string SDesPro = "";
            string SCvePro = "";
            int ICanPro = 0;
            int ICatPro = 0;
            string SCatPro = "";
            for (int IRow = 0; IRow <= GrdPromocion.Rows.Count - 1; IRow++)
            {
                SDesPro = GrdPromocion.Rows[IRow].Cells["Descripcion"].Value.ToString().ToUpper().Replace("'", "").Trim();
                SCvePro = GrdPromocion.Rows[IRow].Cells["Articulo"].Value.ToString().ToUpper().Replace("'", "").Trim();
                ICanPro = int.Parse(GrdPromocion.Rows[IRow].Cells["Cantidad"].Value.ToString());
                SCatPro = GrdPromocion.Rows[IRow].Cells["Catalogado"].Value.ToString().ToUpper().Trim();
                if (SCatPro == "SI")
                    ICatPro = 1;
                else
                    ICatPro = 0;

                IReg = rp.InsPromocion(Folio, SAlm, SDesPro, ICanPro, ICatPro, SCvePro);
                if (IReg <= 0)
                {
                    MessageBox.Show("No fue posible registrar el producto: " + SCvePro + ".", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            MessageBox.Show("Se registró de forma correcta la promoción", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _IFolSel = 0;
            _SAlmSel = "";
        }

        private void BtnAgregaPromo_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                AgregarPromocion();
                TxtCantidad.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim());
                TxtDescripcion.Focus();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnRegistrarPromo_Click(object sender, EventArgs e)
        {
            if (GrdPromocion.Rows.Count > 0)
            {
                if (MessageBox.Show("¿Seguro registrar los productos?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        Cursor = Cursors.WaitCursor;
                        RegistraPromocion(_IFolSel, _SAlmSel);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message.Trim(), "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                        _FrmPromo.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Debe agregar al menos una promoción.", "Compras plaza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PnlPromocion.Visible = false;
        }

        private void chk_Catalogado_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_Catalogado.Checked)
                chk_Catalogado.Text = "Si";
            else if (!chk_Catalogado.Checked)
                chk_Catalogado.Text = "No";
        }

        private void TxtDescuento_TextChanged(object sender, EventArgs e)
        {
            decimal totalIVA = 0;
            decimal totalIEPS = 0;
            decimal subtotal = 0;
            decimal descuento = 0;
            decimal total = 0;

            try { subtotal = decimal.Parse(lb_subtotalCant.Text); } catch { }
            try { totalIVA = decimal.Parse(lb_Total_IVA.Text); } catch { }
            try { totalIEPS = decimal.Parse(lb_Total_IEPS.Text); } catch { }
            try { total = decimal.Parse(lb_total.Text); } catch { }

            if (TxtDescuento.Text.Trim() == "")
                descuento = 0;

            if (TxtDescuento.Text.Trim() != "")
            {
                try
                {
                    descuento = decimal.Parse(TxtDescuento.Text);
                }
                catch { }
            }

            lb_total.Text = String.Format("{0:N2}", subtotal + totalIEPS + totalIVA - descuento);
        }

        private void rb_caja_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rb_pieza_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void evento_rb_pieza_caja()
        {
            string strCadenaCantidad = tb_cantidad.Text.Trim();

            if (strCadenaCantidad.Length > 0)
            {
                if (rb_caja.Checked)
                {
                    string[] strCantidadParse = strCadenaCantidad.Split('.');
                    tb_cantidad.Text = strCantidadParse[0];
                }
            }
        }

        private void tb_articulo_TextChanged(object sender, EventArgs e)
        {
            tb_cantidad.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            frm_chequeo form = new frm_chequeo();

            if (form.ShowDialog() == DialogResult.OK) // Espera a que el usuario interactúe
            {
                string id_chequeo = form.id_chequeo;
                procesoDescarga(id_chequeo);
            }
        }

        private void procesoDescarga(string id_chequeo)
        {
            try
            {
                //Ejecutamos peticion al API para validar el chequeo
                Respuesta resValidar = Repository.ValidarChequeo(id_chequeo);
                int canArticulos;

                //Validamos que se reciba en el mensaje la cantidad de articulos del detalle del chequeo
                if (resValidar.estatus == Estatus.Correcto)
                {
                    bool esInt = int.TryParse(resValidar.mensaje, out canArticulos);

                    if (!esInt)
                    {
                        MessageBox.Show(resValidar.mensaje, "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show(resValidar.mensaje, "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                //Se consume servicio para descargar el hdr y detalle del chequeo 
                Respuesta resDescargar = Repository.DescargarChequeo(id_chequeo);

                if (resDescargar.estatus != Estatus.Correcto)
                {
                    MessageBox.Show("No se pudo descargar el detalle del chequeo: " + resValidar.mensaje, "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                //CONVERTIMOS A INFORMACION DEL JSON A UN JObject PARA PODER OBTENER SUS PROPIEDADES SIN CREAR UNA CLASE ESPECIFICA
                JObject jsonObj = JObject.Parse(resDescargar.mensaje);

                // Obtiene los valores del objeto
                string jsonTablas = jsonObj["tablas"].ToString();
                string jsonEvidencias = jsonObj["evidencias"].ToString();

                //Convertimos la información obtenida en un dataset
                DataSet dataSet = JsonConvert.DeserializeObject<DataSet>(jsonTablas);
                _listEvidencias = JsonConvert.DeserializeObject<List<VM_Evidencias>>(jsonEvidencias);

                if (dataSet != null)
                {
                    Respuesta resAgregar = Repository.AgregaChequeo(id_chequeo, dataSet);

                    if (resAgregar.estatus == Estatus.Correcto && resAgregar.mensaje == "1")
                    {
                        StringBuilder strMensaje = new StringBuilder();
                        int contador = 0;
                        foreach (DataRow row in dataSet.Tables[1].Rows)
                        {
                            string clave = row[1].ToString();
                            string importe = row[2].ToString();
                            string cantidad = row[13].ToString();
                            string tipoEmp = row[9].ToString();

                            string mensaje = agregarArticulo(clave, importe, cantidad, tipoEmp);
                            string[] strSplit = mensaje.Split('|');

                            if (strSplit[0] == "1")
                            {
                                if (strSplit[1] != "1")
                                    strMensaje.AppendLine(strSplit[1]);

                                contador++;
                            }
                            else
                            {
                                strMensaje.AppendLine(strSplit[1]);
                            }
                        }

                        if (string.IsNullOrEmpty(strMensaje.ToString()))
                        {
                            MessageBox.Show("Información agregada correctamente", "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Algunos artículos tuvieron incidencias: \n\n" + strMensaje, "CP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        restablecerBusqueda();
                        ActualizarTablas();

                        if (contador > 0)
                        {
                            _idChequeo = id_chequeo;

                            rb_chequeo.Checked = true;
                            rb_faltante.Checked = false;

                            rb_chequeo.Enabled = false;
                            rb_faltante.Enabled = false;

                            if (_listEvidencias != null && _listEvidencias.Count > 0)
                            {
                                _file64 = _listEvidencias[0].Archivo64;
                                _fileName = _listEvidencias[0].Nombre;
                                _fileExtension = _listEvidencias[0].Nombre.Split('.')[1];

                                lb_adjuntar.Text = _fileName;
                                validaEvidencia = true;
                                tb_descripcion.Focus();
                            }
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un error al descargar la información de VIZOR: " + ex.Message, "CP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private string agregarArticulo(string clave, string importe, string cantidad, string tipoEmp)
        {
            VW_Articulos articulo = getArticulo(clave, "clave");

            if (articulo != null)
            {
                string tipoCompra = "Chequeo";
                string empaque = tipoEmp == "E" ? "Pieza" : "Caja";

                if (!existeArticulo(clave))
                {
                    string mensaje = "1";

                    decimal DPreCom = decimal.Parse(importe);
                    decimal ICanCom = decimal.Parse(cantidad);
                    int IFactor = int.Parse(articulo.FacCosto);
                    decimal DCosto = 0;
                    decimal DDifCos = 0;
                    if (empaque == "Caja")
                    {
                        DCosto = (DPreCom / ICanCom) / IFactor;
                        decimal DPreCaj = decimal.Parse(articulo.PrecioCaja) / IFactor;
                        DDifCos = (1 - (DCosto / DPreCaj)) * 100;
                    }
                    else if (empaque == "Pieza")
                    {
                        DCosto = DPreCom / ICanCom;
                        decimal DPrePie = decimal.Parse(articulo.PrecioCaja);
                        DDifCos = (1 - (DCosto / DPrePie)) * 100;
                    }

                    if (DDifCos < -6)
                    {
                        mensaje = $@"{articulo.Art} - El total sobre el factor es mayor que el del zorro.";
                    }
                    else if (DDifCos > 6)
                    {
                        mensaje = $@"{articulo.Art} - El total sobre el factor es menor que el del zorro.";
                    }

                    VW_Tabla registro = new VW_Tabla();

                    registro.Codigo = articulo.Codigo;
                    registro.Clave = articulo.Art;
                    registro.Descripcion = articulo.Des1;
                    registro.TipoCompra = tipoCompra;
                    registro.Empaque = empaque;
                    registro.Comprado = decimal.Parse(cantidad);
                    registro.PrecioUniCon = decimal.Parse(importe);


                    if (articulo.Imp == "B")
                    {
                        //Para articulos sin impuestos
                        registro.Ieps = 0;
                        registro.Iva = 0;
                        registro.PrecioUniSin = registro.PrecioUniCon / registro.Comprado;
                        registro.TipoImpuesto = "B";
                    }
                    else
                    {
                        //sacamos los valores de los ipuestos
                        decimal iva = decimal.Parse(articulo.c_TasaOCuota_1);
                        decimal ieps = decimal.Parse(articulo.c_TasaOCuota_2);

                        //Validamos si desglosamos o calculamos
                        if (ckConImpuesto.Checked)
                        {
                            //calular el iva
                            if (iva > 0)
                                registro.Iva = registro.PrecioUniCon - (registro.PrecioUniCon / (iva + 1));
                            else
                                registro.Iva = 0;
                            registro.PrecioUniSin = registro.PrecioUniCon - registro.Iva;
                            //calcular ieps
                            if (ieps > 0)
                                registro.Ieps = registro.PrecioUniSin - (registro.PrecioUniSin / (ieps + 1));
                            else
                                registro.Ieps = 0;
                            registro.PrecioUniSin = (registro.PrecioUniSin - registro.Ieps) / registro.Comprado;
                        }
                        else
                        {
                            //Guardamos el precio sin impuesto
                            registro.PrecioUniSin = registro.PrecioUniCon / registro.Comprado;

                            //En este caso primero calculamos ieps
                            if (ieps > 0)
                                registro.Ieps = (registro.PrecioUniCon * ieps);
                            else
                                registro.Ieps = 0;

                            registro.PrecioUniCon = registro.PrecioUniCon + registro.Ieps;

                            //calular el iva
                            if (iva > 0)
                                registro.Iva = registro.PrecioUniCon * iva;
                            else
                                registro.Iva = 0;


                            registro.PrecioUniCon = registro.PrecioUniCon + registro.Iva;
                        }

                        //registro.TipoImpuesto = "F"; COMENTO JAVIER 29/12/23
                        registro.TipoImpuesto = articulo.Imp;
                    }

                    registro.Iva = registro.Iva;
                    registro.Ieps = registro.Ieps;

                    //registro.Total = decimal.Parse(importe);
                    registro.Total = registro.PrecioUniCon;

                    //Se agregaron estos registros by JC 17/01/2024
                    registro.p_des_pro_adi0 = articulo.des_pro_adi0;
                    registro.p_des_pro_adi1 = articulo.des_pro_adi1;
                    registro.p_des_pro_adi2 = articulo.des_pro_adi2;
                    registro.p_des_pro_adi3 = articulo.des_pro_adi3;

                    list_tabla.Add(registro);

                    return "1|" + mensaje;
                }
                else
                {
                    return $@"0|{articulo.Art} - Artículo ingresado ya existe";
                }
            }
            else
            {
                return $@"0|{clave} - Clave de artículo no encontrada.";
            }
        }


        private void BtnAgregaTitular_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                if (CbTitulares.SelectedIndex <= -1) { return; }

                GrdTitulares.Rows.Add(CbTitulares.SelectedValue.ToString().Trim(), CbTitulares.Text.Trim());


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim(), "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnRegCompra_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                if (GrdTitulares.Rows.Count <= 0)
                {
                    MessageBox.Show("Debe seleccionar al menos un titular.", "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }



                clickRegistrar(true);


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim(), "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            finally
            {

                Cursor = Cursors.Default;
            }
        }

        private void clickRegistrar(bool BTarjeta = false)
        {

            _IFolSel = 0;
            _SAlmSel = "";

            List<string[]> datos = new List<string[]>();
            decimal DPorDescuento = 0;

            this.Cursor = Cursors.WaitCursor;
            //if (validaProveedor(tb_Proveedor.Text))
            if (CbProveedor.SelectedIndex > -1)
            {
                //COMENTADO 18SEP2024
                //string[] prov = tb_Proveedor.Text.Split('-');

                string almacen = lb_almacen.Text;
                //COMENTADO 18SEP2024
                //string proveedor = prov[0].PadLeft(9, '0');
                string proveedor = CbProveedor.SelectedValue.ToString().Trim().PadLeft(9, '0');
                string competencia = cb_competencia.SelectedValue.ToString();
                string suc_competencia = cb_competencia.SelectedValue.ToString();
                string comprobante = cb_comprobante.SelectedValue.ToString();

                string numero = tb_no_comprobante.Text;

                DataTable dt_ExisteFolio = getData.Recupera_ExistenciaFolio(numero.PadLeft(9, '0'), proveedor);
                int intExisteFolio = 0;

                try
                {
                    intExisteFolio = int.Parse(dt_ExisteFolio.Rows[0][0].ToString().Trim());
                }
                catch { }

                if (intExisteFolio > 0)
                {
                    MessageBox.Show("El comprobante " + numero.PadLeft(9, '0') + " del proveedor " + proveedor + " ya se encuentra registrado.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!string.IsNullOrEmpty(TxtDescuento.Text.Trim()))
                {
                    DPorDescuento = decimal.Parse(TxtDescuento.Text.Trim());
                }

                //COMENTADO 18SEP2024
                //string proveedorDes = prov[1];
                string proveedorDes = CbProveedor.Text.Trim();

                datos.Add(new string[] { proveedor, "Proveedor" });
                datos.Add(new string[] { competencia, "Competencia" });
                datos.Add(new string[] { suc_competencia, "Sucursal Competencia" });
                datos.Add(new string[] { comprobante, "Tipo Comprobante" });
                datos.Add(new string[] { numero, "Numero Comprobante" });
                datos.Add(new string[] { _file64, "Evidencia" });

                if (list_tabla != null && list_tabla.Count > 0)
                {
                    string validar = ValidarDatos(datos);

                    if (validar == "")
                    {
                        Respuesta res = Repository.addComprasPlaza(almacen, proveedor, suc_competencia, comprobante, numero, _fileExtension, ControlInterfaz.UsuarioNomCto.Trim(), list_tabla, DPorDescuento);

                        if (res.estatus == Estatus.Correcto)
                        {
                            string[] ingresado = res.mensaje.Split('|');

                            if (ingresado[0] == "1")
                            {
                                _IFolSel = int.Parse(ingresado[1]);
                                _SAlmSel = almacen;

                                if (!string.IsNullOrEmpty(_idChequeo))
                                    actualizarVizor(_IFolSel, _SAlmSel, list_tabla);

                                DialogResult DResMsj = MessageBox.Show("¿Recibiste algún tipo de promoción?", "Compras plaza", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                                if (DResMsj == DialogResult.Yes)
                                {
                                    if (GrdPromocion.Rows.Count > 0)
                                        GrdPromocion.Rows.Clear();
                                    _FrmPromo.Controls.Add(PnlPromocion);
                                    PnlPromocion.Visible = true;
                                    PnlPromocion.Dock = DockStyle.Fill;
                                    chk_Catalogado.Checked = false;
                                    chk_Catalogado.Text = "No";
                                    TxtDescripcion.Focus();
                                    _FrmPromo.StartPosition = FormStartPosition.CenterScreen;
                                    _FrmPromo.ShowDialog();
                                }

                                //Se guardan los titulares
                                Repository rp = new Repository();
                                string SAfiliacion = "";
                                string SRSocial = "";
                                int IRegLoc = 0;
                                int IRegOf = 0;

                                if (BTarjeta & GrdTitulares.Rows.Count > 0)
                                {
                                    for (int IRow = 0; IRow <= GrdTitulares.Rows.Count - 1; IRow++)
                                    {
                                        SAfiliacion = GrdTitulares.Rows[IRow].Cells["tes_afiliacion"].Value.ToString().Trim();
                                        SRSocial = GrdTitulares.Rows[IRow].Cells["tes_razon_social"].Value.ToString().Trim();

                                        IRegLoc = rp.InsTitularCompra(1, int.Parse(SAfiliacion), SRSocial, _IFolSel, almacen);
                                        IRegOf = rp.InsTitularCompra(0, int.Parse(SAfiliacion), SRSocial, _IFolSel, almacen);
                                        if (IRegLoc == 0 | IRegOf == 0)
                                        {
                                            MessageBox.Show("No fue posible capturar el titular.", "CP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        }
                                    }
                                }

                                //Se agrega evidencia
                                int IReg = 0;
                                int IOfi = 0;

                                IReg = rp.InsEvidenciaCom(1, _IFolSel, almacen, _fileName);
                                if (IReg <= 0)
                                {
                                    MessageBox.Show("No fue posible hacer el registro de evidencia.", "CP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                if (IReg > 0)
                                {
                                    IOfi = rp.InsEvidenciaCom(0, _IFolSel, almacen, _fileName);
                                    if (IOfi <= 0)
                                    {
                                        MessageBox.Show("No fue posible hacer el registro de evidencia en oficina.", "CP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                }

                                DataSet resMerk = new DataSet();

                                //Solo si vienen CAJAS AGREGA O.C. by JC 05062024
                                resMerk = Repository.addMerksys(ingresado[1], almacen, proveedor, ControlInterfaz.UsuarioNomCto.Trim(),
                                                    ControlInterfaz.UsuarioClave.Trim(), comprobante, numero, list_tabla);

                                if (resMerk.Tables.Count > 0)
                                {
                                    if (resMerk.Tables[0].Rows.Count > 0)
                                    {
                                        if (resMerk.Tables[0].Rows[0][0].ToString().Trim().ToUpper().Contains("ERROR DURANTE EL PROCESO"))
                                        {
                                            MessageBox.Show(resMerk.Tables[0].Rows[0][0].ToString().ToUpper(), ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                        else
                                        {
                                            try
                                            {
                                                try
                                                {
                                                    //Mandamos impresiones de EPROMO
                                                    if (resMerk.Tables[0].Rows[0][10].ToString().Trim() != "")
                                                    {
                                                        Thread.Sleep(SegundosEspera);
                                                        PDF_Mov_Inv pDF_Mov_Inv = new PDF_Mov_Inv();
                                                        pDF_Mov_Inv.ExportarPDF(resMerk.Tables[0].Rows[0][10].ToString().Trim(), "GZA", almacen, almacen + "V", proveedorDes);
                                                    }
                                                }
                                                catch (Exception erPDFs_01)
                                                {
                                                    getData.InsertaLog("Genera PDFs EPROMO", erPDFs_01.Message.ToString().Replace("'", ""));
                                                }

                                                try
                                                {
                                                    //Mandamos impresiones de PIEZAS
                                                    if (list_piezas.Count > 0)
                                                    {
                                                        Thread.Sleep(SegundosEspera);
                                                        PDF_ComprasPlazaPza PDFexp = new PDF_ComprasPlazaPza();
                                                        //PDF_ComprasPlaza PDFexp = new PDF_ComprasPlaza();
                                                        PDFexp.ExportarPDF(resMerk.Tables[0].Rows[0][9].ToString().Trim(), "", DateTime.Now.ToString("dd/MM/yyyy"), list_piezas, "", comprobante, proveedorDes, ingresado[1]);
                                                        //PDFexp.ExportarPDF(ingresado[1], "", DateTime.Now.ToString("dd/MM/yyyy"), list_piezas, "", comprobante, proveedor + "-" + proveedorDes);
                                                    }
                                                }
                                                catch (Exception erPDFs_01)
                                                {
                                                    getData.InsertaLog("Genera PDFs PIEZAS", erPDFs_01.Message.ToString().Replace("'", ""));
                                                }

                                                try
                                                {
                                                    //Mandamos impresiones de CAJAS
                                                    if (list_cajas.Count > 0)
                                                    {
                                                        string ingresadoMerk = resMerk.Tables[0].Rows[0][6].ToString().Trim().ToUpper();
                                                        if (ingresadoMerk != "")
                                                        {
                                                            Thread.Sleep(SegundosEspera);
                                                            PDF_ComprasPlazaCaja PDFcaja = new PDF_ComprasPlazaCaja();
                                                            PDFcaja.ExportarPDF(ingresado[1], proveedor, proveedorDes, numero, "", DateTime.Now.ToString("dd/MM/yyyy"), list_cajas, ingresadoMerk);
                                                        }
                                                        else
                                                        {
                                                            MessageBox.Show("Error al guardar el registro en Merksys: " + ingresadoMerk, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        }
                                                    }
                                                }
                                                catch (Exception erPDFs_01)
                                                {
                                                    getData.InsertaLog("Genera PDFs CAJAS", erPDFs_01.Message.ToString().Replace("'", ""));
                                                }

                                                _fileName = almacen + "_" + ingresado[1] + "_" + numero + _fileExtension;

                                                try
                                                {
                                                    if (!string.IsNullOrEmpty(_idChequeo) && _listEvidencias != null && _listEvidencias.Count > 0)
                                                    {
                                                        foreach (VM_Evidencias e in _listEvidencias)
                                                        {
                                                            string nombre = almacen + "_" + ingresado[1] + "_" + e.Nombre;
                                                            guardarEvidencia(ingresado[1], almacen, numero, nombre, e.Archivo64);
                                                        }
                                                    }
                                                    else
                                                        guardarEvidencia(ingresado[1], almacen, numero, _fileName, _file64);
                                                }
                                                catch (Exception CargaCentral)
                                                {
                                                    getData.InsertaLog("Guardado de evidencia", CargaCentral.Message.ToString().Replace("'", ""));
                                                }

                                                try
                                                {
                                                    //****IMPORTANTE 2024-06-05 Se inabilito JC envio de informacion a servidor central
                                                    enviarCentralizado(ingresado[1]);
                                                }
                                                catch (Exception CargaCentral)
                                                {
                                                    getData.InsertaLog("Inserción en Central", CargaCentral.Message.ToString().Replace("'", ""));
                                                }
                                            }
                                            catch (Exception erPDFs)
                                            {
                                                getData.InsertaLog("Genera PDFs", erPDFs.Message.ToString().Replace("'", ""));
                                            }
                                            finally
                                            {
                                                finalizar();
                                            }

                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error al guardar la compra: " + ingresado[1], ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Error al guardar la compra: " + res.mensaje, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                        MessageBox.Show("Rellena todos los campos (" + validar + ")", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Debe agregar artículos para poder guardar la información", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("El proveedor no existe.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.Cursor = Cursors.Default;


        }

        private void actualizarVizor(int folioCP, string sucursal, List<VW_Tabla> list)
        {
            try
            {
                object jsonObj = new
                {
                    idChequeo = _idChequeo,
                    folio = folioCP.ToString(),
                    almacen = sucursal,
                    articulos = JsonConvert.SerializeObject(list)
                };

                string jsonString = JsonConvert.SerializeObject(jsonObj);

                Respuesta resLoc = Repository.UpdateChequeoLocal(_idChequeo, folioCP.ToString(), sucursal, list);

                Respuesta res = Repository.UpdateChequeo(jsonString);

                getData.InsertaLog("VIZOR", "PRECARGA", "CARGA DE ID_CHEQUEO: " + _idChequeo);

                if (res.mensaje != "1")
                {
                    MessageBox.Show("Ocurrio un error al actualizar la información de VIZOR ", "CP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (Exception e)
            {
                MessageBox.Show("Ocurrio un error al actualizar la información de VIZOR: " + e.Message, "CP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }


        private void guardarEvidencia(string id_compra, string almacen, string no_comprobante, string fileName, string file64)
        {
            try
            {
                string folder = ConfigurationManager.AppSettings["RUTA_EVIDENCIAS"].ToString();
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string rutaArchivo = ConfigurationManager.AppSettings["RUTA_EVIDENCIAS"].ToString() + "\\" + fileName;

                File.WriteAllBytes(rutaArchivo, Convert.FromBase64String(file64));

                try
                {
                    String strRutaServer = Application.StartupPath + "\\Evidencias\\" + fileName;

                    File.Copy(rutaArchivo, strRutaServer);
                }
                catch (Exception e)
                {
                    MessageBox.Show("Ocurrio un error al guardar la evidencia en sucursal: " + e.Message);
                }

                //QUITAR POR API JC
                Respuesta resServidor = Repository.addEvidenciaServidor(file64, fileName, id_compra, almacen, no_comprobante);
                if (resServidor.estatus != Estatus.Correcto)
                {
                    MessageBox.Show("Ocurrio un error al guardar la evidencia en oficina: " + resServidor.mensaje);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Ocurrio un error al guardar la evidencia localmente: " + e.Message);
            }
        }


        private void button2_Click_1(object sender, EventArgs e)
        {
            PnlTitulares.Visible = false;
        }

        private void GrdTitulares_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox)
            {
                TextBox textBox = e.Control as TextBox;

                // Suscribir al evento KeyPress
                textBox.KeyPress -= new KeyPressEventHandler(TextBox_KeyPress); // Asegurarse de no suscribirse múltiples veces
                textBox.KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
            }
        }

        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, tecla de retroceso (Backspace) y tecla de eliminar (Delete)
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete)
            {
                e.Handled = true; // Cancelar la entrada
            }
        }

    }
}