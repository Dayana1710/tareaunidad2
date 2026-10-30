using ejerciciosclase.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejerciciosclase.BL
{
    public class Productoservice
    {
        private List<Producto> Productos;

        public Productoservice()
        {
            Productos = new List<Producto>
            {
                new Producto{nombre= "Laptop", Precio = 1200},
                new Producto{nombre= "Mouse", Precio = 25},
                new Producto{nombre= "Teclado", Precio = 50}

                };
        }
        public List<Producto> Obtenerproducos()
        {
            return Productos;


        }
    }
}
