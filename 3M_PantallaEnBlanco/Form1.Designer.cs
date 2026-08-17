namespace _3M_PantallaEnBlanco
{
    partial class Form1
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
            this.BTN_Aceptar = new System.Windows.Forms.Button();
            this.BTN_Cancelar = new System.Windows.Forms.Button();
            this.LBL_NMB = new System.Windows.Forms.Label();
            this.LBL_APLL = new System.Windows.Forms.Label();
            this.TXT_NMB = new System.Windows.Forms.TextBox();
            this.TXT_APLL = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // BTN_Aceptar
            // 
            this.BTN_Aceptar.Location = new System.Drawing.Point(206, 440);
            this.BTN_Aceptar.Name = "BTN_Aceptar";
            this.BTN_Aceptar.Size = new System.Drawing.Size(107, 57);
            this.BTN_Aceptar.TabIndex = 0;
            this.BTN_Aceptar.Text = "ACEPTAR";
            this.BTN_Aceptar.UseVisualStyleBackColor = true;
            // 
            // BTN_Cancelar
            // 
            this.BTN_Cancelar.Location = new System.Drawing.Point(397, 440);
            this.BTN_Cancelar.Name = "BTN_Cancelar";
            this.BTN_Cancelar.Size = new System.Drawing.Size(107, 57);
            this.BTN_Cancelar.TabIndex = 1;
            this.BTN_Cancelar.Text = "CANCELAR";
            this.BTN_Cancelar.UseVisualStyleBackColor = true;
            // 
            // LBL_NMB
            // 
            this.LBL_NMB.AutoSize = true;
            this.LBL_NMB.Location = new System.Drawing.Point(89, 62);
            this.LBL_NMB.Name = "LBL_NMB";
            this.LBL_NMB.Size = new System.Drawing.Size(69, 16);
            this.LBL_NMB.TabIndex = 2;
            this.LBL_NMB.Text = "NOMBRE:";
            this.LBL_NMB.Click += new System.EventHandler(this.label1_Click);
            // 
            // LBL_APLL
            // 
            this.LBL_APLL.AutoSize = true;
            this.LBL_APLL.Location = new System.Drawing.Point(89, 107);
            this.LBL_APLL.Name = "LBL_APLL";
            this.LBL_APLL.Size = new System.Drawing.Size(74, 16);
            this.LBL_APLL.TabIndex = 3;
            this.LBL_APLL.Text = "APELLIDO:";
            // 
            // TXT_NMB
            // 
            this.TXT_NMB.Location = new System.Drawing.Point(206, 62);
            this.TXT_NMB.Name = "TXT_NMB";
            this.TXT_NMB.Size = new System.Drawing.Size(100, 22);
            this.TXT_NMB.TabIndex = 4;
            // 
            // TXT_APLL
            // 
            this.TXT_APLL.Location = new System.Drawing.Point(206, 107);
            this.TXT_APLL.Name = "TXT_APLL";
            this.TXT_APLL.Size = new System.Drawing.Size(100, 22);
            this.TXT_APLL.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_3M_PantallaEnBlanco.Properties.Resources.images;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(910, 555);
            this.Controls.Add(this.TXT_APLL);
            this.Controls.Add(this.TXT_NMB);
            this.Controls.Add(this.LBL_APLL);
            this.Controls.Add(this.LBL_NMB);
            this.Controls.Add(this.BTN_Cancelar);
            this.Controls.Add(this.BTN_Aceptar);
            this.Name = "Form1";
            this.Text = "ACTIVIDAD 01_PANTALLA EN BLANCO";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTN_Aceptar;
        private System.Windows.Forms.Button BTN_Cancelar;
        private System.Windows.Forms.Label LBL_NMB;
        private System.Windows.Forms.Label LBL_APLL;
        private System.Windows.Forms.TextBox TXT_NMB;
        private System.Windows.Forms.TextBox TXT_APLL;
    }
}

