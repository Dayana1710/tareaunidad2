using MySql.Data.MySqlClient;

namespace Unidad7_BD
{
    internal class Conexion
    {
        private string cadenaConexion = "server=localhost;database=Tienda_online;uid=root;pwd=*A123456789*;";

        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}