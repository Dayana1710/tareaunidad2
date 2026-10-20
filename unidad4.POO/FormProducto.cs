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
    public partial class FormProducto : Form
    {
        public FormProducto()
        {
            InitializeComponent();
        }

    

        private void button1_Click(object sender, EventArgs e)
        {
            Producto productoUno = new Producto();
            productoUno.Nombre = "leche";
            productoUno.Precio = 2000;

            productoUno.MostrarInfo();
        }
    }
}
