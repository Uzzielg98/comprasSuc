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
    public partial class frm_Diferencia_Art_Mov_Inv_Doble : Form
    {
        public frm_Diferencia_Art_Mov_Inv_Doble()
        {
            InitializeComponent();
        }

        public static DataTable dtDiferenciaMovimiento_can;
        public static DataTable dtDiferenciaMovimiento_cos;
        public static DataTable dtDiferenciaMovimiento_con;
        public static String strTipoMovimiento = "";

        private void frm_Diferencia_Art_Mov_Inv_Doble_Load(object sender, EventArgs e)
        {
            cargarGrids();
        }

        public void recepcionDatos(DataTable dtCan, DataTable dtCos, DataTable dtCon, String strTipoMovimientoEnt)
        {
            dtDiferenciaMovimiento_can = dtCan;
            dtDiferenciaMovimiento_cos = dtCos;
            dtDiferenciaMovimiento_con = dtCon;
            strTipoMovimiento = strTipoMovimientoEnt;
        }

        private void cargarGrids()
        {
            if (dtDiferenciaMovimiento_can.Rows.Count > 0)
                dgv_Dif_Cantidad.DataSource = dtDiferenciaMovimiento_can;
            else
                tabPageCan.Parent = null;

            if (dtDiferenciaMovimiento_cos.Rows.Count > 0)
                dgv_Dif_Costo.DataSource = dtDiferenciaMovimiento_cos;
            else
                tabPageCos.Parent = null;

            if (dtDiferenciaMovimiento_con.Rows.Count > 0)
                dgv_Dif_Contenido.DataSource = dtDiferenciaMovimiento_con;
            else
                tabPageCon.Parent = null;

            string strArticulo_prv = "", strArticulo_act = "";

            if (strTipoMovimiento == "SGRANE" || strTipoMovimiento == "SMEREC")
            {
                if (dgv_Dif_Cantidad.Rows.Count > 0)
                {
                    strArticulo_prv = "";
                    strArticulo_act = "";
                    foreach (DataGridViewRow DR in dgv_Dif_Cantidad.Rows)
                    {
                        strArticulo_act = DR.Cells["can_art_02"].Value.ToString().Trim();

                        if (strArticulo_act == strArticulo_prv)
                        {
                            DR.Cells["can_tpo_tra_02"].Value = "";
                            DR.Cells["can_art_02"].Value = "";
                            DR.Cells["can_art_des_02"].Value = "";
                            DR.Cells["can_cantidad_02"].Value = 0;
                        }

                        strArticulo_prv = strArticulo_act;
                    }
                }
            }

        }

        private void btn_Cerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
