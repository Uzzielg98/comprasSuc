namespace ComprasPlaza
{
    partial class frm_Almacen_AltaArticulos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Almacen_AltaArticulos));
            this.label1 = new System.Windows.Forms.Label();
            this.listBResultadosArt = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panelRojo = new System.Windows.Forms.Panel();
            this.lbPuestoUsuario = new System.Windows.Forms.Label();
            this.lbNombreUsuario = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.gridArticulos = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.listBResultadosMotMov = new System.Windows.Forms.ListBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnESCIgnorar = new System.Windows.Forms.Button();
            this.pn_Movimiento = new System.Windows.Forms.Panel();
            this.lbl_consec_orig = new System.Windows.Forms.Label();
            this.lbl_salm = new System.Windows.Forms.Label();
            this.lbl_alm = new System.Windows.Forms.Label();
            this.lbl_cia = new System.Windows.Forms.Label();
            this.lbl_Movimiento = new System.Windows.Forms.Label();
            this.txtIVAart = new PerTextBox();
            this.txtCveNomMotivoMov = new PerTextBox();
            this.txtCantMover = new PerTextBox();
            this.txtTotal = new PerTextBox();
            this.txtIEPS = new PerTextBox();
            this.txtIVA = new PerTextBox();
            this.txtSubTotal = new PerTextBox();
            this.txtMoneda = new PerTextBox();
            this.txtCosto = new PerTextBox();
            this.txtExistencia = new PerTextBox();
            this.txtFactor = new PerTextBox();
            this.txtEmpaque = new PerTextBox();
            this.txtCveNomArticulo = new PerTextBox();
            this.lbl_proveedor = new System.Windows.Forms.Label();
            this.ddl_Proveedor = new System.Windows.Forms.ComboBox();
            this.lbl_Movimiento_descripcion_01 = new System.Windows.Forms.Label();
            this.listBProveedor = new System.Windows.Forms.ListBox();
            this.txt_Proveedor = new PerTextBox();
            this.panelRojo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridArticulos)).BeginInit();
            this.pn_Movimiento.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Artículo:";
            // 
            // listBResultadosArt
            // 
            this.listBResultadosArt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBResultadosArt.FormattingEnabled = true;
            this.listBResultadosArt.ItemHeight = 15;
            this.listBResultadosArt.Location = new System.Drawing.Point(60, 117);
            this.listBResultadosArt.Name = "listBResultadosArt";
            this.listBResultadosArt.Size = new System.Drawing.Size(415, 94);
            this.listBResultadosArt.TabIndex = 240;
            this.listBResultadosArt.Visible = false;
            this.listBResultadosArt.Click += new System.EventHandler(this.ListBResultadosArt_Click);
            this.listBResultadosArt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListBResultadosArt_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(435, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 241;
            this.label2.Text = "Empaque:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(546, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 243;
            this.label3.Text = "Factor:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(160, 141);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 247;
            this.label4.Text = "Costo:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 141);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 245;
            this.label5.Text = "Existencia:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(273, 141);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 13);
            this.label6.TabIndex = 249;
            this.label6.Text = "Moneda:";
            // 
            // panelRojo
            // 
            this.panelRojo.BackColor = System.Drawing.Color.Red;
            this.panelRojo.Controls.Add(this.lbPuestoUsuario);
            this.panelRojo.Controls.Add(this.lbNombreUsuario);
            this.panelRojo.Controls.Add(this.pictureBox2);
            this.panelRojo.Location = new System.Drawing.Point(0, 645);
            this.panelRojo.Name = "panelRojo";
            this.panelRojo.Size = new System.Drawing.Size(661, 34);
            this.panelRojo.TabIndex = 251;
            // 
            // lbPuestoUsuario
            // 
            this.lbPuestoUsuario.AutoSize = true;
            this.lbPuestoUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPuestoUsuario.ForeColor = System.Drawing.Color.White;
            this.lbPuestoUsuario.Location = new System.Drawing.Point(385, 14);
            this.lbPuestoUsuario.Name = "lbPuestoUsuario";
            this.lbPuestoUsuario.Size = new System.Drawing.Size(58, 17);
            this.lbPuestoUsuario.TabIndex = 2;
            this.lbPuestoUsuario.Text = "Puesto";
            // 
            // lbNombreUsuario
            // 
            this.lbNombreUsuario.AutoSize = true;
            this.lbNombreUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNombreUsuario.ForeColor = System.Drawing.Color.White;
            this.lbNombreUsuario.Location = new System.Drawing.Point(47, 15);
            this.lbNombreUsuario.Name = "lbNombreUsuario";
            this.lbNombreUsuario.Size = new System.Drawing.Size(135, 17);
            this.lbNombreUsuario.TabIndex = 1;
            this.lbNombreUsuario.Text = "NombreEmpleado";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::ComprasPlaza.Properties.Resources.UserLog;
            this.pictureBox2.Location = new System.Drawing.Point(12, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(29, 28);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // gridArticulos
            // 
            this.gridArticulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridArticulos.Location = new System.Drawing.Point(14, 268);
            this.gridArticulos.Name = "gridArticulos";
            this.gridArticulos.RowHeadersVisible = false;
            this.gridArticulos.Size = new System.Drawing.Size(629, 305);
            this.gridArticulos.TabIndex = 265;
            this.gridArticulos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridArticulos_CellContentClick);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(346, 603);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 257;
            this.label7.Text = "IEPS:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(201, 603);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(27, 13);
            this.label8.TabIndex = 255;
            this.label8.Text = "IVA:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(21, 603);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 13);
            this.label9.TabIndex = 253;
            this.label9.Text = "Sub. Total:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(501, 603);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(34, 13);
            this.label10.TabIndex = 259;
            this.label10.Text = "Total:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(468, 141);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(77, 13);
            this.label11.TabIndex = 261;
            this.label11.Text = "Cant. a Mover:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(12, 189);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(116, 13);
            this.label12.TabIndex = 264;
            this.label12.Text = "Motivo del Movimiento:";
            // 
            // listBResultadosMotMov
            // 
            this.listBResultadosMotMov.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBResultadosMotMov.FormattingEnabled = true;
            this.listBResultadosMotMov.ItemHeight = 15;
            this.listBResultadosMotMov.Location = new System.Drawing.Point(115, 180);
            this.listBResultadosMotMov.Name = "listBResultadosMotMov";
            this.listBResultadosMotMov.Size = new System.Drawing.Size(455, 94);
            this.listBResultadosMotMov.TabIndex = 265;
            this.listBResultadosMotMov.Visible = false;
            this.listBResultadosMotMov.Click += new System.EventHandler(this.ListBResultadoMotMov_Click);
            this.listBResultadosMotMov.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListBResultadoMotMov_KeyDown);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.White;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.Color.Black;
            this.btnGuardar.Image = global::ComprasPlaza.Properties.Resources.Guardar;
            this.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnGuardar.Location = new System.Drawing.Point(77, 1);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(68, 64);
            this.btnGuardar.TabIndex = 239;
            this.btnGuardar.Text = "\r\nF4 Guardar";
            this.btnGuardar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGuardar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // btnESCIgnorar
            // 
            this.btnESCIgnorar.BackColor = System.Drawing.Color.White;
            this.btnESCIgnorar.FlatAppearance.BorderSize = 0;
            this.btnESCIgnorar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnESCIgnorar.ForeColor = System.Drawing.Color.Black;
            this.btnESCIgnorar.Image = global::ComprasPlaza.Properties.Resources.Terminar;
            this.btnESCIgnorar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnESCIgnorar.Location = new System.Drawing.Point(2, 1);
            this.btnESCIgnorar.Name = "btnESCIgnorar";
            this.btnESCIgnorar.Size = new System.Drawing.Size(72, 64);
            this.btnESCIgnorar.TabIndex = 238;
            this.btnESCIgnorar.Text = "\r\nESC Ignorar";
            this.btnESCIgnorar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnESCIgnorar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnESCIgnorar.UseVisualStyleBackColor = false;
            this.btnESCIgnorar.Click += new System.EventHandler(this.BtnESCIgnorar_Click);
            // 
            // pn_Movimiento
            // 
            this.pn_Movimiento.BackColor = System.Drawing.Color.Red;
            this.pn_Movimiento.Controls.Add(this.lbl_consec_orig);
            this.pn_Movimiento.Controls.Add(this.lbl_salm);
            this.pn_Movimiento.Controls.Add(this.lbl_alm);
            this.pn_Movimiento.Controls.Add(this.lbl_cia);
            this.pn_Movimiento.Controls.Add(this.lbl_Movimiento);
            this.pn_Movimiento.Location = new System.Drawing.Point(163, 0);
            this.pn_Movimiento.Name = "pn_Movimiento";
            this.pn_Movimiento.Size = new System.Drawing.Size(498, 20);
            this.pn_Movimiento.TabIndex = 266;
            // 
            // lbl_consec_orig
            // 
            this.lbl_consec_orig.AutoSize = true;
            this.lbl_consec_orig.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_consec_orig.ForeColor = System.Drawing.Color.White;
            this.lbl_consec_orig.Location = new System.Drawing.Point(369, 3);
            this.lbl_consec_orig.Name = "lbl_consec_orig";
            this.lbl_consec_orig.Size = new System.Drawing.Size(118, 13);
            this.lbl_consec_orig.TabIndex = 6;
            this.lbl_consec_orig.Text = "consec_orig_origen";
            // 
            // lbl_salm
            // 
            this.lbl_salm.AutoSize = true;
            this.lbl_salm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_salm.ForeColor = System.Drawing.Color.White;
            this.lbl_salm.Location = new System.Drawing.Point(133, 3);
            this.lbl_salm.Name = "lbl_salm";
            this.lbl_salm.Size = new System.Drawing.Size(32, 13);
            this.lbl_salm.TabIndex = 5;
            this.lbl_salm.Text = "salm";
            // 
            // lbl_alm
            // 
            this.lbl_alm.AutoSize = true;
            this.lbl_alm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_alm.ForeColor = System.Drawing.Color.White;
            this.lbl_alm.Location = new System.Drawing.Point(64, 3);
            this.lbl_alm.Name = "lbl_alm";
            this.lbl_alm.Size = new System.Drawing.Size(26, 13);
            this.lbl_alm.TabIndex = 4;
            this.lbl_alm.Text = "alm";
            // 
            // lbl_cia
            // 
            this.lbl_cia.AutoSize = true;
            this.lbl_cia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cia.ForeColor = System.Drawing.Color.White;
            this.lbl_cia.Location = new System.Drawing.Point(5, 3);
            this.lbl_cia.Name = "lbl_cia";
            this.lbl_cia.Size = new System.Drawing.Size(32, 13);
            this.lbl_cia.TabIndex = 3;
            this.lbl_cia.Text = "GZA";
            // 
            // lbl_Movimiento
            // 
            this.lbl_Movimiento.AutoSize = true;
            this.lbl_Movimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Movimiento.ForeColor = System.Drawing.Color.White;
            this.lbl_Movimiento.Location = new System.Drawing.Point(206, 3);
            this.lbl_Movimiento.Name = "lbl_Movimiento";
            this.lbl_Movimiento.Size = new System.Drawing.Size(71, 13);
            this.lbl_Movimiento.TabIndex = 2;
            this.lbl_Movimiento.Text = "Movimiento";
            // 
            // txtIVAart
            // 
            this.txtIVAart.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtIVAart.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtIVAart.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtIVAart.BorderSize = 1;
            this.txtIVAart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIVAart.ForeColor = System.Drawing.Color.Gray;
            this.txtIVAart.IsEnabled = false;
            this.txtIVAart.Location = new System.Drawing.Point(398, 132);
            this.txtIVAart.Margin = new System.Windows.Forms.Padding(4);
            this.txtIVAart.MaxLength = 32767;
            this.txtIVAart.Multiline = false;
            this.txtIVAart.Name = "txtIVAart";
            this.txtIVAart.Padding = new System.Windows.Forms.Padding(7);
            this.txtIVAart.PasswordChar = false;
            this.txtIVAart.Size = new System.Drawing.Size(64, 31);
            this.txtIVAart.TabIndex = 267;
            this.txtIVAart.Texts = "";
            this.txtIVAart.UnderlinedStyle = true;
            this.txtIVAart.Visible = false;
            // 
            // txtCveNomMotivoMov
            // 
            this.txtCveNomMotivoMov.BackColor = System.Drawing.SystemColors.Window;
            this.txtCveNomMotivoMov.BorderColor = System.Drawing.Color.Black;
            this.txtCveNomMotivoMov.BorderFocusColor = System.Drawing.Color.LightSteelBlue;
            this.txtCveNomMotivoMov.BorderSize = 1;
            this.txtCveNomMotivoMov.Enabled = false;
            this.txtCveNomMotivoMov.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCveNomMotivoMov.ForeColor = System.Drawing.Color.DimGray;
            this.txtCveNomMotivoMov.IsEnabled = true;
            this.txtCveNomMotivoMov.Location = new System.Drawing.Point(128, 180);
            this.txtCveNomMotivoMov.Margin = new System.Windows.Forms.Padding(4);
            this.txtCveNomMotivoMov.MaxLength = 20;
            this.txtCveNomMotivoMov.Multiline = false;
            this.txtCveNomMotivoMov.Name = "txtCveNomMotivoMov";
            this.txtCveNomMotivoMov.Padding = new System.Windows.Forms.Padding(7);
            this.txtCveNomMotivoMov.PasswordChar = false;
            this.txtCveNomMotivoMov.Size = new System.Drawing.Size(455, 31);
            this.txtCveNomMotivoMov.TabIndex = 263;
            this.txtCveNomMotivoMov.Texts = "";
            this.txtCveNomMotivoMov.UnderlinedStyle = true;
            this.txtCveNomMotivoMov._TextChanged += new System.EventHandler(this.TxtCveNomMotivoMov_TextChanged);
            this.txtCveNomMotivoMov.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.TxtCveNomMotivoMov_PreviewKeyDown);
            // 
            // txtCantMover
            // 
            this.txtCantMover.BackColor = System.Drawing.Color.White;
            this.txtCantMover.BorderColor = System.Drawing.Color.DarkRed;
            this.txtCantMover.BorderFocusColor = System.Drawing.Color.Red;
            this.txtCantMover.BorderSize = 4;
            this.txtCantMover.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCantMover.ForeColor = System.Drawing.Color.Gray;
            this.txtCantMover.IsEnabled = true;
            this.txtCantMover.Location = new System.Drawing.Point(544, 132);
            this.txtCantMover.Margin = new System.Windows.Forms.Padding(4);
            this.txtCantMover.MaxLength = 10;
            this.txtCantMover.Multiline = false;
            this.txtCantMover.Name = "txtCantMover";
            this.txtCantMover.Padding = new System.Windows.Forms.Padding(7);
            this.txtCantMover.PasswordChar = false;
            this.txtCantMover.Size = new System.Drawing.Size(98, 31);
            this.txtCantMover.TabIndex = 262;
            this.txtCantMover.Texts = "";
            this.txtCantMover.UnderlinedStyle = false;
            this.txtCantMover.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtCantMoverEntero_KeyDown);
            this.txtCantMover.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TxtCantMover_KeyUp);
            this.txtCantMover.Leave += new System.EventHandler(this.TxtCantMover_Leave);
            // 
            // txtTotal
            // 
            this.txtTotal.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTotal.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtTotal.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtTotal.BorderSize = 1;
            this.txtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.ForeColor = System.Drawing.Color.Gray;
            this.txtTotal.IsEnabled = false;
            this.txtTotal.Location = new System.Drawing.Point(535, 594);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotal.MaxLength = 32767;
            this.txtTotal.Multiline = false;
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Padding = new System.Windows.Forms.Padding(7);
            this.txtTotal.PasswordChar = false;
            this.txtTotal.Size = new System.Drawing.Size(100, 31);
            this.txtTotal.TabIndex = 269;
            this.txtTotal.Texts = "";
            this.txtTotal.UnderlinedStyle = true;
            // 
            // txtIEPS
            // 
            this.txtIEPS.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtIEPS.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtIEPS.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtIEPS.BorderSize = 1;
            this.txtIEPS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIEPS.ForeColor = System.Drawing.Color.Gray;
            this.txtIEPS.IsEnabled = false;
            this.txtIEPS.Location = new System.Drawing.Point(382, 594);
            this.txtIEPS.Margin = new System.Windows.Forms.Padding(4);
            this.txtIEPS.MaxLength = 32767;
            this.txtIEPS.Multiline = false;
            this.txtIEPS.Name = "txtIEPS";
            this.txtIEPS.Padding = new System.Windows.Forms.Padding(7);
            this.txtIEPS.PasswordChar = false;
            this.txtIEPS.Size = new System.Drawing.Size(100, 31);
            this.txtIEPS.TabIndex = 268;
            this.txtIEPS.Texts = "";
            this.txtIEPS.UnderlinedStyle = true;
            // 
            // txtIVA
            // 
            this.txtIVA.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtIVA.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtIVA.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtIVA.BorderSize = 1;
            this.txtIVA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIVA.ForeColor = System.Drawing.Color.Gray;
            this.txtIVA.IsEnabled = false;
            this.txtIVA.Location = new System.Drawing.Point(230, 594);
            this.txtIVA.Margin = new System.Windows.Forms.Padding(4);
            this.txtIVA.MaxLength = 32767;
            this.txtIVA.Multiline = false;
            this.txtIVA.Name = "txtIVA";
            this.txtIVA.Padding = new System.Windows.Forms.Padding(7);
            this.txtIVA.PasswordChar = false;
            this.txtIVA.Size = new System.Drawing.Size(100, 31);
            this.txtIVA.TabIndex = 267;
            this.txtIVA.Texts = "";
            this.txtIVA.UnderlinedStyle = true;
            // 
            // txtSubTotal
            // 
            this.txtSubTotal.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSubTotal.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtSubTotal.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtSubTotal.BorderSize = 1;
            this.txtSubTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubTotal.ForeColor = System.Drawing.Color.Gray;
            this.txtSubTotal.IsEnabled = false;
            this.txtSubTotal.Location = new System.Drawing.Point(82, 594);
            this.txtSubTotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtSubTotal.MaxLength = 32767;
            this.txtSubTotal.Multiline = false;
            this.txtSubTotal.Name = "txtSubTotal";
            this.txtSubTotal.Padding = new System.Windows.Forms.Padding(7);
            this.txtSubTotal.PasswordChar = false;
            this.txtSubTotal.Size = new System.Drawing.Size(100, 31);
            this.txtSubTotal.TabIndex = 266;
            this.txtSubTotal.Texts = "";
            this.txtSubTotal.UnderlinedStyle = true;
            // 
            // txtMoneda
            // 
            this.txtMoneda.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMoneda.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtMoneda.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtMoneda.BorderSize = 1;
            this.txtMoneda.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMoneda.ForeColor = System.Drawing.Color.Gray;
            this.txtMoneda.IsEnabled = false;
            this.txtMoneda.Location = new System.Drawing.Point(326, 132);
            this.txtMoneda.Margin = new System.Windows.Forms.Padding(4);
            this.txtMoneda.MaxLength = 32767;
            this.txtMoneda.Multiline = false;
            this.txtMoneda.Name = "txtMoneda";
            this.txtMoneda.Padding = new System.Windows.Forms.Padding(7);
            this.txtMoneda.PasswordChar = false;
            this.txtMoneda.Size = new System.Drawing.Size(64, 31);
            this.txtMoneda.TabIndex = 250;
            this.txtMoneda.Texts = "";
            this.txtMoneda.UnderlinedStyle = true;
            // 
            // txtCosto
            // 
            this.txtCosto.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtCosto.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtCosto.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtCosto.BorderSize = 1;
            this.txtCosto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCosto.ForeColor = System.Drawing.Color.Gray;
            this.txtCosto.IsEnabled = false;
            this.txtCosto.Location = new System.Drawing.Point(202, 132);
            this.txtCosto.Margin = new System.Windows.Forms.Padding(4);
            this.txtCosto.MaxLength = 32767;
            this.txtCosto.Multiline = false;
            this.txtCosto.Name = "txtCosto";
            this.txtCosto.Padding = new System.Windows.Forms.Padding(7);
            this.txtCosto.PasswordChar = false;
            this.txtCosto.Size = new System.Drawing.Size(64, 31);
            this.txtCosto.TabIndex = 248;
            this.txtCosto.Texts = "";
            this.txtCosto.UnderlinedStyle = true;
            // 
            // txtExistencia
            // 
            this.txtExistencia.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtExistencia.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtExistencia.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtExistencia.BorderSize = 1;
            this.txtExistencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExistencia.ForeColor = System.Drawing.Color.Gray;
            this.txtExistencia.IsEnabled = false;
            this.txtExistencia.Location = new System.Drawing.Point(73, 132);
            this.txtExistencia.Margin = new System.Windows.Forms.Padding(4);
            this.txtExistencia.MaxLength = 32767;
            this.txtExistencia.Multiline = false;
            this.txtExistencia.Name = "txtExistencia";
            this.txtExistencia.Padding = new System.Windows.Forms.Padding(7);
            this.txtExistencia.PasswordChar = false;
            this.txtExistencia.Size = new System.Drawing.Size(85, 31);
            this.txtExistencia.TabIndex = 246;
            this.txtExistencia.Texts = "";
            this.txtExistencia.UnderlinedStyle = true;
            // 
            // txtFactor
            // 
            this.txtFactor.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtFactor.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtFactor.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtFactor.BorderSize = 1;
            this.txtFactor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFactor.ForeColor = System.Drawing.Color.Gray;
            this.txtFactor.IsEnabled = false;
            this.txtFactor.Location = new System.Drawing.Point(588, 86);
            this.txtFactor.Margin = new System.Windows.Forms.Padding(4);
            this.txtFactor.MaxLength = 32767;
            this.txtFactor.Multiline = false;
            this.txtFactor.Name = "txtFactor";
            this.txtFactor.Padding = new System.Windows.Forms.Padding(7);
            this.txtFactor.PasswordChar = false;
            this.txtFactor.Size = new System.Drawing.Size(52, 31);
            this.txtFactor.TabIndex = 244;
            this.txtFactor.Texts = "";
            this.txtFactor.UnderlinedStyle = true;
            // 
            // txtEmpaque
            // 
            this.txtEmpaque.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtEmpaque.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtEmpaque.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtEmpaque.BorderSize = 1;
            this.txtEmpaque.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpaque.ForeColor = System.Drawing.Color.Gray;
            this.txtEmpaque.IsEnabled = false;
            this.txtEmpaque.Location = new System.Drawing.Point(489, 86);
            this.txtEmpaque.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmpaque.MaxLength = 32767;
            this.txtEmpaque.Multiline = false;
            this.txtEmpaque.Name = "txtEmpaque";
            this.txtEmpaque.Padding = new System.Windows.Forms.Padding(7);
            this.txtEmpaque.PasswordChar = false;
            this.txtEmpaque.Size = new System.Drawing.Size(48, 31);
            this.txtEmpaque.TabIndex = 242;
            this.txtEmpaque.Texts = "";
            this.txtEmpaque.UnderlinedStyle = true;
            // 
            // txtCveNomArticulo
            // 
            this.txtCveNomArticulo.BackColor = System.Drawing.SystemColors.Window;
            this.txtCveNomArticulo.BorderColor = System.Drawing.Color.Black;
            this.txtCveNomArticulo.BorderFocusColor = System.Drawing.Color.LightSteelBlue;
            this.txtCveNomArticulo.BorderSize = 1;
            this.txtCveNomArticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCveNomArticulo.ForeColor = System.Drawing.Color.DimGray;
            this.txtCveNomArticulo.IsEnabled = true;
            this.txtCveNomArticulo.Location = new System.Drawing.Point(60, 86);
            this.txtCveNomArticulo.Margin = new System.Windows.Forms.Padding(4);
            this.txtCveNomArticulo.MaxLength = 20;
            this.txtCveNomArticulo.Multiline = false;
            this.txtCveNomArticulo.Name = "txtCveNomArticulo";
            this.txtCveNomArticulo.Padding = new System.Windows.Forms.Padding(7);
            this.txtCveNomArticulo.PasswordChar = false;
            this.txtCveNomArticulo.Size = new System.Drawing.Size(354, 31);
            this.txtCveNomArticulo.TabIndex = 0;
            this.txtCveNomArticulo.Texts = "";
            this.txtCveNomArticulo.UnderlinedStyle = true;
            this.txtCveNomArticulo._TextChanged += new System.EventHandler(this.TxtCveNomArticulo_TextChanged);
            this.txtCveNomArticulo.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.TxtCveNomArticulo_PreviewKeyDown);
            // 
            // lbl_proveedor
            // 
            this.lbl_proveedor.AutoSize = true;
            this.lbl_proveedor.Location = new System.Drawing.Point(12, 236);
            this.lbl_proveedor.Name = "lbl_proveedor";
            this.lbl_proveedor.Size = new System.Drawing.Size(59, 13);
            this.lbl_proveedor.TabIndex = 268;
            this.lbl_proveedor.Text = "Proveedor:";
            this.lbl_proveedor.Visible = false;
            // 
            // ddl_Proveedor
            // 
            this.ddl_Proveedor.FormattingEnabled = true;
            this.ddl_Proveedor.Location = new System.Drawing.Point(73, 233);
            this.ddl_Proveedor.Name = "ddl_Proveedor";
            this.ddl_Proveedor.Size = new System.Drawing.Size(513, 21);
            this.ddl_Proveedor.TabIndex = 264;
            this.ddl_Proveedor.Visible = false;
            this.ddl_Proveedor.SelectedIndexChanged += new System.EventHandler(this.ddl_Proveedor_SelectedIndexChanged);
            // 
            // lbl_Movimiento_descripcion_01
            // 
            this.lbl_Movimiento_descripcion_01.AutoSize = true;
            this.lbl_Movimiento_descripcion_01.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Movimiento_descripcion_01.ForeColor = System.Drawing.Color.Red;
            this.lbl_Movimiento_descripcion_01.Location = new System.Drawing.Point(227, 23);
            this.lbl_Movimiento_descripcion_01.Name = "lbl_Movimiento_descripcion_01";
            this.lbl_Movimiento_descripcion_01.Size = new System.Drawing.Size(91, 16);
            this.lbl_Movimiento_descripcion_01.TabIndex = 323;
            this.lbl_Movimiento_descripcion_01.Text = "Movimiento";
            // 
            // listBProveedor
            // 
            this.listBProveedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBProveedor.FormattingEnabled = true;
            this.listBProveedor.ItemHeight = 15;
            this.listBProveedor.Location = new System.Drawing.Point(71, 260);
            this.listBProveedor.Name = "listBProveedor";
            this.listBProveedor.Size = new System.Drawing.Size(517, 94);
            this.listBProveedor.TabIndex = 326;
            this.listBProveedor.Visible = false;
            this.listBProveedor.Click += new System.EventHandler(this.listBProveedor_Click);
            this.listBProveedor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listBProveedor_KeyDown);
            // 
            // txt_Proveedor
            // 
            this.txt_Proveedor.BackColor = System.Drawing.Color.AntiqueWhite;
            this.txt_Proveedor.BorderColor = System.Drawing.Color.Black;
            this.txt_Proveedor.BorderFocusColor = System.Drawing.Color.LightSteelBlue;
            this.txt_Proveedor.BorderSize = 1;
            this.txt_Proveedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Proveedor.ForeColor = System.Drawing.Color.DimGray;
            this.txt_Proveedor.IsEnabled = true;
            this.txt_Proveedor.Location = new System.Drawing.Point(73, 230);
            this.txt_Proveedor.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Proveedor.MaxLength = 20;
            this.txt_Proveedor.Multiline = false;
            this.txt_Proveedor.Name = "txt_Proveedor";
            this.txt_Proveedor.Padding = new System.Windows.Forms.Padding(7);
            this.txt_Proveedor.PasswordChar = false;
            this.txt_Proveedor.Size = new System.Drawing.Size(523, 31);
            this.txt_Proveedor.TabIndex = 325;
            this.txt_Proveedor.Texts = "";
            this.txt_Proveedor.UnderlinedStyle = true;
            this.txt_Proveedor._TextChanged += new System.EventHandler(this.txt_Proveedor__TextChanged);
            this.txt_Proveedor.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txt_Proveedor_PreviewKeyDown);
            // 
            // frm_Almacen_AltaArticulos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(656, 679);
            this.Controls.Add(this.listBProveedor);
            this.Controls.Add(this.listBResultadosMotMov);
            this.Controls.Add(this.txt_Proveedor);
            this.Controls.Add(this.lbl_Movimiento_descripcion_01);
            this.Controls.Add(this.listBResultadosArt);
            this.Controls.Add(this.txtIVAart);
            this.Controls.Add(this.pn_Movimiento);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtCveNomMotivoMov);
            this.Controls.Add(this.txtCantMover);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtIEPS);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtIVA);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSubTotal);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.gridArticulos);
            this.Controls.Add(this.panelRojo);
            this.Controls.Add(this.txtMoneda);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtCosto);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtExistencia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtFactor);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtEmpaque);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnESCIgnorar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCveNomArticulo);
            this.Controls.Add(this.lbl_proveedor);
            this.Controls.Add(this.ddl_Proveedor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_Almacen_AltaArticulos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alta de Artículos";
            this.Load += new System.EventHandler(this.Frm_Almacen_AltaArticulos_Load);
            this.panelRojo.ResumeLayout(false);
            this.panelRojo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridArticulos)).EndInit();
            this.pn_Movimiento.ResumeLayout(false);
            this.pn_Movimiento.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PerTextBox txtCveNomArticulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnESCIgnorar;
        private System.Windows.Forms.ListBox listBResultadosArt;
        private System.Windows.Forms.Label label2;
        private PerTextBox txtEmpaque;
        private PerTextBox txtFactor;
        private System.Windows.Forms.Label label3;
        private PerTextBox txtCosto;
        private System.Windows.Forms.Label label4;
        private PerTextBox txtExistencia;
        private System.Windows.Forms.Label label5;
        private PerTextBox txtMoneda;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panelRojo;
        private System.Windows.Forms.Label lbPuestoUsuario;
        private System.Windows.Forms.Label lbNombreUsuario;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridView gridArticulos;
        private PerTextBox txtIEPS;
        private System.Windows.Forms.Label label7;
        private PerTextBox txtIVA;
        private System.Windows.Forms.Label label8;
        private PerTextBox txtSubTotal;
        private System.Windows.Forms.Label label9;
        private PerTextBox txtTotal;
        private System.Windows.Forms.Label label10;
        private PerTextBox txtCantMover;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private PerTextBox txtCveNomMotivoMov;
        private System.Windows.Forms.ListBox listBResultadosMotMov;
        private System.Windows.Forms.Panel pn_Movimiento;
        private System.Windows.Forms.Label lbl_Movimiento;
        private System.Windows.Forms.Label lbl_salm;
        private System.Windows.Forms.Label lbl_alm;
        private System.Windows.Forms.Label lbl_cia;
        private System.Windows.Forms.Label lbl_consec_orig;
        private PerTextBox txtIVAart;
        private System.Windows.Forms.Label lbl_proveedor;
        private System.Windows.Forms.ComboBox ddl_Proveedor;
        private System.Windows.Forms.Label lbl_Movimiento_descripcion_01;
        private System.Windows.Forms.ListBox listBProveedor;
        private PerTextBox txt_Proveedor;
    }
}