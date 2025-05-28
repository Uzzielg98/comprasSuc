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
    public partial class frm_MovInv_BusquedaFoliosPorCancelarUnitarios : Form
    {
        public string strFolioConsecOrig = "";
        private string strFolioConsecOrigTeclado = "";
        private int intRow01 = 0, intRow02 = 0;

        public frm_MovInv_BusquedaFoliosPorCancelarUnitarios()
        {
            InitializeComponent();
        }

        private void frm_MovInv_BusquedaFoliosPorCancelarUnitarios_Load(object sender, EventArgs e)
        {
            DataTable dsFoliosP = getData.Recupera_Mov_Por_Cancelar_Unitarios();

            if (dsFoliosP.Rows.Count > 0)
            {
                dgv_Folios.DataSource = dsFoliosP;
            }
            else
            {
                MessageBox.Show("No hay folios por cancelar.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
