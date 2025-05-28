namespace ComprasPlaza
{
    partial class frm_Reporte_MovInv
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Reporte_MovInv));
            this.panel2 = new System.Windows.Forms.Panel();
            this.gbReporteFiltros = new System.Windows.Forms.GroupBox();
            this.lbl_num_registros_busqueda = new System.Windows.Forms.Label();
            this.chk_Busqueda_Filtros = new System.Windows.Forms.CheckBox();
            this.gb_Busqueda_Filtros = new System.Windows.Forms.GroupBox();
            this.cbo_Busqueda_Filtros_TpoTra = new System.Windows.Forms.ComboBox();
            this.lbl_Busqueda_Filtros_TpoTra = new System.Windows.Forms.Label();
            this.dtp_Busqueda_Filtros_Fechas_FecFin = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_Busqueda_Filtros_Fechas_FecIni = new System.Windows.Forms.DateTimePicker();
            this.lbl_Busqueda_Filtros_Fechas = new System.Windows.Forms.Label();
            this.chk_Busqueda_ConsecOrig = new System.Windows.Forms.CheckBox();
            this.gb_Busqueda_ConsecOrig = new System.Windows.Forms.GroupBox();
            this.chk_Busqueda_ConsecOrig_Contrapartida = new System.Windows.Forms.CheckBox();
            this.txt_Busqueda_ConsecOrig_ConsecOrig = new System.Windows.Forms.TextBox();
            this.lbl_Busqueda_ConsecOrig_ConsecOrig = new System.Windows.Forms.Label();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnESCTerminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.gbReporteFiltros.SuspendLayout();
            this.gb_Busqueda_Filtros.SuspendLayout();
            this.gb_Busqueda_ConsecOrig.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Red;
            this.panel2.Location = new System.Drawing.Point(1, 344);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(483, 35);
            this.panel2.TabIndex = 3;
            // 
            // gbReporteFiltros
            // 
            this.gbReporteFiltros.Controls.Add(this.lbl_num_registros_busqueda);
            this.gbReporteFiltros.Controls.Add(this.chk_Busqueda_Filtros);
            this.gbReporteFiltros.Controls.Add(this.gb_Busqueda_Filtros);
            this.gbReporteFiltros.Controls.Add(this.chk_Busqueda_ConsecOrig);
            this.gbReporteFiltros.Controls.Add(this.gb_Busqueda_ConsecOrig);
            this.gbReporteFiltros.Location = new System.Drawing.Point(12, 68);
            this.gbReporteFiltros.Name = "gbReporteFiltros";
            this.gbReporteFiltros.Size = new System.Drawing.Size(460, 269);
            this.gbReporteFiltros.TabIndex = 3;
            this.gbReporteFiltros.TabStop = false;
            // 
            // lbl_num_registros_busqueda
            // 
            this.lbl_num_registros_busqueda.AutoSize = true;
            this.lbl_num_registros_busqueda.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_num_registros_busqueda.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_num_registros_busqueda.Location = new System.Drawing.Point(14, 240);
            this.lbl_num_registros_busqueda.Name = "lbl_num_registros_busqueda";
            this.lbl_num_registros_busqueda.Size = new System.Drawing.Size(39, 16);
            this.lbl_num_registros_busqueda.TabIndex = 4;
            this.lbl_num_registros_busqueda.Text = "label2";
            // 
            // chk_Busqueda_Filtros
            // 
            this.chk_Busqueda_Filtros.AutoSize = true;
            this.chk_Busqueda_Filtros.Location = new System.Drawing.Point(17, 119);
            this.chk_Busqueda_Filtros.Name = "chk_Busqueda_Filtros";
            this.chk_Busqueda_Filtros.Size = new System.Drawing.Size(122, 17);
            this.chk_Busqueda_Filtros.TabIndex = 2;
            this.chk_Busqueda_Filtros.Text = "Búsqueda por Filtros";
            this.chk_Busqueda_Filtros.UseVisualStyleBackColor = true;
            this.chk_Busqueda_Filtros.CheckedChanged += new System.EventHandler(this.chk_Busqueda_Filtros_CheckedChanged);
            // 
            // gb_Busqueda_Filtros
            // 
            this.gb_Busqueda_Filtros.Controls.Add(this.cbo_Busqueda_Filtros_TpoTra);
            this.gb_Busqueda_Filtros.Controls.Add(this.lbl_Busqueda_Filtros_TpoTra);
            this.gb_Busqueda_Filtros.Controls.Add(this.dtp_Busqueda_Filtros_Fechas_FecFin);
            this.gb_Busqueda_Filtros.Controls.Add(this.label1);
            this.gb_Busqueda_Filtros.Controls.Add(this.dtp_Busqueda_Filtros_Fechas_FecIni);
            this.gb_Busqueda_Filtros.Controls.Add(this.lbl_Busqueda_Filtros_Fechas);
            this.gb_Busqueda_Filtros.Location = new System.Drawing.Point(10, 142);
            this.gb_Busqueda_Filtros.Name = "gb_Busqueda_Filtros";
            this.gb_Busqueda_Filtros.Size = new System.Drawing.Size(439, 87);
            this.gb_Busqueda_Filtros.TabIndex = 3;
            this.gb_Busqueda_Filtros.TabStop = false;
            // 
            // cbo_Busqueda_Filtros_TpoTra
            // 
            this.cbo_Busqueda_Filtros_TpoTra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_Busqueda_Filtros_TpoTra.FormattingEnabled = true;
            this.cbo_Busqueda_Filtros_TpoTra.Location = new System.Drawing.Point(128, 49);
            this.cbo_Busqueda_Filtros_TpoTra.Name = "cbo_Busqueda_Filtros_TpoTra";
            this.cbo_Busqueda_Filtros_TpoTra.Size = new System.Drawing.Size(256, 21);
            this.cbo_Busqueda_Filtros_TpoTra.TabIndex = 4;
            // 
            // lbl_Busqueda_Filtros_TpoTra
            // 
            this.lbl_Busqueda_Filtros_TpoTra.AutoSize = true;
            this.lbl_Busqueda_Filtros_TpoTra.Location = new System.Drawing.Point(16, 52);
            this.lbl_Busqueda_Filtros_TpoTra.Name = "lbl_Busqueda_Filtros_TpoTra";
            this.lbl_Busqueda_Filtros_TpoTra.Size = new System.Drawing.Size(90, 13);
            this.lbl_Busqueda_Filtros_TpoTra.TabIndex = 4;
            this.lbl_Busqueda_Filtros_TpoTra.Text = "Tipo Transacción";
            // 
            // dtp_Busqueda_Filtros_Fechas_FecFin
            // 
            this.dtp_Busqueda_Filtros_Fechas_FecFin.CustomFormat = "dd/MM/yyyy";
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Location = new System.Drawing.Point(276, 16);
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Name = "dtp_Busqueda_Filtros_Fechas_FecFin";
            this.dtp_Busqueda_Filtros_Fechas_FecFin.Size = new System.Drawing.Size(108, 22);
            this.dtp_Busqueda_Filtros_Fechas_FecFin.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(248, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Al";
            // 
            // dtp_Busqueda_Filtros_Fechas_FecIni
            // 
            this.dtp_Busqueda_Filtros_Fechas_FecIni.CustomFormat = "dd/MM/yyyy";
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Location = new System.Drawing.Point(128, 16);
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Name = "dtp_Busqueda_Filtros_Fechas_FecIni";
            this.dtp_Busqueda_Filtros_Fechas_FecIni.Size = new System.Drawing.Size(108, 22);
            this.dtp_Busqueda_Filtros_Fechas_FecIni.TabIndex = 1;
            // 
            // lbl_Busqueda_Filtros_Fechas
            // 
            this.lbl_Busqueda_Filtros_Fechas.AutoSize = true;
            this.lbl_Busqueda_Filtros_Fechas.Location = new System.Drawing.Point(16, 20);
            this.lbl_Busqueda_Filtros_Fechas.Name = "lbl_Busqueda_Filtros_Fechas";
            this.lbl_Busqueda_Filtros_Fechas.Size = new System.Drawing.Size(92, 13);
            this.lbl_Busqueda_Filtros_Fechas.TabIndex = 0;
            this.lbl_Busqueda_Filtros_Fechas.Text = "Rango de Fechas";
            // 
            // chk_Busqueda_ConsecOrig
            // 
            this.chk_Busqueda_ConsecOrig.AutoSize = true;
            this.chk_Busqueda_ConsecOrig.Location = new System.Drawing.Point(17, 19);
            this.chk_Busqueda_ConsecOrig.Name = "chk_Busqueda_ConsecOrig";
            this.chk_Busqueda_ConsecOrig.Size = new System.Drawing.Size(154, 17);
            this.chk_Busqueda_ConsecOrig.TabIndex = 0;
            this.chk_Busqueda_ConsecOrig.Text = "Búsqueda por Consecutivo";
            this.chk_Busqueda_ConsecOrig.UseVisualStyleBackColor = true;
            this.chk_Busqueda_ConsecOrig.CheckedChanged += new System.EventHandler(this.chk_Busqueda_ConsecOrig_CheckedChanged);
            // 
            // gb_Busqueda_ConsecOrig
            // 
            this.gb_Busqueda_ConsecOrig.Controls.Add(this.chk_Busqueda_ConsecOrig_Contrapartida);
            this.gb_Busqueda_ConsecOrig.Controls.Add(this.txt_Busqueda_ConsecOrig_ConsecOrig);
            this.gb_Busqueda_ConsecOrig.Controls.Add(this.lbl_Busqueda_ConsecOrig_ConsecOrig);
            this.gb_Busqueda_ConsecOrig.Location = new System.Drawing.Point(10, 41);
            this.gb_Busqueda_ConsecOrig.Name = "gb_Busqueda_ConsecOrig";
            this.gb_Busqueda_ConsecOrig.Size = new System.Drawing.Size(439, 47);
            this.gb_Busqueda_ConsecOrig.TabIndex = 1;
            this.gb_Busqueda_ConsecOrig.TabStop = false;
            // 
            // chk_Busqueda_ConsecOrig_Contrapartida
            // 
            this.chk_Busqueda_ConsecOrig_Contrapartida.AutoSize = true;
            this.chk_Busqueda_ConsecOrig_Contrapartida.Location = new System.Drawing.Point(196, 17);
            this.chk_Busqueda_ConsecOrig_Contrapartida.Name = "chk_Busqueda_ConsecOrig_Contrapartida";
            this.chk_Busqueda_ConsecOrig_Contrapartida.Size = new System.Drawing.Size(129, 17);
            this.chk_Busqueda_ConsecOrig_Contrapartida.TabIndex = 2;
            this.chk_Busqueda_ConsecOrig_Contrapartida.Text = "Contrapartida (SI/NO)";
            this.chk_Busqueda_ConsecOrig_Contrapartida.UseVisualStyleBackColor = true;
            // 
            // txt_Busqueda_ConsecOrig_ConsecOrig
            // 
            this.txt_Busqueda_ConsecOrig_ConsecOrig.Location = new System.Drawing.Point(74, 15);
            this.txt_Busqueda_ConsecOrig_ConsecOrig.MaxLength = 8;
            this.txt_Busqueda_ConsecOrig_ConsecOrig.Name = "txt_Busqueda_ConsecOrig_ConsecOrig";
            this.txt_Busqueda_ConsecOrig_ConsecOrig.Size = new System.Drawing.Size(100, 20);
            this.txt_Busqueda_ConsecOrig_ConsecOrig.TabIndex = 1;
            // 
            // lbl_Busqueda_ConsecOrig_ConsecOrig
            // 
            this.lbl_Busqueda_ConsecOrig_ConsecOrig.AutoSize = true;
            this.lbl_Busqueda_ConsecOrig_ConsecOrig.Location = new System.Drawing.Point(6, 18);
            this.lbl_Busqueda_ConsecOrig_ConsecOrig.Name = "lbl_Busqueda_ConsecOrig_ConsecOrig";
            this.lbl_Busqueda_ConsecOrig_ConsecOrig.Size = new System.Drawing.Size(66, 13);
            this.lbl_Busqueda_ConsecOrig_ConsecOrig.TabIndex = 0;
            this.lbl_Busqueda_ConsecOrig_ConsecOrig.Text = "Consecutivo";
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
            this.btnBuscar.Text = "\r\nF8 Buscar";
            this.btnBuscar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBuscar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // frm_Reporte_MovInv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(482, 387);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnESCTerminar);
            this.Controls.Add(this.gbReporteFiltros);
            this.Controls.Add(this.panel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_Reporte_MovInv";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte de Movimientos de Inventarios";
            this.Load += new System.EventHandler(this.frm_Reporte_MovInv_Load);
            this.gbReporteFiltros.ResumeLayout(false);
            this.gbReporteFiltros.PerformLayout();
            this.gb_Busqueda_Filtros.ResumeLayout(false);
            this.gb_Busqueda_Filtros.PerformLayout();
            this.gb_Busqueda_ConsecOrig.ResumeLayout(false);
            this.gb_Busqueda_ConsecOrig.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox gbReporteFiltros;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnESCTerminar;
        private System.Windows.Forms.GroupBox gb_Busqueda_ConsecOrig;
        private System.Windows.Forms.TextBox txt_Busqueda_ConsecOrig_ConsecOrig;
        private System.Windows.Forms.Label lbl_Busqueda_ConsecOrig_ConsecOrig;
        private System.Windows.Forms.CheckBox chk_Busqueda_ConsecOrig;
        private System.Windows.Forms.CheckBox chk_Busqueda_ConsecOrig_Contrapartida;
        private System.Windows.Forms.CheckBox chk_Busqueda_Filtros;
        private System.Windows.Forms.GroupBox gb_Busqueda_Filtros;
        private System.Windows.Forms.Label lbl_Busqueda_Filtros_Fechas;
        private System.Windows.Forms.DateTimePicker dtp_Busqueda_Filtros_Fechas_FecIni;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_Busqueda_Filtros_Fechas_FecFin;
        private System.Windows.Forms.Label lbl_Busqueda_Filtros_TpoTra;
        private System.Windows.Forms.ComboBox cbo_Busqueda_Filtros_TpoTra;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lbl_num_registros_busqueda;
    }
}