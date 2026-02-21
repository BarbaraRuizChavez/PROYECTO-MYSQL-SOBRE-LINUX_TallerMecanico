using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace TallerMecanico.Datos
{
    // Clase que proporciona la conexión a la base de datos MySQL.
    public class Conexion
    {
        // Cadena de conexión con los parámetros necesarios para conectarse al servidor MySQL.
        private string cadena = 
        "server=4.204.41.36;port=3306;database=TallerMecanico;uid=barbi;pwd=BarbaraRuiz1;";

        // Crea y retorna una nueva conexión MySQL utilizando la cadena de conexión configurada.
        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadena);
        }
    }
}
