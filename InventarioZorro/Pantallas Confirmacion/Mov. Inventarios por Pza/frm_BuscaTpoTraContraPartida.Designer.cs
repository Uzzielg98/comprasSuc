namespace ComprasPlaza
{
    partial class frm_BuscaTpoTraContraPartida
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_BuscaTpoTraContraPartida));
            this.lbl_Encabezado = new System.Windows.Forms.Label();
            this.lbl_tpoTra_Contrapartida = new System.Windows.Forms.Label();
            this.btn_Buscar = new System.Windows.Forms.Button();
            this.gb1 = new System.Windows.Forms.GroupBox();
            this.lbl_descripcion = new System.Windows.Forms.Label();
            this.txt_Referencia = new System.Windows.Forms.TextBox();
            this.lbl_Referencia = new System.Windows.Forms.Label();
            this.txt_Consec_Orig = new System.Windows.Forms.TextBox();
            this.lbl_Consec_Orig = new System.Windows.Forms.Label();
            this.gb1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Encabezado
            // 
            this.lbl_Encabezado.AutoSize = true;
            this.lbl_Encabezado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Encabezado.Location = new System.Drawing.Point(27, 13);
            this.lbl_Encabezado.Name = "lbl_Encabezado";
            this.lbl_Encabezado.Size = new System.Drawing.Size(220, 17);
            this.lbl_Encabezado.TabIndex = 0;
            this.lbl_Encabezado.Text = "Búsqueda de la transacción :";
            // 
            // lbl_tpoTra_Contrapartida
            // 
            this.lbl_tpoTra_Contrapartida.AutoSize = true;
            this.lbl_tpoTra_Contrapartida.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tpoTra_Contrapartida.ForeColor = System.Drawing.Color.Red;
            this.lbl_tpoTra_Contrapartida.Location = new System.Drawing.Point(249, 13);
            this.lbl_tpoTra_Contrapartida.Name = "lbl_tpoTra_Contrapartida";
            this.lbl_tpoTra_Contrapartida.Size = new System.Drawing.Size(61, 17);
            this.lbl_tpoTra_Contrapartida.TabIndex = 1;
            this.lbl_tpoTra_Contrapartida.Text = "TpoTra";
            // 
            // btn_Buscar
            // 
            this.btn_Buscar.Location = new System.Drawing.Point(252, 163);
            this.btn_Buscar.Name = "btn_Buscar";
            this.btn_Buscar.Size = new System.Drawing.Size(75, 23);
            this.btn_Buscar.TabIndex = 6;
            this.btn_Buscar.Text = "Buscar";
            this.btn_Buscar.UseVisualStyleBackColor = true;
            this.btn_Buscar.Click += new System.EventHandler(this.btn_Buscar_Click);
            // 
            // gb1
            // 
            this.gb1.Controls.Add(this.lbl_descripcion);
            this.gb1.Controls.Add(this.txt_Referencia);
            this.gb1.Controls.Add(this.lbl_Referencia);
            this.gb1.Controls.Add(this.txt_Consec_Orig);
            this.gb1.Controls.Add(this.lbl_Consec_Orig);
            this.gb1.Location = new System.Drawing.Point(11, 36);
            this.gb1.Name = "gb1";
            this.gb1.Size = new System.Drawing.Size(333, 112);
            this.gb1.TabIndex = 8;
            this.gb1.TabStop = false;
            // 
            // lbl_descripcion
            // 
            this.lbl_descripcion.AutoSize = true;
            this.lbl_descripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_descripcion.Location = new System.Drawing.Point(19, 21);
            this.lbl_descripcion.Name = "lbl_descripcion";
            this.lbl_descripcion.Size = new System.Drawing.Size(272, 13);
            this.lbl_descripcion.TabIndex = 12;
            this.lbl_descripcion.Text = "Ingrese la referencia o el consec orig de la contrapartida";
            // 
            // txt_Referencia
            // 
            this.txt_Referencia.Location = new System.Drawing.Point(149, 72);
            this.txt_Referencia.MaxLength = 12;
            this.txt_Referencia.Name = "txt_Referencia";
            this.txt_Referencia.Size = new System.Drawing.Size(100, 20);
            this.txt_Referencia.TabIndex = 11;
            // 
            // lbl_Referencia
            // 
            this.lbl_Referencia.AutoSize = true;
            this.lbl_Referencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Referencia.Location = new System.Drawing.Point(66, 73);
            this.lbl_Referencia.Name = "lbl_Referencia";
            this.lbl_Referencia.Size = new System.Drawing.Size(81, 17);
            this.lbl_Referencia.TabIndex = 10;
            this.lbl_Referencia.Text = "Referencia:";
            // 
            // txt_Consec_Orig
            // 
            this.txt_Consec_Orig.Location = new System.Drawing.Point(149, 46);
            this.txt_Consec_Orig.MaxLength = 8;
            this.txt_Consec_Orig.Name = "txt_Consec_Orig";
            this.txt_Consec_Orig.Size = new System.Drawing.Size(100, 20);
            this.txt_Consec_Orig.TabIndex = 9;
            // 
            // lbl_Consec_Orig
            // 
            this.lbl_Consec_Orig.AutoSize = true;
            this.lbl_Consec_Orig.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Consec_Orig.Location = new System.Drawing.Point(58, 47);
            this.lbl_Consec_Orig.Name = "lbl_Consec_Orig";
            this.lbl_Consec_Orig.Size = new System.Drawing.Size(89, 17);
            this.lbl_Consec_Orig.TabIndex = 8;
            this.lbl_Consec_Orig.Text = "Consecutivo:";
            // 
            // frm_BuscaTpoTraContraPartida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(354, 196);
            this.Controls.Add(this.gb1);
            this.Controls.Add(this.btn_Buscar);
            this.Controls.Add(this.lbl_tpoTra_Contrapartida);
            this.Controls.Add(this.lbl_Encabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_BuscaTpoTraContraPartida";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Buscar Contra Partida";
            this.Load += new System.EventHandler(this.frm_BuscaTpoTraContraPartida_Load);
            this.gb1.ResumeLayout(false);
            this.gb1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Encabezado;
        private System.Windows.Forms.Label lbl_tpoTra_Contrapartida;
        private System.Windows.Forms.Button btn_Buscar;
        private System.Windows.Forms.GroupBox gb1;
        private System.Windows.Forms.Label lbl_descripcion;
        private System.Windows.Forms.TextBox txt_Referencia;
        private System.Windows.Forms.Label lbl_Referencia;
        private System.Windows.Forms.TextBox txt_Consec_Orig;
        private System.Windows.Forms.Label lbl_Consec_Orig;
    }
}