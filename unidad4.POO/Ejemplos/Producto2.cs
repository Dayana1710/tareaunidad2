using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace unidad4.POO.Ejemplos
{
    internal class Producto2
    {
        private string nombre;
        private double precio;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public double Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        public void MostrarInfo()
        {
            MessageBox.Show("Nombre: " + Nombre +
                "\nPrecio: " + Precio);
            {
            }
        }
    }
}