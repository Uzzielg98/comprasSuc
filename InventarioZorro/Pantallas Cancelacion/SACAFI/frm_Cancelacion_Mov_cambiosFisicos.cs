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
    public partial class frm_Cancelacion_Mov_cambiosFisicos : Form
    {
        public frm_Cancelacion_Mov_cambiosFisicos()
        {
            InitializeComponent();
        }

        private static string strEventoSalida = "";
        public static string folioCambioFisico = "";
        public static string cancelacionExitosa = "0";

        private void frm_Cancelacion_Mov_cambiosFisicos_Load(object sender, EventArgs e)
        {
            strEventoSalida = "0";
            limpiar();
            BuscarFoliosPendientes();
        }
        
        public void recepcionFolio(string strEntrada)
        {
            folioCambioFisico = strEntrada;
        }

        private void limpiar()
        {
            txt_mov_01_consec_orig.Text = "";
            txt_mov_01_tpoTra.Text = "";
            txt_mov_01_tpoTra_des.Text = "";
            txt_mov_01_salm.Text = "";
            txt_mov_01_fechaMov.Text = "";
            txt_mov_01_referencia.Text = "";
            txt_mov_01_elaboro.Text = "";

            txt_mov_02_consec_orig.Text = "";
            txt_mov_02_tpoTra.Text = "";
            txt_mov_02_tpoTra_des.Text = "";
            txt_mov_02_salm.Text = "";
            txt_mov_02_fechaMov.Text = "";
            txt_mov_02_referencia.Text = "";
            txt_mov_02_elaboro.Text = "";

            DataTable dt = (DataTable)dgv_detalle.DataSource;
            if (dt != null)
                dt.Clear();
        }

        private void revisionEventoSalida()
        {
            Close();
        }

        private void BuscarFoliosPendientes()
        {
            DataTable dtFolio = getData.Recupera_Mov_Por_Cancelar_Merma(folioCambioFisico);

            if (dtFolio.Rows.Count > 0)
            {
                txt_mov_01_consec_orig.Text = dtFolio.Rows[0]["consec_orig"].ToString().Trim();
                txt_mov_01_tpoTra.Text = dtFolio.Rows[0]["Tpo_Tra"].ToString().Trim();
                txt_mov_01_tpoTra_des.Text = dtFolio.Rows[0]["nom_tra_01"].ToString().Trim();
                txt_mov_01_salm.Text = dtFolio.Rows[0]["salm"].ToString().Trim();
                txt_mov_01_fechaMov.Text = dtFolio.Rows[0]["f_alt"].ToString().Trim();
                txt_mov_01_referencia.Text = dtFolio.Rows[0]["referencia"].ToString().Trim();
                txt_mov_01_elaboro.Text = dtFolio.Rows[0]["usr_alt"].ToString().Trim();

                txt_mov_02_consec_orig.Text = dtFolio.Rows[0]["consec_dest"].ToString().Trim();
                txt_mov_02_tpoTra.Text = dtFolio.Rows[0]["Tpo_Tra_dest"].ToString().Trim();
                txt_mov_02_tpoTra_des.Text = dtFolio.Rows[0]["nom_tra_02"].ToString().Trim();
                txt_mov_02_salm.Text = dtFolio.Rows[0]["salm_dest"].ToString().Trim();
                txt_mov_02_fechaMov.Text = dtFolio.Rows[0]["f_alt"].ToString().Trim();
                txt_mov_02_referencia.Text = dtFolio.Rows[0]["referencia"].ToString().Trim();
                txt_mov_02_elaboro.Text = dtFolio.Rows[0]["usr_alt"].ToString().Trim();
                strEventoSalida = "1";
                btn_Cancelar.Visible = true;
                btn_Cancelar.Focus();
                DataTable dtDetalle = getData.Recupera_Mov_Por_Cancelar_Merma_Detalle(dtFolio.Rows[0]["consec_orig"].ToString().Trim());
                dgv_detalle.DataSource = dtDetalle;
            }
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

                dtCancelacionNegativos = getData.dt_articulosNegativos_Cancelacion(txt_mov_02_consec_orig.Text.Trim().PadLeft(8, ' '), txt_mov_02_salm.Text.Trim().Substring(0, 3), txt_mov_02_salm.Text.Trim());

                if (dtCancelacionNegativos.Rows.Count > 0)
                {
                    MessageBox.Show("No es posible realizar la cancelación debido a que la salida generará números negativos.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                String strConsecutivo_01 = getData.ObtieneConsecutivo_invmhd("GZA", txt_mov_01_salm.Text.Substring(0, 3), txt_mov_01_salm.Text);
                String strConsecutivo_02 = getData.ObtieneConsecutivo_invmhd("GZA", txt_mov_02_salm.Text.Substring(0, 3), txt_mov_02_salm.Text);

                if (strConsecutivo_01.Trim() != "" && strConsecutivo_01.Trim() != "")
                {
                    strConsecutivo_01 = strConsecutivo_01.PadLeft(8, ' ');
                    strConsecutivo_02 = strConsecutivo_02.PadLeft(8, ' ');
                    DataSet dsRespuestaEjecucion_doble = getData.EjecutaCancelacionProceso_2Mov(txt_mov_01_consec_orig.Text.Trim().PadLeft(8, ' '), txt_mov_02_consec_orig.Text.Trim().PadLeft(8, ' '), "GZA", txt_mov_01_tpoTra.Text.Trim(), txt_mov_02_tpoTra.Text.Trim(), txt_mov_01_salm.Text.Trim().Substring(0, 3), txt_mov_02_salm.Text.Trim().Substring(0, 3), txt_mov_01_salm.Text.Trim(), txt_mov_02_salm.Text.Trim(), strConsecutivo_01, strConsecutivo_02, ControlInterfaz.UsuarioLog);
                    int intCOntadorTablas = dsRespuestaEjecucion_doble.Tables.Count;
                    if (intCOntadorTablas > 0)
                    {
                        String strMensajeRespuesta = dsRespuestaEjecucion_doble.Tables[intCOntadorTablas - 1].Rows[0][0].ToString().Trim();

                        if (strMensajeRespuesta == "Registro: OK")
                        {
                            MessageBox.Show("Num. Transacción Asignados: " + strConsecutivo_01 + " y " + strConsecutivo_02, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);

                            frm_ConfirmaImpresion forma_01 = new frm_ConfirmaImpresion();
                            forma_01.RecepcionDatos(txt_mov_01_tpoTra.Text.Trim(), strConsecutivo_01, txt_mov_01_salm.Text.Trim().Substring(0, 3), txt_mov_01_salm.Text.Trim());
                            forma_01.ShowDialog();

                            frm_ConfirmaImpresion forma_02 = new frm_ConfirmaImpresion();
                            forma_02.RecepcionDatos(txt_mov_02_tpoTra.Text.Trim(), strConsecutivo_02, txt_mov_02_salm.Text.Trim().Substring(0, 3), txt_mov_02_salm.Text.Trim());
                            forma_02.ShowDialog();

                            strEventoSalida = "0";
                            cancelacionExitosa = "1";
                            limpiar();
                            Close();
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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
