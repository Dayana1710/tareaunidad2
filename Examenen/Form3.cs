using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Examenen
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            comboopcion.Items.Add("Instalación de software");
            comboopcion.Items.Add("Mantenimiento");
            comboopcion.Items.Add("Soporte técnico");
        }
        private void btncalcuar_Click(object sender, EventArgs e)
        {
            {

                int precio = 0;

                switch (comboopcion.Text)
                {
                    case "Instalación de software":
                        precio = 15000;
                        break;

                    case "Mantenimiento":
                        precio = 20000;
                        break;

                    case "Soporte técnico":
                        precio = 10000;
                        break;

                    default:
                        MessageBox.Show("Seleccione un servicio");
                        return;
                }

                MessageBox.Show("Precio del servicio: ₡" + precio);
            }
        }
                   private void limpiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            comboopcion.SelectedIndex = -1;
            comboopcion.Text = "";
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}




