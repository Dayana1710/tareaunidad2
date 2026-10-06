using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ejemplos : Form
    {
        public ejemplos()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtnum1.Text);

            int num2 = int.Parse(txtnum2.Text);

            if (num1 > num2)
            {
                MessageBox.Show("El primer numero es mayor ");
            }
            else if (num2 > num1)
            {
                MessageBox.Show(" el segundo numero es mayor");
            }
            else
            {
                MessageBox.Show("ambos numeros son iguales ");
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            listBox1.Items.Add("VERDE");
            listBox1.Items.Add("ROJO");
            listBox1.Items.Add("AZUL");

            listBox1.BackColor = Color.LightBlue;
            this.BackColor = Color.LightGray;


        }

        private void num2_Click(object sender, EventArgs e)
        {

        }

        private void btnverde_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
            listBox1.Items.Add("se selecciono verde");
        }

        private void btnrojo_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Red;
            listBox1.Items.Add("se selecciono Rojo");
        }

        private void btnazul_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Blue;
            listBox1.Items.Add("se selecciono azul");
        }
    }
   }


