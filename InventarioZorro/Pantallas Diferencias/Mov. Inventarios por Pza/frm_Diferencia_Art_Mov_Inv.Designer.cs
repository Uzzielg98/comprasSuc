namespace ComprasPlaza
{
    partial class frm_Diferencia_Art_Mov_Inv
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Diferencia_Art_Mov_Inv));
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.dgArticulosDiferencias = new System.Windows.Forms.DataGridView();
            this.btn_Cerrar = new System.Windows.Forms.Button();
            this.lbl_Descripcion = new System.Windows.Forms.Label();
            this.cve_art = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mensaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.inv_unid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tmp_cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.inv_costo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tmp_costo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgArticulosDiferencias)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titulo.ForeColor = System.Drawing.Color.Red;
            this.lbl_titulo.Location = new System.Drawing.Point(90, 23);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(482, 31);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "Diferencia de Artículos en Movimientos";
            // 
            // dgArticulosDiferencias
            // 
            this.dgArticulosDiferencias.AllowUserToAddRows = false;
            this.dgArticulosDiferencias.AllowUserToDeleteRows = false;
            this.dgArticulosDiferencias.AllowUserToResizeColumns = false;
            this.dgArticulosDiferencias.AllowUserToResizeRows = false;
            this.dgArticulosDiferencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgArticulosDiferencias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cve_art,
            this.Mensaje,
            this.inv_unid,
            this.tmp_cantidad,
            this.inv_costo,
            this.tmp_costo});
            this.dgArticulosDiferencias.Location = new System.Drawing.Point(11, 100);
            this.dgArticulosDiferencias.Name = "dgArticulosDiferencias";
            this.dgArticulosDiferencias.RowHeadersVisible = false;
            this.dgArticulosDiferencias.Size = new System.Drawing.Size(649, 205);
            this.dgArticulosDiferencias.TabIndex = 1;
            // 
            // btn_Cerrar
            // 
            this.btn_Cerrar.BackColor = System.Drawing.Color.Red;
            this.btn_Cerrar.ForeColor = System.Drawing.Color.White;
            this.btn_Cerrar.Location = new System.Drawing.Point(570, 311);
            this.btn_Cerrar.Name = "btn_Cerrar";
            this.btn_Cerrar.Size = new System.Drawing.Size(75, 23);
            this.btn_Cerrar.TabIndex = 2;
            this.btn_Cerrar.Text = "Cerrar";
            this.btn_Cerrar.UseVisualStyleBackColor = false;
            this.btn_Cerrar.Click += new System.EventHandler(this.btn_Cerrar_Click);
            // 
            // lbl_Descripcion
            // 
            this.lbl_Descripcion.AutoSize = true;
            this.lbl_Descripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Descripcion.Location = new System.Drawing.Point(22, 71);
            this.lbl_Descripcion.Name = "lbl_Descripcion";
            this.lbl_Descripcion.Size = new System.Drawing.Size(528, 17);
            this.lbl_Descripcion.TabIndex = 3;
            this.lbl_Descripcion.Text = "No se puede cerrar este movimiento debido a que existen las siguiente diferencias" +
    "";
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
            // Mensaje
            // 
            this.Mensaje.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Mensaje.DataPropertyName = "Mensaje";
            this.Mensaje.HeaderText = "Mensaje";
            this.Mensaje.Name = "Mensaje";
            this.Mensaje.ReadOnly = true;
            this.Mensaje.Width = 72;
            // 
            // inv_unid
            // 
            this.inv_unid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.inv_unid.DataPropertyName = "inv_unid";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.NullValue = null;
            this.inv_unid.DefaultCellStyle = dataGridViewCellStyle1;
            this.inv_unid.HeaderText = "Unidades Mov";
            this.inv_unid.Name = "inv_unid";
            this.inv_unid.ReadOnly = true;
            this.inv_unid.Width = 101;
            // 
            // tmp_cantidad
            // 
            this.tmp_cantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.tmp_cantidad.DataPropertyName = "tmp_cantidad";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = null;
            this.tmp_cantidad.DefaultCellStyle = dataGridViewCellStyle2;
            this.tmp_cantidad.HeaderText = "Unidades Mov Actual";
            this.tmp_cantidad.Name = "tmp_cantidad";
            this.tmp_cantidad.ReadOnly = true;
            this.tmp_cantidad.Width = 96;
            // 
            // inv_costo
            // 
            this.inv_costo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.inv_costo.DataPropertyName = "inv_costo";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "C2";
            dataGridViewCellStyle3.NullValue = null;
            this.inv_costo.DefaultCellStyle = dataGridViewCellStyle3;
            this.inv_costo.HeaderText = "Costo Mov";
            this.inv_costo.Name = "inv_costo";
            this.inv_costo.ReadOnly = true;
            this.inv_costo.Width = 77;
            // 
            // tmp_costo
            // 
            this.tmp_costo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.tmp_costo.DataPropertyName = "tmp_costo";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "C2";
            dataGridViewCellStyle4.NullValue = null;
            this.tmp_costo.DefaultCellStyle = dataGridViewCellStyle4;
            this.tmp_costo.HeaderText = "Costo Mov Actual";
            this.tmp_costo.Name = "tmp_costo";
            this.tmp_costo.ReadOnly = true;
            this.tmp_costo.Width = 106;
            // 
            // frm_Diferencia_Art_Mov_Inv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(672, 344);
            this.Controls.Add(this.lbl_Descripcion);
            this.Controls.Add(this.btn_Cerrar);
            this.Controls.Add(this.dgArticulosDiferencias);
            this.Controls.Add(this.lbl_titulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_Diferencia_Art_Mov_Inv";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Diferencia de Artículos Movimiento";
            this.Load += new System.EventHandler(this.frm_Diferencia_Art_Mov_Inv_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgArticulosDiferencias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_titulo;
        private System.Windows.Forms.DataGridView dgArticulosDiferencias;
        private System.Windows.Forms.Button btn_Cerrar;
        private System.Windows.Forms.Label lbl_Descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn cve_art;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mensaje;
        private System.Windows.Forms.DataGridViewTextBoxColumn inv_unid;
        private System.Windows.Forms.DataGridViewTextBoxColumn tmp_cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn inv_costo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tmp_costo;
    }
}