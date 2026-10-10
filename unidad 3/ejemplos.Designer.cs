namespace unidad_3
{
    partial class ejemplos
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
            this.btnmostrarnumero = new System.Windows.Forms.Button();
            this.txtnumero = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnmostrarnumero
            // 
            this.btnmostrarnumero.Location = new System.Drawing.Point(172, 34);
            this.btnmostrarnumero.Name = "btnmostrarnumero";
            this.btnmostrarnumero.Size = new System.Drawing.Size(75, 23);
            this.btnmostrarnumero.TabIndex = 0;
            this.btnmostrarnumero.Text = "mostrar";
            this.btnmostrarnumero.UseVisualStyleBackColor = true;
            this.btnmostrarnumero.Click += new System.EventHandler(this.btnmostrar_Click);
            // 
            // txtnumero
            // 
            this.txtnumero.Location = new System.Drawing.Point(35, 35);
            this.txtnumero.Name = "txtnumero";
            this.txtnumero.Size = new System.Drawing.Size(100, 22);
            this.txtnumero.TabIndex = 1;
            // 
            // ejemplos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(280, 82);
            this.Controls.Add(this.txtnumero);
            this.Controls.Add(this.btnmostrarnumero);
            this.Name = "ejemplos";
            this.Text = "Formulario";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnmostrarnumero;
        private System.Windows.Forms.TextBox txtnumero;
    }
}

