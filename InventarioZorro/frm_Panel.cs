using ComprasPlaza.App_Code;
using ComprasPlaza.Pantalla_Compras;
using System;
using System.Data;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace ComprasPlaza
{
    public partial class frm_Panel : Form
    {
        #region ControlInterfaz
        public static String ObjectNom
        {
            set
            {
                NomObject = value;
            }
        }

        public static Boolean Status
        {
            set
            {
                if (NomObject.Contains("Tool"))
                {
                    MenuStrip m = (MenuStrip)instance.Controls["menuOpciones"];
                    foreach (ToolStripMenuItem o in m.Items)
                    {
                        if (o.DropDownItems.Count == 0)
                        {
                            if (o.Name.Equals(NomObject))
                            {
                                o.Enabled = value;
                                break;
                            }
                        }

                        foreach (ToolStripItem i in o.DropDownItems)
                        {
                            if (i.Name.Equals(NomObject))
                            {
                                i.Enabled = value;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    Panel p = (Panel)instance.Controls["panelCompleto"];
                    foreach (Control c in p.Controls)
                    {
                        if (c is PictureBox)
                        {
                            if (c.Name.Equals(NomObject))
                            {
                                c.Enabled = value;
                                break;
                            }
                        }

                    }
                }
            }
        }

        public static Form Interfaz
        {
            get
            {
                return instance;
            }
        }

        private static frm_Panel instance;
        private static String NomObject;
        #endregion

        public frm_Panel()
        {
            InitializeComponent();
            instance = this;
        }

        private void Frm_Panel_Load(object sender, EventArgs e)
        {
            Hide();

            frm_Login login = new frm_Login();
            login.ShowDialog();
            lbVersion.Text = "Versión: " + Application.ProductVersion;

            if (login.Login)
            {
                ControlInterfaz.UsuarioLog = login.Usuario;
                ControlInterfaz.UsuarioNombre = login.Nombre;
                ControlInterfaz.UsuarioNomCto = login.NomCto;
                ControlInterfaz.UsuarioPuesto = login.Puesto;
                ControlInterfaz.UsuarioDepAcc = login.DepAcc;
                ControlInterfaz.UsuarioClave = login.UsuarioClave;
                ControlInterfaz.UsuarioIP = obtenerIP();
                ControlInterfaz.UsuarioPC = obtenerNombreMaquina(ControlInterfaz.UsuarioIP);
                lbNombreUsuario.Text = login.Nombre;
                Datos_Usuario_Login.NomUsuario = login.Usuario;
                lbPuestoUsuario.Text = login.Puesto;
                lblSucursal.Text = login.Alm + "001";

                if (login.Puesto.Equals("SUPERVISGE"))
                {
                }
                if (login.Puesto.Equals("CHECADOR"))
                {
                }
                if (login.Puesto.Equals("SISTEMAS"))
                {
                }

                adaptarComponentes();
                Show();
            }
            else
            {
                this.Close();
            }
        }

        private void adaptarComponentes()
        {
            this.Location = new Point(0, 0);
            int ancho = Screen.PrimaryScreen.Bounds.Width;
            int alto = Screen.PrimaryScreen.Bounds.Height - 40;
            this.Size = new Size(ancho, alto);
            this.Refresh();

            #region Imagenes Fondo y ultima Liena

            pbLogoCompleto.Width = this.Width;
            pbLogoCompleto.Height = this.Height - 100;

            panelRojo.Width = this.Width;
            panelRojo.Height = panelRojo.Height + 10;
            panelRojo.Location = new Point(0, (this.Height - panelRojo.Height - 60));
            lbVersion.Location = new Point(0, (this.Height - panelRojo.Height - 10));

            pictureBox2.Width = pictureBox2.Width + 10;
            pictureBox2.Height = pictureBox2.Height + 10;
            pictureBox2.Location = new Point(5, 3);

            lbNombreUsuario.Location = new Point(pictureBox2.Location.X + pictureBox2.Width + 10, panelRojo.Height - lbNombreUsuario.Height - 3);
            lbPuestoUsuario.Location = new Point(lbNombreUsuario.Location.X + lbNombreUsuario.Width + 30, lbNombreUsuario.Location.Y);
            lblSucursal.Location = new Point(lbPuestoUsuario.Location.X + lbPuestoUsuario.Width + 60, lbPuestoUsuario.Location.Y);
            #endregion
        }

        private void MovInventarioXPzaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ControlInterfaz.MovInventarioXPza)
            {
                DataSet dsSeguridadModulo01 = getData.Seguridad_TCALOCK_revision("NET InvPza", ControlInterfaz.UsuarioNomCto);

                if (dsSeguridadModulo01 != null)
                {
                    if (dsSeguridadModulo01.Tables.Count > 0)
                    {
                        if (dsSeguridadModulo01.Tables[0].Rows.Count > 0)
                        {
                            MessageBox.Show("Ya hay un modulo abierto (o bloqueado) de NET InvPza para el usuario " + ControlInterfaz.UsuarioNombre, ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                    }
                }

                Cursor.Current = Cursors.WaitCursor;
                movInventarioXPzaToolStripMenuItem.Enabled = false;
                frm_Almacen_MovInventarioXPza movInvPza = new frm_Almacen_MovInventarioXPza();
                movInvPza.Show(this.pbLogoCompleto);
                ControlInterfaz.MovInventarioXPza = false;
                movInvPza.BringToFront();
            }
        }

        private void impresionDeMovimientosPDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_ImpresionPDF forma = new frm_ImpresionPDF();
            forma.ShowDialog();
        }

        private void movimientosDeInventariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Reporte_MovInv forma = new frm_Reporte_MovInv();
            forma.ShowDialog();
        }

        private void cancelaciónMovimientosMermaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Cancelacion_Mov_Merma forma = new frm_Cancelacion_Mov_Merma();
            forma.ShowDialog();
        }

        private void cancelaciónMovimientosEGRANESGRANEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Cancelacion_Mov_Granel forma = new frm_Cancelacion_Mov_Granel();
            forma.ShowDialog();
        }

        private static string obtenerIP()
        {
            string localIP = " | ";

            try
            {
                IPHostEntry host;
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily.ToString() == "InterNetwork")
                    {
                        localIP = ip.ToString();
                    }
                }
            }
            catch (Exception er)
            {

            }

            return localIP;
        }

        private static string obtenerNombreMaquina(string IP)
        {
            string nombreMaquina = "";

            if (IP != "")
            {
                try
                {
                    nombreMaquina = (System.Net.Dns.GetHostByAddress(IP).HostName).ToUpper().Replace(".ASEZOR.LOCAL", "").Replace(".Asezor.Local", "").Replace(".asezor.local", "");
                }
                catch (Exception er)
                {

                }
                if (nombreMaquina.Length > 30)
                    nombreMaquina = nombreMaquina.Substring(0, 30);
            }

            return nombreMaquina;
        }

        private void cancelaciónMovimientosPedaceríaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Cancelacion_Mov_Pedaceria forma = new frm_Cancelacion_Mov_Pedaceria();
            forma.ShowDialog();
        }

        private void cancelaciónMovimientosUnitariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Cancelacion_1 forma = new frm_Cancelacion_1();
            forma.ShowDialog();
        }

        private void kardexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Kardex forma = new frm_Kardex();
            forma.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            revisionEventoSalida();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                revisionEventoSalida();
            }
            
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void revisionEventoSalida()
        {
            if (MessageBox.Show("¿Seguro que desea salir?", ControlInterfaz.NombreApp, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void cancelaciónMovimientosDesuerosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Cancelacion_Mov_Desueros forma = new frm_Cancelacion_Mov_Desueros();
            forma.ShowDialog();
        }

        private void comprasEnPlazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_comprasPlaza compras = new frm_comprasPlaza();
            compras.ShowDialog();
        }

        private void consultaComprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_consultaCompras compras = new frm_consultaCompras();
            compras.ShowDialog();
        }

        private void altaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Competencias competencias = new frm_Competencias();
            competencias.ShowDialog();
        }

        private void historialVizorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_consultaVizor vizor = new frm_consultaVizor();
            vizor.ShowDialog();
        }
    }
}
