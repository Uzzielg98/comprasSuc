using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComprasPlaza.App_Code;
using ComprasPlaza.Modals;
using Newtonsoft.Json;


namespace ComprasPlaza.Pantalla_Compras
{
    public partial class frm_Competencias : Form
    {
        public frm_Competencias()
        {
            InitializeComponent();
        }

        private void frm_Competencias_Load(object sender, EventArgs e)
        {
            mostrarCompetencias();
            mostrarCompetenciasGrid();
        }

        private void btnRegistrarCompetencia_Click(object sender, EventArgs e)
        {
            if (txtCompetencia.Text.Trim() == "")
            {
                MessageBox.Show("Favor de capturar el nombre de la competencia", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCompetencia.Focus();
                return;
            }
                

            if (txtRazonSocial.Text.Trim() == "")
            {
                MessageBox.Show("Favor de capturar la razón social", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRazonSocial.Focus();
                return;
            }


            if (txtRFC.Text.Trim() == "")
            {
                MessageBox.Show("Favor de capturar el RFC", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRFC.Focus();
                return;
            }

            RegistraCompetencia();
        }

        private void btnRegistrarSucursal_Click(object sender, EventArgs e)
        {
            if (cboCompetencias.SelectedIndex == -1)
            {
                MessageBox.Show("Favor de seleccionar una competencia", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboCompetencias.Focus();
                return;
            }

            if (txtSucursalCompetencia.Text.Trim() == "")
            {
                MessageBox.Show("Favor de capturar la sucursal de la competencia", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSucursalCompetencia.Focus();
                return;
            }

            if (txtDireccionSucursal.Text.Trim() == "")
            {
                MessageBox.Show("Favor de capturar la dirección", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDireccionSucursal.Focus();
                return;
            }

            if (txtCiudad.Text.Trim() == "")
            {
                MessageBox.Show("Favor de capturar la ciudad", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCiudad.Focus();
                return;
            }

            RegistraSucursalCompetencia();
        }

        private async void mostrarCompetencias()
        {
            Task<List<VW_ClaveValor>> task = new Task<List<VW_ClaveValor>>(getListCompetencias);
            task.Start();

            List<VW_ClaveValor> competencias = await task;

            cboCompetencias.DataSource = competencias;
            cboCompetencias.ValueMember = "Clave";
            cboCompetencias.DisplayMember = "Valor";

        }

        private async void mostrarCompetenciasGrid()
        {

            grdCompetencias.Location = new Point(6, 6);
            grdCompetencias.Size = new Size(707, 500);

            Task<List<VW_Competencia>> task = new Task<List<VW_Competencia>>(getTablaCompetencias);
            task.Start();

            List<VW_Competencia> competencias = await task;

            grdCompetencias.DataSource = competencias;

            if (competencias.Count > 0)
            {
                // Ajustar solo las primeras 3 columnas manualmente
                grdCompetencias.Columns[0].Width = 80;
                grdCompetencias.Columns[1].Width = 210;
                grdCompetencias.Columns[2].Width = 240;
                grdCompetencias.Columns[3].Width = 130;
                // Ajustar automáticamente todas las columnas al contenido
                //grdCompetencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }



        private List<VW_ClaveValor> getListCompetencias()
        {
            Respuesta res = Repository.getCompetencias();

            List<VW_ClaveValor> competencias = new List<VW_ClaveValor>();

            if (res.estatus == Estatus.Correcto)
            {
                competencias = JsonConvert.DeserializeObject<List<VW_ClaveValor>>(res.mensaje);
            }

            return competencias;
        }

        private List<VW_Competencia> getTablaCompetencias()
        {
            Respuesta res = Repository.getCompetenciasTabla();

            List<VW_Competencia> competencias = new List<VW_Competencia>();

            if (res.estatus == Estatus.Correcto)
            {
                competencias = JsonConvert.DeserializeObject<List<VW_Competencia>>(res.mensaje);
            }

            return competencias;
        }

        private void RegistraCompetencia()
        {
            string strCompetencia = txtCompetencia.Text.Trim();
            string strRazon = txtRazonSocial.Text.Trim();
            string strRFC = txtRFC.Text.Trim().ToUpper();

            Respuesta res = Repository.addCompetencia(strCompetencia, strRazon, strRFC);

            if (res.estatus == Estatus.Correcto)
            {
                string[] ingresado = res.mensaje.Split('|');
                if (ingresado[0] == "Error")
                {
                    MessageBox.Show(ingresado[1], "Validando", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    txtCompetencia.Text = "";
                    txtRazonSocial.Text = "";
                    txtRFC.Text = "";
                    mostrarCompetencias();
                    mostrarCompetenciasGrid();
                    MessageBox.Show("Se registro la competencia", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                    
            }
            else
            {
                MessageBox.Show("Error al guardar el registro: " + res.mensaje);
            }

        }

        private void RegistraSucursalCompetencia()
        {
            string strIdCompetencia = cboCompetencias.SelectedValue.ToString().Trim();
            string strSucursalCompetencia = txtSucursalCompetencia.Text.Trim();
            string strDireccion = txtDireccionSucursal.Text.Trim();
            string strCP = txtCP.Text.Trim();
            string strTelefono = txtTelefono.Text.Trim();
            string strCiudad = txtCiudad.Text.Trim();

            Respuesta res = Repository.addSucursalCompetencia(strSucursalCompetencia, strIdCompetencia, strDireccion, strCP, strTelefono, strCiudad);

            if (res.estatus == Estatus.Correcto)
            {
                string[] ingresado = res.mensaje.Split('|');
                if (ingresado[0] == "Error")
                {
                    MessageBox.Show(ingresado[1], "Validando", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    //Limpiamos las sucursales
                    txtSucursalCompetencia.Text = "";
                    txtDireccionSucursal.Text = "";
                    txtCP.Text = "";
                    txtTelefono.Text = "";
                    txtCiudad.Text = "";
                    mostrarSucCompetenciasGrid();
                    MessageBox.Show("Se registro la sucursal", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            else
            {
                MessageBox.Show("Error al guardar el registro: " + res.mensaje);
            }

        }

        private void cboCompetencias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCompetencias.SelectedIndex > -1)
            {
                mostrarSucCompetenciasGrid();
            }
        }

        private List<VW_SUCURSALESCOMP> getTablaSucCompetencia(string id_competencia)
        {
            Respuesta res = Repository.getSucursalesCompetenciaTabla(id_competencia);

            List<VW_SUCURSALESCOMP> suc_competencias = new List<VW_SUCURSALESCOMP>();

            if (res.estatus == Estatus.Correcto)
            {
                suc_competencias = JsonConvert.DeserializeObject<List<VW_SUCURSALESCOMP>>(res.mensaje);
            }

            return suc_competencias;
        }

        private void mostrarSucCompetenciasGrid()
        {

            //grdSucursales.Location = new Point(6, 6);
            //grdSucursales.Size = new Size(707, 500);
            string value = cboCompetencias.SelectedValue.ToString();

            List<VW_SUCURSALESCOMP> sucCompetencia = getTablaSucCompetencia(value);
            grdSucursales.DataSource = sucCompetencia;

            if (sucCompetencia.Count > 0)
            {
                // Ajusta automáticamente todas las columnas al contenido
                grdSucursales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                grdSucursales.Columns[0].HeaderText = "Sucursal competencia";
                grdSucursales.Columns[1].HeaderText = "Dirección";
            }

          
        }


    }
}
