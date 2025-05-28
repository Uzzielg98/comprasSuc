namespace ComprasPlaza
{
    partial class frm_MovInv_BusquedaFoliosPendientes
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_MovInv_BusquedaFoliosPendientes));
            this.dgv_Folios = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.consec_orig = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tpo_tra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alm_dest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salm_dest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.referencia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.f_alt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.h_alt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usr_alt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Folios)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Folios
            // 
            this.dgv_Folios.AllowUserToAddRows = false;
            this.dgv_Folios.AllowUserToDeleteRows = false;
            this.dgv_Folios.AllowUserToResizeColumns = false;
            this.dgv_Folios.AllowUserToResizeRows = false;
            this.dgv_Folios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Folios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.consec_orig,
            this.tpo_tra,
            this.alm,
            this.salm,
            this.alm_dest,
            this.salm_dest,
            this.referencia,
            this.f_alt,
            this.h_alt,
            this.usr_alt});
            this.dgv_Folios.Location = new System.Drawing.Point(12, 45);
            this.dgv_Folios.Name = "dgv_Folios";
            this.dgv_Folios.RowHeadersVisible = false;
            this.dgv_Folios.Size = new System.Drawing.Size(822, 208);
            this.dgv_Folios.TabIndex = 0;
            this.dgv_Folios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Folios_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Dar doble clic sobre el folio que se quiere trabajar";
            // 
            // consec_orig
            // 
            this.consec_orig.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.consec_orig.DataPropertyName = "consec_orig";
            this.consec_orig.HeaderText = "Consecutivo";
            this.consec_orig.Name = "consec_orig";
            this.consec_orig.ReadOnly = true;
            this.consec_orig.Width = 91;
            // 
            // tpo_tra
            // 
            this.tpo_tra.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.tpo_tra.DataPropertyName = "tpo_tra";
            this.tpo_tra.HeaderText = "Transacción";
            this.tpo_tra.Name = "tpo_tra";
            this.tpo_tra.ReadOnly = true;
            this.tpo_tra.Width = 91;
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
            // salm
            // 
            this.salm.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.salm.DataPropertyName = "salm";
            this.salm.HeaderText = "Sub Alm";
            this.salm.Name = "salm";
            this.salm.ReadOnly = true;
            this.salm.Width = 71;
            // 
            // alm_dest
            // 
            this.alm_dest.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.alm_dest.DataPropertyName = "alm_dest";
            this.alm_dest.HeaderText = "Alm Dest";
            this.alm_dest.Name = "alm_dest";
            this.alm_dest.ReadOnly = true;
            this.alm_dest.Width = 74;
            // 
            // salm_dest
            // 
            this.salm_dest.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.salm_dest.DataPropertyName = "salm_dest";
            this.salm_dest.HeaderText = "Sub Alm Dest";
            this.salm_dest.Name = "salm_dest";
            this.salm_dest.ReadOnly = true;
            this.salm_dest.Width = 96;
            // 
            // referencia
            // 
            this.referencia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.referencia.DataPropertyName = "referencia";
            this.referencia.HeaderText = "Referencia";
            this.referencia.Name = "referencia";
            this.referencia.ReadOnly = true;
            this.referencia.Width = 84;
            // 
            // f_alt
            // 
            this.f_alt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.f_alt.DataPropertyName = "f_alt";
            dataGridViewCellStyle1.Format = "d";
            dataGridViewCellStyle1.NullValue = null;
            this.f_alt.DefaultCellStyle = dataGridViewCellStyle1;
            this.f_alt.HeaderText = "Fecha Alta";
            this.f_alt.Name = "f_alt";
            this.f_alt.ReadOnly = true;
            this.f_alt.Width = 83;
            // 
            // h_alt
            // 
            this.h_alt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.h_alt.DataPropertyName = "h_alt";
            dataGridViewCellStyle2.Format = "T";
            dataGridViewCellStyle2.NullValue = null;
            this.h_alt.DefaultCellStyle = dataGridViewCellStyle2;
            this.h_alt.HeaderText = "Hora Alta";
            this.h_alt.Name = "h_alt";
            this.h_alt.ReadOnly = true;
            this.h_alt.Width = 76;
            // 
            // usr_alt
            // 
            this.usr_alt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.usr_alt.DataPropertyName = "usr_alt";
            this.usr_alt.HeaderText = "Usr Alta";
            this.usr_alt.Name = "usr_alt";
            this.usr_alt.ReadOnly = true;
            this.usr_alt.Width = 69;
            // 
            // frm_MovInv_BusquedaFoliosPendientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(846, 267);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgv_Folios);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_MovInv_BusquedaFoliosPendientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Folios Pendientes";
            this.Load += new System.EventHandler(this.frm_MovInv_BusquedaFoliosPendientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Folios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Folios;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn consec_orig;
        private System.Windows.Forms.DataGridViewTextBoxColumn tpo_tra;
        private System.Windows.Forms.DataGridViewTextBoxColumn alm;
        private System.Windows.Forms.DataGridViewTextBoxColumn salm;
        private System.Windows.Forms.DataGridViewTextBoxColumn alm_dest;
        private System.Windows.Forms.DataGridViewTextBoxColumn salm_dest;
        private System.Windows.Forms.DataGridViewTextBoxColumn referencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn f_alt;
        private System.Windows.Forms.DataGridViewTextBoxColumn h_alt;
        private System.Windows.Forms.DataGridViewTextBoxColumn usr_alt;
    }
}