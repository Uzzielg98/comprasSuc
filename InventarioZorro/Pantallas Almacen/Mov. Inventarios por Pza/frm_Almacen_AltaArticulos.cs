using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ComprasPlaza
{
    public partial class frm_Almacen_AltaArticulos : Form
    {
        private static bool comboSelArt;
        private static bool comboSelMotMov;
        public bool guardar;
        public List<Articulos> listArt;
        public string strConsecCorig = "";
        public string strConsecCorig_mov_01 = "";
        private static string strAlmacen;
        private static string strAlmacenDest;
        private static string strSAlmacenDest;
        private static string strTipoTransaccion;
        private static string strTipoTransaccionCve;
        private static string strTraspaso = "";
        private static string strComentario01 = "";
        private static string strComentario02 = "";

        public frm_Almacen_AltaArticulos(string strAlm, string strSAlmDes, string strTipoTra, string strTipoTraCve, string strConsec_orig_base, string strComentarioEnt_01, string strComentarioEnt_02)
        {
            InitializeComponent();
            guardar = false;
            listArt = new List<Articulos>();
            strAlmacen = strAlm;
            strAlmacenDest = "";
            strSAlmacenDest = strSAlmDes;
            if(strSAlmDes.Trim() != "")
            {
                strAlmacenDest = strSAlmDes.Trim().Substring(0, 3);
            }
            else
            {
                strAlmacenDest = strAlm.Trim().Substring(0, 3);
                strSAlmacenDest = strAlm;
            }
            strTipoTransaccion = strTipoTra;
            strTipoTransaccionCve = strTipoTraCve;
            strConsecCorig_mov_01 = strConsec_orig_base;
            strComentario01 = strComentarioEnt_01;
            strComentario02 = strComentarioEnt_02;
        }

        private void Frm_Almacen_AltaArticulos_Load(object sender, EventArgs e)
        {
            colocarColumnas_GridArticulos();
            
            lbNombreUsuario.Text = ControlInterfaz.UsuarioNombre;
            lbPuestoUsuario.Text = ControlInterfaz.UsuarioPuesto;
            lbl_Movimiento.Text = strTipoTransaccionCve;
            lbl_Movimiento_descripcion_01.Text = getData.RegresaDatosTipoTra(lbl_Movimiento.Text);
            lbl_salm.Text = strAlmacen.ToUpper();
            lbl_alm.Text = strAlmacen.ToUpper().Trim().Substring(0, 3);
            lbl_consec_orig.Text = strConsecCorig_mov_01;
            if (strConsecCorig_mov_01.Trim() == "")
                strTraspaso = "1";
            else
                strTraspaso = "2";

            LimpiarRegistrosTemporal();
            AgregarArticuloConsecOrig();
            lbl_proveedor.Visible = false;
            ddl_Proveedor.Visible = false;
            txt_Proveedor.Visible = false;
            if (lbl_Movimiento.Text.ToUpper().Trim() == "DVSREF" || lbl_Movimiento.Text.ToUpper().Trim() == "SFMCC")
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

        private void LimpiarRegistrosTemporal()
        {
            getData.EliminaDetalleTemporal(strTipoTransaccionCve, ControlInterfaz.UsuarioLog);
        }

        private void Calcular()
        {
            var result = (from m in listArt select m).ToList();
            txtSubTotal.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.Costo * double.Parse(X.CantMover)));
            txtIVA.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.costoIVA));
            txtTotal.Texts = ControlInterfaz.ValidarNumeroFormat(result.Sum(X => X.costoIVAPzas));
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

                if (listArt.Any(X => X.Clave == txtCveNomArticulo.Texts.Split('-')[0]))
                {
                    if (MessageBox.Show("El artículo ya se encuentra agregado ¿Deseas sumarlo?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.No)
                    {
                        return;
                    }
                    else
                    {
                        listArt.Where(X => X.Clave == txtCveNomArticulo.Texts.Split('-')[0]).
                            Select(Y => {
                                Y.CantMover =
                                ControlInterfaz.ValidarNumeroFormat(double.Parse(Y.CantMover) + double.Parse(txtCantMover.Texts));
                                return Y;
                            }).ToList();

                        MessageBox.Show("Se ha sumado la Cant. a Mover.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                        LimpiarCamposAgregar();
                        gridArticulos.Refresh();
                        Calcular();
                        return;
                    }
                }

                Articulos art = new Articulos
                {
                    Id = listArt.Count + 1,
                    Clave = txtCveNomArticulo.Texts.Split('-')[0],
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
                gridArticulos.DataSource = null;
                gridArticulos.DataSource = listArt;
                gridArticulos.Refresh();
                Calcular();
                LimpiarCamposAgregar();
                txtCveNomArticulo.Focus();
                MessageBox.Show("Artículo agregado.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { txtCveNomArticulo.Focus(); }
        }

        private void AgregarArticuloConsecOrig()
        {
            if (lbl_consec_orig.Text.Trim() != "")
            {
                DataSet dsArt = getData.Recupera_Articulo_INVMDT(lbl_cia.Text.Trim(), lbl_alm.Text.Trim(), lbl_salm.Text, lbl_consec_orig.Text.Trim());

                if (dsArt.Tables.Count > 0)
                {
                    foreach (DataRow DR in dsArt.Tables[0].Rows)
                    {
                        try
                        {
                            Articulos art = new Articulos
                            {
                                Id = listArt.Count + 1,
                                Clave = DR["cve_art"].ToString().Trim(),
                                Descripcion = DR["des_art"].ToString().Trim(),
                                Empaque = DR["emp_ori"].ToString().Trim(),
                                Factor = DR["fac_ori"].ToString().Trim(),
                                Excistencia = DR["existencia"].ToString().Trim(),
                                Costo = double.Parse(DR["costo"].ToString().Trim()),
                                Moneda = DR["cve_mon"].ToString().Trim(),
                                CantMover = DR["unid"].ToString().Trim(),
                                ClaveMotivoMov = DR["cod_ajus"].ToString().Trim(),
                                DescripcionMotivoMov = DR["des"].ToString().Trim(),
                                IVA = double.Parse(DR["IVA"].ToString().Trim()),
                                costoIVA = double.Parse(DR["costoIVA"].ToString().Trim()),
                                costoIVAPzas = double.Parse(DR["costoIVAPzas"].ToString().Trim())
                            };

                            listArt.Add(art);
                        }
                        catch { }
                    }
                    gridArticulos.DataSource = null;
                    gridArticulos.DataSource = listArt;
                    gridArticulos.Refresh();
                    Calcular();
                    LimpiarCamposAgregar();
                    txtCveNomArticulo.Focus();

                    txtCveNomArticulo.Enabled = false;
                    txtCantMover.Enabled = false;
                    txtCveNomMotivoMov.Enabled = false;
                    gridArticulos.Enabled = false;

                }
            }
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
                for(int i = 1; i<strNombreEntrada_spilt.Length; i++)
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
            string strConfirmaJC = "";
            if (gridArticulos.Rows.Count < 1)
            {
                MessageBox.Show("No hay artículos cargados para guardar.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int intContadorCostoCero = 0;

            foreach (DataGridViewRow DR in gridArticulos.Rows)
            {
                if (double.Parse(DR.Cells["Costo"].Value.ToString().Trim()) == 0)
                    intContadorCostoCero++;
            }

            if (intContadorCostoCero > 0)
            {
                MessageBox.Show("No se puede generar los movimientos si hay artículos con costo cero. ", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int negativos = 0;
            foreach (DataGridViewRow DR in gridArticulos.Rows)
            {
                double dlValor = double.Parse(DR.Cells["CantMover"].Value.ToString().Trim());
                string strArtNega = DR.Cells["Clave"].Value.ToString().Trim();

                DataTable dtValidaMovSalida = getData.ValidaMovimientoSalida(lbl_Movimiento.Text);

                if(dtValidaMovSalida.Rows.Count > 0)
                {
                    DataTable dtValidaMovSalidaExistencia = getData.RecuperaValidaExistencia(strArtNega, lbl_salm.Text.Trim(), dlValor.ToString());
                    Double dlExisNeg = double.Parse(dtValidaMovSalidaExistencia.Rows[0][0].ToString().Trim());
                    if (dlExisNeg < 0)
                        negativos++;
                }
            }

            if(negativos > 0)
            {
                MessageBox.Show("No se puede generar los movimientos ya que la existencia de alguno de los artículos quedará en negativos.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("¿Seguro que desea guardar el movimiento?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpiarRegistrosTemporal();

                if (lbl_Movimiento.Text.Trim().ToUpper() == "COBFAL" || lbl_Movimiento.Text.Trim().ToUpper() == "COBMER")
                {
                    string strTRAN_Articulo_Hoy = "";
                    foreach (DataGridViewRow DR in gridArticulos.Rows)
                    {
                        DataTable dt_ValidacionENTEME_Abierto = getData.dt_validacionArticulo_Transaccion_Hoy(lbl_Movimiento.Text.Trim().ToUpper(), DR.Cells["Clave"].Value.ToString().Trim().PadRight(15, ' '));
                        foreach (DataRow DR_ENTEME in dt_ValidacionENTEME_Abierto.Rows)
                        {
                            strTRAN_Articulo_Hoy += "Artículo: " + DR_ENTEME["cve_art"].ToString().Trim() + " - Consecutivo: " + DR_ENTEME["consec_orig"].ToString().Trim() + "\n";
                        }
                    }

                    if (strTRAN_Articulo_Hoy.Trim() != "")
                    {
                        MessageBox.Show("No se puede realizar este movimiento ya que ya se ha generado un " + lbl_Movimiento.Text.Trim().ToUpper() + " el día de hoy con los artículos aquí enlistados:\n\n" + strTRAN_Articulo_Hoy, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                if (lbl_Movimiento.Text.Trim().ToUpper() == "SDICFV" || lbl_Movimiento.Text.Trim().ToUpper() == "EDICFV")
                {
                    string strMensajeError = "";
                    foreach (DataGridViewRow DR in gridArticulos.Rows)
                    {
                        Double dl_Cantidad = 0;

                        dl_Cantidad = double.Parse(DR.Cells["CantMover"].Value.ToString());

                        if (dl_Cantidad > 1)
                        {
                            strMensajeError += "El artículo " + DR.Cells["Clave"].Value.ToString().Trim() + " tiene un gramaje mayor a 1 KG\n";
                        }
                    }

                    if (strMensajeError.Trim() != "")
                    {
                        MessageBox.Show(strMensajeError, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                DataSet dsValidacionConfirma = getData.Recupera_Validacion_Transaccion_Traspaso(lbl_Movimiento.Text.Trim());
                foreach (DataTable DT in dsValidacionConfirma.Tables)
                {
                    foreach (DataRow DR in DT.Rows)
                    {
                        if (DR["req_autoriza"].ToString().Trim() == "1")
                        {
                            frm_Confirma_JefeCategoria forma = new frm_Confirma_JefeCategoria();
                            forma.ShowDialog();
                            strConfirmaJC = forma.strNombreJC;

                            if (strConfirmaJC.Trim() == "")
                            {
                                MessageBox.Show("Este movimiento requiere autorización, favor de ingresar el nombre para continuar.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                    }
                }

                if (lbl_Movimiento.Text.Trim().ToUpper() == "ENTEME")
                {
                    string strENTEME_ABIERTO_Articulo = "";
                    foreach (DataGridViewRow DR in gridArticulos.Rows)
                    {
                        DataTable dt_ValidacionENTEME_Abierto = getData.dt_validacionArticulo_ENTEME_Abierto(DR.Cells["Clave"].Value.ToString().Trim().PadRight(15, ' '));
                        foreach (DataRow DR_ENTEME in dt_ValidacionENTEME_Abierto.Rows)
                        {
                            strENTEME_ABIERTO_Articulo += "Artículo: " + DR_ENTEME["cve_art"].ToString().Trim() + " - Consecutivo: " + DR_ENTEME["consec_orig"].ToString().Trim() + "\n";
                        }
                    }

                    if (strENTEME_ABIERTO_Articulo.Trim() != "")
                    {
                        MessageBox.Show("No se puede realizar este movimiento ya que no se han cerrado los movimientos ENTEME con artículos aquí enlistados:\n\n" + strENTEME_ABIERTO_Articulo, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                if (lbl_Movimiento.Text.Trim().ToUpper() == "SACAFI" || lbl_Movimiento.Text.Trim().ToUpper() == "DVSREF" || lbl_Movimiento.Text.Trim().ToUpper() == "SFMCC")
                    strConfirmaJC = ddl_Proveedor.SelectedValue.ToString().Trim();

                int contador = 0;
                foreach (DataGridViewRow DR in gridArticulos.Rows)
                {
                    invmdt elementoDetalle = new invmdt();

                    getData.InsertarDetalleTemporal(strTipoTransaccionCve, ControlInterfaz.UsuarioLog, contador.ToString(), DR.Cells["Clave"].Value.ToString().Trim().PadRight(15, ' '), DR.Cells["Descripcion"].Value.ToString().Trim().PadRight(60, ' '), DR.Cells["CantMover"].Value.ToString(), DR.Cells["Empaque"].Value.ToString().Trim(), DR.Cells["Costo"].Value.ToString().Trim(), DR.Cells["ClaveMotivoMov"].Value.ToString().Trim());

                    contador++;
                }

                if (lbl_Movimiento.Text.Trim() == "SALEME" || lbl_Movimiento.Text.Trim() == "ETRAMA" || lbl_Movimiento.Text.Trim() == "EMRC" || lbl_Movimiento.Text.Trim() == "EMRS" || lbl_Movimiento.Text.Trim() == "EMRP" || lbl_Movimiento.Text.Trim() == "EMRCO")
                {
                    DataSet dsDiferenciaSALEME = getData.Recupera_Validacion_ENTEME(lbl_consec_orig.Text.Trim(), lbl_Movimiento.Text, ControlInterfaz.UsuarioLog);

                    if (dsDiferenciaSALEME.Tables.Count > 0)
                    {
                        if (dsDiferenciaSALEME.Tables[0].Rows.Count > 0)
                        {
                            frm_Diferencia_Art_Mov_Inv frmDif = new frm_Diferencia_Art_Mov_Inv();
                            frmDif.recepcionDatos(dsDiferenciaSALEME.Tables[0]);
                            frmDif.ShowDialog();
                            return;
                        }
                    }
                }

                String strConsecutivo = getData.ObtieneConsecutivo_invmhd(lbl_cia.Text, lbl_alm.Text, lbl_salm.Text);

                if (strConsecutivo.Trim() != "")
                {
                    strConsecutivo = strConsecutivo.PadLeft(8, ' ');
                    DataSet dsRespuestaEjecucion = getData.EjecutaAltaProceso(strConsecutivo, lbl_cia.Text, lbl_alm.Text, lbl_salm.Text, ControlInterfaz.UsuarioLog, strTipoTransaccionCve, strTipoTransaccion, strTraspaso, "", strAlmacenDest, strSAlmacenDest, lbl_consec_orig.Text, strComentario01, strComentario02, strConfirmaJC);

                    int intCOntadorTablas = dsRespuestaEjecucion.Tables.Count;
                    if (intCOntadorTablas > 0)
                    {
                        String strMensajeRespuesta = dsRespuestaEjecucion.Tables[intCOntadorTablas - 1].Rows[0][0].ToString().Trim();

                        if (strMensajeRespuesta == "Registro: OK")
                        {
                            listArt.Clear();
                            gridArticulos.DataSource = null;
                            gridArticulos.DataSource = listArt;
                            gridArticulos.Refresh();
                            Calcular();
                            LimpiarCamposAgregar();
                            txtCveNomArticulo.Focus();
                            MessageBox.Show("Num. Transacción Asignada: " + strConsecutivo, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frm_ConfirmaImpresion forma = new frm_ConfirmaImpresion();
                            forma.RecepcionDatos(strTipoTransaccionCve, strConsecutivo, lbl_alm.Text, lbl_salm.Text);
                            forma.ShowDialog();
                            strConsecCorig = strConsecutivo;
                            Close();
                        }
                        else
                        {

                        }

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
                    gridArticulos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos.Columns[3].Width = 60;

                    gridArticulos.Columns.Add("Empaque", "Empaque");
                    gridArticulos.Columns[4].DataPropertyName = "Empaque";
                    gridArticulos.Columns[4].ReadOnly = true;
                    gridArticulos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos.Columns[4].Width = 60;

                    gridArticulos.Columns.Add("Costo", "Costo");
                    gridArticulos.Columns[5].DataPropertyName = "Costo";
                    gridArticulos.Columns[5].ReadOnly = true;
                    gridArticulos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridArticulos.Columns[5].DefaultCellStyle.Format = "N2";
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

        private void GridArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 7)
            {
                if (MessageBox.Show("¿Esta segúro de eliminar el artículo?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Cursor.Current = Cursors.WaitCursor;

                    if (listArt.Count > 0) {
                        listArt.Where(X => X.Id > int.Parse(gridArticulos.Rows[e.RowIndex].Cells[0].Value.ToString()))
                            .Select(Y => { Y.Id -= 1; return Y; }).ToList();
                    }

                    listArt.RemoveAll(X => X.Clave == gridArticulos.Rows[e.RowIndex].Cells[1].Value.ToString());

                    gridArticulos.DataSource = null;
                    gridArticulos.DataSource = listArt;
                    gridArticulos.Refresh();
                    Calcular();
                }

                Cursor.Current = Cursors.Default;
            }
        }

        #endregion

        #region Artículo
        private void TxtCveNomArticulo_TextChanged(object sender, EventArgs e)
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
                dsDatos = getData.RecuperarArticulos(txtCveNomArticulo.Texts, lbl_salm.Text, lbl_Movimiento.Text.ToUpper().Trim(), strProveedor);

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

        private void TxtCveNomArticulo_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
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

        private void ListBResultadosArt_Click(object sender, EventArgs e)
        {
            ComboSeleccionadoArt();
        }

        private void ListBResultadosArt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ComboSeleccionadoArt();
            }
        }

        private void ComboSeleccionadoArt()
        {
            txtCveNomArticulo.Texts = listBResultadosArt.SelectedItem.ToString();
            listBResultadosArt.Visible = false;
            comboSelArt = true;

            DataSet ds = getData.RecuperarDatosArticulo(txtCveNomArticulo.Texts.Split('-')[0], lbl_salm.Text.Trim());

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
        }

        #endregion

        #region Motivo Movimiento
        private void TxtCveNomMotivoMov_TextChanged(object sender, EventArgs e)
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

        private void TxtCveNomMotivoMov_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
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

        private void ListBResultadoMotMov_Click(object sender, EventArgs e)
        {
            ComboSeleccionadoMotMov();
        }

        private void ListBResultadoMotMov_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ComboSeleccionadoMotMov();
            }
        }

        private void ComboSeleccionadoMotMov()
        {
            txtCveNomMotivoMov.Texts = listBResultadosMotMov.SelectedItem.ToString();
            listBResultadosMotMov.Visible = false;
            comboSelMotMov = true;

            gridArticulos.Focus();
        }

        #endregion

        #region Botones
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            guardar = true;
            Guardar();
        }

        private void BtnESCIgnorar_Click(object sender, EventArgs e)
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
                if (MessageBox.Show("Se limpiará el grid para volver a seleccionar otro proveedor\n¿Está seguro de continuar?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ddl_Proveedor.SelectedIndex = 0;
                    ddl_Proveedor.Enabled = true;
                    txt_Proveedor.Texts = "";
                    txt_Proveedor.Visible = true;

                    string[] articuloS1 = new string[listArt.Count];

                    for (int i = listArt.Count; i > 0; i--)
                    {
                        listArt.RemoveAt(i - 1);
                    }

                    LimpiarCamposAgregar();
                    Calcular();
                    gridArticulos.DataSource = null;
                    txt_Proveedor.Focus();
                }
            }
        }        

        #endregion

        #region eventos TextBox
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

        private void TxtCantMover_KeyUp(object sender, KeyEventArgs e)
        {
            ControlInterfaz.TxtValidaCtrlVNoLetra_KeyUp(sender, e);
        }

        private void TxtCantMover_Leave(object sender, EventArgs e)
        {
            ControlInterfaz.DisenoNumero_Leave(sender, e);
        }

        #endregion

        private void ddl_Proveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddl_Proveedor.SelectedIndex > 0)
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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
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

                        for (int i = listArt.Count; i > 0; i--)
                        {
                            listArt.RemoveAt(i - 1);
                        }

                        LimpiarCamposAgregar();
                        Calcular();
                        gridArticulos.DataSource = null;
                        txt_Proveedor.Focus();
                    }
                }
            }
            else if (keyData == Keys.F4)
            {
                guardar = true;
                Guardar();
            }
            else if (keyData == Keys.Enter && !listBResultadosArt.Visible && !listBResultadosMotMov.Visible && ((!txt_Proveedor.Visible && !ddl_Proveedor.Visible) || (ddl_Proveedor.Visible && !ddl_Proveedor.Enabled)))
            {
                AgregarArticulo();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
