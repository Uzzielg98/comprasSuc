
namespace ComprasPlaza
{
    partial class frm_Cancelacion_Mov_Desueros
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Cancelacion_Mov_Desueros));
            this.txt_mov_01_tpoTra_des = new System.Windows.Forms.TextBox();
            this.dgv_detalle = new System.Windows.Forms.DataGridView();
            this.alm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cve_art = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.des_art = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.importe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Cancelar = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_mov_01_referencia = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_mov_01_tpoTra = new System.Windows.Forms.TextBox();
            this.lbl_mov_01_elaboro = new System.Windows.Forms.Label();
            this.txt_mov_01_elaboro = new System.Windows.Forms.TextBox();
            this.lbl_mov_01_fechaMov = new System.Windows.Forms.Label();
            this.txt_mov_01_fechaMov = new System.Windows.Forms.TextBox();
            this.txt_mov_01_salm = new System.Windows.Forms.TextBox();
            this.txt_mov_01_consec_orig = new System.Windows.Forms.TextBox();
            this.gb_Mov_Cancelacion = new System.Windows.Forms.GroupBox();
            this.btnESCTerminar = new System.Windows.Forms.Button();
            this.btn_foliosPendientes = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_detalle)).BeginInit();
            this.gb_Mov_Cancelacion.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_mov_01_tpoTra_des
            // 
            this.txt_mov_01_tpoTra_des.Enabled = false;
            this.txt_mov_01_tpoTra_des.Location = new System.Drawing.Point(293, 46);
            this.txt_mov_01_tpoTra_des.Name = "txt_mov_01_tpoTra_des";
            this.txt_mov_01_tpoTra_des.ReadOnly = true;
            this.txt_mov_01_tpoTra_des.Size = new System.Drawing.Size(218, 20);
            this.txt_mov_01_tpoTra_des.TabIndex = 55;
            // 
            // dgv_detalle
            // 
            this.dgv_detalle.AllowUserToAddRows = false;
            this.dgv_detalle.AllowUserToDeleteRows = false;
            this.dgv_detalle.AllowUserToResizeColumns = false;
            this.dgv_detalle.AllowUserToResizeRows = false;
            this.dgv_detalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_detalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.alm,
            this.cve_art,
            this.des_art,
            this.unid,
            this.costo,
            this.importe});
            this.dgv_detalle.Location = new System.Drawing.Point(34, 117);
            this.dgv_detalle.Name = "dgv_detalle";
            this.dgv_detalle.RowHeadersVisible = false;
            this.dgv_detalle.Size = new System.Drawing.Size(750, 175);
            this.dgv_detalle.TabIndex = 53;
            // 
            // alm
            // 
            this.alm.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.alm.DataPropertyName = "alm";
            this.alm.HeaderText = "Alm";
            this.alm.Name = "alm";
            this.alm.ReadOnly = true;
            this.alm.Width = 49;
            // 
            // cve_art
            // 
            this.cve_art.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.cve_art.DataPropertyName = "cve_art";
            this.cve_art.HeaderText = "Artículo";
            this.cve_art.Name = "cve_art";
            this.cve_art.ReadOnly = true;
            this.cve_art.Width = 69;
            // 
            // des_art
            // 
            this.des_art.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.des_art.DataPropertyName = "des_art";
            this.des_art.HeaderText = "Descripción";
            this.des_art.Name = "des_art";
            this.des_art.ReadOnly = true;
            // 
            // unid
            // 
            this.unid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.unid.DataPropertyName = "unid";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.NullValue = null;
            this.unid.DefaultCellStyle = dataGridViewCellStyle4;
            this.unid.HeaderText = "Cantidad";
            this.unid.Name = "unid";
            this.unid.ReadOnly = true;
            this.unid.Width = 74;
            // 
            // costo
            // 
            this.costo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.costo.DataPropertyName = "costo";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "C2";
            dataGridViewCellStyle5.NullValue = null;
            this.costo.DefaultCellStyle = dataGridViewCellStyle5;
            this.costo.HeaderText = "Costo";
            this.costo.Name = "costo";
            this.costo.ReadOnly = true;
            this.costo.Width = 59;
            // 
            // importe
            // 
            this.importe.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.importe.DataPropertyName = "importe";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "C2";
            dataGridViewCellStyle6.NullValue = null;
            this.importe.DefaultCellStyle = dataGridViewCellStyle6;
            this.importe.HeaderText = "Importe";
            this.importe.Name = "importe";
            this.importe.ReadOnly = true;
            this.importe.Width = 67;
            // 
            // btn_Cancelar
            // 
            this.btn_Cancelar.BackColor = System.Drawing.Color.Red;
            this.btn_Cancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancelar.ForeColor = System.Drawing.Color.White;
            this.btn_Cancelar.Location = new System.Drawing.Point(695, 308);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Size = new System.Drawing.Size(89, 23);
            this.btn_Cancelar.TabIndex = 52;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.UseVisualStyleBackColor = false;
            this.btn_Cancelar.Visible = false;
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(14, 23);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(89, 17);
            this.label11.TabIndex = 0;
            this.label11.Text = "Movimiento";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 35;
            this.label4.Text = "Referencia:";
            // 
            // txt_mov_01_referencia
            // 
            this.txt_mov_01_referencia.Enabled = false;
            this.txt_mov_01_referencia.Location = new System.Drawing.Point(79, 72);
            this.txt_mov_01_referencia.Name = "txt_mov_01_referencia";
            this.txt_mov_01_referencia.ReadOnly = true;
            this.txt_mov_01_referencia.Size = new System.Drawing.Size(127, 20);
            this.txt_mov_01_referencia.TabIndex = 36;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(531, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 31;
            this.label3.Text = "Almacen:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(157, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tipo Tra:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Consecutivo:";
            // 
            // txt_mov_01_tpoTra
            // 
            this.txt_mov_01_tpoTra.Enabled = false;
            this.txt_mov_01_tpoTra.Location = new System.Drawing.Point(209, 46);
            this.txt_mov_01_tpoTra.Name = "txt_mov_01_tpoTra";
            this.txt_mov_01_tpoTra.ReadOnly = true;
            this.txt_mov_01_tpoTra.Size = new System.Drawing.Size(81, 20);
            this.txt_mov_01_tpoTra.TabIndex = 4;
            // 
            // lbl_mov_01_elaboro
            // 
            this.lbl_mov_01_elaboro.AutoSize = true;
            this.lbl_mov_01_elaboro.Location = new System.Drawing.Point(228, 75);
            this.lbl_mov_01_elaboro.Name = "lbl_mov_01_elaboro";
            this.lbl_mov_01_elaboro.Size = new System.Drawing.Size(46, 13);
            this.lbl_mov_01_elaboro.TabIndex = 37;
            this.lbl_mov_01_elaboro.Text = "Elaboro:";
            // 
            // txt_mov_01_elaboro
            // 
            this.txt_mov_01_elaboro.Enabled = false;
            this.txt_mov_01_elaboro.Location = new System.Drawing.Point(276, 72);
            this.txt_mov_01_elaboro.Name = "txt_mov_01_elaboro";
            this.txt_mov_01_elaboro.ReadOnly = true;
            this.txt_mov_01_elaboro.Size = new System.Drawing.Size(211, 20);
            this.txt_mov_01_elaboro.TabIndex = 38;
            // 
            // lbl_mov_01_fechaMov
            // 
            this.lbl_mov_01_fechaMov.AutoSize = true;
            this.lbl_mov_01_fechaMov.Location = new System.Drawing.Point(637, 49);
            this.lbl_mov_01_fechaMov.Name = "lbl_mov_01_fechaMov";
            this.lbl_mov_01_fechaMov.Size = new System.Drawing.Size(64, 13);
            this.lbl_mov_01_fechaMov.TabIndex = 33;
            this.lbl_mov_01_fechaMov.Text = "Fecha Mov:";
            // 
            // txt_mov_01_fechaMov
            // 
            this.txt_mov_01_fechaMov.Enabled = false;
            this.txt_mov_01_fechaMov.Location = new System.Drawing.Point(703, 46);
            this.txt_mov_01_fechaMov.Name = "txt_mov_01_fechaMov";
            this.txt_mov_01_fechaMov.ReadOnly = true;
            this.txt_mov_01_fechaMov.Size = new System.Drawing.Size(93, 20);
            this.txt_mov_01_fechaMov.TabIndex = 34;
            // 
            // txt_mov_01_salm
            // 
            this.txt_mov_01_salm.Enabled = false;
            this.txt_mov_01_salm.Location = new System.Drawing.Point(584, 46);
            this.txt_mov_01_salm.Name = "txt_mov_01_salm";
            this.txt_mov_01_salm.ReadOnly = true;
            this.txt_mov_01_salm.Size = new System.Drawing.Size(40, 20);
            this.txt_mov_01_salm.TabIndex = 32;
            // 
            // txt_mov_01_consec_orig
            // 
            this.txt_mov_01_consec_orig.Enabled = false;
            this.txt_mov_01_consec_orig.Location = new System.Drawing.Point(79, 46);
            this.txt_mov_01_consec_orig.Name = "txt_mov_01_consec_orig";
            this.txt_mov_01_consec_orig.ReadOnly = true;
            this.txt_mov_01_consec_orig.Size = new System.Drawing.Size(70, 20);
            this.txt_mov_01_consec_orig.TabIndex = 2;
            // 
            // gb_Mov_Cancelacion
            // 
            this.gb_Mov_Cancelacion.Controls.Add(this.txt_mov_01_tpoTra_des);
            this.gb_Mov_Cancelacion.Controls.Add(this.dgv_detalle);
            this.gb_Mov_Cancelacion.Controls.Add(this.btn_Cancelar);
            this.gb_Mov_Cancelacion.Controls.Add(this.label11);
            this.gb_Mov_Cancelacion.Controls.Add(this.label4);
            this.gb_Mov_Cancelacion.Controls.Add(this.txt_mov_01_referencia);
            this.gb_Mov_Cancelacion.Controls.Add(this.label3);
            this.gb_Mov_Cancelacion.Controls.Add(this.label2);
            this.gb_Mov_Cancelacion.Controls.Add(this.label1);
            this.gb_Mov_Cancelacion.Controls.Add(this.txt_mov_01_tpoTra);
            this.gb_Mov_Cancelacion.Controls.Add(this.lbl_mov_01_elaboro);
            this.gb_Mov_Cancelacion.Controls.Add(this.txt_mov_01_elaboro);
            this.gb_Mov_Cancelacion.Controls.Add(this.lbl_mov_01_fechaMov);
            this.gb_Mov_Cancelacion.Controls.Add(this.txt_mov_01_fechaMov);
            this.gb_Mov_Cancelacion.Controls.Add(this.txt_mov_01_salm);
            this.gb_Mov_Cancelacion.Controls.Add(this.txt_mov_01_consec_orig);
            this.gb_Mov_Cancelacion.Location = new System.Drawing.Point(11, 75);
            this.gb_Mov_Cancelacion.Name = "gb_Mov_Cancelacion";
            this.gb_Mov_Cancelacion.Size = new System.Drawing.Size(814, 343);
            this.gb_Mov_Cancelacion.TabIndex = 5;
            this.gb_Mov_Cancelacion.TabStop = false;
            this.gb_Mov_Cancelacion.Text = "Movimiento a cancelar";
            // 
            // btnESCTerminar
            // 
            this.btnESCTerminar.BackColor = System.Drawing.Color.White;
            this.btnESCTerminar.FlatAppearance.BorderSize = 0;
            this.btnESCTerminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnESCTerminar.ForeColor = System.Drawing.Color.Black;
            this.btnESCTerminar.Image = global::ComprasPlaza.Properties.Resources.Terminar;
            this.btnESCTerminar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnESCTerminar.Location = new System.Drawing.Point(2, 2);
            this.btnESCTerminar.Name = "btnESCTerminar";
            this.btnESCTerminar.Size = new System.Drawing.Size(80, 64);
            this.btnESCTerminar.TabIndex = 3;
            this.btnESCTerminar.Text = "\r\nESC Terminar";
            this.btnESCTerminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnESCTerminar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnESCTerminar.UseVisualStyleBackColor = false;
            this.btnESCTerminar.Click += new System.EventHandler(this.btnESCTerminar_Click);
            // 
            // btn_foliosPendientes
            // 
            this.btn_foliosPendientes.BackColor = System.Drawing.Color.White;
            this.btn_foliosPendientes.FlatAppearance.BorderSize = 0;
            this.btn_foliosPendientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_foliosPendientes.ForeColor = System.Drawing.Color.Black;
            this.btn_foliosPendientes.Image = ((System.Drawing.Image)(resources.GetObject("btn_foliosPendientes.Image")));
            this.btn_foliosPendientes.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_foliosPendientes.Location = new System.Drawing.Point(87, 3);
            this.btn_foliosPendientes.Name = "btn_foliosPendientes";
            this.btn_foliosPendientes.Size = new System.Drawing.Size(92, 64);
            this.btn_foliosPendientes.TabIndex = 4;
            this.btn_foliosPendientes.Text = "\r\nF10 Pendientes";
            this.btn_foliosPendientes.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_foliosPendientes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_foliosPendientes.UseVisualStyleBackColor = false;
            this.btn_foliosPendientes.Visible = false;
            this.btn_foliosPendientes.Click += new System.EventHandler(this.btn_foliosPendientes_Click);
            // 
            // frm_Cancelacion_Mov_Desueros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(837, 426);
            this.Controls.Add(this.btnESCTerminar);
            this.Controls.Add(this.btn_foliosPendientes);
            this.Controls.Add(this.gb_Mov_Cancelacion);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_Cancelacion_Mov_Desueros";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cancelación Movimientos Desueros";
            this.Load += new System.EventHandler(this.frm_Cancelacion_Mov_Desueros_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_detalle)).EndInit();
            this.gb_Mov_Cancelacion.ResumeLayout(false);
            this.gb_Mov_Cancelacion.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnESCTerminar;
        private System.Windows.Forms.TextBox txt_mov_01_tpoTra_des;
        private System.Windows.Forms.DataGridView dgv_detalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn alm;
        private System.Windows.Forms.DataGridViewTextBoxColumn cve_art;
        private System.Windows.Forms.DataGridViewTextBoxColumn des_art;
        private System.Windows.Forms.DataGridViewTextBoxColumn unid;
        private System.Windows.Forms.DataGridViewTextBoxColumn costo;
        private System.Windows.Forms.DataGridViewTextBoxColumn importe;
        private System.Windows.Forms.Button btn_foliosPendientes;
        private System.Windows.Forms.Button btn_Cancelar;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_mov_01_referencia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_mov_01_tpoTra;
        private System.Windows.Forms.Label lbl_mov_01_elaboro;
        private System.Windows.Forms.TextBox txt_mov_01_elaboro;
        private System.Windows.Forms.Label lbl_mov_01_fechaMov;
        private System.Windows.Forms.TextBox txt_mov_01_fechaMov;
        private System.Windows.Forms.TextBox txt_mov_01_salm;
        private System.Windows.Forms.TextBox txt_mov_01_consec_orig;
        private System.Windows.Forms.GroupBox gb_Mov_Cancelacion;
    }
}