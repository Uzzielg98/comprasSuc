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
    public partial class frm_BuscaTpoTraContraPartida : Form
    {
        public frm_BuscaTpoTraContraPartida()
        {
            InitializeComponent();
        }

        private static string strTpoTra = "";
        public DataSet dsRespuesta;

        private void frm_BuscaTpoTraContraPartida_Load(object sender, EventArgs e)
        {
            lbl_tpoTra_Contrapartida.Text = strTpoTra;
        }

        public void recepcionDatos(string strTpoTraEntrada)
        {
            strTpoTra = strTpoTraEntrada;
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            string strConsec_orig = "", strReferencia = "";

            strConsec_orig = txt_Consec_Orig.Text.Trim();
            strReferencia = txt_Referencia.Text.Trim();

            if (strConsec_orig.Trim() == "" && strReferencia.Trim() == "")
            {
                MessageBox.Show("No se ha ingresado un Consec Orig o Referencia", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            
            DataSet dsDatos = getData.Recupera_Validacion_Transaccion_Traspaso_Disponible(strTpoTra, strConsec_orig, strReferencia);

            if (dsDatos.Tables.Count > 0)
            {
                if (dsDatos.Tables[0].Rows.Count > 0)
                {
                    if (dsDatos.Tables[0].Rows[0]["consec_dest"].ToString().Trim() != "")
                    {
                        MessageBox.Show("Este movimiento ya tiene hecha su contrapartida.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                    dsRespuesta = getData.Recuperar_movimientos_Consec_orig(dsDatos.Tables[0].Rows[0]["consec_orig"].ToString());

                    Close();
                }
                else
                {
                    MessageBox.Show("No se encontraron movimientos con los datos ingresados", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                MessageBox.Show("No se encontraron movimientos con los datos ingresados", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

        }

    }
}
