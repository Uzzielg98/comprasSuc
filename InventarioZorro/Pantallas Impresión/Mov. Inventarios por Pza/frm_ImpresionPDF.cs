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
    public partial class frm_ImpresionPDF : Form
    {
        public frm_ImpresionPDF()
        {
            InitializeComponent();
        }

        private static int revisionEvento = 0;

        private void frm_ImpresionPDF_Load(object sender, EventArgs e)
        {
            inicio();
        }

        private void inicio()
        {
            btnImprimir.Visible = false;
            elementosGB(false);
            revisionEvento = 0;
            txt_consec_orig.Text = "";
            txt_consec_orig.Focus();
        }

        private void elementosGB(bool blEntrada)
        {
            if (!blEntrada)
            {
                txt_consec_orig.Enabled = true;
                txt_mov_01_consec_orig.Text = "";
                txt_mov_01_elaboro.Text = "";
                txt_mov_01_fechaMov.Text = "";
                txt_mov_01_referencia.Text = "";
                txt_mov_01_salm.Text = "";
                txt_mov_01_tpoTra.Text = "";
                txt_mov_02_consec_orig.Text = "";
                txt_mov_02_elaboro.Text = "";
                txt_mov_02_fechaMov.Text = "";
                txt_mov_02_referencia.Text = "";
                txt_mov_02_salm.Text = "";
                txt_mov_02_tpoTra.Text = "";
            }
            else
            {
                txt_consec_orig.Enabled = false;
            }

        }

        private void busquedaFolio()
        {
            string strConsec_orig = "";
            strConsec_orig = txt_consec_orig.Text.Trim();
            elementosGB(false);

            if (strConsec_orig == "")
            {
                MessageBox.Show("No ha ingresado un folio de búsqueda.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            DataSet dsConsecOrig = getData.Recuperar_movimientos_Consec_orig(strConsec_orig);

            if (dsConsecOrig.Tables.Count > 0)
            {
                if (dsConsecOrig.Tables[0].Rows.Count > 0)
                {
                    DataSet dsConsecutivoDest = getData.Recupera_Validacion_Transaccion_ContraPartida(strConsec_orig);
                    string strConsecMov01 = "", strAlmMov01 = "", strSAlmMov01 = "", strConsecMov02 = "", strAlmMov02 = "", strSAlmMov02 = "";

                    if (dsConsecutivoDest.Tables.Count > 0)
                    {
                        if (dsConsecutivoDest.Tables[0].Rows.Count > 0)
                        {
                            strConsecMov01 = dsConsecutivoDest.Tables[0].Rows[0]["consec_orig"].ToString().Trim();
                            strConsecMov02 = dsConsecutivoDest.Tables[0].Rows[0]["consec_dest"].ToString().Trim();
                            strAlmMov01 = dsConsecutivoDest.Tables[0].Rows[0]["alm"].ToString().Trim();
                            strSAlmMov01 = dsConsecutivoDest.Tables[0].Rows[0]["salm"].ToString().Trim();
                            strAlmMov02 = dsConsecutivoDest.Tables[0].Rows[0]["alm_dest"].ToString().Trim();
                            strSAlmMov02 = dsConsecutivoDest.Tables[0].Rows[0]["salm_dest"].ToString().Trim();
                        }
                        else
                        {
                            strConsecMov01 = strConsec_orig;
                            strAlmMov01 = dsConsecOrig.Tables[0].Rows[0]["alm"].ToString().Trim().ToUpper();
                            strSAlmMov01 = dsConsecOrig.Tables[0].Rows[0]["salm"].ToString().Trim().ToUpper();
                        }
                    }
                    else
                    {
                        strConsecMov01 = strConsec_orig;
                        strAlmMov01 = dsConsecOrig.Tables[0].Rows[0]["alm"].ToString().Trim().ToUpper();
                        strSAlmMov01 = dsConsecOrig.Tables[0].Rows[0]["salm"].ToString().Trim().ToUpper();
                    }

                    btnImprimir.Visible = true;

                    #region Datos Movimiento
                    DataSet dsReporte01 = getData.Reporte_mov_inv(strConsecMov01, dsConsecOrig.Tables[0].Rows[0]["cia"].ToString().Trim().ToUpper(), strAlmMov01, strSAlmMov01);

                    if (dsReporte01.Tables.Count > 0)
                    {
                        elementosGB(true);
                        txt_mov_01_consec_orig.Text = dsReporte01.Tables[0].Rows[0]["consec_orig"].ToString();
                        txt_mov_01_tpoTra.Text = dsReporte01.Tables[0].Rows[0]["tpo_tra"].ToString().Trim();
                        txt_mov_01_salm.Text = dsReporte01.Tables[0].Rows[0]["salm"].ToString().Trim();
                        txt_mov_01_fechaMov.Text = dsReporte01.Tables[0].Rows[0]["f_alt"].ToString().Trim();
                        txt_mov_01_referencia.Text = dsReporte01.Tables[0].Rows[0]["referencia"].ToString().Trim();
                        if (dsReporte01.Tables[6].Rows.Count > 0)
                        {
                            txt_mov_01_elaboro.Text = dsReporte01.Tables[6].Rows[0]["nombre_lar"].ToString().Trim();
                        }
                        Refresh();
                    }

                    #endregion Datos Movimiento

                    #region Datos Movimiento Contrapartida

                    DataSet dsConsecOrig02 = getData.Recuperar_movimientos_Consec_orig(strConsecMov02);

                    try
                    {
                        if (dsConsecOrig02.Tables.Count > 0)
                        {
                            if (dsConsecOrig02.Tables[0].Rows.Count > 0)
                            {
                                DataSet dsReporte02 = getData.Reporte_mov_inv(strConsecMov02, dsConsecOrig02.Tables[0].Rows[0]["cia"].ToString().Trim().ToUpper(), dsConsecOrig02.Tables[0].Rows[0]["alm"].ToString().Trim().ToUpper(), dsConsecOrig02.Tables[0].Rows[0]["salm"].ToString().Trim().ToUpper());

                                if (dsReporte02.Tables.Count > 0)
                                {
                                    elementosGB(true);
                                    txt_mov_02_consec_orig.Text = dsReporte02.Tables[0].Rows[0]["consec_orig"].ToString();
                                    txt_mov_02_tpoTra.Text = dsReporte02.Tables[0].Rows[0]["tpo_tra"].ToString().Trim();
                                    txt_mov_02_salm.Text = dsReporte02.Tables[0].Rows[0]["salm"].ToString().Trim();
                                    txt_mov_02_fechaMov.Text = dsReporte02.Tables[0].Rows[0]["f_alt"].ToString().Trim();
                                    txt_mov_02_referencia.Text = dsReporte02.Tables[0].Rows[0]["referencia"].ToString().Trim();
                                    if (dsReporte02.Tables[6].Rows.Count > 0)
                                    {
                                        txt_mov_02_elaboro.Text = dsReporte02.Tables[6].Rows[0]["nombre_lar"].ToString().Trim();
                                    }
                                    Refresh();
                                }
                            }
                        }
                    }
                    catch { }
                    
                    #endregion Datos Movimiento Contrapartida

                }
                else
                {
                    MessageBox.Show("No hay información con el consecutivo " + strConsec_orig, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            else
            {
                MessageBox.Show("No hay información con el consecutivo " + strConsec_orig, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btn_busqueda_consec_orig_Click(object sender, EventArgs e)
        {
            // Sin uso
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Alt | Keys.F))
            {
                // Alt+F pressed
                return true;
            }
            else if (keyData == Keys.Enter)
            {
                // Búsqueda
                btnImprimir.Visible = false;
                if (revisionEvento == 0)
                {
                    busquedaFolio();
                    if (txt_mov_01_consec_orig.Text.Trim() != "")
                        revisionEvento = 1;
                }
            }
            else if (keyData == Keys.F9)
            {
                // Impresión
                impresionEvento();
            }
            else if (keyData == Keys.Escape)
            {
                // Salir
                salirEvento();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void impresionEvento()
        {
            PDF_Mov_Inv PDFexp = new PDF_Mov_Inv();
            string strAlm = "";
            if (txt_mov_01_consec_orig.Text.Trim() != "")
            {
                strAlm = txt_mov_01_salm.Text.Substring(0, 3).Trim();
                PDFexp.ExportarPDF(txt_mov_01_consec_orig.Text.Trim(), "GZA", strAlm, txt_mov_01_salm.Text.Trim());
            }
            if (txt_mov_02_consec_orig.Text.Trim() != "")
            {
                strAlm = txt_mov_02_salm.Text.Substring(0, 3).Trim();
                PDFexp.ExportarPDF(txt_mov_02_consec_orig.Text.Trim(), "GZA", strAlm, txt_mov_02_salm.Text.Trim());
            }
        }

        private void salirEvento()
        {
            btnImprimir.Visible = false;
            if (revisionEvento == 1)
            {
                revisionEvento = 0;
                inicio();
                txt_consec_orig.Focus();
            }
            else if (revisionEvento == 0)
            {
                if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }

        private void btnESCTerminar_Click(object sender, EventArgs e)
        {
            //salirEvento();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            impresionEvento();
        }
    }
}
