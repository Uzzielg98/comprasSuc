namespace ComprasPlaza
{
    partial class frm_Kardex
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Kardex));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnESCTerminar = new System.Windows.Forms.Button();
            this.gb_almacen = new System.Windows.Forms.GroupBox();
            this.dtp_Busqueda_Filtros_Fechas_FecFin = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_Busqueda_Filtros_Fechas_FecIni = new System.Windows.Forms.DateTimePicker();
            this.lbl_Busqueda_Filtros_Fechas = new System.Windows.Forms.Label();
            this.cboAlmacen = new System.Windows.Forms.ComboBox();
            this.lbl_Busqueda_Filtros_TpoTra = new System.Windows.Forms.Label();
            this.txt_alm = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_art_des = new System.Windows.Forms.TextBox();
            this.txt_art = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dgv_kardex_art = new System.Windows.Forms.DataGridView();
            this.Fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Concep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Referencia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clie_Prov = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Factura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.N_rec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Con_alm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Entradas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Salidas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Saldo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Depto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Costo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Valor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cto_prom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Valor_inven = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Num_par = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gb_almacen.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_kardex_art)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.White;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.ForeColor = System.Drawing.Color.Black;
            this.btnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.Image")));
            this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnBuscar.Location = new System.Drawing.Point(88, 1);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(71, 64);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "\r\nF2 Buscar";
            this.btnBuscar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBuscar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.BackColor = System.Drawing.Color.White;
            this.btnExportar.FlatAppearance.BorderSize = 0;
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.ForeColor = System.Drawing.Color.Black;
            this.btnExportar.Image = ((System.Drawing.Image)(resources.GetObject("btnExportar.Image")));
            this.btnExportar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExportar.Location = new System.Drawing.Point(161, 1);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(71, 64);
            this.btnExportar.TabIndex = 2;
            this.btnExportar.Text = "\r\nF9 Exportar";
            this.btnExportar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExportar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Visible = false;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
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
            this.btnESCTerminar.Click += new System.EventHandler(this.btnESCTerminar_Click);
            // 
            // gb_almacen
            // 
            this.gb_almacen.Controls.Add(this.dtp_Busqueda_Filtros_Fechas_FecFin);
            this.gb_almacen.Controls.Add(this.label1);
            this.gb_almacen.Controls.Add(this.dtp_Busqueda_Filtros_Fechas_FecIni);
            this.gb_almacen.Controls.Add(this.lbl_Busqueda_Filtros_Fechas);
            this.gb_almacen.Controls.Add(this.cboAlmacen);
            this.gb_almacen.Controls.Add(this.lbl_Busqueda_Filtros_TpoTra);
            this.gb_almacen.Controls.Add(this.txt_alm);
            this.gb_almacen.Controls.Add(this.label6);
            this.gb_almacen.Location = new System.Drawing.Point(26, 82);
            this.gb_almacen.Name = "gb_almacen";
            this.gb_almacen.Size = new System.Drawing.Size(357, 115);
            this.gb_almacen.TabIndex = 3;
            this.gb_almacen.TabStop = false;
            // 
            // dtp_Busqueda_Filtros_Fechas_FecFin
            // 
            this.dtp_Busqueda_Filtros_Fechas_FecFin.CustomFormat = "dd/MM/yyyy";
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Location = new System.Drawing.Point(219, 81);
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Name = "dtp_Busqueda_Filtros_Fechas_FecFin";
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Size = new System.Drawing.Size(108, 22);
            this.dtp_Busqueda_Filtros_Fechas_FecFin.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(191, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Al";
            // 
            // dtp_Busqueda_Filtros_Fechas_FecIni
            // 
            this.dtp_Busqueda_Filtros_Fechas_FecIni.CustomFormat = "dd/MM/yyyy";
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Location = new System.Drawing.Point(71, 81);
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Name = "dtp_Busqueda_Filtros_Fechas_FecIni";
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Size = new System.Drawing.Size(108, 22);
            this.dtp_Busqueda_Filtros_Fechas_FecIni.TabIndex = 5;
            // 
            // lbl_Busqueda_Filtros_Fechas
            // 
            this.lbl_Busqueda_Filtros_Fechas.AutoSize = true;
            this.lbl_Busqueda_Filtros_Fechas.Location = new System.Drawing.Point(45, 86);
            this.lbl_Busqueda_Filtros_Fechas.Name = "lbl_Busqueda_Filtros_Fechas";
            this.lbl_Busqueda_Filtros_Fechas.Size = new System.Drawing.Size(23, 13);
            this.lbl_Busqueda_Filtros_Fechas.TabIndex = 4;
            this.lbl_Busqueda_Filtros_Fechas.Text = "Del";
            // 
            // cboAlmacen
            // 
            this.cboAlmacen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlmacen.FormattingEnabled = true;
            this.cboAlmacen.Location = new System.Drawing.Point(71, 50);
            this.cboAlmacen.Name = "cboAlmacen";
            this.cboAlmacen.Size = new System.Drawing.Size(256, 21);
            this.cboAlmacen.TabIndex = 3;
            // 
            // lbl_Busqueda_Filtros_TpoTra
            // 
            this.lbl_Busqueda_Filtros_TpoTra.AutoSize = true;
            this.lbl_Busqueda_Filtros_TpoTra.Location = new System.Drawing.Point(18, 54);
            this.lbl_Busqueda_Filtros_TpoTra.Name = "lbl_Busqueda_Filtros_TpoTra";
            this.lbl_Busqueda_Filtros_TpoTra.Size = new System.Drawing.Size(51, 13);
            this.lbl_Busqueda_Filtros_TpoTra.TabIndex = 2;
            this.lbl_Busqueda_Filtros_TpoTra.Text = "Almacen:";
            // 
            // txt_alm
            // 
            this.txt_alm.Enabled = false;
            this.txt_alm.Location = new System.Drawing.Point(71, 18);
            this.txt_alm.MaxLength = 3;
            this.txt_alm.Name = "txt_alm";
            this.txt_alm.Size = new System.Drawing.Size(62, 20);
            this.txt_alm.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Sucursal:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_art_des);
            this.groupBox1.Controls.Add(this.txt_art);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(406, 82);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(623, 115);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // txt_art_des
            // 
            this.txt_art_des.Enabled = false;
            this.txt_art_des.Location = new System.Drawing.Point(66, 47);
            this.txt_art_des.MaxLength = 60;
            this.txt_art_des.Name = "txt_art_des";
            this.txt_art_des.Size = new System.Drawing.Size(503, 20);
            this.txt_art_des.TabIndex = 2;
            // 
            // txt_art
            // 
            this.txt_art.Location = new System.Drawing.Point(66, 18);
            this.txt_art.MaxLength = 15;
            this.txt_art.Name = "txt_art";
            this.txt_art.Size = new System.Drawing.Size(129, 20);
            this.txt_art.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(17, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Artículo:";
            // 
            // dgv_kardex_art
            // 
            this.dgv_kardex_art.AllowUserToAddRows = false;
            this.dgv_kardex_art.AllowUserToDeleteRows = false;
            this.dgv_kardex_art.AllowUserToResizeRows = false;
            this.dgv_kardex_art.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_kardex_art.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Fecha,
            this.Concep,
            this.Referencia,
            this.Clie_Prov,
            this.Factura,
            this.N_rec,
            this.Con_alm,
            this.Entradas,
            this.Salidas,
            this.Saldo,
            this.Depto,
            this.Costo,
            this.Valor,
            this.Cto_prom,
            this.Valor_inven,
            this.Num_par});
            this.dgv_kardex_art.Location = new System.Drawing.Point(26, 210);
            this.dgv_kardex_art.Name = "dgv_kardex_art";
            this.dgv_kardex_art.RowHeadersVisible = false;
            this.dgv_kardex_art.Size = new System.Drawing.Size(1003, 217);
            this.dgv_kardex_art.TabIndex = 5;
            // 
            // Fecha
            // 
            this.Fecha.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Fecha.DataPropertyName = "Fecha";
            this.Fecha.HeaderText = "Fecha";
            this.Fecha.Name = "Fecha";
            this.Fecha.ReadOnly = true;
            this.Fecha.Width = 62;
            // 
            // Concep
            // 
            this.Concep.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Concep.DataPropertyName = "Concep";
            this.Concep.HeaderText = "Concep";
            this.Concep.Name = "Concep";
            this.Concep.ReadOnly = true;
            this.Concep.Width = 69;
            // 
            // Referencia
            // 
            this.Referencia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Referencia.DataPropertyName = "Referencia";
            this.Referencia.HeaderText = "Referencia";
            this.Referencia.Name = "Referencia";
            this.Referencia.ReadOnly = true;
            this.Referencia.Width = 84;
            // 
            // Clie_Prov
            // 
            this.Clie_Prov.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Clie_Prov.DataPropertyName = "Clie_Prov";
            this.Clie_Prov.HeaderText = "Clie/Prov";
            this.Clie_Prov.Name = "Clie_Prov";
            this.Clie_Prov.ReadOnly = true;
            this.Clie_Prov.Width = 76;
            // 
            // Factura
            // 
            this.Factura.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Factura.DataPropertyName = "Factura";
            this.Factura.HeaderText = "Factura";
            this.Factura.Name = "Factura";
            this.Factura.ReadOnly = true;
            this.Factura.Width = 68;
            // 
            // N_rec
            // 
            this.N_rec.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.N_rec.DataPropertyName = "N_rec";
            this.N_rec.HeaderText = "N.rec";
            this.N_rec.Name = "N_rec";
            this.N_rec.ReadOnly = true;
            this.N_rec.Width = 58;
            // 
            // Con_alm
            // 
            this.Con_alm.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Con_alm.DataPropertyName = "Con_alm";
            this.Con_alm.HeaderText = "Con.alm";
            this.Con_alm.Name = "Con_alm";
            this.Con_alm.ReadOnly = true;
            this.Con_alm.Width = 70;
            // 
            // Entradas
            // 
            this.Entradas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Entradas.DataPropertyName = "Entradas";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            this.Entradas.DefaultCellStyle = dataGridViewCellStyle1;
            this.Entradas.HeaderText = "Entradas";
            this.Entradas.Name = "Entradas";
            this.Entradas.ReadOnly = true;
            this.Entradas.Width = 74;
            // 
            // Salidas
            // 
            this.Salidas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Salidas.DataPropertyName = "Salidas";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            this.Salidas.DefaultCellStyle = dataGridViewCellStyle2;
            this.Salidas.HeaderText = "Salidas";
            this.Salidas.Name = "Salidas";
            this.Salidas.ReadOnly = true;
            this.Salidas.Width = 66;
            // 
            // Saldo
            // 
            this.Saldo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Saldo.DataPropertyName = "Saldo";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.Saldo.DefaultCellStyle = dataGridViewCellStyle3;
            this.Saldo.HeaderText = "Saldo";
            this.Saldo.Name = "Saldo";
            this.Saldo.ReadOnly = true;
            this.Saldo.Width = 59;
            // 
            // Depto
            // 
            this.Depto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Depto.DataPropertyName = "Depto";
            this.Depto.HeaderText = "Depto";
            this.Depto.Name = "Depto";
            this.Depto.ReadOnly = true;
            this.Depto.Width = 61;
            // 
            // Costo
            // 
            this.Costo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Costo.DataPropertyName = "Costo";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle4.Format = "C2";
            dataGridViewCellStyle4.NullValue = null;
            this.Costo.DefaultCellStyle = dataGridViewCellStyle4;
            this.Costo.HeaderText = "Costo";
            this.Costo.Name = "Costo";
            this.Costo.ReadOnly = true;
            this.Costo.Width = 59;
            // 
            // Valor
            // 
            this.Valor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Valor.DataPropertyName = "Valor";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle5.Format = "C2";
            dataGridViewCellStyle5.NullValue = null;
            this.Valor.DefaultCellStyle = dataGridViewCellStyle5;
            this.Valor.HeaderText = "Valor";
            this.Valor.Name = "Valor";
            this.Valor.ReadOnly = true;
            this.Valor.Width = 56;
            // 
            // Cto_prom
            // 
            this.Cto_prom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Cto_prom.DataPropertyName = "Cto_prom";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle6.Format = "C2";
            dataGridViewCellStyle6.NullValue = null;
            this.Cto_prom.DefaultCellStyle = dataGridViewCellStyle6;
            this.Cto_prom.HeaderText = "Cto. prom";
            this.Cto_prom.Name = "Cto_prom";
            this.Cto_prom.ReadOnly = true;
            this.Cto_prom.Width = 77;
            // 
            // Valor_inven
            // 
            this.Valor_inven.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Valor_inven.DataPropertyName = "Valor_inven";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle7.Format = "C2";
            dataGridViewCellStyle7.NullValue = null;
            this.Valor_inven.DefaultCellStyle = dataGridViewCellStyle7;
            this.Valor_inven.HeaderText = "Valor inven.";
            this.Valor_inven.Name = "Valor_inven";
            this.Valor_inven.ReadOnly = true;
            this.Valor_inven.Width = 88;
            // 
            // Num_par
            // 
            this.Num_par.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Num_par.DataPropertyName = "Num_par";
            this.Num_par.HeaderText = "Num. par";
            this.Num_par.Name = "Num_par";
            this.Num_par.ReadOnly = true;
            this.Num_par.Width = 75;
            // 
            // frm_Kardex
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1052, 450);
            this.Controls.Add(this.dgv_kardex_art);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gb_almacen);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnESCTerminar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_Kardex";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kardex de Artículos";
            this.Load += new System.EventHandler(this.frm_Kardex_Load);
            this.gb_almacen.ResumeLayout(false);
            this.gb_almacen.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_kardex_art)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnESCTerminar;
        private System.Windows.Forms.GroupBox gb_almacen;
        private System.Windows.Forms.TextBox txt_alm;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboAlmacen;
        private System.Windows.Forms.Label lbl_Busqueda_Filtros_TpoTra;
        private System.Windows.Forms.DateTimePicker dtp_Busqueda_Filtros_Fechas_FecFin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_Busqueda_Filtros_Fechas_FecIni;
        private System.Windows.Forms.Label lbl_Busqueda_Filtros_Fechas;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_art;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_art_des;
        private System.Windows.Forms.DataGridView dgv_kardex_art;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn Concep;
        private System.Windows.Forms.DataGridViewTextBoxColumn Referencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clie_Prov;
        private System.Windows.Forms.DataGridViewTextBoxColumn Factura;
        private System.Windows.Forms.DataGridViewTextBoxColumn N_rec;
        private System.Windows.Forms.DataGridViewTextBoxColumn Con_alm;
        private System.Windows.Forms.DataGridViewTextBoxColumn Entradas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Salidas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Saldo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Depto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Costo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Valor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cto_prom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Valor_inven;
        private System.Windows.Forms.DataGridViewTextBoxColumn Num_par;
    }
}