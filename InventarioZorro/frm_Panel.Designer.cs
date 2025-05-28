namespace ComprasPlaza
{
    partial class frm_Panel
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Panel));
            this.menuOpciones = new System.Windows.Forms.MenuStrip();
            this.almacenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.movInventarioXPzaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.movimientosDeInventariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kardexToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.impresionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.impresionDeMovimientosPDFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelacionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelaciónMovimientosMermaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelaciónMovimientosEGRANESGRANEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelaciónMovimientosPedaceríaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelaciónMovimientosUnitariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelaciónMovimientosDesuerosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.comprasEnPlazaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaComprasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.competenciasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.altaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.historialVizorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelRojo = new System.Windows.Forms.Panel();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.lbPuestoUsuario = new System.Windows.Forms.Label();
            this.lbNombreUsuario = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pbLogoCompleto = new System.Windows.Forms.PictureBox();
            this.lbVersion = new System.Windows.Forms.Label();
            this.menuOpciones.SuspendLayout();
            this.panelRojo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoCompleto)).BeginInit();
            this.SuspendLayout();
            // 
            // menuOpciones
            // 
            this.menuOpciones.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuOpciones.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuOpciones.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.almacenToolStripMenuItem,
            this.reportesToolStripMenuItem,
            this.impresionToolStripMenuItem,
            this.cancelacionToolStripMenuItem,
            this.comprasEnPlazaToolStripMenuItem,
            this.consultaComprasToolStripMenuItem,
            this.competenciasToolStripMenuItem,
            this.historialVizorToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuOpciones.Location = new System.Drawing.Point(0, 0);
            this.menuOpciones.Name = "menuOpciones";
            this.menuOpciones.Padding = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.menuOpciones.Size = new System.Drawing.Size(1200, 35);
            this.menuOpciones.TabIndex = 0;
            this.menuOpciones.Text = "menuStrip1";
            // 
            // almacenToolStripMenuItem
            // 
            this.almacenToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.movInventarioXPzaToolStripMenuItem});
            this.almacenToolStripMenuItem.Name = "almacenToolStripMenuItem";
            this.almacenToolStripMenuItem.Size = new System.Drawing.Size(96, 29);
            this.almacenToolStripMenuItem.Text = "Almacén";
            this.almacenToolStripMenuItem.Visible = false;
            // 
            // movInventarioXPzaToolStripMenuItem
            // 
            this.movInventarioXPzaToolStripMenuItem.Name = "movInventarioXPzaToolStripMenuItem";
            this.movInventarioXPzaToolStripMenuItem.Size = new System.Drawing.Size(322, 34);
            this.movInventarioXPzaToolStripMenuItem.Text = "1. Mov. Inventario por Pza";
            this.movInventarioXPzaToolStripMenuItem.Click += new System.EventHandler(this.MovInventarioXPzaToolStripMenuItem_Click);
            // 
            // reportesToolStripMenuItem
            // 
            this.reportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.movimientosDeInventariosToolStripMenuItem,
            this.kardexToolStripMenuItem});
            this.reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            this.reportesToolStripMenuItem.Size = new System.Drawing.Size(98, 29);
            this.reportesToolStripMenuItem.Text = "Reportes";
            this.reportesToolStripMenuItem.Visible = false;
            // 
            // movimientosDeInventariosToolStripMenuItem
            // 
            this.movimientosDeInventariosToolStripMenuItem.Name = "movimientosDeInventariosToolStripMenuItem";
            this.movimientosDeInventariosToolStripMenuItem.Size = new System.Drawing.Size(335, 34);
            this.movimientosDeInventariosToolStripMenuItem.Text = "Movimientos de Inventarios";
            this.movimientosDeInventariosToolStripMenuItem.Click += new System.EventHandler(this.movimientosDeInventariosToolStripMenuItem_Click);
            // 
            // kardexToolStripMenuItem
            // 
            this.kardexToolStripMenuItem.Name = "kardexToolStripMenuItem";
            this.kardexToolStripMenuItem.Size = new System.Drawing.Size(335, 34);
            this.kardexToolStripMenuItem.Text = "Kardex Artículos";
            this.kardexToolStripMenuItem.Click += new System.EventHandler(this.kardexToolStripMenuItem_Click);
            // 
            // impresionToolStripMenuItem
            // 
            this.impresionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.impresionDeMovimientosPDFToolStripMenuItem});
            this.impresionToolStripMenuItem.Name = "impresionToolStripMenuItem";
            this.impresionToolStripMenuItem.Size = new System.Drawing.Size(108, 29);
            this.impresionToolStripMenuItem.Text = "Impresión";
            this.impresionToolStripMenuItem.Visible = false;
            // 
            // impresionDeMovimientosPDFToolStripMenuItem
            // 
            this.impresionDeMovimientosPDFToolStripMenuItem.Name = "impresionDeMovimientosPDFToolStripMenuItem";
            this.impresionDeMovimientosPDFToolStripMenuItem.Size = new System.Drawing.Size(375, 34);
            this.impresionDeMovimientosPDFToolStripMenuItem.Text = "Impresión de Movimientos (PDF)";
            this.impresionDeMovimientosPDFToolStripMenuItem.Click += new System.EventHandler(this.impresionDeMovimientosPDFToolStripMenuItem_Click);
            // 
            // cancelacionToolStripMenuItem
            // 
            this.cancelacionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cancelaciónMovimientosMermaToolStripMenuItem,
            this.cancelaciónMovimientosEGRANESGRANEToolStripMenuItem,
            this.cancelaciónMovimientosPedaceríaToolStripMenuItem,
            this.cancelaciónMovimientosUnitariosToolStripMenuItem,
            this.cancelaciónMovimientosDesuerosToolStripMenuItem});
            this.cancelacionToolStripMenuItem.Name = "cancelacionToolStripMenuItem";
            this.cancelacionToolStripMenuItem.Size = new System.Drawing.Size(121, 29);
            this.cancelacionToolStripMenuItem.Text = "Cancelación";
            this.cancelacionToolStripMenuItem.Visible = false;
            // 
            // cancelaciónMovimientosMermaToolStripMenuItem
            // 
            this.cancelaciónMovimientosMermaToolStripMenuItem.Name = "cancelaciónMovimientosMermaToolStripMenuItem";
            this.cancelaciónMovimientosMermaToolStripMenuItem.Size = new System.Drawing.Size(461, 34);
            this.cancelaciónMovimientosMermaToolStripMenuItem.Text = "Cancelación Movimientos Merma";
            this.cancelaciónMovimientosMermaToolStripMenuItem.Click += new System.EventHandler(this.cancelaciónMovimientosMermaToolStripMenuItem_Click);
            // 
            // cancelaciónMovimientosEGRANESGRANEToolStripMenuItem
            // 
            this.cancelaciónMovimientosEGRANESGRANEToolStripMenuItem.Name = "cancelaciónMovimientosEGRANESGRANEToolStripMenuItem";
            this.cancelaciónMovimientosEGRANESGRANEToolStripMenuItem.Size = new System.Drawing.Size(461, 34);
            this.cancelaciónMovimientosEGRANESGRANEToolStripMenuItem.Text = "Cancelación Movimientos EGRANE/SGRANE";
            this.cancelaciónMovimientosEGRANESGRANEToolStripMenuItem.Click += new System.EventHandler(this.cancelaciónMovimientosEGRANESGRANEToolStripMenuItem_Click);
            // 
            // cancelaciónMovimientosPedaceríaToolStripMenuItem
            // 
            this.cancelaciónMovimientosPedaceríaToolStripMenuItem.Name = "cancelaciónMovimientosPedaceríaToolStripMenuItem";
            this.cancelaciónMovimientosPedaceríaToolStripMenuItem.Size = new System.Drawing.Size(461, 34);
            this.cancelaciónMovimientosPedaceríaToolStripMenuItem.Text = "Cancelación Movimientos Recorte";
            this.cancelaciónMovimientosPedaceríaToolStripMenuItem.Click += new System.EventHandler(this.cancelaciónMovimientosPedaceríaToolStripMenuItem_Click);
            // 
            // cancelaciónMovimientosUnitariosToolStripMenuItem
            // 
            this.cancelaciónMovimientosUnitariosToolStripMenuItem.Name = "cancelaciónMovimientosUnitariosToolStripMenuItem";
            this.cancelaciónMovimientosUnitariosToolStripMenuItem.Size = new System.Drawing.Size(461, 34);
            this.cancelaciónMovimientosUnitariosToolStripMenuItem.Text = "Cancelación Movimientos Unitarios";
            this.cancelaciónMovimientosUnitariosToolStripMenuItem.Visible = false;
            this.cancelaciónMovimientosUnitariosToolStripMenuItem.Click += new System.EventHandler(this.cancelaciónMovimientosUnitariosToolStripMenuItem_Click);
            // 
            // cancelaciónMovimientosDesuerosToolStripMenuItem
            // 
            this.cancelaciónMovimientosDesuerosToolStripMenuItem.Name = "cancelaciónMovimientosDesuerosToolStripMenuItem";
            this.cancelaciónMovimientosDesuerosToolStripMenuItem.Size = new System.Drawing.Size(461, 34);
            this.cancelaciónMovimientosDesuerosToolStripMenuItem.Text = "Cancelación Movimientos Unitarios";
            this.cancelaciónMovimientosDesuerosToolStripMenuItem.Click += new System.EventHandler(this.cancelaciónMovimientosDesuerosToolStripMenuItem_Click);
            // 
            // comprasEnPlazaToolStripMenuItem
            // 
            this.comprasEnPlazaToolStripMenuItem.Name = "comprasEnPlazaToolStripMenuItem";
            this.comprasEnPlazaToolStripMenuItem.Size = new System.Drawing.Size(169, 29);
            this.comprasEnPlazaToolStripMenuItem.Text = "Compras en Plaza";
            this.comprasEnPlazaToolStripMenuItem.Click += new System.EventHandler(this.comprasEnPlazaToolStripMenuItem_Click);
            // 
            // consultaComprasToolStripMenuItem
            // 
            this.consultaComprasToolStripMenuItem.Name = "consultaComprasToolStripMenuItem";
            this.consultaComprasToolStripMenuItem.Size = new System.Drawing.Size(174, 29);
            this.consultaComprasToolStripMenuItem.Text = "Consulta Compras";
            this.consultaComprasToolStripMenuItem.Click += new System.EventHandler(this.consultaComprasToolStripMenuItem_Click);
            // 
            // competenciasToolStripMenuItem
            // 
            this.competenciasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.altaToolStripMenuItem});
            this.competenciasToolStripMenuItem.Name = "competenciasToolStripMenuItem";
            this.competenciasToolStripMenuItem.Size = new System.Drawing.Size(140, 29);
            this.competenciasToolStripMenuItem.Text = "Competencias";
            // 
            // altaToolStripMenuItem
            // 
            this.altaToolStripMenuItem.Name = "altaToolStripMenuItem";
            this.altaToolStripMenuItem.Size = new System.Drawing.Size(145, 34);
            this.altaToolStripMenuItem.Text = "Alta";
            this.altaToolStripMenuItem.Click += new System.EventHandler(this.altaToolStripMenuItem_Click);
            // 
            // historialVizorToolStripMenuItem
            // 
            this.historialVizorToolStripMenuItem.Name = "historialVizorToolStripMenuItem";
            this.historialVizorToolStripMenuItem.Size = new System.Drawing.Size(138, 29);
            this.historialVizorToolStripMenuItem.Text = "Historial Vizor";
            this.historialVizorToolStripMenuItem.Click += new System.EventHandler(this.historialVizorToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(61, 29);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // panelRojo
            // 
            this.panelRojo.BackColor = System.Drawing.Color.Red;
            this.panelRojo.Controls.Add(this.lblSucursal);
            this.panelRojo.Controls.Add(this.lbPuestoUsuario);
            this.panelRojo.Controls.Add(this.lbNombreUsuario);
            this.panelRojo.Controls.Add(this.pictureBox2);
            this.panelRojo.Location = new System.Drawing.Point(0, 608);
            this.panelRojo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelRojo.Name = "panelRojo";
            this.panelRojo.Size = new System.Drawing.Size(1200, 52);
            this.panelRojo.TabIndex = 2;
            // 
            // lblSucursal
            // 
            this.lblSucursal.AutoSize = true;
            this.lblSucursal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSucursal.ForeColor = System.Drawing.Color.White;
            this.lblSucursal.Location = new System.Drawing.Point(1032, 22);
            this.lblSucursal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(97, 25);
            this.lblSucursal.TabIndex = 3;
            this.lblSucursal.Text = "Sucursal";
            // 
            // lbPuestoUsuario
            // 
            this.lbPuestoUsuario.AutoSize = true;
            this.lbPuestoUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPuestoUsuario.ForeColor = System.Drawing.Color.White;
            this.lbPuestoUsuario.Location = new System.Drawing.Point(578, 22);
            this.lbPuestoUsuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPuestoUsuario.Name = "lbPuestoUsuario";
            this.lbPuestoUsuario.Size = new System.Drawing.Size(79, 25);
            this.lbPuestoUsuario.TabIndex = 2;
            this.lbPuestoUsuario.Text = "Puesto";
            // 
            // lbNombreUsuario
            // 
            this.lbNombreUsuario.AutoSize = true;
            this.lbNombreUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNombreUsuario.ForeColor = System.Drawing.Color.White;
            this.lbNombreUsuario.Location = new System.Drawing.Point(70, 23);
            this.lbNombreUsuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNombreUsuario.Name = "lbNombreUsuario";
            this.lbNombreUsuario.Size = new System.Drawing.Size(183, 25);
            this.lbNombreUsuario.TabIndex = 1;
            this.lbNombreUsuario.Text = "NombreEmpleado";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::ComprasPlaza.Properties.Resources.UserLog;
            this.pictureBox2.Location = new System.Drawing.Point(18, 5);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(44, 43);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // pbLogoCompleto
            // 
            this.pbLogoCompleto.Image = global::ComprasPlaza.Properties.Resources.Logo_zorro;
            this.pbLogoCompleto.Location = new System.Drawing.Point(0, 42);
            this.pbLogoCompleto.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbLogoCompleto.Name = "pbLogoCompleto";
            this.pbLogoCompleto.Size = new System.Drawing.Size(1200, 649);
            this.pbLogoCompleto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbLogoCompleto.TabIndex = 1;
            this.pbLogoCompleto.TabStop = false;
            // 
            // lbVersion
            // 
            this.lbVersion.AutoSize = true;
            this.lbVersion.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbVersion.Location = new System.Drawing.Point(14, 665);
            this.lbVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbVersion.Name = "lbVersion";
            this.lbVersion.Size = new System.Drawing.Size(66, 22);
            this.lbVersion.TabIndex = 13;
            this.lbVersion.Text = "Versión :";
            // 
            // frm_Panel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.lbVersion);
            this.Controls.Add(this.panelRojo);
            this.Controls.Add(this.pbLogoCompleto);
            this.Controls.Add(this.menuOpciones);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuOpciones;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "frm_Panel";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Compras en Plaza";
            this.Load += new System.EventHandler(this.Frm_Panel_Load);
            this.menuOpciones.ResumeLayout(false);
            this.menuOpciones.PerformLayout();
            this.panelRojo.ResumeLayout(false);
            this.panelRojo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoCompleto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuOpciones;
        private System.Windows.Forms.ToolStripMenuItem almacenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem impresionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.PictureBox pbLogoCompleto;
        private System.Windows.Forms.Panel panelRojo;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbNombreUsuario;
        private System.Windows.Forms.Label lbPuestoUsuario;
        private System.Windows.Forms.ToolStripMenuItem movInventarioXPzaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem impresionDeMovimientosPDFToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem movimientosDeInventariosToolStripMenuItem;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.ToolStripMenuItem cancelacionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelaciónMovimientosMermaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelaciónMovimientosEGRANESGRANEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelaciónMovimientosPedaceríaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kardexToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelaciónMovimientosUnitariosToolStripMenuItem;
        private System.Windows.Forms.Label lbVersion;
        private System.Windows.Forms.ToolStripMenuItem cancelaciónMovimientosDesuerosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem comprasEnPlazaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaComprasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem competenciasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem altaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem historialVizorToolStripMenuItem;
    }
}

