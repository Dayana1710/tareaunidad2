namespace examen2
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
            this.textcodigo = new System.Windows.Forms.TextBox();
            this.textnombre = new System.Windows.Forms.TextBox();
            this.textprecio = new System.Windows.Forms.TextBox();
            this.textcantidad = new System.Windows.Forms.TextBox();
            this.BTNAGRGAR = new System.Windows.Forms.Button();
            this.BTNMOSTRAR = new System.Windows.Forms.Button();
            this.BTNELIMINAR = new System.Windows.Forms.Button();
            this.dgvproductos = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproductos)).BeginInit();
            this.SuspendLayout();
            // 
            // textcodigo
            // 
            this.textcodigo.Location = new System.Drawing.Point(97, 37);
            this.textcodigo.Name = "textcodigo";
            this.textcodigo.Size = new System.Drawing.Size(100, 22);
            this.textcodigo.TabIndex = 0;
            // 
            // textnombre
            // 
            this.textnombre.Location = new System.Drawing.Point(348, 37);
            this.textnombre.Name = "textnombre";
            this.textnombre.Size = new System.Drawing.Size(210, 22);
            this.textnombre.TabIndex = 1;
            // 
            // textprecio
            // 
            this.textprecio.Location = new System.Drawing.Point(348, 93);
            this.textprecio.Name = "textprecio";
            this.textprecio.Size = new System.Drawing.Size(100, 22);
            this.textprecio.TabIndex = 2;
            // 
            // textcantidad
            // 
            this.textcantidad.Location = new System.Drawing.Point(97, 96);
            this.textcantidad.Name = "textcantidad";
            this.textcantidad.Size = new System.Drawing.Size(100, 22);
            this.textcantidad.TabIndex = 3;
            // 
            // BTNAGRGAR
            // 
            this.BTNAGRGAR.Location = new System.Drawing.Point(49, 163);
            this.BTNAGRGAR.Name = "BTNAGRGAR";
            this.BTNAGRGAR.Size = new System.Drawing.Size(103, 23);
            this.BTNAGRGAR.TabIndex = 4;
            this.BTNAGRGAR.Text = "AGREGAR";
            this.BTNAGRGAR.UseVisualStyleBackColor = true;
            this.BTNAGRGAR.Click += new System.EventHandler(this.BTNAGRGAR_Click);
            // 
            // BTNMOSTRAR
            // 
            this.BTNMOSTRAR.Location = new System.Drawing.Point(222, 163);
            this.BTNMOSTRAR.Name = "BTNMOSTRAR";
            this.BTNMOSTRAR.Size = new System.Drawing.Size(113, 23);
            this.BTNMOSTRAR.TabIndex = 5;
            this.BTNMOSTRAR.Text = "MOSTRAR";
            this.BTNMOSTRAR.UseVisualStyleBackColor = true;
            this.BTNMOSTRAR.Click += new System.EventHandler(this.BTNMOSTRAR_Click);
            // 
            // BTNELIMINAR
            // 
            this.BTNELIMINAR.Location = new System.Drawing.Point(393, 163);
            this.BTNELIMINAR.Name = "BTNELIMINAR";
            this.BTNELIMINAR.Size = new System.Drawing.Size(113, 23);
            this.BTNELIMINAR.TabIndex = 6;
            this.BTNELIMINAR.Text = "ELIMINAR";
            this.BTNELIMINAR.Click += new System.EventHandler(this.BTNELIMINAR_Click);
            // 
            // dgvproductos
            // 
            this.dgvproductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvproductos.Location = new System.Drawing.Point(49, 221);
            this.dgvproductos.Name = "dgvproductos";
            this.dgvproductos.RowHeadersWidth = 51;
            this.dgvproductos.RowTemplate.Height = 24;
            this.dgvproductos.Size = new System.Drawing.Size(687, 150);
            this.dgvproductos.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "CODIGO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(231, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "NOMBRE";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(231, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "PRECIO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "CANTIDAD";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 383);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvproductos);
            this.Controls.Add(this.BTNELIMINAR);
            this.Controls.Add(this.BTNMOSTRAR);
            this.Controls.Add(this.BTNAGRGAR);
            this.Controls.Add(this.textcantidad);
            this.Controls.Add(this.textprecio);
            this.Controls.Add(this.textnombre);
            this.Controls.Add(this.textcodigo);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvproductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textcodigo;
        private System.Windows.Forms.TextBox textnombre;
        private System.Windows.Forms.TextBox textprecio;
        private System.Windows.Forms.TextBox textcantidad;
        private System.Windows.Forms.Button BTNAGRGAR;
        private System.Windows.Forms.Button BTNMOSTRAR;
        private System.Windows.Forms.Button BTNELIMINAR;
        private System.Windows.Forms.DataGridView dgvproductos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

