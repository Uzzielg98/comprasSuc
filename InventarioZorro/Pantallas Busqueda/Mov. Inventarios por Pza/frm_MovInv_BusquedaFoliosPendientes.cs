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
    public partial class frm_MovInv_BusquedaFoliosPendientes : Form
    {
        public frm_MovInv_BusquedaFoliosPendientes()
        {
            InitializeComponent();
        }

        public string strFolioConsecOrig = "";

        private void frm_MovInv_BusquedaFoliosPendientes_Load(object sender, EventArgs e)
        {
            DataSet dsFoliosP = getData.Recupera_Folios_Pendientes();

            if (dsFoliosP.Tables.Count > 0)
            {
                if (dsFoliosP.Tables[0].Rows.Count > 0)
                {
                    dgv_Folios.DataSource = dsFoliosP.Tables[0];
                }
                else
                {
                    MessageBox.Show("No hay folios pendientes.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    Close();
                }
            }
            else
            {
                MessageBox.Show("No hay folios pendientes.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                Close();
            }
        }

        private void dgv_Folios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            strFolioConsecOrig = "";

            if (e.RowIndex >= 0)
            {
                strFolioConsecOrig = dgv_Folios.Rows[e.RowIndex].Cells["consec_orig"].Value.ToString().Trim();
                Close();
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
