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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textnombre.Text == "" ||
                texthoras.Text == "" ||
                textpagadas.Text == "")
            {
                MessageBox.Show("Complete todos los espacios");
                return;
            }

            double horas;
            double pago;

            if (!double.TryParse(texthoras.Text, out horas) ||
                !double.TryParse(textpagadas.Text, out pago))
            {
                MessageBox.Show("Ingrese valores numéricos");
                return;
            }

            if (horas <= 0 || pago <= 0)
            {
                MessageBox.Show("Las horas y el pago deben ser mayores que cero");
                return;
            }

            double salario;

            if (horas <= 40)
                salario = horas * pago;
            else
                salario = (40 * pago) + ((horas - 40) * pago * 1.5);

            Resultado.Text = "Trabajador: " + textnombre.Text +
                             "\nSalario total: ₡" + salario;

            MessageBox.Show("Salario total: ₡" + salario);
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            textnombre.Clear();
            texthoras.Clear();
            textpagadas.Clear();
            Resultado.Text = "Resultado";
            textnombre.Focus();
        }
    }
}
