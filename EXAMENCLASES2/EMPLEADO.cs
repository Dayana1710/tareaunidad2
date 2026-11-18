namespace EXAMENCLASES2
{
    public class Empleado : Persona
    {
        public decimal Salario { get; set; }

        // Propiedad calculada solicitada en el examen
        public decimal SalarioAnual
        {
            get
            {
                return Salario * 12;
            }
        }
    }
}