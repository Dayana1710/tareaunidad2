namespace unidad4.POO
{
    partial class FormProducto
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
            this.btnmostrarinfo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnmostrarinfo
            // 
            this.btnmostrarinfo.Location = new System.Drawing.Point(38, 39);
            this.btnmostrarinfo.Name = "btnmostrarinfo";
            this.btnmostrarinfo.Size = new System.Drawing.Size(127, 52);
            this.btnmostrarinfo.TabIndex = 0;
            this.btnmostrarinfo.Text = "Mostrar";
            this.btnmostrarinfo.UseVisualStyleBackColor = true;
            this.btnmostrarinfo.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(197, 127);
            this.Controls.Add(this.btnmostrarinfo);
            this.Name = "Form1";
            this.Text = "Producto,Poo";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnmostrarinfo;
    }
}

