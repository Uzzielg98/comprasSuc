using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ComprasPlaza
{
    public partial class frm_Almacen_MovInventarioXPza : Form
    {
        private static string strEventoSalida = "";
        private static string strEventoBusqueda = "";
        private static string strNombreModulo = "NET CompraPlaza"; // El sistema generará una instancia con el nombre del Mismo y del Usuario para evitar que se abran dos sesiones con el mismo usuario y evitar que se revuelvan los inventarios

        public frm_Almacen_MovInventarioXPza()
        {
            InitializeComponent();
        }

        private void Frm_MovInventarioXPza_Load(object sender, EventArgs e)
        {
            getData.Seguridad_TCALOCK_InsertaPrograma(ControlInterfaz.UsuarioPC, strNombreModulo, ControlInterfaz.UsuarioNomCto);

            lbNombreUsuario.Text = ControlInterfaz.UsuarioNombre;
            lbPuestoUsuario.Text = ControlInterfaz.UsuarioPuesto;
            lblAlm.Text = ControlInterfaz.Almacen;

            llenaCombo_TipoTransacciones();
            strEventoSalida = "0";
            revisionEventoSalida();
            txt_ConsecOrig_revision.Focus();

            tTInfo.ShowAlways = true;
            tTInfo.SetToolTip(txtTipoTransaccion, "Teclee el nombre o descripción transacción a realizar.");
        }

        private void revisionEventoSalida()
        {
            btnImprimir.Visible = false;
            btn_foliosPendientes.Visible = false;
            btnAltaMov.Enabled = false;
            strEventoBusqueda = "";
            if (strEventoSalida == "0")
            {
                // Seleccion Inicial. Campos en blanco, y bloqueados, a excepción del consec_orig
                btn_foliosPendientes.Visible = true;
                camposBloqueados();
                txt_ConsecOrig_revision.Focus();
            }
            else if (strEventoSalida == "1")
            {
                // Segunda Seleccion. Al querer generar un nuevo movimiento
                btn_foliosPendientes.Visible = false;
                strEventoBusqueda = "";

                if (txt_ConsecOrig_revision.Text.Trim() == "")
                {
                    camposDesbloqueados();
                }
                else
                {
                    DataSet dsConsecOrig = getData.Recuperar_movimientos_Consec_orig(txt_ConsecOrig_revision.Text);

                    if (dsConsecOrig.Tables.Count > 0)
                    {
                        if (dsConsecOrig.Tables[0].Rows.Count == 0)
                        {
                            MessageBox.Show("No hay información con el consecutivo " + txt_ConsecOrig_revision.Text.Trim(), ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            camposDesbloqueados();
                        }
                        else if (dsConsecOrig.Tables[0].Rows.Count > 0)
                        {
                            camposDesbloqueados_ConDatos(dsConsecOrig);
                            if(dsConsecOrig.Tables[0].Rows[0]["tpo_tra"].ToString().ToUpper().Trim() == "SACAFI")
                            {
                                DataSet dsDatos = getData.Recupera_Validacion_Transaccion_Traspaso_Disponible(dsConsecOrig.Tables[0].Rows[0]["tpo_tra"].ToString(), dsConsecOrig.Tables[0].Rows[0]["consec_orig"].ToString(), dsConsecOrig.Tables[0].Rows[0]["referencia"].ToString());

                                if (dsDatos.Tables.Count > 0)
                                {
                                    if (dsDatos.Tables[0].Rows.Count > 0)
                                    {
                                        frm_Cancelacion_Mov_cambiosFisicos forma = new frm_Cancelacion_Mov_cambiosFisicos();
                                        forma.recepcionFolio(dsConsecOrig.Tables[0].Rows[0]["consec_orig"].ToString());
                                        forma.ShowDialog();
                                        strEventoSalida = "0";
                                        revisionEventoSalida();
                                        return;
                                    }
                                    else
                                    {
                                        MessageBox.Show("No se encontraron datos de Cambio Físico con los datos ingresados", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                        btnAltaMov.Enabled = false;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("No hay información con el consecutivo " + txt_ConsecOrig_revision.Text.Trim(), ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        camposDesbloqueados();
                    }

                }
                cboTipoTransaccion.Focus();
            }
            Evento_CambioAlmacen();
            //Evento_CambioTransaccion();
        }

        private void camposBloqueados()
        {
            // Seleccion Inicial. Campos en blanco, y bloqueados, a excepción del consec_orig
            txt_ConsecOrig_revision.Text = "";
            txt_ConsecOrig_revision.Enabled = true;

            cboTipoTransaccion.SelectedIndex = 0;
            cboTipoTransaccion.Enabled = false;
            txt_Referencia.Text = "";
            txt_Referencia.Enabled = false;
            txt_Comentarios_01.Text = "";
            txt_Comentarios_01.Enabled = false;
            txt_Comentarios_02.Text = "";
            txt_Comentarios_02.Enabled = false;
            txtTipoTransaccion.Texts = "";
            txtTipoTransaccion.Enabled = false;
            lbl_descripcionAccion_TpoTra.Visible = false;
        }

        private void camposDesbloqueados()
        {
            txt_ConsecOrig_revision.Text = "";
            txt_ConsecOrig_revision.Enabled = false;

            cboTipoTransaccion.SelectedIndex = 0;
            txt_Referencia.Text = "";
            txt_Referencia.Enabled = false;
            txt_Comentarios_01.Text = "";
            txt_Comentarios_01.Enabled = true;
            txt_Comentarios_02.Text = "";
            txt_Comentarios_02.Enabled = true;
            btnAltaMov.Enabled = true;
            txtTipoTransaccion.Enabled = true;
            strEventoBusqueda = "1";
            txtTipoTransaccion.Focus();
            lbl_descripcionAccion_TpoTra.Visible = true;
        }

        private void camposDesbloqueados_ConDatos(DataSet dsConsecOrig)
        {
            txt_ConsecOrig_revision.Enabled = false;

            try { cboTipoTransaccion.SelectedValue = dsConsecOrig.Tables[0].Rows[0]["contra_trf"].ToString(); } catch { cboTipoTransaccion.SelectedIndex = 0; }
            cboTipoTransaccion.Enabled = false;
            cboAlmacen.SelectedValue = dsConsecOrig.Tables[0].Rows[0]["salm"].ToString();
            cboAlmacen.Enabled = false;
            txt_Referencia.Text = dsConsecOrig.Tables[0].Rows[0]["referencia"].ToString();
            txt_Referencia.Enabled = false;
            txt_Comentarios_01.Text = dsConsecOrig.Tables[0].Rows[0]["com1"].ToString();
            txt_Comentarios_01.Enabled = true;
            txt_Comentarios_02.Text = dsConsecOrig.Tables[0].Rows[0]["com2"].ToString();
            txt_Comentarios_02.Enabled = true;

            if (dsConsecOrig.Tables[0].Rows[0]["contra_trf"].ToString().Trim() != "" && dsConsecOrig.Tables[0].Rows[0]["contra_trf"].ToString().Trim() != "?" && dsConsecOrig.Tables[0].Rows[0]["contra_trf"].ToString().Trim() != "0")
            {
                btnAltaMov.Enabled = true;
            }
            else
            {
                btnAltaMov.Enabled = false;
            }

            DataSet dsDatos = getData.Recupera_Validacion_Transaccion_Traspaso_Disponible(dsConsecOrig.Tables[0].Rows[0]["tpo_tra"].ToString(), dsConsecOrig.Tables[0].Rows[0]["consec_orig"].ToString(), dsConsecOrig.Tables[0].Rows[0]["referencia"].ToString());

            if (dsDatos.Tables.Count > 0)
            {
                if (dsDatos.Tables[0].Rows.Count > 0)
                {
                    if (dsDatos.Tables[0].Rows[0]["destino"].ToString().Trim() != "")
                    {
                        MessageBox.Show("Este movimiento ya tiene hecha su contrapartida.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        btnAltaMov.Enabled = false;
                        return;
                    }
                    else
                    {
                        btnAltaMov.Enabled = true;
                    }
                }
                else
                {
                    MessageBox.Show("No se encontraron movimientos con los datos ingresados", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btnAltaMov.Enabled = false;
                    return;
                }
            }
            else
            {
                MessageBox.Show("No se encontraron movimientos con los datos ingresados", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAltaMov.Enabled = false;
                return;
            }

        }

        private void llenaCombo_Almacen()
        {
            txtAlmacen.Enabled = false;
            cboAlmacen.Enabled = false;
            txtDepartamento.Enabled = false;
            txtZona.Enabled = false;

            txtAlmacenDest.Enabled = false;
            cboAlmacenDest.Enabled = false;
            txtDepartamentoDest.Enabled = false;
            txtZonaDest.Enabled = false;

            lbl_datosDestino.Visible = false;
            label11.Visible = false;
            label9.Visible = false;
            label10.Visible = false;
            txtAlmacenDest.Visible = false;
            cboAlmacenDest.Visible = false;
            txtDepartamentoDest.Visible = false;
            txtZonaDest.Visible = false;

            txtAlmacen.Texts = "";
            cboAlmacen.DataSource = null;
            txtDepartamento.Texts = "";
            txtZona.Texts = "";
            txtAlmacenDest.Texts = "";
            cboAlmacenDest.DataSource = null;
            txtDepartamentoDest.Texts = "";
            txtZonaDest.Texts = "";

            if (txtTipoTra.Texts != "")
            {
                DataSet dtTransa = getData.Recupera_Contrapartida(txtTipoTra.Texts);

                if (dtTransa.Tables.Count > 0)
                {
                    if (dtTransa.Tables[0].Rows.Count > 0)
                    {
                        try
                        {
                            int intoConteo = 0;
                            String strSubAlmacenes = "", strAlmacenBase = "";

                            #region Origen

                            String strSubAlmOrigen01 = getData.Recupera_AlmacenesTpoTra(dtTransa.Tables[0].Rows[0]["tpo_tra"].ToString().Trim());
                            String[] strSubAlmOrigen01_splt = strSubAlmOrigen01.Split(';');

                            foreach (string cadena in strSubAlmOrigen01_splt)
                            {
                                if (cadena.Trim() != "")
                                {
                                    if (strSubAlmacenes.Trim() != "")
                                        strSubAlmacenes += ",";
                                    if (cadena.Trim().Length == 1)
                                    {
                                        strSubAlmacenes += "'" + lblAlm.Text + cadena + "'";
                                        intoConteo++;
                                        if (intoConteo == 1)
                                            strAlmacenBase = lblAlm.Text + cadena;
                                    }
                                }
                            }

                            DataSet dsDatos = getData.RecuperarAlmacenes(strSubAlmacenes);

                            if (getData.validarDataSetMultiple(dsDatos))
                            {
                                cboAlmacen.DataSource = dsDatos.Tables[0];
                                cboAlmacen.DisplayMember = "Descripcion";
                                cboAlmacen.ValueMember = "id";
                                if (strSubAlmacenes.Trim() != "" && strAlmacenBase.Trim() != "")
                                {
                                    if (strSubAlmacenes.Trim().Split(',').Length == 1)
                                    {
                                        cboAlmacen.SelectedValue = strAlmacenBase;
                                    }
                                    else
                                    {
                                        cboAlmacen.SelectedValue = "0";
                                        cboAlmacen.Enabled = true;
                                    }
                                }
                            }
                            cboAlmacen.Refresh();

                            #endregion Origen

                            #region Destino

                            intoConteo = 0; strSubAlmacenes = ""; strAlmacenBase = "";

                            if (dtTransa.Tables[0].Rows[0]["mov_x_transaccion"].ToString().Trim() == "2" || txtTipoTra.Texts.Trim().ToUpper() == "SATRMA")
                            {
                                String strSubAlmOrigen02 = getData.Recupera_AlmacenesTpoTra(dtTransa.Tables[0].Rows[0]["contra_trf"].ToString().Trim());
                                String[] strSubAlmOrigen02_splt = strSubAlmOrigen02.Split(';');

                                foreach (string cadena in strSubAlmOrigen02_splt)
                                {
                                    if (cadena.Trim() != "")
                                    {
                                        if (strSubAlmacenes.Trim() != "")
                                            strSubAlmacenes += ",";
                                        if (cadena.Trim().Length == 1)
                                        {
                                            strSubAlmacenes += "'" + lblAlm.Text + cadena + "'";
                                            intoConteo++;
                                            if (intoConteo == 1)
                                                strAlmacenBase = lblAlm.Text + cadena;
                                        }
                                    }
                                }

                                if(txtTipoTra.Texts.Trim().ToUpper() != "SATRMA")
                                {
                                    DataSet dsDatosDest = getData.RecuperarAlmacenes(strSubAlmacenes);

                                    if (getData.validarDataSetMultiple(dsDatosDest))
                                    {
                                        cboAlmacenDest.DataSource = dsDatosDest.Tables[0];
                                        cboAlmacenDest.DisplayMember = "Descripcion";
                                        cboAlmacenDest.ValueMember = "id";
                                        if (strSubAlmacenes.Trim() != "" && strAlmacenBase.Trim() != "")
                                        {
                                            lbl_datosDestino.Visible = true;
                                            label11.Visible = true;
                                            label9.Visible = true;
                                            label10.Visible = true;
                                            txtAlmacenDest.Visible = true;
                                            cboAlmacenDest.Visible = true;
                                            txtDepartamentoDest.Visible = true;
                                            txtZonaDest.Visible = true;

                                            if (strSubAlmacenes.Trim().Split(',').Length == 1)
                                            {
                                                cboAlmacenDest.SelectedValue = strAlmacenBase;
                                            }
                                            else
                                            {
                                                cboAlmacenDest.SelectedValue = "0";
                                                cboAlmacenDest.Enabled = true;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    lbl_datosDestino.Visible = true;
                                    label11.Visible = true;
                                    label9.Visible = true;
                                    label10.Visible = true;
                                    txtAlmacenDest.Visible = true;
                                    cboAlmacenDest.Visible = true;
                                    txtDepartamentoDest.Visible = true;
                                    txtZonaDest.Visible = true;
                                }

                            }

                            #endregion Destino
                        }
                        catch (Exception er)
                        { MessageBox.Show("Error," + er.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                }

            }
        }

        private void llenaCombo_TipoTransacciones()
        {
            try
            {
                DataSet dsDatos = getData.RecuperarTransacciones();
                cboTipoTransaccion.DataSource = null;
                if (getData.validarDataSetMultiple(dsDatos))
                {
                    cboTipoTransaccion.DataSource = dsDatos.Tables[0];
                    cboTipoTransaccion.DisplayMember = "Descripcion";
                    cboTipoTransaccion.ValueMember = "id";
                    cboTipoTransaccion.SelectedIndex = 0;
                }
                cboTipoTransaccion.Refresh();
            }
            catch (Exception er)
            { MessageBox.Show("Error," + er.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Frm_MovInventarioXPza_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (strEventoSalida == "1")
                {
                    strEventoSalida = "0";
                    revisionEventoSalida();
                }
                else if (strEventoSalida == "0")
                {
                    if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        this.Close();
                    }
                }
            }
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txt_ConsecOrig_revision_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txt_ConsecOrig_revision_KeyDown(object sender, KeyEventArgs e)
        {
            // Text Box Consec_orig principal de revisión
            if (e.KeyCode == Keys.Enter)
            {
                strEventoSalida = "1";
                revisionEventoSalida();
            }
        }

        private void CboAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        {
            Evento_CambioAlmacen();
        }

        private void Evento_CambioAlmacen()
        {
            txtAlmacen.Texts = ""; txtDepartamento.Texts = ""; txtZona.Texts = "";
            if (cboAlmacen.SelectedIndex > 0)
            {
                txtAlmacen.Texts = cboAlmacen.SelectedValue.ToString();

                DataSet ds = getData.RecuperarDatosAlmacen(txtAlmacen.Texts);
                if (getData.validarDataSet(ds))
                {
                    txtDepartamento.Texts = ds.Tables[0].Rows[0]["Departamento"].ToString();
                    txtZona.Texts = ds.Tables[0].Rows[0]["Zona"].ToString();
                }

                if (cboTipoTransaccion.SelectedIndex > 0)
                {
                    if (txtTipoTra.Texts.Trim().ToUpper() == "SATRMA")
                    {
                        DataSet dsDatosDest = getData.RecuperarAlmacenes_esp(txtTipoTra.Texts.Trim().ToUpper(), cboAlmacen.SelectedValue.ToString());

                        if (getData.validarDataSetMultiple(dsDatosDest))
                        {
                            cboAlmacenDest.DataSource = dsDatosDest.Tables[0];
                            cboAlmacenDest.DisplayMember = "Descripcion";
                            cboAlmacenDest.ValueMember = "id";
                        }
                        cboAlmacenDest.SelectedValue = "0";
                        cboAlmacenDest.Enabled = true;
                    }
                }

            }
        }

        private void cboAlmacenDest_SelectedIndexChanged(object sender, EventArgs e)
        {
            Evento_CambioAlmacenDest();
        }

        private void Evento_CambioAlmacenDest()
        {
            txtAlmacenDest.Texts = ""; txtDepartamentoDest.Texts = ""; txtZonaDest.Texts = "";
            if (cboAlmacenDest.SelectedIndex > 0)
            {
                txtAlmacenDest.Texts = cboAlmacenDest.SelectedValue.ToString();

                DataSet ds = getData.RecuperarDatosAlmacen(txtAlmacenDest.Texts);
                if (getData.validarDataSet(ds))
                {
                    txtDepartamentoDest.Texts = ds.Tables[0].Rows[0]["Departamento"].ToString();
                    txtZonaDest.Texts = ds.Tables[0].Rows[0]["Zona"].ToString();
                }

                string strTransaccion = txtTipoTra.Texts.ToUpper().Trim();

                if (strTransaccion == "SATRMA")
                {
                    txt_Comentarios_01.Text = "SALIDA A SUB-ALMACEN  " + txtAlmacenDest.Texts.ToUpper().Trim();
                }
                else if (strTransaccion == "ETRAMA")
                {
                    txt_Comentarios_01.Text = "ENTRADA DE SUB-ALMACEN  " + txtAlmacen.Texts.ToUpper().Trim();
                }
            }
        }

        private void CboTipoTransaccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            Evento_CambioTransaccion();
        }

        private void Evento_CambioTransaccion()
        {
            txtTipoTra.Texts = "";
            
            if (cboTipoTransaccion.SelectedIndex > 0)
            {
                txtTipoTra.Texts = cboTipoTransaccion.SelectedValue.ToString();
                llenaCombo_Almacen();

                DataSet dsMovimientoRevision = getData.Recupera_Validacion_Transaccion_Traspaso(txtTipoTra.Texts.Trim());

                if (dsMovimientoRevision.Tables.Count > 0)
                {
                    if (dsMovimientoRevision.Tables[0].Rows.Count > 0)
                    {
                        if (dsMovimientoRevision.Tables[0].Rows[0]["traspaso"].ToString() == "2")
                        {
                            btnAltaMov.Enabled = false;

                            if (strEventoBusqueda == "")
                                return;

                            frm_BuscaTpoTraContraPartida forma = new frm_BuscaTpoTraContraPartida();
                            forma.recepcionDatos(dsMovimientoRevision.Tables[0].Rows[0]["contra_trf"].ToString());
                            forma.ShowDialog();
                            DataSet dsDatosMovimientoReplica = forma.dsRespuesta;

                            if (dsDatosMovimientoReplica == null)
                            {
                                btnAltaMov.Enabled = false;
                            }
                            else
                            {
                                if (dsDatosMovimientoReplica.Tables.Count > 0)
                                {
                                    if (dsDatosMovimientoReplica.Tables[0].Rows.Count > 0)
                                    {
                                        txt_ConsecOrig_revision.Text = dsDatosMovimientoReplica.Tables[0].Rows[0]["consec_orig"].ToString();
                                        camposDesbloqueados_ConDatos(dsDatosMovimientoReplica);
                                    }
                                    else
                                    {
                                        btnAltaMov.Enabled = false;
                                    }
                                }
                                else
                                {
                                    btnAltaMov.Enabled = false;
                                }
                            }
                        }
                        else
                        {
                            btnAltaMov.Enabled = true;
                        }
                    }
                }

            }
            else
            {
                llenaCombo_Almacen();
            }
        }

        private void BtnAltaMov_Click(object sender, EventArgs e)
        {
            string strSubAlmacenOri = "";
            string strSubAlmacenDes = "";
            string strTipTransac = "";

            if (cboTipoTransaccion.SelectedIndex > 0)
                strTipTransac = cboTipoTransaccion.SelectedValue.ToString().ToUpper().Trim();

            if (cboAlmacen.SelectedIndex > 0)
                strSubAlmacenOri = cboAlmacen.SelectedValue.ToString().ToUpper().Trim();

            if (cboAlmacenDest.Visible)
            {
                if (cboAlmacenDest.SelectedIndex > 0)
                    strSubAlmacenDes = cboAlmacenDest.SelectedValue.ToString().ToUpper().Trim();
            }

            if (strTipTransac == "SPERSO")
            {
                if (!getData.bl_validacion_Fecha_Inicio_Fin())
                {
                    MessageBox.Show("No es posible realizar el movimiento SPERSO el día de hoy.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if ((!cboAlmacenDest.Visible || (strTipTransac == "SATRMA" && strSubAlmacenDes.Trim() != "")) && strTipTransac.Trim() != "" && strSubAlmacenOri.Trim() != "")
            {
                this.Visible = false;

                frm_Almacen_AltaArticulos altaArts = new frm_Almacen_AltaArticulos(strSubAlmacenOri, strSubAlmacenDes.Trim(), 
                    getData.RecuperarTipoTransaccion(strTipTransac), strTipTransac, txt_ConsecOrig_revision.Text.Trim(), txt_Comentarios_01.Text.Trim(), txt_Comentarios_02.Text.Trim());
                altaArts.ShowDialog();

                this.Visible = true;
                List<Articulos> l = altaArts.listArt;
                txt_ConsecOrig_revision.Text = altaArts.strConsecCorig.Trim();
                strEventoSalida = "0";
                revisionEventoSalida();
            }
            else if ((cboAlmacenDest.Visible && strTipTransac != "SATRMA") && strTipTransac.Trim() != "" && strSubAlmacenOri.Trim() != "" && strSubAlmacenDes.Trim() != "")
            {
                this.Visible = false;

                frm_Almacen_AltaArticulos_Doble altaArts = new frm_Almacen_AltaArticulos_Doble(lblAlm.Text, strSubAlmacenOri, strSubAlmacenDes,
                    getData.RecuperarTipoTransaccion(strTipTransac), strTipTransac, txt_ConsecOrig_revision.Text.Trim(), txt_Comentarios_01.Text.Trim(), txt_Comentarios_02.Text.Trim());
                altaArts.ShowDialog();

                this.Visible = true;
                List<Articulos> l = altaArts.listArt;
                txt_ConsecOrig_revision.Text = altaArts.strConsecCorig.Trim();
                strEventoSalida = "0";
                revisionEventoSalida();
            }
            else
            {
                MessageBox.Show("Los campos de Tipo de Transacción y Almacén son obligatorios, favor de completar la información para continuar.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

        }

        private void BtnESCTerminar_Click(object sender, EventArgs e)
        {
            if (strEventoSalida == "1")
            {
                strEventoSalida = "0";
                revisionEventoSalida();
            }
            else if (strEventoSalida == "0")
            {
                if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            Imprimir();
        }

        private void Imprimir()
        {
            string strAlm = "", strSalm = "";
            strSalm = txtAlmacen.Texts.Trim();
            strAlm = strSalm.Substring(0, 3);
            frm_ConfirmaImpresion impresionPDF = new frm_ConfirmaImpresion();
            impresionPDF.RecepcionDatos(txtTipoTra.Texts, txt_ConsecOrig_revision.Text, strAlm, strSalm);
            impresionPDF.ShowDialog();
        }

        private void BuscarFoliosPendientes()
        {
            if (btn_foliosPendientes.Visible)
            {
                frm_MovInv_BusquedaFoliosPendientes forma = new frm_MovInv_BusquedaFoliosPendientes();
                forma.ShowDialog();
                string strFolioBusqueda = forma.strFolioConsecOrig.Trim();

                if (strFolioBusqueda.Trim() != "")
                {
                    txt_ConsecOrig_revision.Text = strFolioBusqueda.Trim().PadLeft(8, ' ');
                }
            }
            txt_ConsecOrig_revision.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                if (strEventoSalida == "1")
                {
                    strEventoSalida = "0";
                    revisionEventoSalida();
                }
                else if (strEventoSalida == "0")
                {
                    if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        getData.Seguridad_TCALOCK_EliminaPrograma(ControlInterfaz.UsuarioPC, strNombreModulo);
                        getData.Limpieza_Limpia_Transacciones_Incompletas();
                        this.Close();
                        return true;
                    }
                }
            }
            else if (keyData == Keys.F9 && btnImprimir.Visible)
            {
                Imprimir();
            }
            else if (keyData == Keys.F10 && btn_foliosPendientes.Visible)
            {
                BuscarFoliosPendientes();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Frm_MovInventarioXPza_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                getData.Seguridad_TCALOCK_EliminaPrograma(ControlInterfaz.UsuarioPC, strNombreModulo);
                getData.Limpieza_Limpia_Transacciones_Incompletas();
                ControlInterfaz.MovInventarioXPza = true;
                frm_Panel.ObjectNom = "movInventarioXPzaToolStripMenuItem";
                frm_Panel.Status = true;
            }
            catch (Exception ex) { }
        }

        private void btn_foliosPendientes_Click(object sender, EventArgs e)
        {
            BuscarFoliosPendientes();
        }

        private void txtTipoTransaccion__TextChanged(object sender, EventArgs e)
        {
            listBTipoTransaccion.Visible = false;
            lbl_descripcionAccion_TpoTra.Visible = false;
            if (txtTipoTransaccion.Texts.Trim().Length < 1)
                lbl_descripcionAccion_TpoTra.Visible = true;

            if (txtTipoTransaccion.Texts.Trim().Length > 3)
            {
                DataTable dtTransacciones = getData.RecuperarTransacciones_Filtro(txtTipoTransaccion.Texts.Trim());
                listBTipoTransaccion.Visible = true;

                listBTipoTransaccion.Items.Clear();
                if (getData.validarDataTable(dtTransacciones))
                {
                    foreach (DataRow row in dtTransacciones.Rows)
                        listBTipoTransaccion.Items.Add(row["Descripcion"]);

                    int tam = listBTipoTransaccion.Items.Count * 18;
                    if (tam < 274)
                        listBTipoTransaccion.Height = (tam == 18) ? 20 : tam;
                    else
                        listBTipoTransaccion.Height = 274;

                }
                else
                {
                    listBTipoTransaccion.Items.Add("Sin resultados.");
                }
                
            }
        }

        private void txtTipoTransaccion_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if ((e.KeyCode == Keys.Tab || e.KeyCode == Keys.Down) && listBTipoTransaccion.Visible)
            {
                listBTipoTransaccion.SetSelected(0, true);
                listBTipoTransaccion.Focus();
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

        private void listBTipoTransaccion_Click(object sender, EventArgs e)
        {
            seleccionaTransaccionComboNuevo();
        }
        
        private void listBTipoTransaccion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                seleccionaTransaccionComboNuevo();
            }
        }

        private void seleccionaTransaccionComboNuevo()
        {
            string strSeleccion = "";

            try
            {
                strSeleccion =  listBTipoTransaccion.SelectedItem.ToString();

                if (strSeleccion.Trim() != "Sin resultados.")
                {
                    cboTipoTransaccion.SelectedValue = strSeleccion.Split('-')[0].Trim();
                    txtTipoTransaccion.Texts = strSeleccion.Trim();
                    listBTipoTransaccion.Visible = false;
                    if (txt_Comentarios_01.Enabled)
                        txt_Comentarios_01.Focus();
                    else
                        txt_Comentarios_02.Focus();
                }
            }
            catch { }
        }

        private void txt_Comentarios_01_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_Comentarios_02.Focus();
            }
        }

        private void txt_Comentarios_02_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAltaMov.Focus();
            }
        }

        private void txtTipoTra__TextChanged(object sender, EventArgs e)
        {
            if (txtTipoTransaccion.Enabled)
            {
                string strTransaccion = txtTipoTra.Texts.ToUpper().Trim();

                if (strTransaccion == "SATRMA" || strTransaccion == "ETRAMA")
                    txt_Comentarios_01.Enabled = false;
                else
                    txt_Comentarios_01.Enabled = true;

                txt_Comentarios_01.Text = "";
            }
        }

    }
}
