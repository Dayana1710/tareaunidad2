using ejersico3.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejersico3.DAL
{
    public class PersonaService
    {
        public List<Persona> ObtenerPersonas()
        {
            List<Persona> personas = new List<Persona>();

            personas.Add(new Persona { Nombre = "Ana", Edad = 20 });
            personas.Add(new Persona { Nombre = "Carlos", Edad = 25 });
            personas.Add(new Persona { Nombre = "María", Edad = 22 });

            return personas;
        }
    }
}
