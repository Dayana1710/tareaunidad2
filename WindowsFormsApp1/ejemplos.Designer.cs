namespace WindowsFormsApp1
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
            this.button1 = new System.Windows.Forms.Button();
            this.txtnum1 = new System.Windows.Forms.TextBox();
            this.num1 = new System.Windows.Forms.Label();
            this.num2 = new System.Windows.Forms.Label();
            this.txtnum2 = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnverde = new System.Windows.Forms.Button();
            this.btnrojo = new System.Windows.Forms.Button();
            this.btnazul = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(71, 108);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(108, 33);
            this.button1.TabIndex = 0;
            this.button1.Text = "EVALUAR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtnum1
            // 
            this.txtnum1.Location = new System.Drawing.Point(134, 27);
            this.txtnum1.Name = "txtnum1";
            this.txtnum1.Size = new System.Drawing.Size(100, 22);
            this.txtnum1.TabIndex = 1;
            // 
            // num1
            // 
            this.num1.AutoSize = true;
            this.num1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.num1.Location = new System.Drawing.Point(12, 30);
            this.num1.Name = "num1";
            this.num1.Size = new System.Drawing.Size(107, 16);
            this.num1.TabIndex = 3;
            this.num1.Text = "Primer numero";
            this.num1.Click += new System.EventHandler(this.label1_Click);
            // 
            // num2
            // 
            this.num2.AutoSize = true;
            this.num2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.num2.Location = new System.Drawing.Point(12, 65);
            this.num2.Name = "num2";
            this.num2.Size = new System.Drawing.Size(128, 16);
            this.num2.TabIndex = 4;
            this.num2.Text = "Segundo numero ";
            this.num2.Click += new System.EventHandler(this.num2_Click);
            // 
            // txtnum2
            // 
            this.txtnum2.Location = new System.Drawing.Point(146, 65);
            this.txtnum2.Name = "txtnum2";
            this.txtnum2.Size = new System.Drawing.Size(100, 22);
            this.txtnum2.TabIndex = 6;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(71, 157);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(101, 52);
            this.listBox1.TabIndex = 7;
            // 
            // btnverde
            // 
            this.btnverde.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnverde.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnverde.Location = new System.Drawing.Point(12, 229);
            this.btnverde.Name = "btnverde";
            this.btnverde.Size = new System.Drawing.Size(79, 30);
            this.btnverde.TabIndex = 8;
            this.btnverde.Text = "VERDE";
            this.btnverde.UseVisualStyleBackColor = false;
            this.btnverde.Click += new System.EventHandler(this.btnverde_Click);
            // 
            // btnrojo
            // 
            this.btnrojo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnrojo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrojo.Location = new System.Drawing.Point(97, 229);
            this.btnrojo.Name = "btnrojo";
            this.btnrojo.Size = new System.Drawing.Size(75, 30);
            this.btnrojo.TabIndex = 9;
            this.btnrojo.Text = "ROJO ";
            this.btnrojo.UseVisualStyleBackColor = false;
            this.btnrojo.Click += new System.EventHandler(this.btnrojo_Click);
            // 
            // btnazul
            // 
            this.btnazul.BackColor = System.Drawing.Color.Blue;
            this.btnazul.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnazul.Location = new System.Drawing.Point(187, 229);
            this.btnazul.Name = "btnazul";
            this.btnazul.Size = new System.Drawing.Size(86, 30);
            this.btnazul.TabIndex = 10;
            this.btnazul.Text = "AZUL";
            this.btnazul.UseVisualStyleBackColor = false;
            this.btnazul.Click += new System.EventHandler(this.btnazul_Click);
            // 
            // ejemplos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(285, 271);
            this.Controls.Add(this.btnazul);
            this.Controls.Add(this.btnrojo);
            this.Controls.Add(this.btnverde);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.txtnum2);
            this.Controls.Add(this.num2);
            this.Controls.Add(this.num1);
            this.Controls.Add(this.txtnum1);
            this.Controls.Add(this.button1);
            this.Name = "ejemplos";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtnum1;
        private System.Windows.Forms.Label num1;
        private System.Windows.Forms.Label num2;
        private System.Windows.Forms.TextBox txtnum2;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnverde;
        private System.Windows.Forms.Button btnrojo;
        private System.Windows.Forms.Button btnazul;
    }
}

