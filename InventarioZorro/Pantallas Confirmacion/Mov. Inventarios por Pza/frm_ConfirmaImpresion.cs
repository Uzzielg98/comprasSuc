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
    public partial class frm_ConfirmaImpresion : Form
    {
        public frm_ConfirmaImpresion()
        {
            InitializeComponent();
        }

        private void frm_ConfirmaImpresion_Load(object sender, EventArgs e)
        {
            pB_Imagen_01.Focus();
        }

        public void RecepcionDatos(String strTipoMov, String strConsec, String strAlm, String strSalm)
        {
            lbl_movimiento_02.Text = strTipoMov.ToUpper().Trim();
            lbl_Consecutivo_02.Text = strConsec.ToUpper().Trim();
            lbl_Almacen_02 .Text = strAlm.ToUpper().Trim();
            lbl_SubAlmacen_02.Text = strSalm.ToUpper().Trim();
        }

        private void btn_Imprimir_Click(object sender, EventArgs e)
        {
            PDF_Mov_Inv PDFexp = new PDF_Mov_Inv();
            PDFexp.ExportarPDF(lbl_Consecutivo_02.Text.Trim(), "GZA", lbl_Almacen_02.Text.Trim(), lbl_SubAlmacen_02.Text.Trim());
            Close();
        }

        private void btn_Cerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
