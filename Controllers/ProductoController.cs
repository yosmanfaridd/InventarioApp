using MySql.Data.MySqlClient;
using InventarioApp.Models;
using System.Collections.Generic;

namespace InventarioApp.Controllers
{
    public class ProductoController
    {
        private readonly ConexionDB conexionDB;

        public ProductoController()
        {
            conexionDB = new ConexionDB();
        }

        // ✅ LISTAR PRODUCTOS
        public List<Producto> ObtenerProductos()
        {
            List<Producto> lista = new List<Producto>();

            using (var conn = conexionDB.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM productos";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        Id = reader.GetInt32("id"),
                        Nombre = reader.GetString("nombre"),
                        Precio = reader.GetDecimal("precio"),
                        Cantidad = reader.GetInt32("cantidad")
                    });
                }
            }

            return lista;
        }

        // ✅ INSERTAR PRODUCTO
        public void InsertarProducto(Producto producto)
        {
            using (var conn = conexionDB.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO productos (nombre, precio, cantidad) VALUES (@nombre, @precio, @cantidad)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@precio", producto.Precio);
                cmd.Parameters.AddWithValue("@cantidad", producto.Cantidad);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ ACTUALIZAR PRODUCTO
        public void ActualizarProducto(Producto producto)
        {
            using (var conn = conexionDB.GetConnection())
            {
                conn.Open();
                string query = "UPDATE productos SET nombre=@nombre, precio=@precio, cantidad=@cantidad WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@precio", producto.Precio);
                cmd.Parameters.AddWithValue("@cantidad", producto.Cantidad);
                cmd.Parameters.AddWithValue("@id", producto.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ ELIMINAR PRODUCTO
        public void EliminarProducto(int id)
        {
            using (var conn = conexionDB.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM productos WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
