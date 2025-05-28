namespace ComprasPlaza
{
    partial class frm_Confirma_JefeCategoria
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Confirma_JefeCategoria));
            this.lbl_nombre = new System.Windows.Forms.Label();
            this.txt_nombreJC = new System.Windows.Forms.TextBox();
            this.btn_Cerrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_nombre
            // 
            this.lbl_nombre.AutoSize = true;
            this.lbl_nombre.Location = new System.Drawing.Point(159, 21);
            this.lbl_nombre.Name = "lbl_nombre";
            this.lbl_nombre.Size = new System.Drawing.Size(196, 13);
            this.lbl_nombre.TabIndex = 0;
            this.lbl_nombre.Text = "Ingrese el nombre del Jefe de Categoría";
            // 
            // txt_nombreJC
            // 
            this.txt_nombreJC.Location = new System.Drawing.Point(37, 47);
            this.txt_nombreJC.MaxLength = 49;
            this.txt_nombreJC.Name = "txt_nombreJC";
            this.txt_nombreJC.Size = new System.Drawing.Size(433, 20);
            this.txt_nombreJC.TabIndex = 1;
            // 
            // btn_Cerrar
            // 
            this.btn_Cerrar.Location = new System.Drawing.Point(415, 84);
            this.btn_Cerrar.Name = "btn_Cerrar";
            this.btn_Cerrar.Size = new System.Drawing.Size(75, 23);
            this.btn_Cerrar.TabIndex = 10;
            this.btn_Cerrar.Text = "Confirmar";
            this.btn_Cerrar.UseVisualStyleBackColor = true;
            this.btn_Cerrar.Click += new System.EventHandler(this.btn_Cerrar_Click);
            // 
            // frm_Confirma_JefeCategoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 131);
            this.Controls.Add(this.btn_Cerrar);
            this.Controls.Add(this.txt_nombreJC);
            this.Controls.Add(this.lbl_nombre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_Confirma_JefeCategoria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Confirmación de Jefe de Categoría";
            this.Load += new System.EventHandler(this.frm_Confirma_JefeCategoria_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_nombre;
        private System.Windows.Forms.TextBox txt_nombreJC;
        private System.Windows.Forms.Button btn_Cerrar;
    }
}