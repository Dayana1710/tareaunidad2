using ejercicios.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicios.BL
{
  public class Productosservice
    {
        public List<Producto> Obtenerproductos()
        {
            List<Producto> productos = new List<Producto>();

            productos.Add(new Producto { Nombre = "Leche", Precio = 2000 });
            productos.Add(new Producto { Nombre = "Pan", Precio = 1500 });
            productos.Add(new Producto { Nombre = "Arroz", Precio = 1200 });
            productos.Add(new Producto { Nombre = "Azúcar", Precio = 1000 });

            return productos;
        }
    }
}

