using ComprasPlaza.App_Code;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace ComprasPlaza
{
    public partial class frm_Login : Form
    {
        public bool Login = false;
        public String Usuario = "";
        public String Nombre = "";
        public String Puesto = "";
        public String DepAcc = "";
        public String NomCto = "";
        public String Alm = "";
        public String UsuarioClave = "";
        private static String strNombreFuncion = "";

        public frm_Login()
        {
            InitializeComponent();
        }

        //private void BtnLogin_Click(object sender, EventArgs e)
        //{
        //    if (!getData.ValidaConexion())
        //    {
        //        MessageBox.Show("Se ha agotado el tiempo de espera, favor de revisar su conexión de red.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //        return;
        //    }

        //    if (!txtUsuario.Text.Trim().Equals("") && !txtContrasena.Text.Trim().Equals(""))
        //    {
        //        System.Data.DataSet dsDatos = new System.Data.DataSet();
        //        dsDatos = getData.LoginUsuario(txtUsuario.Text.Trim(), txtContrasena.Text.Trim());

        //        if (getData.validarDataSet(dsDatos))
        //        {
        //            Login = true;
        //            Puesto = dsDatos.Tables[0].Rows[0]["Puesto"].ToString();
        //            Nombre = dsDatos.Tables[0].Rows[0]["Nombre"].ToString();
        //            DepAcc = dsDatos.Tables[0].Rows[0]["DepAcce"].ToString();
        //            NomCto = dsDatos.Tables[0].Rows[0]["nom_cto"].ToString();
        //            Alm = dsDatos.Tables[0].Rows[0]["Alm"].ToString();
        //            UsuarioClave = dsDatos.Tables[0].Rows[0]["UsuarioClave"].ToString();
        //            Usuario = txtUsuario.Text.Trim();
        //            Close();
        //        }
        //        else
        //        {
        //            MessageBox.Show("El usuario y/o contraseña son incorrectos, favor de revisar e intentar nuevamente", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("El usuario y contraseña son obligatorios, completa los campos para continuar", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //        txtUsuario.Focus();
        //    }
        //}

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!getData.ValidaConexion())
                {
                    MessageBox.Show("Se ha agotado el tiempo de espera, favor de revisar su conexión de red.", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (!txtUsuario.Text.Trim().Equals("") && !txtContrasena.Text.Trim().Equals(""))
                {
                    System.Data.DataSet dsDatos = new System.Data.DataSet();
                    dsDatos = getData.LoginUsuario(txtUsuario.Text.Trim(), txtContrasena.Text.Trim());

                    if (getData.validarDataSet(dsDatos))
                    {
                        Login = true;
                        Puesto = dsDatos.Tables[0].Rows[0]["Puesto"].ToString();
                        Nombre = dsDatos.Tables[0].Rows[0]["Nombre"].ToString();
                        DepAcc = dsDatos.Tables[0].Rows[0]["DepAcce"].ToString();
                        NomCto = dsDatos.Tables[0].Rows[0]["nom_cto"].ToString();
                        Alm = dsDatos.Tables[0].Rows[0]["Alm"].ToString();
                        Usuario = txtUsuario.Text.Trim();
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("El usuario y/o contraseña son incorrectos, favor de revisar e intentar nuevamente", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    MessageBox.Show("El usuario y contraseña son obligatorios, completa los campos para continuar", ControlInterfaz.NombreApp, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtUsuario.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.Trim());
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void TxtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }        

        private void TxtContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        private void Frm_Login_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        private static bool getPrevInstance()
        {

            string currPrsName = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            System.Diagnostics.Process[] allProcessWithThisName = System.Diagnostics.Process.GetProcessesByName(currPrsName);
            if (allProcessWithThisName.Length > 1)
            {
                //return true;
                return false;
            }
            else
            {
                return false;
            }
        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
            lbVersion.Text = "Versión: " + Application.ProductVersion;
            txtUsuario.Focus();

            txtUsuario.Enabled = false;
            txtContrasena.Enabled = false;
            btnLogin.Enabled = false;

            if (getPrevInstance() == true)
            {
                MessageBox.Show("Existe otra instancia del sistema de Movimiento de Inventarios abierta.", "Movimiento de Inventarios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                Application.ExitThread();
            }
            else
            {
                //registroVersionAPI();
                string strVersionSistema = Application.ProductVersion.ToString().Replace(".", "");

                bool blValidacionSist = false;

                DataTable dtVersion = getData.dt_versionSistema();

                if (getData.validarDataTable(dtVersion))
                {
                    foreach (DataRow DR in dtVersion.Rows)
                    {
                        if (DR["NumVer"].ToString().Trim() == strVersionSistema)
                            blValidacionSist = true;
                    }

                    if (blValidacionSist)
                    {
                        txtUsuario.Enabled = true;
                        txtContrasena.Enabled = true;
                        btnLogin.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Favor de actualizar el sistema a la versión " + dtVersion.Rows[0]["NumVer"].ToString().Trim() + ".", "Movimiento de Inventarios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    txtUsuario.Enabled = true;
                    txtContrasena.Enabled = true;
                    btnLogin.Enabled = true;
                    MessageBox.Show("No hay registro de versión de Sistema de Movimientos de Inventarios.", "Movimiento de Inventarios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

            }
        }

        private void registroVersionAPI()
        {
            try
            {
                strNombreFuncion = "RegistroUso";
                var url = getData.ConsultaURL() + "api/RegistroUso";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                #region Mando el Body

                Aplicacion objetoAplicacion = new Aplicacion();
                Recepcion_Aplicacion objetoEnvio = new Recepcion_Aplicacion();

                objetoAplicacion.Alm = getData.Recupera_AlmacenSuc();
                objetoAplicacion.FechaUltimoUso = DateTime.Now.ToString("yyyy/MM/dd");
                objetoAplicacion.IP = ConfigurationSettings.AppSettings["SERVER_IP"].ToString();
                objetoAplicacion.Nombre = Application.ProductName;
                objetoAplicacion.Version = Application.ProductVersion;

                objetoEnvio.Aplicacion = objetoAplicacion;
                objetoEnvio.strLlave = getData.ConsultaKey();

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(objetoEnvio);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                }

                #endregion Mando el Body

                MensajeError objetoMensajeError = new MensajeError();
                Mensaje objetoMensaje = new Mensaje();

                try
                {
                    using (WebResponse response = request.GetResponse())
                    {
                        using (Stream strReader = response.GetResponseStream())
                        {
                            if (strReader == null)
                            {
                                objetoMensajeError = getData.obtenerMensajeError(0, "Returno NULL", 1, "");
                            }
                            else
                            {
                                using (StreamReader objReader = new StreamReader(strReader))
                                {
                                    string respuestaApi = objReader.ReadToEnd();

                                    if (respuestaApi.Trim().ToUpper().Contains("\"ERRORMESSAGE\""))
                                    {
                                        objetoMensajeError = Newtonsoft.Json.JsonConvert.DeserializeObject<MensajeError>(respuestaApi);
                                    }
                                    else if (respuestaApi.Trim().ToUpper().Contains("\"RESULTADO\""))
                                    {
                                        objetoMensaje = Newtonsoft.Json.JsonConvert.DeserializeObject<Mensaje>(respuestaApi);
                                    }
                                    else
                                    {
                                        objetoMensaje = Newtonsoft.Json.JsonConvert.DeserializeObject<Mensaje>(respuestaApi);
                                    }

                                }
                            }
                        }
                    }
                }
                catch (WebException ex)
                {
                    if (ex.Message.ToString().Trim().ToUpper().Contains("(404)"))
                    {
                        objetoMensajeError = getData.obtenerMensajeError(0, "Error: No se encuentra el API o método " + strNombreFuncion + " en el centralizado.", 1, "");
                    }
                    else
                    {
                        objetoMensajeError = getData.obtenerMensajeError(0, "Error: " + ex.Message.ToString().Trim(), 1, "");
                    }
                }

            }
            catch (Exception er) { }
        }

    }
}
