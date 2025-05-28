using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComprasPlaza.Pantalla_Compras
{
    public partial class frm_chequeo : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        public string id_chequeo { get; private set; }

        public frm_chequeo()
        {
            InitializeComponent();
        }

        private void frm_chequeo_Load(object sender, EventArgs e)
        {
            redondearBordes();
        }

        private void redondearBordes()
        {
            tableLayoutPanel2.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tableLayoutPanel2.Width, tableLayoutPanel2.Height, 15, 15));
        }

        private void bt_cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void bt_aceptar_Click(object sender, EventArgs e)
        {
            id_chequeo = tb_chequeo.Text; // txtCantidad es el TextBox en el formulario

            if(string.IsNullOrEmpty(id_chequeo))
            {
                MessageBox.Show("Ingresa un número de chequeo valido.", "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                bool esInt = int.TryParse(id_chequeo, out int intChequeo);

                if(esInt)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ingresa un número de chequeo valido.", "CP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void tb_chequeo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y tecla de retroceso (Backspace)
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloquear la entrada no válida
            }
        }
    }
}
