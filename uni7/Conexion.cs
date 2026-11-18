using MySql.Data.MySqlClient;

namespace examen2
{
    internal class Conexion
    {
        private string cadenaConexion = "server=localhost;database=Tienda;uid=root;pwd=*A123456789*;";

        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}