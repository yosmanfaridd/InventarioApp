using MySql.Data.MySqlClient;

namespace InventarioApp.Controllers
{
    public class ConexionDB
    {
        private string connectionString = "server=localhost;database=restaurantelasdelicias;user=root;password=yosmanmu2021;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
 
