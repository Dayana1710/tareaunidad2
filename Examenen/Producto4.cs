using Examenen.Examenen;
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
    public partial class Producto4 : Form
    {
        public Producto4()
        {
            InitializeComponent();
        }

        private void btnmostrar_Click(object sender, EventArgs e)
        {
            double precio;

            if (textcodigo.Text == "")
                errorProvider1.SetError(textcodigo, "Ingrese el código");

            if (textnombre.Text == "")
                errorProvider1.SetError(textnombre, "Ingrese el nombre");

            if (!double.TryParse(textprecio.Text, out precio) || precio <= 0)
                errorProvider1.SetError(textprecio, "Ingrese un precio mayor que cero");

            if (textcodigo.Text == "" || textnombre.Text == "" ||
                !double.TryParse(textprecio.Text, out precio) || precio <= 0)
                return;

            Producto p = new Producto();

            p.Codigo = textcodigo.Text;
            p.Nombre = textnombre.Text;
            p.Precio = precio;

            MessageBox.Show(
                "Código: " + p.Codigo +
                "\nNombre: " + p.Nombre +
                "\nPrecio: ₡" + p.Precio +
                "\nPrecio con IVA: ₡" + p.ObtenerPrecioConIVA()
            );
        }
    }
    }

