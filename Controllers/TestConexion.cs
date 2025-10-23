using System;
using MySql.Data.MySqlClient;

namespace InventarioApp.Controllers
{
    public class TestConexion
    {
        public static void ProbarConexion()
        {
            try
            {
                // Crear instancia de tu clase de conexión
                ConexionDB conexion = new ConexionDB();
                MySqlConnection conn = conexion.GetConnection();

                // Intentar abrir la conexión
                conn.Open();
                Console.WriteLine("✅ Conexión exitosa a la base de datos restaurantelasdelicias.");

                // Cerrar la conexión
                conn.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al conectar a la base de datos:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
