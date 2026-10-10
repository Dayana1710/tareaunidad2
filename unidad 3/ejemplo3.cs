using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace unidad_3
{
    public partial class ejemplo3 : Form
    {
        public ejemplo3()
        {
            InitializeComponent();
        }

        private void btnmostrar_Click(object sender, EventArgs e)
        {
            int numero;
            {
                numero = Convert.ToInt32(textnumero.Text);

                switch (numero)
                {
                    case 1:
                        MessageBox.Show("Seleccionó la opción 1");
                        break;

                    case 2:
                        MessageBox.Show("Seleccionó la opción 2");
                        break;

                    case 3:
                        MessageBox.Show("Seleccionó la opción 3");
                        break;

                    case 4:
                        MessageBox.Show("Seleccionó la opción 4");
                        break;

                    default:
                        MessageBox.Show("Error: ingrese un número del 1 al 4");
                        break;
                }
            }
        }
    }
}
    


