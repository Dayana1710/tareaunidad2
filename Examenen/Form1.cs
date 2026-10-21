using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examenen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Resultado.Items.Add("Excelente");
            Resultado.Items.Add("Muy bueno");
            Resultado.Items.Add("Bueno");
            Resultado.Items.Add("Regular");
            Resultado.Items.Add("Deficiente");
        }

        private void Resultado_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private string CalcularCategoria(int nota)
        {
            if (nota >= 90)
                return "Excelente";
            else if (nota >= 80)
                return "Muy bueno";
            else if (nota >= 70)
                return "Bueno";
            else if (nota >= 60)
                return "Regular";
            else
                return "Deficiente";
        }

        private void btnevaluar_Click(object sender, EventArgs e)
        {
            if (txtnota.Text == "")
            {
                MessageBox.Show("Ingrese la nota");
                return;
            }

            int nota = Convert.ToInt32(txtnota.Text);

            if (nota < 0 || nota > 100)
            {
                MessageBox.Show("Ingrese una nota entre 0 y 100");
                return;
            }

            string resultado = CalcularCategoria(nota);

            Resultado.SelectedItem = resultado;

            if (nota >= 90)
                Resultado.BackColor = Color.LightGreen;
            else if (nota < 60)
                Resultado.BackColor = Color.LightCoral;
            else
                Resultado.BackColor = Color.White;
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtnota.Clear();
            Resultado.ClearSelected();
            Resultado.BackColor = Color.White;
            txtnota.Focus();
        }
    }
}



