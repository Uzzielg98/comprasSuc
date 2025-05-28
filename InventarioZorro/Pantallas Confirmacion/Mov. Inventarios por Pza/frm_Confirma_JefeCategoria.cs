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
    public partial class frm_Confirma_JefeCategoria : Form
    {
        public frm_Confirma_JefeCategoria()
        {
            InitializeComponent();
        }

        public string strNombreJC = "";

        private void frm_Confirma_JefeCategoria_Load(object sender, EventArgs e)
        {
            strNombreJC = "";
            txt_nombreJC.Focus();
        }

        private void btn_Cerrar_Click(object sender, EventArgs e)
        {
            strNombreJC = "";
            if(txt_nombreJC.Text.Replace("'","").Trim() == "")
            {
                MessageBox.Show("No ha ingresado el nombre de Jefe de Categoría", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            strNombreJC = txt_nombreJC.Text.Replace("'", "").Trim().Replace("  ", " ").Replace("  ", " ").Replace("  ", " ").ToUpper();
            Close();
        }

    }
}
