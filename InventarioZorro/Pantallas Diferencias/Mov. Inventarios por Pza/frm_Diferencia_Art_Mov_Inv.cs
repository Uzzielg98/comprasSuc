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
    public partial class frm_Diferencia_Art_Mov_Inv : Form
    {
        public frm_Diferencia_Art_Mov_Inv()
        {
            InitializeComponent();
        }

        public static DataTable dtDiferencias;

        private void frm_Diferencia_Art_Mov_Inv_Load(object sender, EventArgs e)
        {
            if (dtDiferencias != null)
            {
                if (dtDiferencias.Rows.Count > 0)
                {
                    dgArticulosDiferencias.DataSource = dtDiferencias;
                }
            }
            btn_Cerrar.Focus();
        }

        public void recepcionDatos(DataTable dtEntrada)
        {
            dtDiferencias = dtEntrada;
        }

        private void btn_Cerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
