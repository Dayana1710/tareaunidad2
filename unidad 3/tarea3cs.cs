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
    public partial class tarea3cs : Form
    {
        public tarea3cs()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int dia;

            dia = Convert.ToInt32(textDia.Text);

            switch (dia)
            {
                case 1: MessageBox.Show("Lunes");  break;

                case 2: MessageBox.Show("Martes"); break;

                case 3: MessageBox.Show("Miércoles"); break;

                case 4: MessageBox.Show("Jueves"); break;

                case 5: MessageBox.Show("Viernes"); break;

                case 6: MessageBox.Show("Sábado"); break;

                case 7: MessageBox.Show("Domingo"); break;

                default: MessageBox.Show("Error: ingrese un número del 1 al 7"); break;
            }
        }
    }
    }

