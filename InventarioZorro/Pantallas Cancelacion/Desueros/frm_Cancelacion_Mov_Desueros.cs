using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComprasPlaza
{
    public partial class frm_Cancelacion_Mov_Desueros : Form
    {
        public frm_Cancelacion_Mov_Desueros()
        {
            InitializeComponent();
        }

        private static string strEventoSalida = "";

        private void frm_Cancelacion_Mov_Desueros_Load(object sender, EventArgs e)
        {
            strEventoSalida = "0";
            limpiar();
        }

        private void limpiar()
        {
            btn_foliosPendientes.Visible = true;
            btn_Cancelar.Visible = false;
            txt_mov_01_consec_orig.Text = "";
            txt_mov_01_tpoTra.Text = "";
            txt_mov_01_tpoTra_des.Text = "";
            txt_mov_01_salm.Text = "";
            txt_mov_01_fechaMov.Text = "";
            txt_mov_01_referencia.Text = "";
            txt_mov_01_elaboro.Text = "";

            DataTable dt = (DataTable)dgv_detalle.DataSource;
            if (dt != null)
                dt.Clear();
        }

        private void revisionEventoSalida()
        {
            btn_foliosPendientes.Visible = false;
            //strEventoBusqueda = "";
            if (strEventoSalida == "0")
            {
                limpiar();
            }
            else if (strEventoSalida == "1")
            {

            }
        }

        private void BuscarFoliosPendientes()
        {
            btn_Cancelar.Visible = false;
            if (btn_foliosPendientes.Visible)
            {
                frm_MovInv_BusquedaFoliosPorCancelarDesueros forma = new frm_MovInv_BusquedaFoliosPorCancelarDesueros();
                forma.ShowDialog();
                string strFolioBusqueda = forma.strFolioConsecOrig.Trim();

                if (strFolioBusqueda.Trim() != "")
                {
                    DataTable dtFolio = getData.Recupera_Mov_Por_Cancelar_Desueros(strFolioBusqueda);

                    if (dtFolio.Rows.Count > 0)
                    {
                        txt_mov_01_consec_orig.Text = dtFolio.Rows[0]["consec_orig"].ToString().Trim();
                        txt_mov_01_tpoTra.Text = dtFolio.Rows[0]["Tpo_Tra"].ToString().Trim();
                        txt_mov_01_tpoTra_des.Text = dtFolio.Rows[0]["nom_tra_01"].ToString().Trim();
                        txt_mov_01_salm.Text = dtFolio.Rows[0]["salm"].ToString().Trim();
                        txt_mov_01_fechaMov.Text = dtFolio.Rows[0]["f_alt"].ToString().Trim();
                        txt_mov_01_referencia.Text = dtFolio.Rows[0]["referencia"].ToString().Trim();
                        txt_mov_01_elaboro.Text = dtFolio.Rows[0]["usr_alt"].ToString().Trim();

                        strEventoSalida = "1";
                        btn_Cancelar.Visible = true;
                        btn_Cancelar.Focus();
                        DataTable dtDetalle = getData.Recupera_Mov_Por_Cancelar_Merma_Detalle(dtFolio.Rows[0]["consec_orig"].ToString().Trim());
                        dgv_detalle.DataSource = dtDetalle;
                    }
                }
            }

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
                        this.Close();
                        return true;
                    }
                }
            }
            else if (keyData == Keys.F10 && btn_foliosPendientes.Visible)
            {
                BuscarFoliosPendientes();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Seguro que desea cancelar el movimiento?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataTable dtCancelacionNegativos = new DataTable();

                dtCancelacionNegativos = getData.dt_articulosNegativos_Cancelacion(txt_mov_01_consec_orig.Text.Trim().PadLeft(8, ' '), txt_mov_01_salm.Text.Trim().Substring(0, 3), txt_mov_01_salm.Text.Trim());

                if (dtCancelacionNegativos.Rows.Count > 0)
                {
                    MessageBox.Show("No es posible realizar la cancelación debido a que la salida generará números negativos.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                String strConsecutivo_01 = getData.ObtieneConsecutivo_invmhd("GZA", txt_mov_01_salm.Text.Substring(0, 3), txt_mov_01_salm.Text);

                if (strConsecutivo_01.Trim() != "")
                {
                    strConsecutivo_01 = strConsecutivo_01.PadLeft(8, ' ');
                    DataSet dsRespuestaEjecucion_cancelacionDesuero = getData.EjecutaCancelacionProceso_Desuero("GZA", txt_mov_01_salm.Text.Trim().Substring(0, 3), txt_mov_01_salm.Text.Trim(), txt_mov_01_tpoTra.Text.Trim(), strConsecutivo_01, txt_mov_01_consec_orig.Text.Trim().PadLeft(8, ' '), ControlInterfaz.UsuarioLog);
                    int intCOntadorTablas = dsRespuestaEjecucion_cancelacionDesuero.Tables.Count;
                    if (intCOntadorTablas > 0)
                    {
                        String strMensajeRespuesta = dsRespuestaEjecucion_cancelacionDesuero.Tables[intCOntadorTablas - 1].Rows[0][0].ToString().Trim();

                        if (strMensajeRespuesta == "Registro: OK")
                        {
                            MessageBox.Show("Num. Transacción Asignados: " + strConsecutivo_01 + ".", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);

                            frm_ConfirmaImpresion forma_01 = new frm_ConfirmaImpresion();
                            forma_01.RecepcionDatos(txt_mov_01_tpoTra.Text.Trim(), strConsecutivo_01, txt_mov_01_salm.Text.Trim().Substring(0, 3), txt_mov_01_salm.Text.Trim());
                            forma_01.ShowDialog();

                            strEventoSalida = "0";
                            limpiar();
                        }
                        else
                        {
                            MessageBox.Show(strMensajeRespuesta, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            limpiar();
                        }
                    }
                }
            }
        }

        private void btn_foliosPendientes_Click(object sender, EventArgs e)
        {
            BuscarFoliosPendientes();
        }

        private void btnESCTerminar_Click(object sender, EventArgs e)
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
}
