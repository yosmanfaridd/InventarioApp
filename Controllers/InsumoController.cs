using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using InventarioApp.Models;

namespace InventarioApp.Controllers
{
    public class InsumoController
    {
        private readonly ConexionDB conexion = new ConexionDB();

        // ✅ OBTENER INSUMOS
        public List<Insumo> ObtenerInsumos()
        {
            var lista = new List<Insumo>();
            using (var conn = conexion.GetConnection())
            {
                conn.Open();
                string query = "SELECT idinsumo, nombre, cantidadactual, cantidadminima FROM insumo";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Insumo
                        {
                            IdInsumo = reader.GetInt32("idinsumo"),
                            Nombre = reader.GetString("nombre"),
                            CantidadActual = reader.GetDecimal("cantidadactual"),
                            CantidadMinima = reader.GetDecimal("cantidadminima")
                        });
                    }
                }
            }
            return lista;
        }

        // ✅ INSERTAR
        public void InsertarInsumo(Insumo insumo)
        {
            using (var conn = conexion.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO insumo (nombre, cantidadactual, cantidadminima) VALUES (@nombre, @actual, @minima)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", insumo.Nombre);
                cmd.Parameters.AddWithValue("@actual", insumo.CantidadActual);
                cmd.Parameters.AddWithValue("@minima", insumo.CantidadMinima);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ ACTUALIZAR
        public void ActualizarInsumo(Insumo insumo)
        {
            using (var conn = conexion.GetConnection())
            {
                conn.Open();
                string query = "UPDATE insumo SET nombre=@nombre, cantidadactual=@actual, cantidadminima=@minima WHERE idinsumo=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", insumo.IdInsumo);
                cmd.Parameters.AddWithValue("@nombre", insumo.Nombre);
                cmd.Parameters.AddWithValue("@actual", insumo.CantidadActual);
                cmd.Parameters.AddWithValue("@minima", insumo.CantidadMinima);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ ELIMINAR
        public void EliminarInsumo(int id)
        {
            using (var conn = conexion.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM insumo WHERE idinsumo=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
