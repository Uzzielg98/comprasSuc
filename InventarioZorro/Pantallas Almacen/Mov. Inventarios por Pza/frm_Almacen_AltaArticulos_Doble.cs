using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ComprasPlaza
{
    public partial class frm_Almacen_AltaArticulos_Doble : Form
    {
        private static bool comboSelArt;
        private static bool comboSelArt_mov2;
        private static bool comboSelMotMov;
        private static bool comboSelMotMov_mov2;
        public bool guardar;
        public List<Articulos> listArt;
        public List<Articulos> listArt_mov2;
        public string strConsecCorig = "";
        public string strConsecCorig_mov_01 = "";
        private static string strAlmacen = "";
        private static string strSAlmOri = "";
        private static string strSAlmDes = "";
        private static string strTipoTransaccion;
        private static string strTipoTransaccion_mov2;
        private static string strTipoTransaccionCve;
        private static string strTipoTransaccionCve_mov2;
        private static string strTraspaso = "";
        private static string strComentario01 = "";
        private static string strComentario02 = "";

        public frm_Almacen_AltaArticulos_Doble(string strAlm, string strAlmOri, string strAlmDes, string strTipoTra, string strTipoTraCve, string strConsec_orig_base, string strComentarioEnt_01, string strComentarioEnt_02)
        {
            InitializeComponent();
            guardar = false;
            listArt = new List<Articulos>();
            listArt_mov2 = new List<Articulos>();
            strAlmacen = strAlm;
            strSAlmOri = strAlmOri;
            strSAlmDes = strAlmDes;
            strTipoTransaccion = strTipoTra;
            strTipoTransaccionCve = strTipoTraCve;
            strConsecCorig_mov_01 = strConsec_orig_base;
            strComentario01 = strComentarioEnt_01;
            strComentario02 = strComentarioEnt_02;
        }

        private void frm_Almacen_AltaArticulos_Doble_Load(object sender, EventArgs e)
        {
            lbl_focus.Text = "";
            colocarColumnas_GridArticulos();
            colocarColumnas_GridArticulos_mov2();

            lbNombreUsuario.Text = ControlInterfaz.UsuarioNombre;
            lbPuestoUsuario.Text = ControlInterfaz.UsuarioPuesto;
            lbl_Movimiento.Text = strTipoTransaccionCve;
            lbl_Movimiento_01.Text = strTipoTransaccionCve;
            lbl_Movimiento_descripcion_01.Text = getData.RegresaDatosTipoTra(lbl_Movimiento_01.Text);
            lbl_Movimiento_02.Text = "";
            DataSet dsContraPar = getData.Recupera_Contrapartida(strTipoTransaccionCve);
            if (dsContraPar.Tables.Count > 0)
            {
                if (dsContraPar.Tables[0].Rows.Count > 0)
                {
                    lbl_Movimiento_02.Text = dsContraPar.Tables[0].Rows[0]["contra_trf"].ToString().ToUpper().Trim();
                    lbl_Movimiento_descripcion_02.Text = getData.RegresaDatosTipoTra(lbl_Movimiento_02.Text);
                    strTipoTransaccionCve_mov2 = dsContraPar.Tables[0].Rows[0]["contra_trf"].ToString().ToUpper().Trim();
                }
            }
            lbl_alm.Text = strAlmacen.ToUpper();
            lbl_salm.Text = strSAlmOri.ToUpper();
            lbl_salm_d.Text = strSAlmDes.ToUpper();
            lbl_consec_orig.Text = strConsecCorig_mov_01;
            if (strConsecCorig_mov_01.Trim() == "")
                strTraspaso = "1";
            else
                strTraspaso = "2";

            if (strTipoTransaccion.Trim() == "1")
                strTipoTransaccion_mov2 = "0";
            else
                strTipoTransaccion_mov2 = "1";

            LimpiarRegistrosTemporal();
            LimpiarRegistrosTemporal_mov2();
            if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SMEREC" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
            {
                txtCveNomArticulo_mov2.Enabled = false;
                txtCveNomMotivoMov_mov2.Enabled = false;
                txtCantMover_mov2.Enabled = false;
            }

            lbl_proveedor.Visible = false;
            ddl_Proveedor.Visible = false;
            txt_Proveedor.Visible = false;
            if (lbl_Movimiento.Text.ToUpper().Trim() == "SACAFI" || lbl_Movimiento.Text.ToUpper().Trim() == "ENCAFI")
            {
                lbl_proveedor.Visible = true;
                ddl_Proveedor.Visible = true;
                txt_Proveedor.Visible = true;
                buscarProveedores();
                txtCveNomArticulo.Enabled = false;
                txtCantMover.Enabled = false;
                gridArticulos.Enabled = false;
                txt_Proveedor.Focus();
            }
        }

        #region Metodos

        private void buscarProveedores()
        {
            DataSet dsProveedor = getData.RecuperarProveedores();
            ddl_Proveedor.Items.Clear();
            ddl_Proveedor.DataSource = dsProveedor.Tables[0];
            ddl_Proveedor.DisplayMember = "nom";
            ddl_Proveedor.ValueMember = "proveedor";
        }

        private void LimpiarCamposAgregar()
        {
            txtCveNomArticulo.Texts = "";
            txtEmpaque.Texts = "";
            txtFactor.Texts = "";
            txtExistencia.Texts = "";
            txtCosto.Texts = "";
            txtIVAart.Texts = "";
            txtMoneda.Texts = "";
            txtCantMover.Texts = "";
            txtCveNomMotivoMov.Texts = "";
        }

        private void LimpiarCamposAgregar_mov2()
        {
            txtCveNomArticulo_mov2.Texts = "";
            txtEmpaque_mov2.Texts = "";
            txtFactor_mov2.Texts = "";
            txtExistencia_mov2.Texts = "";
            txtCosto_mov2.Texts = "";
            txtIVAart_mov2.Texts = "";
            txtMoneda_mov2.Texts = "";
            txtCantMover_mov2.Texts = "";
            txtCveNomMotivoMov_mov2.Texts = "";
        }

        private void LimpiarRegistrosTemporal()
        {
            getData.EliminaDetalleTemporal(strTipoTransaccionCve, ControlInterfaz.UsuarioLog);
        }

        private void LimpiarRegistrosTemporal_mov2()
        {
            getData.EliminaDetalleTemporal(strTipoTransaccionCve_mov2, ControlInterfaz.UsuarioLog);
        }

        private void InsertarTemporal()
        {
            int contador = 0;
            foreach (DataGridViewRow DR in gridArticulos.Rows)
            {
                invmdt elementoDetalle = new invmdt();

                getData.InsertarDetalleTemporal(strTipoTransaccionCve, ControlInterfaz.UsuarioLog, contador.ToString(), DR.Cells["Clave"].Value.ToString().Trim().PadRight(15, ' '), DR.Cells["Descripcion"].Value.ToString().Trim().PadRight(60, ' '), DR.Cells["CantMover"].Value.ToString(), DR.Cells["Empaque"].Value.ToString().Trim(), DR.Cells["Costo"].Value.ToString().Trim(), DR.Cells["ClaveMotivoMov"].Value.ToString().Trim());

                contador++;
            }
        }

        private void InsertarTemporal_mov2()
        {
            int contador = 0;
            foreach (DataGridViewRow DR in gridArticulos_mov2.Rows)
            {
                invmdt elementoDetalle = new invmdt();

                getData.InsertarDetalleTemporal(strTipoTransaccionCve_mov2, ControlInterfaz.UsuarioLog, contador.ToString(), DR.Cells["Clave"].Value.ToString().Trim().PadRight(15, ' '), DR.Cells["Descripcion"].Value.ToString().Trim().PadRight(60, ' '), DR.Cells["CantMover"].Value.ToString(), DR.Cells["Empaque"].Value.ToString().Trim(), DR.Cells["Costo"].Value.ToString().Trim(), DR.Cells["ClaveMotivoMov"].Value.ToString().Trim());

                contador++;
            }
        }

        private void Calcular()
        {
            var result = (from m in listArt select m).ToList();
            txtSubTotal.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.Costo * double.Parse(X.CantMover)));
            txtIVA.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.costoIVA));
            txtTotal.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.costoIVAPzas));
        }

        private void Calcular_mov2()
        {
            var result = (from m in listArt_mov2 select m).ToList();
            txtSubTotal_mov2.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.Costo * double.Parse(X.CantMover)));
            txtIVA_mov2.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.costoIVA));
            txtTotal_mov2.Texts = (result.Sum(X => double.Parse(X.CantMover)) > 0.00) ? ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.costoIVAPzas)) : "0.00";
        }

        private void AgregarArticulo()
        {
            try
            {
                if ((txtCveNomArticulo.Texts.Equals("") || !comboSelArt) ||
                txtCantMover.Texts.Equals("") ||
                txtCveNomMotivoMov.Texts.Equals(""))
                {
                    MessageBox.Show("Los campos de Artículo, Motivo del Movimiento y Cant. a Mover son obligatorios, favor de completar la información para continuar.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                try
                {
                    double dbCantMover = double.Parse(txtCantMover.Texts.Trim());
                    if (dbCantMover <= 0)
                    {
                        MessageBox.Show("No se pueden hacer movimientos en Cantidad Cero.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                catch { }

                if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
                {
                    txtCantMover_mov2.Texts = txtCantMover.Texts;
                    txtCveNomMotivoMov_mov2.Texts = txtCveNomMotivoMov.Texts;
                    listBResultadosArt_mov2.Visible = false;
                    listBResultadosMotMov_mov2.Visible = false;
                    Refresh();
                }

                if (strTipoTransaccion == "1")
                {
                    try
                    {
                        double dbExistencia = 0, dbPza = 0;

                        dbPza = double.Parse(txtCantMover.Texts);
                        dbExistencia = double.Parse(txtExistencia.Texts);

                        if ((dbExistencia - dbPza) < 0)
                        {
                            MessageBox.Show("Unidades son más que la existencia.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txtExistencia.Focus();
                            return;
                        }

                    }
                    catch { }
                }

                if (strTipoTransaccionCve.ToUpper().Trim() != "SMRC" && strTipoTransaccionCve.ToUpper().Trim() != "SMRS" && strTipoTransaccionCve.ToUpper().Trim() != "SMRP" && strTipoTransaccionCve.ToUpper().Trim() != "SMRCO" && strTipoTransaccionCve.ToUpper().Trim() != "SMDACL" && strTipoTransaccionCve.ToUpper().Trim() != "SMRMTO" && strTipoTransaccionCve.ToUpper().Trim() != "SMRI" && strTipoTransaccionCve.ToUpper().Trim() != "SMRTAR" && strTipoTransaccionCve.ToUpper().Trim() != "SAMEVE" && strTipoTransaccionCve.ToUpper().Trim() != "SGRANE" && strTipoTransaccionCve.ToUpper().Trim() != "SMELOG" && strTipoTransaccionCve.ToUpper().Trim() != "SMECAD" && strTipoTransaccionCve.ToUpper().Trim() != "SACAFI" && strTipoTransaccionCve.ToUpper().Trim() != "ENCAFI" && strTipoTransaccionCve.ToUpper().Trim() != "SMERMA" && strTipoTransaccionCve.ToUpper().Trim() != "EMERMA")
                {
                    // Se agrega validación para impedir que existan los mismos artículos como entrada y salida
                    if (listArt_mov2.Any(X => X.Clave == txtCveNomArticulo.Texts.Split('-')[0].Trim()))
                    {
                        MessageBox.Show("No se puede agregar el mismo artículo en los grid de entrada y salida.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }

                if (listArt.Any(X => X.Clave == txtCveNomArticulo.Texts.Split('-')[0].Trim()))
                {
                    if (MessageBox.Show("El artículo ya se encuentra agregado ¿Deseas sumarlo?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.No)
                    {
                        return;
                    }
                    else
                    {
                        listArt.Where(X => X.Clave == txtCveNomArticulo.Texts.Split('-')[0].Trim()).
                            Select(Y => {
                                Y.CantMover =
                                ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) + double.Parse(txtCantMover.Texts));
                                return Y;
                            }).ToList();

                        if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
                        {
                            listArt_mov2.Where(X => X.Clave == txtCveNomArticulo.Texts.Split('-')[0].Trim()).
                            Select(Y => {
                                Y.CantMover =
                                ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) + double.Parse(txtCantMover.Texts));
                                return Y;
                            }).ToList();
                        }
                        else if (strTipoTransaccionCve.ToUpper().Trim() == "SGRANE")
                        {
                            string factorEGRANE = "1";

                            try
                            {
                                factorEGRANE = (double.Parse(lbl_factor_mo1.Text) * double.Parse(lbl_factor_mo2.Text) * double.Parse(txtCantMover_mov2.Texts)).ToString();
                            }
                            catch { }

                            listArt_mov2.Where(X => X.Clave == getData.RecuperarArticulo_contra(strTipoTransaccionCve.ToUpper().Trim(), txtCveNomArticulo.Texts.Split('-')[0].Trim())).
                            Select(Y => {
                                Y.CantMover =
                                ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) + double.Parse(factorEGRANE));
                                return Y;
                            }).ToList();
                        }

                        MessageBox.Show("Se ha sumado la Cant. a Mover.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarCamposAgregar();
                        gridArticulos.Refresh();
                        Calcular();
                        if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SMEREC" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
                        {
                            var resultMov1 = (from m in listArt select m).ToList();
                            double dbCantMov1 = resultMov1.Sum(X => double.Parse(X.CantMover));
                            string strCantMov1 = dbCantMov1.ToString();

                            if (strTipoTransaccionCve.ToUpper().Trim() == "SMEREC")
                                listArt_mov2[0].CantMover = strCantMov1;

                            LimpiarCamposAgregar_mov2();
                            gridArticulos_mov2.Refresh();
                            Calcular_mov2();
                        }
                        return;
                    }
                }

                Articulos art = new Articulos
                {
                    Id = listArt.Count + 1,
                    Clave = txtCveNomArticulo.Texts.Split('-')[0].Trim(),
                    Descripcion = _strNombreArticulo(txtCveNomArticulo.Texts),
                    Empaque = txtEmpaque.Texts,
                    Factor = txtFactor.Texts,
                    Excistencia = txtExistencia.Texts,
                    Costo = double.Parse(txtCosto.Texts),
                    Moneda = txtMoneda.Texts,
                    CantMover = txtCantMover.Texts,
                    ClaveMotivoMov = txtCveNomMotivoMov.Texts.Split('-')[0],
                    DescripcionMotivoMov = txtCveNomMotivoMov.Texts.Split('-')[1],
                    IVA = double.Parse(txtIVAart.Texts),
                    costoIVA = double.Parse(txtCantMover.Texts) * double.Parse(txtCosto.Texts) * double.Parse(txtIVAart.Texts),
                    costoIVAPzas = double.Parse(txtCantMover.Texts) * (double.Parse(txtCosto.Texts) * (1 + double.Parse(txtIVAart.Texts)))
                };

                listArt.Add(art);

                if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SMEREC" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
                {
                    var resultMov1 = (from m in listArt select m).ToList();
                    double dbCantMov1 = resultMov1.Sum(X => double.Parse(X.CantMover));
                    string strCantMov1 = dbCantMov1.ToString();

                    Articulos art2 = new Articulos();

                    if (strTipoTransaccionCve.ToUpper().Trim() == "SMEREC")
                    {
                        listArt_mov2.Clear();
                        art2 = new Articulos
                        {
                            Id = listArt_mov2.Count + 1,
                            Clave = txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim(),
                            Descripcion = _strNombreArticulo(txtCveNomArticulo_mov2.Texts),
                            Empaque = txtEmpaque_mov2.Texts,
                            Factor = txtFactor_mov2.Texts,
                            Excistencia = txtExistencia_mov2.Texts,
                            Costo = double.Parse(txtCosto_mov2.Texts),
                            Moneda = txtMoneda_mov2.Texts,
                            CantMover = strCantMov1,
                            ClaveMotivoMov = txtCveNomMotivoMov_mov2.Texts.Split('-')[0],
                            DescripcionMotivoMov = txtCveNomMotivoMov_mov2.Texts.Split('-')[1],
                            IVA = double.Parse(txtIVAart_mov2.Texts),
                            costoIVA = double.Parse(strCantMov1) * double.Parse(txtCosto_mov2.Texts) * double.Parse(txtIVAart_mov2.Texts),
                            costoIVAPzas = double.Parse(strCantMov1) * (double.Parse(txtCosto_mov2.Texts) * (1 + double.Parse(txtIVAart_mov2.Texts)))
                        };
                        listArt_mov2.Add(art2);
                    }
                    else
                    {
                        string factorEGRANE = "1";

                        try
                        {
                            factorEGRANE = ( (double.Parse(lbl_factor_mo1.Text) / double.Parse(lbl_factor_mo2.Text) ) * double.Parse(txtCantMover_mov2.Texts)).ToString();
                            txtCantMover_mov2.Texts = factorEGRANE;
                        }
                        catch { }

                        if(listArt_mov2.Any(X => X.Clave == txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim()))
                        {
                            listArt_mov2.Where(X => X.Clave == txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim()).
                            Select(Y => {
                                Y.CantMover =
                                ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) + double.Parse(factorEGRANE));
                                return Y;
                            }).ToList();
                        }
                        else
                        {
                            art2 = new Articulos
                            {
                                Id = listArt_mov2.Count + 1,
                                Clave = txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim(),
                                Descripcion = _strNombreArticulo(txtCveNomArticulo_mov2.Texts),
                                Empaque = txtEmpaque_mov2.Texts,
                                Factor = txtFactor_mov2.Texts,
                                Excistencia = txtExistencia_mov2.Texts,
                                Costo = double.Parse(txtCosto_mov2.Texts),
                                Moneda = txtMoneda_mov2.Texts,
                                CantMover = factorEGRANE,
                                ClaveMotivoMov = txtCveNomMotivoMov_mov2.Texts.Split('-')[0],
                                DescripcionMotivoMov = txtCveNomMotivoMov_mov2.Texts.Split('-')[1],
                                IVA = double.Parse(txtIVAart_mov2.Texts),
                                costoIVA = double.Parse(txtCantMover_mov2.Texts) * double.Parse(txtCosto_mov2.Texts) * double.Parse(txtIVAart_mov2.Texts),
                                costoIVAPzas = double.Parse(txtCantMover_mov2.Texts) * (double.Parse(txtCosto_mov2.Texts) * (1 + double.Parse(txtIVAart_mov2.Texts)))
                            };
                            listArt_mov2.Add(art2);
                        }
   
                    }

                    gridArticulos_mov2.DataSource = null;
                    gridArticulos_mov2.DataSource = listArt_mov2;
                    gridArticulos_mov2.Refresh();
                    Calcular_mov2();
                    LimpiarCamposAgregar_mov2();
                }

                gridArticulos.DataSource = null;
                gridArticulos.DataSource = listArt;
                gridArticulos.Refresh();
                Calcular();
                LimpiarCamposAgregar();

                txtCveNomArticulo.Focus();
                MessageBox.Show("Artículo agregado.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception er) { txtCveNomArticulo.Focus(); }
        }

        private void AgregarArticulo_mov2()
        {
            try
            {
                if ((txtCveNomArticulo_mov2.Texts.Equals("") || !comboSelArt_mov2) ||
                txtCantMover_mov2.Texts.Equals("") ||
                txtCveNomMotivoMov_mov2.Texts.Equals(""))
                {
                    MessageBox.Show("Los campos de Artículo, Motivo del Movimiento y Cant. a Mover son obligatorios, favor de completar la información para continuar.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                try
                {
                    double dbCantMover = double.Parse(txtCantMover_mov2.Texts.Trim());
                    if (dbCantMover <= 0)
                    {
                        MessageBox.Show("No se pueden hacer movimientos en Cantidad Cero.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                catch { }

                if (strTipoTransaccion_mov2 == "1")
                {
                    try
                    {
                        double dbExistencia = 0, dbPza = 0;

                        dbPza = double.Parse(txtCantMover_mov2.Texts);
                        dbExistencia = double.Parse(txtExistencia_mov2.Texts);

                        if ((dbExistencia - dbPza) < 0)
                        {
                            MessageBox.Show("Unidades son más que la existencia.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txtExistencia_mov2.Focus();
                            return;
                        }

                    }
                    catch { }
                }

                if (strTipoTransaccionCve.ToUpper().Trim() != "SMRC" && strTipoTransaccionCve.ToUpper().Trim() != "SMRS" && strTipoTransaccionCve.ToUpper().Trim() != "SMRP" && strTipoTransaccionCve.ToUpper().Trim() != "SMRCO" && strTipoTransaccionCve.ToUpper().Trim() != "SMDACL" && strTipoTransaccionCve.ToUpper().Trim() != "SMRMTO" && strTipoTransaccionCve.ToUpper().Trim() != "SMRI" && strTipoTransaccionCve.ToUpper().Trim() != "SMRTAR" && strTipoTransaccionCve.ToUpper().Trim() != "SAMEVE" && strTipoTransaccionCve.ToUpper().Trim() != "SGRANE" && strTipoTransaccionCve.ToUpper().Trim() != "SMELOG" && strTipoTransaccionCve.ToUpper().Trim() != "SMECAD" && strTipoTransaccionCve.ToUpper().Trim() != "SACAFI" && strTipoTransaccionCve.ToUpper().Trim() != "ENCAFI" && strTipoTransaccionCve.ToUpper().Trim() != "SMERMA" && strTipoTransaccionCve.ToUpper().Trim() != "EMERMA")
                {
                    // Se agrega validación para impedir que existan los mismos artículos como entrada y salida
                    if (listArt.Any(X => X.Clave == txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim()))
                    {
                        MessageBox.Show("No se puede agregar el mismo artículo en los grid de entrada y salida.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                
                if (listArt_mov2.Any(X => X.Clave == txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim()))
                {
                    if (MessageBox.Show("El artículo ya se encuentra agregado ¿Deseas sumarlo?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.No)
                    {
                        return;
                    }
                    else
                    {
                        listArt_mov2.Where(X => X.Clave == txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim()).
                            Select(Y => {
                                Y.CantMover =
                                ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) + double.Parse(txtCantMover_mov2.Texts));
                                return Y;
                            }).ToList();

                        MessageBox.Show("Se ha sumado la Cant. a Mover.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarCamposAgregar_mov2();
                        gridArticulos_mov2.Refresh();
                        Calcular_mov2();
                        return;
                    }
                }

                Articulos art = new Articulos
                {
                    Id = listArt_mov2.Count + 1,
                    Clave = txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim(),
                    Descripcion = _strNombreArticulo(txtCveNomArticulo_mov2.Texts),
                    Empaque = txtEmpaque_mov2.Texts,
                    Factor = txtFactor_mov2.Texts,
                    Excistencia = txtExistencia_mov2.Texts,
                    Costo = double.Parse(txtCosto_mov2.Texts),
                    Moneda = txtMoneda_mov2.Texts,
                    CantMover = txtCantMover_mov2.Texts,
                    ClaveMotivoMov = txtCveNomMotivoMov_mov2.Texts.Split('-')[0],
                    DescripcionMotivoMov = txtCveNomMotivoMov_mov2.Texts.Split('-')[1],
                    IVA = double.Parse(txtIVAart_mov2.Texts),
                    costoIVA = double.Parse(txtCantMover_mov2.Texts) * double.Parse(txtCosto_mov2.Texts) * double.Parse(txtIVAart_mov2.Texts),
                    costoIVAPzas = double.Parse(txtCantMover_mov2.Texts) * (double.Parse(txtCosto_mov2.Texts) * (1 + double.Parse(txtIVAart_mov2.Texts)))
                };

                listArt_mov2.Add(art);
                gridArticulos_mov2.DataSource = null;
                gridArticulos_mov2.DataSource = listArt_mov2;
                gridArticulos_mov2.Refresh();
                Calcular_mov2();
                LimpiarCamposAgregar_mov2();
                txtCveNomArticulo_mov2.Focus();
                MessageBox.Show("Artículo agregado.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { txtCveNomArticulo_mov2.Focus(); }
        }

        private void actualizarCosto_ListArt(string strArt, string strCosto)
        {
            listArt.Where(X => X.Clave == strArt).
                Select(Y => {
                    Y.Costo = double.Parse(strCosto);
                    return Y;
                }).ToList();
        }

        private void actualizarCosto_ListArt_mov2(string strArt, string strCosto)
        {
            listArt_mov2.Where(X => X.Clave == strArt).
                Select(Y => {
                    Y.Costo = double.Parse(strCosto);
                    return Y;
                }).ToList();
        }

        private string _strNombreArticulo(string strNombreEntrada)
        {
            string strRespuesta = "";
            string[] strNombreEntrada_spilt = strNombreEntrada.Split('-');

            if (strNombreEntrada_spilt.Length == 1)
            {
                strRespuesta = strNombreEntrada_spilt[0];
            }
            else if (strNombreEntrada_spilt.Length == 2)
            {
                strRespuesta = strNombreEntrada_spilt[1];
            }
            else if (strNombreEntrada_spilt.Length > 2)
            {
                for (int i = 1; i < strNombreEntrada_spilt.Length; i++)
                {
                    if (strRespuesta.Trim() != "")
                        strRespuesta += "-";
                    strRespuesta += strNombreEntrada_spilt[i];
                }

            }

            return strRespuesta;
        }

        private void Guardar()
        {
            strConsecCorig = "";
            string strMensajeError = "";
            string strConfirmaJC = "";
            
            if (gridArticulos.Rows.Count < 1)
            {
                strMensajeError += "No hay artículos cargados en el movimiento de ";
                if (strTipoTransaccion == "1")
                    strMensajeError += "salida ";
                else
                    strMensajeError += "entrada ";
                strMensajeError += "para guardar. ";
            }

            if (gridArticulos_mov2.Rows.Count < 1)
            {
                strMensajeError += "No hay artículos cargados en el movimiento de ";
                if (strTipoTransaccion_mov2 == "1")
                    strMensajeError += "salida ";
                else
                    strMensajeError += "entrada ";
                strMensajeError += "para guardar. ";
            }

            int intContadorCostoCero = 0;

            bool blCostoCero = getData.bl_validacionTransaccionCostoCero(lbl_Movimiento.Text.ToUpper().Trim());

            if (!blCostoCero)
            {
                foreach (DataGridViewRow DR in gridArticulos.Rows)
                {
                    if (double.Parse(DR.Cells["Costo"].Value.ToString().Trim()) == 0)
                        intContadorCostoCero++;
                }
            }
            else
            {
                foreach (DataGridViewRow DR in gridArticulos.Rows)
                {
                    if (double.Parse(DR.Cells["Costo"].Value.ToString().Trim()) == 0)
                        intContadorCostoCero++;
                }

                foreach (DataGridViewRow DR in gridArticulos_mov2.Rows)
                {
                    if (double.Parse(DR.Cells["Costo"].Value.ToString().Trim()) == 0)
                        intContadorCostoCero++;
                }
            }
            
            if (intContadorCostoCero > 0)
            {
                strMensajeError += "No se puede generar los movimientos si hay artículos con costo cero. ";
            }

            if (strMensajeError.Trim() != "")
            {
                MessageBox.Show(strMensajeError, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (lbl_Movimiento.Text.Trim().ToUpper() == "SACAFI")
                strConfirmaJC = ddl_Proveedor.SelectedValue.ToString().Trim();

            //return;

            if (MessageBox.Show("¿Seguro que desea guardar el movimiento?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpiarRegistrosTemporal();
                LimpiarRegistrosTemporal_mov2();
                InsertarTemporal();
                InsertarTemporal_mov2();

                if (lbl_Movimiento.Text.ToUpper().Trim() == "SCHECA" || lbl_Movimiento.Text.ToUpper().Trim() == "SGRANE" || lbl_Movimiento.Text.ToUpper().Trim() == "SMRC" || lbl_Movimiento.Text.ToUpper().Trim() == "SMRS" || lbl_Movimiento.Text.ToUpper().Trim() == "SMRP" || lbl_Movimiento.Text.ToUpper().Trim() == "SMRCO" || lbl_Movimiento.Text.ToUpper().Trim() == "SMDACL" || lbl_Movimiento.Text.ToUpper().Trim() == "SMRMTO" || lbl_Movimiento.Text.ToUpper().Trim() == "SMRI" || lbl_Movimiento.Text.ToUpper().Trim() == "SMRTAR" || lbl_Movimiento.Text.ToUpper().Trim() == "SAMEVE" || lbl_Movimiento.Text.ToUpper().Trim() == "SMEREC" || lbl_Movimiento.Text.ToUpper().Trim() == "SMELOG" || lbl_Movimiento.Text.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
                {
                    DataTable dtDiferenciaMovimiento_can = new DataTable(); // Diferencias Cantidades
                    DataTable dtDiferenciaMovimiento_cos = new DataTable(); // Diferencias Costo
                    DataTable dtDiferenciaMovimiento_con = new DataTable(); // Diferencias Contenido
                    DataTable dtDiferenciaMovimiento_can2 = new DataTable(); // Diferencias Cantidades

                    if (lbl_Movimiento.Text.Trim().ToUpper() == "SDICFV" || lbl_Movimiento.Text.Trim().ToUpper() == "EDICFV")
                    {
                        string strMensajeErrorFyV = "";
                        foreach (DataGridViewRow DR in gridArticulos.Rows)
                        {
                            Double dl_Cantidad = 0;

                            dl_Cantidad = double.Parse(DR.Cells["CantMover"].Value.ToString());

                            if (dl_Cantidad > 1)
                            {
                                strMensajeErrorFyV += "El artículo " + DR.Cells["Clave"].Value.ToString().Trim() + " tiene un gramaje mayor a 1 KG\n";
                            }
                        }

                        if (strMensajeErrorFyV.Trim() != "")
                        {
                            MessageBox.Show(strMensajeErrorFyV, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    dtDiferenciaMovimiento_can = getData.Recupera_Validacion_Mov_especiales(lbl_Movimiento_01.Text.Trim(), lbl_Movimiento_02.Text, ControlInterfaz.UsuarioLog, lbl_alm.Text.Trim(), 0);

                    if (lbl_Movimiento_01.Text.Trim() == "SCHECA" || lbl_Movimiento_01.Text.Trim() == "ECHECA")
                    {
                        dtDiferenciaMovimiento_can2 = getData.Recupera_Validacion_Mov_especiales(lbl_Movimiento_01.Text.Trim(), lbl_Movimiento_02.Text, ControlInterfaz.UsuarioLog, lbl_alm.Text.Trim(), 3);

                        if (dtDiferenciaMovimiento_can2.Rows.Count > 0)
                        {
                            try
                            {
                                double intCantidad_can2_1 = 0, intCantidad_can2_2 = 0;

                                intCantidad_can2_1 = double.Parse(dtDiferenciaMovimiento_can2.Rows[0]["cantidad_02"].ToString());
                                foreach (DataRow DR in dtDiferenciaMovimiento_can2.Rows)
                                {
                                    intCantidad_can2_2 += double.Parse(DR["cantidad_01"].ToString());
                                }

                                if (intCantidad_can2_2 == 0 && intCantidad_can2_1 == 0)
                                {

                                }
                                else
                                {
                                    if (intCantidad_can2_2 == 0 || intCantidad_can2_1 == 0)
                                    {
                                        dtDiferenciaMovimiento_can.Merge(dtDiferenciaMovimiento_can2);
                                    }
                                    else
                                    {
                                        if (double.Parse(dtDiferenciaMovimiento_can2.Rows[0]["cantidad_01"].ToString()) != 0 && double.Parse(dtDiferenciaMovimiento_can2.Rows[1]["cantidad_01"].ToString()) != 0)
                                        {
                                            dtDiferenciaMovimiento_can.Merge(dtDiferenciaMovimiento_can2);
                                        }
                                        else
                                        {
                                            if (double.Parse(dtDiferenciaMovimiento_can2.Rows[0]["cantidad_01"].ToString()) == 0 && double.Parse(dtDiferenciaMovimiento_can2.Rows[1]["cantidad_01"].ToString()) != 0)
                                            {
                                                dtDiferenciaMovimiento_can2.Rows.RemoveAt(0);
                                            }
                                            else if (double.Parse(dtDiferenciaMovimiento_can2.Rows[0]["cantidad_01"].ToString()) != 0 && double.Parse(dtDiferenciaMovimiento_can2.Rows[1]["cantidad_01"].ToString()) == 0)
                                            {
                                                dtDiferenciaMovimiento_can2.Rows.RemoveAt(1);
                                            }

                                            if (intCantidad_can2_1 != intCantidad_can2_2)
                                            {
                                                dtDiferenciaMovimiento_can.Merge(dtDiferenciaMovimiento_can2);
                                            }
                                        }
                                    }
                                }

                            }
                            catch { dtDiferenciaMovimiento_can.Merge(dtDiferenciaMovimiento_can2); }
                        }
                    }

                    dtDiferenciaMovimiento_cos = getData.Recupera_Validacion_Mov_especiales(lbl_Movimiento_01.Text.Trim(), lbl_Movimiento_02.Text, ControlInterfaz.UsuarioLog, lbl_alm.Text.Trim(), 1);

                    if (dtDiferenciaMovimiento_cos.Rows.Count > 0)
                    {
                        
                        if (!blCostoCero)
                        {
                            if (MessageBox.Show("El costo de uno o más artículos entre el almacen de Venta y Merma es distinto. ¿Desea afectar el costo en el Almacen de Merma?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                foreach (DataRow DRCost in dtDiferenciaMovimiento_cos.Rows)
                                {
                                    string strAfectaCosto = getData.Actualizar_Costo(DRCost["art_01"].ToString().Trim(), lbl_Movimiento.Text.ToUpper().Trim(), lbl_salm_d.Text.ToUpper().Trim(), DRCost["costo_02"].ToString().Trim(), DRCost["costo_01"].ToString().Trim(), ControlInterfaz.UsuarioLog);

                                    if (strAfectaCosto.Trim().ToUpper() == "OK")
                                        actualizarCosto_ListArt_mov2(DRCost["art_01"].ToString().Trim(), DRCost["costo_01"].ToString().Trim());
                                }
                                gridArticulos_mov2.DataSource = null;
                                gridArticulos_mov2.DataSource = listArt_mov2;
                                gridArticulos_mov2.Refresh();
                                Calcular_mov2();
                                Refresh();
                                LimpiarRegistrosTemporal_mov2();
                                InsertarTemporal_mov2();
                                dtDiferenciaMovimiento_cos = getData.Recupera_Validacion_Mov_especiales(lbl_Movimiento_01.Text.Trim(), lbl_Movimiento_02.Text, ControlInterfaz.UsuarioLog, lbl_alm.Text.Trim(), 1);
                            }
                        }
                    }

                    dtDiferenciaMovimiento_con = getData.Recupera_Validacion_Mov_especiales(lbl_Movimiento_01.Text.Trim(), lbl_Movimiento_02.Text, ControlInterfaz.UsuarioLog, lbl_alm.Text.Trim(), 2);

                    if (dtDiferenciaMovimiento_can.Rows.Count > 0 || dtDiferenciaMovimiento_cos.Rows.Count > 0 || dtDiferenciaMovimiento_con.Rows.Count > 0)
                    {
                        frm_Diferencia_Art_Mov_Inv_Doble frmDif = new frm_Diferencia_Art_Mov_Inv_Doble();
                        frmDif.recepcionDatos(dtDiferenciaMovimiento_can, dtDiferenciaMovimiento_cos, dtDiferenciaMovimiento_con, lbl_Movimiento_01.Text.Trim());
                        frmDif.ShowDialog();
                        return;
                    }
                }

                //return;

                String strConsecutivo_01 = getData.ObtieneConsecutivo_invmhd(lbl_cia.Text, lbl_alm.Text, lbl_salm.Text);
                String strConsecutivo_02 = getData.ObtieneConsecutivo_invmhd(lbl_cia.Text, lbl_alm.Text, lbl_salm_d.Text);

                if (strConsecutivo_01.Trim() != "" && strConsecutivo_01.Trim() != "")
                {
                    strConsecutivo_01 = strConsecutivo_01.PadLeft(8, ' ');
                    strConsecutivo_02 = strConsecutivo_02.PadLeft(8, ' ');
                    DataSet dsRespuestaEjecucion_doble = getData.EjecutaAltaProceso_2Mov(strConsecutivo_01, strConsecutivo_02, lbl_cia.Text, lbl_alm.Text, lbl_salm.Text, "", "", "", lbl_salm_d.Text, lbl_Movimiento_01.Text, lbl_Movimiento_02.Text, strTipoTransaccion, strTipoTransaccion_mov2, ControlInterfaz.UsuarioLog, strComentario01, strComentario02, strConfirmaJC);

                    int intCOntadorTablas = dsRespuestaEjecucion_doble.Tables.Count;
                    if (intCOntadorTablas > 0)
                    {
                        try
                        {
                            String strMensajeRespuesta = dsRespuestaEjecucion_doble.Tables[intCOntadorTablas - 1].Rows[0][0].ToString().Trim();

                            if (strMensajeRespuesta == "Registro: OK")
                            {
                                listArt.Clear();
                                listArt_mov2.Clear();
                                gridArticulos.DataSource = null;
                                gridArticulos.DataSource = listArt;
                                gridArticulos.Refresh();
                                gridArticulos_mov2.DataSource = null;
                                gridArticulos_mov2.DataSource = listArt;
                                gridArticulos_mov2.Refresh();
                                Calcular();
                                Calcular_mov2();
                                LimpiarCamposAgregar();
                                LimpiarCamposAgregar_mov2();
                                txtCveNomArticulo.Focus();
                                MessageBox.Show("Num. Transacción Asignados: " + strConsecutivo_01 + " y " + strConsecutivo_02, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);

                                frm_ConfirmaImpresion forma_01 = new frm_ConfirmaImpresion();
                                forma_01.RecepcionDatos(lbl_Movimiento_01.Text, strConsecutivo_01, lbl_alm.Text, lbl_salm.Text);
                                forma_01.ShowDialog();

                                frm_ConfirmaImpresion forma_02 = new frm_ConfirmaImpresion();
                                forma_02.RecepcionDatos(lbl_Movimiento_02.Text, strConsecutivo_02, lbl_alm.Text, lbl_salm_d.Text);
                                forma_02.ShowDialog();

                                strConsecCorig = strConsecutivo_01;
                                Close();
                            }
                            else
                            {

                            }
                        }
                        catch { }
                    }
                }
            }
        }

        #endregion

        #region Grid
        private void colocarColumnas_GridArticulos()
        {
            DataGridViewCellStyle estiloCeldaMoneda = new DataGridViewCellStyle();
            estiloCeldaMoneda.Format = "N2";
            estiloCeldaMoneda.NullValue = null;

            try
            {
                gridArticulos.AutoGenerateColumns = false;

                if (gridArticulos.Columns.Count == 0)
                {
                    gridArticulos.AllowUserToAddRows = false;
                    gridArticulos.AllowUserToDeleteRows = false;
                    gridArticulos.AllowUserToResizeColumns = false;
                    gridArticulos.AllowUserToResizeRows = false;

                    gridArticulos.Columns.Add("Id", "#");
                    gridArticulos.Columns[0].DataPropertyName = "Id";
                    gridArticulos.Columns[0].ReadOnly = true;
                    gridArticulos.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos.Columns[0].Width = 30;

                    gridArticulos.Columns.Add("Clave", "Artículo");
                    gridArticulos.Columns[1].DataPropertyName = "Clave";
                    gridArticulos.Columns[1].ReadOnly = true;
                    gridArticulos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos.Columns[1].Width = 60;

                    gridArticulos.Columns.Add("Descripcion", "Descripción");
                    gridArticulos.Columns[2].DataPropertyName = "Descripcion";
                    gridArticulos.Columns[2].ReadOnly = true;
                    gridArticulos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    gridArticulos.Columns[2].Width = 250;

                    gridArticulos.Columns.Add("CantMover", "Cantidad");
                    gridArticulos.Columns[3].DataPropertyName = "CantMover";
                    gridArticulos.Columns[3].ReadOnly = true;
                    gridArticulos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    gridArticulos.Columns[3].DefaultCellStyle.Format = "N2";
                    gridArticulos.Columns[3].Width = 60;

                    gridArticulos.Columns.Add("Empaque", "Empaque");
                    gridArticulos.Columns[4].DataPropertyName = "Empaque";
                    gridArticulos.Columns[4].ReadOnly = true;
                    gridArticulos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos.Columns[4].Width = 60;

                    gridArticulos.Columns.Add("Costo", "Costo");
                    gridArticulos.Columns[5].DataPropertyName = "Costo";
                    gridArticulos.Columns[5].ReadOnly = true;
                    gridArticulos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    gridArticulos.Columns[5].DefaultCellStyle.Format = "C2";
                    gridArticulos.Columns[5].Width = 80;
                    //gridArticulos.Columns[5].DefaultCellStyle = estiloCeldaMoneda;

                    gridArticulos.Columns.Add("ClaveMotivoMov", "Motivo Mov");
                    gridArticulos.Columns[6].DataPropertyName = "ClaveMotivoMov";
                    gridArticulos.Columns[6].ReadOnly = true;
                    gridArticulos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos.Columns[6].Width = 60;

                    DataGridViewImageColumn imgElim = new DataGridViewImageColumn();
                    String rutaElim = Application.StartupPath.ToString();
                    Image imageElim = Image.FromFile(rutaElim + "\\Imagenes\\Eliminar.png");
                    imgElim.Image = imageElim;
                    gridArticulos.Columns.Add(imgElim);
                    gridArticulos.Columns[7].Width = imageElim.Width + 10;
                    imgElim.HeaderText = "";
                    imgElim.Name = "elim";
                }
            }
            catch { }
        }

        private void colocarColumnas_GridArticulos_mov2()
        {
            DataGridViewCellStyle estiloCeldaMoneda = new DataGridViewCellStyle();
            estiloCeldaMoneda.Format = "N2";
            estiloCeldaMoneda.NullValue = null;

            try
            {
                gridArticulos_mov2.AutoGenerateColumns = false;

                if (gridArticulos_mov2.Columns.Count == 0)
                {
                    gridArticulos_mov2.AllowUserToAddRows = false;
                    gridArticulos_mov2.AllowUserToDeleteRows = false;
                    gridArticulos_mov2.AllowUserToResizeColumns = false;
                    gridArticulos_mov2.AllowUserToResizeRows = false;

                    gridArticulos_mov2.Columns.Add("Id", "#");
                    gridArticulos_mov2.Columns[0].DataPropertyName = "Id";
                    gridArticulos_mov2.Columns[0].ReadOnly = true;
                    gridArticulos_mov2.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos_mov2.Columns[0].Width = 30;

                    gridArticulos_mov2.Columns.Add("Clave", "Artículo");
                    gridArticulos_mov2.Columns[1].DataPropertyName = "Clave";
                    gridArticulos_mov2.Columns[1].ReadOnly = true;
                    gridArticulos_mov2.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos_mov2.Columns[1].Width = 60;

                    gridArticulos_mov2.Columns.Add("Descripcion", "Descripción");
                    gridArticulos_mov2.Columns[2].DataPropertyName = "Descripcion";
                    gridArticulos_mov2.Columns[2].ReadOnly = true;
                    gridArticulos_mov2.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    gridArticulos_mov2.Columns[2].Width = 250;

                    gridArticulos_mov2.Columns.Add("CantMover", "Cantidad");
                    gridArticulos_mov2.Columns[3].DataPropertyName = "CantMover";
                    gridArticulos_mov2.Columns[3].ReadOnly = true;
                    gridArticulos_mov2.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    gridArticulos_mov2.Columns[3].DefaultCellStyle.Format = "N2";
                    gridArticulos_mov2.Columns[3].Width = 60;

                    gridArticulos_mov2.Columns.Add("Empaque", "Empaque");
                    gridArticulos_mov2.Columns[4].DataPropertyName = "Empaque";
                    gridArticulos_mov2.Columns[4].ReadOnly = true;
                    gridArticulos_mov2.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos_mov2.Columns[4].Width = 60;

                    gridArticulos_mov2.Columns.Add("Costo", "Costo");
                    gridArticulos_mov2.Columns[5].DataPropertyName = "Costo";
                    gridArticulos_mov2.Columns[5].ReadOnly = true;
                    gridArticulos_mov2.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    gridArticulos_mov2.Columns[5].DefaultCellStyle.Format = "C2";
                    gridArticulos_mov2.Columns[5].Width = 80;
                    //gridArticulos_mov2.Columns[5].DefaultCellStyle = estiloCeldaMoneda;

                    gridArticulos_mov2.Columns.Add("ClaveMotivoMov", "Motivo Mov");
                    gridArticulos_mov2.Columns[6].DataPropertyName = "ClaveMotivoMov";
                    gridArticulos_mov2.Columns[6].ReadOnly = true;
                    gridArticulos_mov2.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos_mov2.Columns[6].Width = 60;

                    DataGridViewImageColumn imgElim = new DataGridViewImageColumn();
                    String rutaElim = Application.StartupPath.ToString();
                    Image imageElim = Image.FromFile(rutaElim + "\\Imagenes\\Eliminar.png");
                    imgElim.Image = imageElim;
                    gridArticulos_mov2.Columns.Add(imgElim);
                    gridArticulos_mov2.Columns[7].Width = imageElim.Width + 10;
                    imgElim.HeaderText = "";
                    imgElim.Name = "elim";
                }
            }
            catch { }
        }

        private void gridArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 7)
            {
                if (MessageBox.Show("¿Esta segúro de eliminar el artículo?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    string strArticuloBase = gridArticulos.Rows[e.RowIndex].Cells[1].Value.ToString();
                    string strCantMovArtBa = gridArticulos.Rows[e.RowIndex].Cells[3].Value.ToString();

                    if (listArt.Count > 0)
                    {
                        listArt.Where(X => X.Id > int.Parse(gridArticulos.Rows[e.RowIndex].Cells[0].Value.ToString()))
                            .Select(Y => { Y.Id -= 1; return Y; }).ToList();
                    }

                    listArt.RemoveAll(X => X.Clave == gridArticulos.Rows[e.RowIndex].Cells[1].Value.ToString());

                    gridArticulos.DataSource = null;
                    gridArticulos.DataSource = listArt;
                    gridArticulos.Refresh();
                    Calcular();

                    if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SMEREC" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
                    {
                        var resultMov1 = (from m in listArt select m).ToList();
                        double dbCantMov1 = (listArt.Count > 0) ? resultMov1.Sum(X => double.Parse(X.CantMover)) : 0;
                        string strCantMov1 = dbCantMov1.ToString();

                        if (strTipoTransaccionCve.ToUpper().Trim() == "SMEREC")
                        {
                            listArt_mov2[0].CantMover = strCantMov1;
                            listArt_mov2[0].costoIVAPzas = dbCantMov1 * (listArt_mov2[0].Costo * (1 + listArt_mov2[0].IVA));
                        }
                        else if (strTipoTransaccionCve.ToUpper().Trim() == "SGRANE")
                        {
                            string strArticuloCont = getData.RecuperarArticulo_contra(strTipoTransaccionCve.ToUpper().Trim(), strArticuloBase);

                            DataSet dsDatosArticuloBase = getData.RecuperarDatosArticulo(strArticuloBase, lbl_salm.Text);
                            DataSet dsDatosArticuloCont = getData.RecuperarDatosArticulo(strArticuloCont, lbl_salm_d.Text);

                            if (dsDatosArticuloBase.Tables.Count > 0 && dsDatosArticuloCont.Tables.Count > 0)
                            {
                                if (dsDatosArticuloBase.Tables[0].Rows.Count > 0 && dsDatosArticuloCont.Tables[0].Rows.Count > 0)
                                {
                                    double dbArtBaseContenido = double.Parse(dsDatosArticuloBase.Tables[0].Rows[0]["contenido"].ToString());
                                    double dbArtContContenido = double.Parse(dsDatosArticuloCont.Tables[0].Rows[0]["contenido"].ToString());

                                    double dbTotalMovArtBase = double.Parse(strCantMovArtBa) * dbArtBaseContenido;
                                    double dbTotalMovArtCont = dbTotalMovArtBase / dbArtContContenido;

                                    double dbTotalRestante = 0;

                                    listArt_mov2.Where(X => X.Clave == strArticuloCont.Trim()).
                                        Select(Y => {
                                            Y.CantMover =
                                            ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) - dbTotalMovArtCont);
                                            return Y;
                                        }).ToList();

                                    listArt_mov2.Where(X => X.Clave == strArticuloCont.Trim()).
                                        Select(Y => {
                                            dbTotalRestante = double.Parse(Y.CantMover);
                                            return Y;
                                        }).ToList();

                                    //listArt_mov2.Where(X => X.Clave == strArticuloCont.Trim()).
                                    //    Select(Y => {
                                    //        Y.costoIVAPzas = double.Parse(ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) * Y.costoIVA));
                                    //        return Y;
                                    //    }).ToList();

                                    if (dbTotalRestante <= 0)
                                    {
                                        listArt_mov2.RemoveAll(X => X.Clave == strArticuloCont);
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (listArt_mov2.Count > 0)
                            {
                                listArt_mov2.Where(X => X.Id > int.Parse(gridArticulos_mov2.Rows[e.RowIndex].Cells[0].Value.ToString()))
                                    .Select(Y => { Y.Id -= 1; return Y; }).ToList();
                            }

                            listArt_mov2.RemoveAll(X => X.Clave == gridArticulos_mov2.Rows[e.RowIndex].Cells[1].Value.ToString());
                        }
                        gridArticulos_mov2.DataSource = null;
                        gridArticulos_mov2.DataSource = listArt_mov2;
                        gridArticulos_mov2.Refresh();

                        Calcular_mov2();
                    }
                }

                Cursor.Current = Cursors.Default;
            }
        }

        private void gridArticulos_mov2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SMEREC" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
            {
                //
            }
            else
            {
                if (e.ColumnIndex == 7)
                {
                    if (MessageBox.Show("¿Esta segúro de eliminar el artículo?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Cursor.Current = Cursors.WaitCursor;

                        if (listArt_mov2.Count > 0)
                        {
                            listArt_mov2.Where(X => X.Id > int.Parse(gridArticulos_mov2.Rows[e.RowIndex].Cells[0].Value.ToString()))
                                .Select(Y => { Y.Id -= 1; return Y; }).ToList();
                        }

                        listArt_mov2.RemoveAll(X => X.Clave == gridArticulos_mov2.Rows[e.RowIndex].Cells[1].Value.ToString());

                        gridArticulos_mov2.DataSource = null;
                        gridArticulos_mov2.DataSource = listArt_mov2;
                        gridArticulos_mov2.Refresh();
                        Calcular_mov2();
                    }

                    Cursor.Current = Cursors.Default;
                }
            }
            
        }

        #endregion Grid

        #region Artículo

        private void txtCveNomArticulo__TextChanged(object sender, EventArgs e)
        {
            if (txtCveNomArticulo.Texts.Trim().Length > 3)
            {
                string strProveedor = "";

                if (ddl_Proveedor.Visible)
                {
                    if (ddl_Proveedor.SelectedIndex > 0)
                        strProveedor = ddl_Proveedor.SelectedValue.ToString().Trim();
                }

                DataSet dsDatos = new DataSet();
                dsDatos = getData.RecuperarArticulos(txtCveNomArticulo.Texts, lbl_salm.Text, lbl_Movimiento_01.Text.ToUpper().Trim(), strProveedor);

                listBResultadosArt.Items.Clear();
                if (getData.validarDataSet(dsDatos))
                {
                    foreach (DataRow row in dsDatos.Tables[0].Rows)
                        listBResultadosArt.Items.Add(row["Descripcion"]);

                    int tam = listBResultadosArt.Items.Count * 18;
                    if (tam < 274)
                        listBResultadosArt.Height = (tam == 18) ? 20 : tam;
                    else
                        listBResultadosArt.Height = 274;

                }
                else
                {
                    listBResultadosArt.Items.Add("Sin resultados.");
                }
                listBResultadosArt.Visible = true;
            }
            else
            {
                listBResultadosArt.Items.Clear();
                listBResultadosArt.Visible = false;
            }
        }
        
        private void txtCveNomArticulo_mov2__TextChanged(object sender, EventArgs e)
        {
            if (txtCveNomArticulo_mov2.Texts.Trim().Length > 3)
            {
                DataSet dsDatos = new DataSet();
                dsDatos = getData.RecuperarArticulos(txtCveNomArticulo_mov2.Texts, lbl_salm.Text, lbl_Movimiento_02.Text.ToUpper().Trim());

                listBResultadosArt_mov2.Items.Clear();
                if (getData.validarDataSet(dsDatos))
                {
                    foreach (DataRow row in dsDatos.Tables[0].Rows)
                        listBResultadosArt_mov2.Items.Add(row["Descripcion"]);

                    int tam = listBResultadosArt_mov2.Items.Count * 18;
                    if (tam < 274)
                        listBResultadosArt_mov2.Height = (tam == 18) ? 20 : tam;
                    else
                        listBResultadosArt_mov2.Height = 274;

                }
                else
                {
                    listBResultadosArt_mov2.Items.Add("Sin resultados.");
                }
                listBResultadosArt_mov2.Visible = true;
            }
            else
            {
                listBResultadosArt_mov2.Items.Clear();
                listBResultadosArt_mov2.Visible = false;
            }
        }

        private void txtCveNomArticulo_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if ((e.KeyCode == Keys.Tab || e.KeyCode == Keys.Down) && listBResultadosArt.Visible)
            {
                listBResultadosArt.SetSelected(0, true);
                listBResultadosArt.Focus();
            }
            else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                if (comboSelArt)
                {
                    txtCveNomArticulo.Texts = "";
                    comboSelArt = false;
                }
            }
        }

        private void txtCveNomArticulo_mov2_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if ((e.KeyCode == Keys.Tab || e.KeyCode == Keys.Down) && listBResultadosArt_mov2.Visible)
            {
                listBResultadosArt_mov2.SetSelected(0, true);
                listBResultadosArt_mov2.Focus();
            }
            else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                if (comboSelArt_mov2)
                {
                    txtCveNomArticulo_mov2.Texts = "";
                    comboSelArt_mov2 = false;
                }
            }
        }

        private void listBResultadosArt_Click(object sender, EventArgs e)
        {
            ComboSeleccionadoArt();
        }

        private void listBResultadosArt_mov2_Click(object sender, EventArgs e)
        {
            ComboSeleccionadoArt_mov2();
        }

        private void listBResultadosArt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ComboSeleccionadoArt();
            }
        }

        private void listBResultadosArt_mov2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ComboSeleccionadoArt_mov2();
            }
        }

        private void ComboSeleccionadoArt()
        {
            string strArticuloSel = listBResultadosArt.SelectedItem.ToString();
            txtCveNomArticulo.Texts = strArticuloSel;
            listBResultadosArt.Visible = false;
            comboSelArt = true;

            lbl_factor_mo1.Text = "";
            lbl_factor_mo2.Text = "";

            DataSet ds = getData.RecuperarDatosArticulo(txtCveNomArticulo.Texts.Split('-')[0].Trim(), lbl_salm.Text.Trim());
            DataSet ds_SGRANE = getData.RecuperarDatosArticulo(getData.RecuperarArticulo_contra(strTipoTransaccionCve.ToUpper().Trim(), txtCveNomArticulo.Texts.Split('-')[0].Trim()), lbl_salm.Text.Trim());

            if (getData.validarDataSet(ds))
            {
                txtCveNomMotivoMov.Texts = "";
                Refresh();
                txtEmpaque.Texts = ds.Tables[0].Rows[0]["Empaque"].ToString();
                txtFactor.Texts = ds.Tables[0].Rows[0]["Factor"].ToString();
                txtExistencia.Texts = ds.Tables[0].Rows[0]["Existenca"].ToString();
                txtCosto.Texts = ds.Tables[0].Rows[0]["Costo"].ToString();
                txtMoneda.Texts = ds.Tables[0].Rows[0]["Moneda"].ToString();
                txtIVAart.Texts = ds.Tables[0].Rows[0]["IVA"].ToString();
                string strTipo = ds.Tables[0].Rows[0]["Controlado"].ToString();
                txtCveNomMotivoMov.Texts = "IS - INVENTARIO SELECTIVO";
                lbl_factor_mo1.Text = ds.Tables[0].Rows[0]["contenido"].ToString();
                if (strTipoTransaccionCve.ToUpper().Trim() != "SGRANE")
                    lbl_factor_mo1.Text = "1";
                if (strTipo.Equals("N"))
                {
                    txtCantMover.MaxLength = 5;
                    txtCantMover.KeyDown -= new KeyEventHandler(TxtCantMoverEntero_KeyDown);
                    txtCantMover.KeyDown += new KeyEventHandler(TxtCantMoverEntero_KeyDown);
                }
                else if (strTipo.Equals("P"))
                {
                    txtCantMover.MaxLength = 8;
                    txtCantMover.KeyDown -= new KeyEventHandler(TxtCantMoverDecimal_KeyDown);
                    txtCantMover.KeyDown += new KeyEventHandler(TxtCantMoverDecimal_KeyDown);
                }

                txtCantMover.Focus();
            }

            if (strTipoTransaccionCve.ToUpper().Trim() == "SMRC" || strTipoTransaccionCve.ToUpper().Trim() == "SMRS" || strTipoTransaccionCve.ToUpper().Trim() == "SMRP" || strTipoTransaccionCve.ToUpper().Trim() == "SMRCO" || strTipoTransaccionCve.ToUpper().Trim() == "SMDACL" || strTipoTransaccionCve.ToUpper().Trim() == "SMRMTO" || strTipoTransaccionCve.ToUpper().Trim() == "SMRI" || strTipoTransaccionCve.ToUpper().Trim() == "SMRTAR" || strTipoTransaccionCve.ToUpper().Trim() == "SAMEVE" || strTipoTransaccionCve.ToUpper().Trim() == "SMEREC" || strTipoTransaccionCve.ToUpper().Trim() == "SGRANE" || strTipoTransaccionCve.ToUpper().Trim() == "SMELOG" || strTipoTransaccionCve.ToUpper().Trim() == "SMECAD" || strTipoTransaccionCve.ToUpper().Trim() == "SACAFI" || strTipoTransaccionCve.ToUpper().Trim() == "ENCAFI" || strTipoTransaccionCve.ToUpper().Trim() == "SMERMA" || strTipoTransaccionCve.ToUpper().Trim() == "EMERMA")
            {
                if (strTipoTransaccionCve.ToUpper().Trim() != "SGRANE")
                {
                    txtCveNomArticulo_mov2.Texts = strArticuloSel;
                }
                else
                {
                    if (getData.validarDataSet(ds_SGRANE))
                    {
                        txtCveNomArticulo_mov2.Texts = getData.RecuperarArticulo_contra(strTipoTransaccionCve.ToUpper().Trim(), txtCveNomArticulo.Texts.Split('-')[0].Trim()) + " - " + ds_SGRANE.Tables[0].Rows[0]["des1"].ToString().ToUpper().Trim();
                    }
                    else
                        txtCveNomArticulo_mov2.Texts = getData.RecuperarArticulo_contra(strTipoTransaccionCve.ToUpper().Trim(), txtCveNomArticulo.Texts.Split('-')[0].Trim());
                }

                listBResultadosArt_mov2.Visible = false;

                if (strTipoTransaccionCve.ToUpper().Trim() == "SMEREC")
                {
                    txtCveNomArticulo_mov2.Texts = "0050104 - JAMON (RECORTE)";
                    listBResultadosArt_mov2.Visible = false;
                    ds = getData.RecuperarDatosArticulo("0050104", lbl_salm_d.Text.Trim());
                    lbl_factor_mo2.Text = "1";
                }
                else
                {
                    ds = getData.RecuperarDatosArticulo(txtCveNomArticulo.Texts.Split('-')[0].Trim(), lbl_salm_d.Text.Trim());
                    lbl_factor_mo2.Text = ds.Tables[0].Rows[0]["contenido"].ToString();
                }

                if (getData.validarDataSet(ds) && strTipoTransaccionCve.ToUpper().Trim() != "SGRANE")
                {
                    txtCveNomMotivoMov_mov2.Texts = "";
                    Refresh();
                    txtEmpaque_mov2.Texts = ds.Tables[0].Rows[0]["Empaque"].ToString();
                    txtFactor_mov2.Texts = ds.Tables[0].Rows[0]["Factor"].ToString();
                    txtExistencia_mov2.Texts = ds.Tables[0].Rows[0]["Existenca"].ToString();
                    txtCosto_mov2.Texts = ds.Tables[0].Rows[0]["Costo"].ToString();
                    txtMoneda_mov2.Texts = ds.Tables[0].Rows[0]["Moneda"].ToString();
                    txtIVAart_mov2.Texts = ds.Tables[0].Rows[0]["IVA"].ToString();
                    string strTipo = ds.Tables[0].Rows[0]["Controlado"].ToString();
                    txtCveNomMotivoMov_mov2.Texts = "IS - INVENTARIO SELECTIVO";
                    lbl_factor_mo2.Text = "1";

                    if (strTipo.Equals("N"))
                    {
                        txtCantMover_mov2.MaxLength = 5;
                        txtCantMover_mov2.KeyDown -= new KeyEventHandler(TxtCantMoverEntero_mov2_KeyDown);
                        txtCantMover_mov2.KeyDown += new KeyEventHandler(TxtCantMoverEntero_mov2_KeyDown);
                    }
                    else if (strTipo.Equals("P"))
                    {
                        txtCantMover_mov2.MaxLength = 8;
                        txtCantMover_mov2.KeyDown -= new KeyEventHandler(TxtCantMoverDecimal_mov2_KeyDown);
                        txtCantMover_mov2.KeyDown += new KeyEventHandler(TxtCantMoverDecimal_mov2_KeyDown);
                    }

                    txtCantMover_mov2.Focus();
                }
                else if (getData.validarDataSet(ds_SGRANE) && strTipoTransaccionCve.ToUpper().Trim() == "SGRANE")
                {
                    txtCveNomMotivoMov_mov2.Texts = "";
                    Refresh();
                    txtEmpaque_mov2.Texts = ds_SGRANE.Tables[0].Rows[0]["Empaque"].ToString();
                    txtFactor_mov2.Texts = ds_SGRANE.Tables[0].Rows[0]["Factor"].ToString();
                    txtExistencia_mov2.Texts = ds_SGRANE.Tables[0].Rows[0]["Existenca"].ToString();
                    txtCosto_mov2.Texts = ds_SGRANE.Tables[0].Rows[0]["Costo"].ToString();
                    txtMoneda_mov2.Texts = ds_SGRANE.Tables[0].Rows[0]["Moneda"].ToString();
                    txtIVAart_mov2.Texts = ds_SGRANE.Tables[0].Rows[0]["IVA"].ToString();
                    string strTipo = ds_SGRANE.Tables[0].Rows[0]["Controlado"].ToString();
                    txtCveNomMotivoMov_mov2.Texts = "IS - INVENTARIO SELECTIVO";

                    if (strTipoTransaccionCve.ToUpper().Trim() == "SGRANE")
                        lbl_factor_mo2.Text = ds_SGRANE.Tables[0].Rows[0]["contenido"].ToString();
                    else
                        lbl_factor_mo2.Text = "1";

                    if (strTipo.Equals("N"))
                    {
                        txtCantMover_mov2.MaxLength = 5;
                        txtCantMover_mov2.KeyDown -= new KeyEventHandler(TxtCantMoverEntero_mov2_KeyDown);
                        txtCantMover_mov2.KeyDown += new KeyEventHandler(TxtCantMoverEntero_mov2_KeyDown);
                    }
                    else if (strTipo.Equals("P"))
                    {
                        txtCantMover_mov2.MaxLength = 8;
                        txtCantMover_mov2.KeyDown -= new KeyEventHandler(TxtCantMoverDecimal_mov2_KeyDown);
                        txtCantMover_mov2.KeyDown += new KeyEventHandler(TxtCantMoverDecimal_mov2_KeyDown);
                    }

                    txtCantMover_mov2.Focus();
                }
            }

        }

        private void ComboSeleccionadoArt_mov2()
        {
            txtCveNomArticulo_mov2.Texts = listBResultadosArt_mov2.SelectedItem.ToString();
            listBResultadosArt_mov2.Visible = false;
            comboSelArt_mov2 = true;

            DataSet ds = getData.RecuperarDatosArticulo(txtCveNomArticulo_mov2.Texts.Split('-')[0].Trim(), lbl_salm_d.Text.Trim());

            if (getData.validarDataSet(ds))
            {
                txtCveNomMotivoMov_mov2.Texts = "";
                Refresh();
                txtEmpaque_mov2.Texts = ds.Tables[0].Rows[0]["Empaque"].ToString();
                txtFactor_mov2.Texts = ds.Tables[0].Rows[0]["Factor"].ToString();
                txtExistencia_mov2.Texts = ds.Tables[0].Rows[0]["Existenca"].ToString();
                txtCosto_mov2.Texts = ds.Tables[0].Rows[0]["Costo"].ToString();
                txtMoneda_mov2.Texts = ds.Tables[0].Rows[0]["Moneda"].ToString();
                txtIVAart_mov2.Texts = ds.Tables[0].Rows[0]["IVA"].ToString();
                string strTipo = ds.Tables[0].Rows[0]["Controlado"].ToString();
                txtCveNomMotivoMov_mov2.Texts = "IS - INVENTARIO SELECTIVO";
                if (strTipo.Equals("N"))
                {
                    txtCantMover_mov2.MaxLength = 5;
                    txtCantMover_mov2.KeyDown -= new KeyEventHandler(TxtCantMoverEntero_mov2_KeyDown);
                    txtCantMover_mov2.KeyDown += new KeyEventHandler(TxtCantMoverEntero_mov2_KeyDown);
                }
                else if (strTipo.Equals("P"))
                {
                    txtCantMover_mov2.MaxLength = 8;
                    txtCantMover_mov2.KeyDown -= new KeyEventHandler(TxtCantMoverDecimal_mov2_KeyDown);
                    txtCantMover_mov2.KeyDown += new KeyEventHandler(TxtCantMoverDecimal_mov2_KeyDown);
                }

                txtCantMover_mov2.Focus();
            }
        }

        #endregion Artículo

        #region Motivo Movimiento

        private void txtCveNomMotivoMov__TextChanged(object sender, EventArgs e)
        {
            if (txtCveNomMotivoMov.Texts.Trim().Length > 1)
            {
                DataSet dsDatos = new DataSet();
                dsDatos = getData.RecuperarMotivos(txtCveNomMotivoMov.Texts);

                listBResultadosMotMov.Items.Clear();
                if (getData.validarDataSet(dsDatos))
                {
                    foreach (DataRow row in dsDatos.Tables[0].Rows)
                        listBResultadosMotMov.Items.Add(row["Descripcion"]);

                    int tam = listBResultadosMotMov.Items.Count * 18;
                    if (tam < 274)
                        listBResultadosMotMov.Height = (tam == 18) ? 20 : tam;
                    else
                        listBResultadosMotMov.Height = 274;

                }
                else
                {
                    listBResultadosMotMov.Items.Add("Sin resultados.");
                }
                //listBResultadosMotMov.Visible = true;
            }
            else
            {
                listBResultadosMotMov.Items.Clear();
                listBResultadosMotMov.Visible = false;
            }
        }

        private void txtCveNomMotivoMov_mov2__TextChanged(object sender, EventArgs e)
        {
            if (txtCveNomMotivoMov_mov2.Texts.Trim().Length > 1)
            {
                DataSet dsDatos = new DataSet();
                dsDatos = getData.RecuperarMotivos(txtCveNomMotivoMov_mov2.Texts);

                listBResultadosMotMov_mov2.Items.Clear();
                if (getData.validarDataSet(dsDatos))
                {
                    foreach (DataRow row in dsDatos.Tables[0].Rows)
                        listBResultadosMotMov_mov2.Items.Add(row["Descripcion"]);

                    int tam = listBResultadosMotMov_mov2.Items.Count * 18;
                    if (tam < 274)
                        listBResultadosMotMov_mov2.Height = (tam == 18) ? 20 : tam;
                    else
                        listBResultadosMotMov_mov2.Height = 274;

                }
                else
                {
                    listBResultadosMotMov_mov2.Items.Add("Sin resultados.");
                }
                //listBResultadosMotMov_mov2.Visible = true;
            }
            else
            {
                listBResultadosMotMov_mov2.Items.Clear();
                listBResultadosMotMov_mov2.Visible = false;
            }
        }

        private void txtCveNomMotivoMov_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if ((e.KeyCode == Keys.Tab || e.KeyCode == Keys.Down) && listBResultadosMotMov.Visible)
            {
                listBResultadosMotMov.SetSelected(0, true);
                listBResultadosMotMov.Focus();
            }
            else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                if (comboSelMotMov)
                {
                    txtCveNomMotivoMov.Texts = "";
                    comboSelMotMov = false;
                }
            }
        }

        private void txtCveNomMotivoMov_mov2_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if ((e.KeyCode == Keys.Tab || e.KeyCode == Keys.Down) && listBResultadosMotMov_mov2.Visible)
            {
                listBResultadosMotMov_mov2.SetSelected(0, true);
                listBResultadosMotMov_mov2.Focus();
            }
            else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                if (comboSelMotMov_mov2)
                {
                    txtCveNomMotivoMov_mov2.Texts = "";
                    comboSelMotMov_mov2 = false;
                }
            }
        }

        private void listBResultadosMotMov_Click(object sender, EventArgs e)
        {
            ComboSeleccionadoMotMov();
        }

        private void listBResultadosMotMov_mov2_Click(object sender, EventArgs e)
        {
            ComboSeleccionadoMotMov_mov2();
        }

        private void listBResultadosMotMov_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ComboSeleccionadoMotMov();
            }
        }

        private void listBResultadosMotMov_mov2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ComboSeleccionadoMotMov_mov2();
            }
        }

        private void ComboSeleccionadoMotMov()
        {
            txtCveNomMotivoMov.Texts = listBResultadosMotMov.SelectedItem.ToString();
            listBResultadosMotMov.Visible = false;
            comboSelMotMov = true;

            gridArticulos.Focus();
        }

        private void ComboSeleccionadoMotMov_mov2()
        {
            txtCveNomMotivoMov_mov2.Texts = listBResultadosMotMov_mov2.SelectedItem.ToString();
            listBResultadosMotMov_mov2.Visible = false;
            comboSelMotMov_mov2 = true;

            gridArticulos_mov2.Focus();
        }

        #endregion Motivo Movimiento

        #region Botones

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar = true;
            Guardar();
        }

        private void btnESCIgnorar_Click(object sender, EventArgs e)
        {
            //if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //{
            //    this.Close();
            //}
            if ((!txt_Proveedor.Visible && !ddl_Proveedor.Visible) || (txt_Proveedor.Visible && ddl_Proveedor.Visible && ddl_Proveedor.Enabled))
            {
                if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else if (!txt_Proveedor.Visible && ddl_Proveedor.Visible && !ddl_Proveedor.Enabled)
            {
                if (MessageBox.Show("Se limpiaran los grids para volver a seleccionar otro proveedor\n¿Está seguro de continuar?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ddl_Proveedor.SelectedIndex = 0;
                    ddl_Proveedor.Enabled = true;
                    txt_Proveedor.Texts = "";
                    txt_Proveedor.Visible = true;

                    string[] articuloS1 = new string[listArt.Count];
                    string[] articuloS2 = new string[listArt_mov2.Count];

                    for (int i = listArt.Count; i > 0; i--)
                    {
                        listArt.RemoveAt(i - 1);
                    }

                    for (int i = listArt_mov2.Count; i > 0; i--)
                    {
                        listArt_mov2.RemoveAt(i - 1);
                    }

                    LimpiarCamposAgregar();
                    LimpiarCamposAgregar_mov2();
                    Calcular();
                    Calcular_mov2();
                    gridArticulos.DataSource = null;
                    gridArticulos_mov2.DataSource = null;
                    txt_Proveedor.Focus();
                }
            }
        }

        #endregion Botones

        #region eventos TextBox

        private void txtCantMover_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtCantMover_mov2_KeyDown(object sender, KeyEventArgs e)
        {

        }
        
        private void TxtCantMoverDecimal_KeyDown(object sender, KeyEventArgs e)
        {
            if (ControlInterfaz.TxtValidaNumDecimal_KeyPress(sender, e))
            {
                e.SuppressKeyPress = false;
            }
            else if (e.KeyCode == Keys.V && e.Control)
            {
                e.SuppressKeyPress = true;
            }
            else
            {
                e.SuppressKeyPress = true;
            }
        }

        private void TxtCantMoverEntero_KeyDown(object sender, KeyEventArgs e)
        {
            if (ControlInterfaz.TxtValidaNumEntero_KeyPerss(sender, e))
            {
                e.SuppressKeyPress = false;
            }
            else if (e.KeyCode == Keys.V && e.Control)
            {
                e.SuppressKeyPress = true;
                //Refresh();
                //string strText = txtCantMover.Texts.Trim().Split('.')[0];
                //txtCantMover.Texts = strText;
            }
            else
            {
                e.SuppressKeyPress = true;
            }
        }

        private void TxtCantMoverDecimal_mov2_KeyDown(object sender, KeyEventArgs e)
        {
            if (ControlInterfaz.TxtValidaNumDecimal_KeyPress(sender, e))
            {
                e.SuppressKeyPress = false;
            }
            else if (e.KeyCode == Keys.V && e.Control)
            {
                e.SuppressKeyPress = true;
            }
            else
            {
                e.SuppressKeyPress = true;
            }
        }

        private void TxtCantMoverEntero_mov2_KeyDown(object sender, KeyEventArgs e)
        {
            if (ControlInterfaz.TxtValidaNumEntero_KeyPerss(sender, e))
            {
                e.SuppressKeyPress = false;
            }
            else if (e.KeyCode == Keys.V && e.Control)
            {
                e.SuppressKeyPress = true;
                //Refresh();
                //string strText = txtCantMover.Texts.Trim().Split('.')[0];
                //txtCantMover.Texts = strText;
            }
            else
            {
                e.SuppressKeyPress = true;
            }
        }

        private void txtCantMover_KeyUp(object sender, KeyEventArgs e)
        {
            ControlInterfaz.TxtValidaCtrlVNoLetra_KeyUp(sender, e);
        }

        private void txtCantMover_mov2_KeyUp(object sender, KeyEventArgs e)
        {
            ControlInterfaz.TxtValidaCtrlVNoLetra_KeyUp(sender, e);
        }

        private void txtCantMover_Leave(object sender, EventArgs e)
        {
            ControlInterfaz.DisenoNumero_Leave(sender, e);
        }

        private void txtCantMover_mov2_Leave(object sender, EventArgs e)
        {
            ControlInterfaz.DisenoNumero_Leave(sender, e);
        }

        #endregion eventos TextBox

        private void ddl_Proveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddl_Proveedor.SelectedIndex > 0)
            {
                txtCveNomArticulo.Enabled = true;
                txtCantMover.Enabled = true;
                gridArticulos.Enabled = true;
                ddl_Proveedor.Enabled = false;
            }
            else
            {
                txtCveNomArticulo.Enabled = false;
                txtCantMover.Enabled = false;
                gridArticulos.Enabled = false;
                ddl_Proveedor.Enabled = true;
            }
        }

        private void txt_Proveedor__TextChanged(object sender, EventArgs e)
        {
            listBProveedor.Visible = false;
            if (txt_Proveedor.Texts.Trim().Length > 3)
            {
                DataTable dtProveedores = getData.Recupera_Proveedor_Busqueda(txt_Proveedor.Texts.Trim());
                listBProveedor.Visible = true;

                listBProveedor.Items.Clear();
                if (getData.validarDataTable(dtProveedores))
                {
                    foreach (DataRow row in dtProveedores.Rows)
                        listBProveedor.Items.Add(row["nom"]);

                    int tam = listBProveedor.Items.Count * 18;
                    if (tam < 274)
                        listBProveedor.Height = (tam == 18) ? 20 : tam;
                    else
                        listBProveedor.Height = 274;

                }
                else
                {
                    listBProveedor.Items.Add("Sin resultados.");
                }

            }
        }

        private void listBProveedor_Click(object sender, EventArgs e)
        {
            seleccionaProveedorComboNuevo();
        }

        private void listBProveedor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                seleccionaProveedorComboNuevo();
            }
        }

        private void seleccionaProveedorComboNuevo()
        {
            string strSeleccion = "";

            try
            {
                strSeleccion = listBProveedor.SelectedItem.ToString();

                if (strSeleccion.Trim() != "Sin resultados.")
                {
                    ddl_Proveedor.SelectedValue = strSeleccion.Split('-')[0].Trim();
                    listBProveedor.Visible = false;
                    txt_Proveedor.Visible = false;
                    txtCveNomArticulo.Focus();
                }
            }
            catch { }
        }

        private void txt_Proveedor_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if ((e.KeyCode == Keys.Tab || e.KeyCode == Keys.Down) && listBProveedor.Visible)
            {
                listBProveedor.SetSelected(0, true);
                listBProveedor.Focus();
            }
            else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                //if (comboSelArt)
                //{
                //    txtCveNomArticulo.Texts = "";
                //    comboSelArt = false;
                //}
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (txtCantMover.ContainsFocus || txtCveNomArticulo.ContainsFocus || txtCveNomMotivoMov.ContainsFocus || listBResultadosArt.ContainsFocus || listBResultadosMotMov.ContainsFocus)
                lbl_focus.Text = "Mov 01";

            if (txtCantMover_mov2.ContainsFocus || txtCveNomArticulo_mov2.ContainsFocus || txtCveNomMotivoMov_mov2.ContainsFocus || listBResultadosArt_mov2.ContainsFocus || listBResultadosMotMov_mov2.ContainsFocus)
                lbl_focus.Text = "Mov 02";

            if (keyData == Keys.Escape)
            {
                if ((!txt_Proveedor.Visible && !ddl_Proveedor.Visible) || (txt_Proveedor.Visible && ddl_Proveedor.Visible && ddl_Proveedor.Enabled))
                {
                    if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        this.Close();
                        return true;
                    }
                }
                else if (!txt_Proveedor.Visible && ddl_Proveedor.Visible && !ddl_Proveedor.Enabled)
                {
                    if (MessageBox.Show("Se limpiaran los grids para volver a seleccionar otro proveedor\n¿Está seguro de continuar?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        ddl_Proveedor.SelectedIndex = 0;
                        ddl_Proveedor.Enabled = true;
                        txt_Proveedor.Texts = "";
                        txt_Proveedor.Visible = true;

                        string[] articuloS1 = new string[listArt.Count];
                        string[] articuloS2 = new string[listArt_mov2.Count];

                        for (int i = listArt.Count; i > 0; i--)
                        {
                            listArt.RemoveAt(i - 1);
                        }

                        for (int i = listArt_mov2.Count; i > 0; i--)
                        {
                            listArt_mov2.RemoveAt(i - 1);
                        }

                        LimpiarCamposAgregar();
                        LimpiarCamposAgregar_mov2();
                        Calcular();
                        Calcular_mov2();
                        gridArticulos.DataSource = null;
                        gridArticulos_mov2.DataSource = null;
                        txt_Proveedor.Focus();
                    }
                }
            }
            else if (keyData == Keys.F4)
            {
                guardar = true;
                Guardar();
            }
            else if (keyData == Keys.Enter && lbl_focus.Text == "Mov 01" && !listBResultadosArt.Visible && !listBResultadosMotMov.Visible && ((!txt_Proveedor.Visible && !ddl_Proveedor.Visible) || (ddl_Proveedor.Visible && !ddl_Proveedor.Enabled)))
            {
                AgregarArticulo();
            }
            else if (keyData == Keys.Enter && lbl_focus.Text == "Mov 02" && !listBResultadosArt_mov2.Visible && !listBResultadosMotMov_mov2.Visible && ((!txt_Proveedor.Visible && !ddl_Proveedor.Visible) || (txt_Proveedor.Visible && ddl_Proveedor.Visible && ddl_Proveedor.Enabled)))
            {
                AgregarArticulo_mov2();
            }
            else if (keyData == Keys.F12)
            {
                if (lbl_focus.Text.Trim() == "" || lbl_focus.Text.Trim() == "Mov 01")
                    txtCveNomArticulo_mov2.Focus();
                else if (lbl_focus.Text.Trim() == "Mov 02")
                    txtCveNomArticulo.Focus();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
