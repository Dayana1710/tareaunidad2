using ejersicio2.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejersicio2.BL
{

        public class Estudiante : Persona
        {
            public int EdadCalculada
            {
                get { return DateTime.Now.Year - AñoNacimiento; }
            }
        }
    }

