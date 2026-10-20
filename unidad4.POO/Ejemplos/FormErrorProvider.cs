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

namespace unidad4.POO.Ejemplos
{
    public partial class FormErrorProvider : Form
    {
        public FormErrorProvider()
        {
            InitializeComponent();
        }

        private void btnError_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textnombre.Text))
                errorProvider1.SetError(textnombre, "El nombre no puede estar vacío");
            else
            {
                errorProvider1.SetError(textnombre, "");
            }
        }
    }
}
