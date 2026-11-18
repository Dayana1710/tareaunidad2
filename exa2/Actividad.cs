using System;

namespace exa2  
{
    public class Actividad
    {
        public string Descripcion { get; set; }
        public string Responsable { get; set; }
        public DateTime Fecha { get; set; }

        public Actividad()
        {
            Fecha = DateTime.Now;
        }

        public string Informacion
        {
            get
            {
                return $"{Descripcion} - {Responsable} - {Fecha.ToString("dd/MM/yyyy")}";
            }
        }
    }
}