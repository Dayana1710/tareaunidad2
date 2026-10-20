using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using unidad4.POO.Ejemplos;

namespace unidad4.POO
{
    public partial class FormProducto2 : Form
    {
        public FormProducto2()
        {
            InitializeComponent();
            
        }

        private void btnmostrarinfo_Click(object sender, EventArgs e)
        {
            Producto productoUno = new Producto();

            productoUno.Nombre = "Leche";
            productoUno.Precio = 2000;

            MessageBox.Show("Nombre: " + productoUno.Nombre +
                            "\nPrecio: " + productoUno.Precio);
        }
    }
}
