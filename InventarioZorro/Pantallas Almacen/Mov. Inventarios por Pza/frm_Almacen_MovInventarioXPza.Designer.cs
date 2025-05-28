namespace ComprasPlaza
{
    partial class frm_Almacen_MovInventarioXPza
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Almacen_MovInventarioXPza));
            this.panelRojo = new System.Windows.Forms.Panel();
            this.lblAlm = new System.Windows.Forms.Label();
            this.lbPuestoUsuario = new System.Windows.Forms.Label();
            this.lbNombreUsuario = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnAltaMov = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cboAlmacen = new System.Windows.Forms.ComboBox();
            this.txtFechaIni = new System.Windows.Forms.DateTimePicker();
            this.txt_ConsecOrig_revision = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cboTipoTransaccion = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_Referencia = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_Comentarios_01 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnESCTerminar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_foliosPendientes = new System.Windows.Forms.Button();
            this.txt_Comentarios_02 = new System.Windows.Forms.TextBox();
            this.lbl_datosOrigen = new System.Windows.Forms.Label();
            this.lbl_datosDestino = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cboAlmacenDest = new System.Windows.Forms.ComboBox();
            this.listBTipoTransaccion = new System.Windows.Forms.ListBox();
            this.tTInfo = new System.Windows.Forms.ToolTip(this.components);
            this.lbl_descripcionAccion_TpoTra = new System.Windows.Forms.Label();
            this.txtTipoTransaccion = new PerTextBox();
            this.txtDepartamentoDest = new PerTextBox();
            this.txtZonaDest = new PerTextBox();
            this.txtAlmacenDest = new PerTextBox();
            this.txtTipoTra = new PerTextBox();
            this.txtDepartamento = new PerTextBox();
            this.txtZona = new PerTextBox();
            this.txtAlmacen = new PerTextBox();
            this.panelRojo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelRojo
            // 
            this.panelRojo.BackColor = System.Drawing.Color.Red;
            this.panelRojo.Controls.Add(this.lblAlm);
            this.panelRojo.Controls.Add(this.lbPuestoUsuario);
            this.panelRojo.Controls.Add(this.lbNombreUsuario);
            this.panelRojo.Controls.Add(this.pictureBox2);
            this.panelRojo.Location = new System.Drawing.Point(0, 419);
            this.panelRojo.Name = "panelRojo";
            this.panelRojo.Size = new System.Drawing.Size(877, 34);
            this.panelRojo.TabIndex = 30;
            // 
            // lblAlm
            // 
            this.lblAlm.AutoSize = true;
            this.lblAlm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlm.ForeColor = System.Drawing.Color.White;
            this.lblAlm.Location = new System.Drawing.Point(646, 15);
            this.lblAlm.Name = "lblAlm";
            this.lblAlm.Size = new System.Drawing.Size(71, 17);
            this.lblAlm.TabIndex = 3;
            this.lblAlm.Text = "Sucursal";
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
            // btnAltaMov
            // 
            this.btnAltaMov.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAltaMov.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAltaMov.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAltaMov.ForeColor = System.Drawing.Color.White;
            this.btnAltaMov.Location = new System.Drawing.Point(768, 380);
            this.btnAltaMov.Name = "btnAltaMov";
            this.btnAltaMov.Size = new System.Drawing.Size(75, 23);
            this.btnAltaMov.TabIndex = 29;
            this.btnAltaMov.Text = "Alta Mov.";
            this.btnAltaMov.UseVisualStyleBackColor = false;
            this.btnAltaMov.Click += new System.EventHandler(this.BtnAltaMov_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(599, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Numero de Transacción:";
            // 
            // cboAlmacen
            // 
            this.cboAlmacen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlmacen.FormattingEnabled = true;
            this.cboAlmacen.Location = new System.Drawing.Point(203, 223);
            this.cboAlmacen.Name = "cboAlmacen";
            this.cboAlmacen.Size = new System.Drawing.Size(227, 21);
            this.cboAlmacen.TabIndex = 11;
            this.cboAlmacen.SelectedIndexChanged += new System.EventHandler(this.CboAlmacen_SelectedIndexChanged);
            // 
            // txtFechaIni
            // 
            this.txtFechaIni.CustomFormat = "dd/MM/yyyy";
            this.txtFechaIni.Enabled = false;
            this.txtFechaIni.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtFechaIni.Location = new System.Drawing.Point(747, 178);
            this.txtFechaIni.Name = "txtFechaIni";
            this.txtFechaIni.Size = new System.Drawing.Size(108, 22);
            this.txtFechaIni.TabIndex = 8;
            // 
            // txt_ConsecOrig_revision
            // 
            this.txt_ConsecOrig_revision.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txt_ConsecOrig_revision.Enabled = false;
            this.txt_ConsecOrig_revision.Location = new System.Drawing.Point(725, 103);
            this.txt_ConsecOrig_revision.Name = "txt_ConsecOrig_revision";
            this.txt_ConsecOrig_revision.Size = new System.Drawing.Size(100, 20);
            this.txt_ConsecOrig_revision.TabIndex = 4;
            this.txt_ConsecOrig_revision.TextChanged += new System.EventHandler(this.TextBox1_TextChanged);
            this.txt_ConsecOrig_revision.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_ConsecOrig_revision_KeyDown);
            this.txt_ConsecOrig_revision.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_ConsecOrig_revision_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(68, 228);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Almacen:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(610, 228);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Zona:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 183);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Tipo de Transacción:";
            // 
            // cboTipoTransaccion
            // 
            this.cboTipoTransaccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoTransaccion.FormattingEnabled = true;
            this.cboTipoTransaccion.Location = new System.Drawing.Point(203, 178);
            this.cboTipoTransaccion.Name = "cboTipoTransaccion";
            this.cboTipoTransaccion.Size = new System.Drawing.Size(376, 21);
            this.cboTipoTransaccion.TabIndex = 7;
            this.cboTipoTransaccion.SelectedIndexChanged += new System.EventHandler(this.CboTipoTransaccion_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(445, 228);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Departamento:";
            // 
            // txt_Referencia
            // 
            this.txt_Referencia.Location = new System.Drawing.Point(80, 296);
            this.txt_Referencia.Name = "txt_Referencia";
            this.txt_Referencia.Size = new System.Drawing.Size(167, 20);
            this.txt_Referencia.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 299);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 13);
            this.label6.TabIndex = 24;
            this.label6.Text = "Referencia:";
            // 
            // txt_Comentarios_01
            // 
            this.txt_Comentarios_01.Location = new System.Drawing.Point(80, 326);
            this.txt_Comentarios_01.MaxLength = 80;
            this.txt_Comentarios_01.Name = "txt_Comentarios_01";
            this.txt_Comentarios_01.Size = new System.Drawing.Size(775, 20);
            this.txt_Comentarios_01.TabIndex = 27;
            this.txt_Comentarios_01.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Comentarios_01_KeyDown);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 329);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Comentarios:";
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.White;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.ForeColor = System.Drawing.Color.Black;
            this.btnImprimir.Image = global::ComprasPlaza.Properties.Resources.imprimir;
            this.btnImprimir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnImprimir.Location = new System.Drawing.Point(93, 1);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(65, 64);
            this.btnImprimir.TabIndex = 1;
            this.btnImprimir.Text = "\r\nF9 Imprimir";
            this.btnImprimir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnImprimir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Visible = false;
            this.btnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);
            // 
            // btnESCTerminar
            // 
            this.btnESCTerminar.BackColor = System.Drawing.Color.White;
            this.btnESCTerminar.FlatAppearance.BorderSize = 0;
            this.btnESCTerminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnESCTerminar.ForeColor = System.Drawing.Color.Black;
            this.btnESCTerminar.Image = global::ComprasPlaza.Properties.Resources.Terminar;
            this.btnESCTerminar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnESCTerminar.Location = new System.Drawing.Point(2, 1);
            this.btnESCTerminar.Name = "btnESCTerminar";
            this.btnESCTerminar.Size = new System.Drawing.Size(80, 64);
            this.btnESCTerminar.TabIndex = 0;
            this.btnESCTerminar.Text = "\r\nESC Terminar";
            this.btnESCTerminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnESCTerminar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnESCTerminar.UseVisualStyleBackColor = false;
            this.btnESCTerminar.Click += new System.EventHandler(this.BtnESCTerminar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ComprasPlaza.Properties.Resources.Logo_zorro;
            this.pictureBox1.Location = new System.Drawing.Point(725, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 80);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // btn_foliosPendientes
            // 
            this.btn_foliosPendientes.BackColor = System.Drawing.Color.White;
            this.btn_foliosPendientes.FlatAppearance.BorderSize = 0;
            this.btn_foliosPendientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_foliosPendientes.ForeColor = System.Drawing.Color.Black;
            this.btn_foliosPendientes.Image = ((System.Drawing.Image)(resources.GetObject("btn_foliosPendientes.Image")));
            this.btn_foliosPendientes.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_foliosPendientes.Location = new System.Drawing.Point(166, 2);
            this.btn_foliosPendientes.Name = "btn_foliosPendientes";
            this.btn_foliosPendientes.Size = new System.Drawing.Size(92, 64);
            this.btn_foliosPendientes.TabIndex = 2;
            this.btn_foliosPendientes.Text = "\r\nF10 Pendientes";
            this.btn_foliosPendientes.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_foliosPendientes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_foliosPendientes.UseVisualStyleBackColor = false;
            this.btn_foliosPendientes.Visible = false;
            this.btn_foliosPendientes.Click += new System.EventHandler(this.btn_foliosPendientes_Click);
            // 
            // txt_Comentarios_02
            // 
            this.txt_Comentarios_02.Location = new System.Drawing.Point(80, 352);
            this.txt_Comentarios_02.MaxLength = 80;
            this.txt_Comentarios_02.Name = "txt_Comentarios_02";
            this.txt_Comentarios_02.Size = new System.Drawing.Size(775, 20);
            this.txt_Comentarios_02.TabIndex = 28;
            this.txt_Comentarios_02.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Comentarios_02_KeyDown);
            // 
            // lbl_datosOrigen
            // 
            this.lbl_datosOrigen.AutoSize = true;
            this.lbl_datosOrigen.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lbl_datosOrigen.Location = new System.Drawing.Point(12, 226);
            this.lbl_datosOrigen.Name = "lbl_datosOrigen";
            this.lbl_datosOrigen.Size = new System.Drawing.Size(38, 13);
            this.lbl_datosOrigen.TabIndex = 235;
            this.lbl_datosOrigen.Text = "Origen";
            // 
            // lbl_datosDestino
            // 
            this.lbl_datosDestino.AutoSize = true;
            this.lbl_datosDestino.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lbl_datosDestino.Location = new System.Drawing.Point(12, 262);
            this.lbl_datosDestino.Name = "lbl_datosDestino";
            this.lbl_datosDestino.Size = new System.Drawing.Size(43, 13);
            this.lbl_datosDestino.TabIndex = 16;
            this.lbl_datosDestino.Text = "Destino";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(445, 264);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 13);
            this.label9.TabIndex = 20;
            this.label9.Text = "Departamento:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(610, 264);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(35, 13);
            this.label10.TabIndex = 22;
            this.label10.Text = "Zona:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(68, 264);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(51, 13);
            this.label11.TabIndex = 17;
            this.label11.Text = "Almacen:";
            // 
            // cboAlmacenDest
            // 
            this.cboAlmacenDest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlmacenDest.FormattingEnabled = true;
            this.cboAlmacenDest.Location = new System.Drawing.Point(203, 259);
            this.cboAlmacenDest.Name = "cboAlmacenDest";
            this.cboAlmacenDest.Size = new System.Drawing.Size(227, 21);
            this.cboAlmacenDest.TabIndex = 19;
            this.cboAlmacenDest.SelectedIndexChanged += new System.EventHandler(this.cboAlmacenDest_SelectedIndexChanged);
            // 
            // listBTipoTransaccion
            // 
            this.listBTipoTransaccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBTipoTransaccion.FormattingEnabled = true;
            this.listBTipoTransaccion.ItemHeight = 15;
            this.listBTipoTransaccion.Location = new System.Drawing.Point(203, 199);
            this.listBTipoTransaccion.Name = "listBTipoTransaccion";
            this.listBTipoTransaccion.Size = new System.Drawing.Size(443, 109);
            this.listBTipoTransaccion.TabIndex = 326;
            this.listBTipoTransaccion.Visible = false;
            this.listBTipoTransaccion.Click += new System.EventHandler(this.listBTipoTransaccion_Click);
            this.listBTipoTransaccion.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listBTipoTransaccion_KeyDown);
            // 
            // lbl_descripcionAccion_TpoTra
            // 
            this.lbl_descripcionAccion_TpoTra.AutoSize = true;
            this.lbl_descripcionAccion_TpoTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_descripcionAccion_TpoTra.ForeColor = System.Drawing.Color.Red;
            this.lbl_descripcionAccion_TpoTra.Location = new System.Drawing.Point(205, 201);
            this.lbl_descripcionAccion_TpoTra.Name = "lbl_descripcionAccion_TpoTra";
            this.lbl_descripcionAccion_TpoTra.Size = new System.Drawing.Size(280, 13);
            this.lbl_descripcionAccion_TpoTra.TabIndex = 327;
            this.lbl_descripcionAccion_TpoTra.Text = "Teclee el nombre o descripción de la transacción a realizar.";
            // 
            // txtTipoTransaccion
            // 
            this.txtTipoTransaccion.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTipoTransaccion.BorderColor = System.Drawing.Color.Black;
            this.txtTipoTransaccion.BorderFocusColor = System.Drawing.Color.LightSteelBlue;
            this.txtTipoTransaccion.BorderSize = 1;
            this.txtTipoTransaccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTipoTransaccion.ForeColor = System.Drawing.Color.DimGray;
            this.txtTipoTransaccion.IsEnabled = true;
            this.txtTipoTransaccion.Location = new System.Drawing.Point(203, 168);
            this.txtTipoTransaccion.Margin = new System.Windows.Forms.Padding(4);
            this.txtTipoTransaccion.MaxLength = 20;
            this.txtTipoTransaccion.Multiline = false;
            this.txtTipoTransaccion.Name = "txtTipoTransaccion";
            this.txtTipoTransaccion.Padding = new System.Windows.Forms.Padding(7);
            this.txtTipoTransaccion.PasswordChar = false;
            this.txtTipoTransaccion.Size = new System.Drawing.Size(442, 31);
            this.txtTipoTransaccion.TabIndex = 7;
            this.txtTipoTransaccion.Texts = "";
            this.txtTipoTransaccion.UnderlinedStyle = true;
            this.txtTipoTransaccion._TextChanged += new System.EventHandler(this.txtTipoTransaccion__TextChanged);
            this.txtTipoTransaccion.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtTipoTransaccion_PreviewKeyDown);
            // 
            // txtDepartamentoDest
            // 
            this.txtDepartamentoDest.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDepartamentoDest.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtDepartamentoDest.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtDepartamentoDest.BorderSize = 1;
            this.txtDepartamentoDest.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartamentoDest.ForeColor = System.Drawing.Color.Gray;
            this.txtDepartamentoDest.IsEnabled = false;
            this.txtDepartamentoDest.Location = new System.Drawing.Point(521, 252);
            this.txtDepartamentoDest.Margin = new System.Windows.Forms.Padding(4);
            this.txtDepartamentoDest.MaxLength = 32767;
            this.txtDepartamentoDest.Multiline = false;
            this.txtDepartamentoDest.Name = "txtDepartamentoDest";
            this.txtDepartamentoDest.Padding = new System.Windows.Forms.Padding(7);
            this.txtDepartamentoDest.PasswordChar = false;
            this.txtDepartamentoDest.Size = new System.Drawing.Size(72, 28);
            this.txtDepartamentoDest.TabIndex = 21;
            this.txtDepartamentoDest.Texts = "";
            this.txtDepartamentoDest.UnderlinedStyle = true;
            // 
            // txtZonaDest
            // 
            this.txtZonaDest.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtZonaDest.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtZonaDest.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtZonaDest.BorderSize = 1;
            this.txtZonaDest.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtZonaDest.ForeColor = System.Drawing.Color.Gray;
            this.txtZonaDest.IsEnabled = false;
            this.txtZonaDest.Location = new System.Drawing.Point(649, 252);
            this.txtZonaDest.Margin = new System.Windows.Forms.Padding(4);
            this.txtZonaDest.MaxLength = 32767;
            this.txtZonaDest.Multiline = false;
            this.txtZonaDest.Name = "txtZonaDest";
            this.txtZonaDest.Padding = new System.Windows.Forms.Padding(7);
            this.txtZonaDest.PasswordChar = false;
            this.txtZonaDest.Size = new System.Drawing.Size(206, 28);
            this.txtZonaDest.TabIndex = 23;
            this.txtZonaDest.Texts = "";
            this.txtZonaDest.UnderlinedStyle = true;
            // 
            // txtAlmacenDest
            // 
            this.txtAlmacenDest.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtAlmacenDest.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtAlmacenDest.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtAlmacenDest.BorderSize = 1;
            this.txtAlmacenDest.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlmacenDest.ForeColor = System.Drawing.Color.Gray;
            this.txtAlmacenDest.IsEnabled = false;
            this.txtAlmacenDest.Location = new System.Drawing.Point(122, 252);
            this.txtAlmacenDest.Margin = new System.Windows.Forms.Padding(4);
            this.txtAlmacenDest.MaxLength = 32767;
            this.txtAlmacenDest.Multiline = false;
            this.txtAlmacenDest.Name = "txtAlmacenDest";
            this.txtAlmacenDest.Padding = new System.Windows.Forms.Padding(7);
            this.txtAlmacenDest.PasswordChar = false;
            this.txtAlmacenDest.Size = new System.Drawing.Size(73, 28);
            this.txtAlmacenDest.TabIndex = 18;
            this.txtAlmacenDest.Texts = "";
            this.txtAlmacenDest.UnderlinedStyle = true;
            // 
            // txtTipoTra
            // 
            this.txtTipoTra.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTipoTra.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtTipoTra.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtTipoTra.BorderSize = 1;
            this.txtTipoTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTipoTra.ForeColor = System.Drawing.Color.Gray;
            this.txtTipoTra.IsEnabled = false;
            this.txtTipoTra.Location = new System.Drawing.Point(123, 171);
            this.txtTipoTra.Margin = new System.Windows.Forms.Padding(4);
            this.txtTipoTra.MaxLength = 32767;
            this.txtTipoTra.Multiline = false;
            this.txtTipoTra.Name = "txtTipoTra";
            this.txtTipoTra.Padding = new System.Windows.Forms.Padding(7);
            this.txtTipoTra.PasswordChar = false;
            this.txtTipoTra.Size = new System.Drawing.Size(73, 28);
            this.txtTipoTra.TabIndex = 6;
            this.txtTipoTra.Texts = "";
            this.txtTipoTra.UnderlinedStyle = true;
            this.txtTipoTra._TextChanged += new System.EventHandler(this.txtTipoTra__TextChanged);
            // 
            // txtDepartamento
            // 
            this.txtDepartamento.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDepartamento.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtDepartamento.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtDepartamento.BorderSize = 1;
            this.txtDepartamento.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartamento.ForeColor = System.Drawing.Color.Gray;
            this.txtDepartamento.IsEnabled = false;
            this.txtDepartamento.Location = new System.Drawing.Point(521, 216);
            this.txtDepartamento.Margin = new System.Windows.Forms.Padding(4);
            this.txtDepartamento.MaxLength = 32767;
            this.txtDepartamento.Multiline = false;
            this.txtDepartamento.Name = "txtDepartamento";
            this.txtDepartamento.Padding = new System.Windows.Forms.Padding(7);
            this.txtDepartamento.PasswordChar = false;
            this.txtDepartamento.Size = new System.Drawing.Size(72, 28);
            this.txtDepartamento.TabIndex = 13;
            this.txtDepartamento.Texts = "";
            this.txtDepartamento.UnderlinedStyle = true;
            // 
            // txtZona
            // 
            this.txtZona.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtZona.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtZona.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtZona.BorderSize = 1;
            this.txtZona.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtZona.ForeColor = System.Drawing.Color.Gray;
            this.txtZona.IsEnabled = false;
            this.txtZona.Location = new System.Drawing.Point(649, 216);
            this.txtZona.Margin = new System.Windows.Forms.Padding(4);
            this.txtZona.MaxLength = 32767;
            this.txtZona.Multiline = false;
            this.txtZona.Name = "txtZona";
            this.txtZona.Padding = new System.Windows.Forms.Padding(7);
            this.txtZona.PasswordChar = false;
            this.txtZona.Size = new System.Drawing.Size(206, 28);
            this.txtZona.TabIndex = 15;
            this.txtZona.Texts = "";
            this.txtZona.UnderlinedStyle = true;
            // 
            // txtAlmacen
            // 
            this.txtAlmacen.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtAlmacen.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtAlmacen.BorderFocusColor = System.Drawing.Color.LightBlue;
            this.txtAlmacen.BorderSize = 1;
            this.txtAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlmacen.ForeColor = System.Drawing.Color.Gray;
            this.txtAlmacen.IsEnabled = false;
            this.txtAlmacen.Location = new System.Drawing.Point(122, 216);
            this.txtAlmacen.Margin = new System.Windows.Forms.Padding(4);
            this.txtAlmacen.MaxLength = 32767;
            this.txtAlmacen.Multiline = false;
            this.txtAlmacen.Name = "txtAlmacen";
            this.txtAlmacen.Padding = new System.Windows.Forms.Padding(7);
            this.txtAlmacen.PasswordChar = false;
            this.txtAlmacen.Size = new System.Drawing.Size(73, 28);
            this.txtAlmacen.TabIndex = 10;
            this.txtAlmacen.Texts = "";
            this.txtAlmacen.UnderlinedStyle = true;
            // 
            // frm_Almacen_MovInventarioXPza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(877, 458);
            this.Controls.Add(this.listBTipoTransaccion);
            this.Controls.Add(this.lbl_descripcionAccion_TpoTra);
            this.Controls.Add(this.txtTipoTransaccion);
            this.Controls.Add(this.lbl_datosDestino);
            this.Controls.Add(this.txtDepartamentoDest);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtZonaDest);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtAlmacenDest);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cboAlmacenDest);
            this.Controls.Add(this.lbl_datosOrigen);
            this.Controls.Add(this.txt_Comentarios_02);
            this.Controls.Add(this.btn_foliosPendientes);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.txtTipoTra);
            this.Controls.Add(this.txt_Comentarios_01);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_Referencia);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtDepartamento);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboTipoTransaccion);
            this.Controls.Add(this.txtZona);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAlmacen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_ConsecOrig_revision);
            this.Controls.Add(this.txtFechaIni);
            this.Controls.Add(this.cboAlmacen);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAltaMov);
            this.Controls.Add(this.btnESCTerminar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelRojo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_Almacen_MovInventarioXPza";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Compras en Plaza por Piezas";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_MovInventarioXPza_FormClosing);
            this.Load += new System.EventHandler(this.Frm_MovInventarioXPza_Load);
            this.panelRojo.ResumeLayout(false);
            this.panelRojo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelRojo;
        private System.Windows.Forms.Label lbPuestoUsuario;
        private System.Windows.Forms.Label lbNombreUsuario;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnESCTerminar;
        private System.Windows.Forms.Button btnAltaMov;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboAlmacen;
        private System.Windows.Forms.DateTimePicker txtFechaIni;
        private System.Windows.Forms.TextBox txt_ConsecOrig_revision;
        private System.Windows.Forms.Label label2;
        private PerTextBox txtAlmacen;
        private System.Windows.Forms.Label label3;
        private PerTextBox txtZona;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboTipoTransaccion;
        private PerTextBox txtDepartamento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_Referencia;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_Comentarios_01;
        private System.Windows.Forms.Label label7;
        private PerTextBox txtTipoTra;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btn_foliosPendientes;
        private System.Windows.Forms.Label lblAlm;
        private System.Windows.Forms.TextBox txt_Comentarios_02;
        private System.Windows.Forms.Label lbl_datosOrigen;
        private System.Windows.Forms.Label lbl_datosDestino;
        private PerTextBox txtDepartamentoDest;
        private System.Windows.Forms.Label label9;
        private PerTextBox txtZonaDest;
        private System.Windows.Forms.Label label10;
        private PerTextBox txtAlmacenDest;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboAlmacenDest;
        private System.Windows.Forms.ListBox listBTipoTransaccion;
        private PerTextBox txtTipoTransaccion;
        private System.Windows.Forms.ToolTip tTInfo;
        private System.Windows.Forms.Label lbl_descripcionAccion_TpoTra;
    }
}