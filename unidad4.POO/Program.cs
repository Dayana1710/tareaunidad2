using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using unidad4.POO.Ejemplos;

namespace unidad4.POO
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new FormProducto());
            // Application.Run(new FormProducto2());
            Application.Run(new FormErrorProvider());
        }
        
       
    }
}
