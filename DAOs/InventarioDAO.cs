using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    public class InventarioDAO
    {
        private readonly string _cadenaConexion;

        public InventarioDAO(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion;
        }

        public int Insertar(InventarioDTO item)
        {
            const string query = @"
                INSERT INTO Inventario (IdMedicamento, cantidadDisponible, fechaVencimiento, dosis)
                VALUES (@IdMedicamento, @CantidadDisponible, @FechaVencimiento, @Dosis);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdMedicamento", item.IdMedicamento);
            comando.Parameters.AddWithValue("@CantidadDisponible", item.CantidadDisponible);
            comando.Parameters.AddWithValue("@FechaVencimiento", item.FechaVencimiento.Date);
            comando.Parameters.AddWithValue("@Dosis", item.Dosis);

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        public List<InventarioDTO> ObtenerTodos()
        {
            var lista = new List<InventarioDTO>();
            const string query = @"
                SELECT i.IdInventario, i.IdMedicamento, m.nombreMedicamento,
                       i.cantidadDisponible, i.fechaVencimiento, i.dosis
                FROM Inventario i
                LEFT JOIN Medicamentos m ON i.IdMedicamento = m.IdMedicamento
                ORDER BY i.IdInventario;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);

            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearInventario(reader));
            }
            return lista;
        }

        public InventarioDTO? ObtenerPorId(int idInventario)
        {
            const string query = @"
                SELECT i.IdInventario, i.IdMedicamento, m.nombreMedicamento,
                       i.cantidadDisponible, i.fechaVencimiento, i.dosis
                FROM Inventario i
                LEFT JOIN Medicamentos m ON i.IdMedicamento = m.IdMedicamento
                WHERE i.IdInventario = @IdInventario;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdInventario", idInventario);

            conexion.Open();
            using var reader = comando.ExecuteReader();
            return reader.Read() ? MapearInventario(reader) : null;
        }

        public bool ActualizarStock(int idInventario, int nuevaCantidad)
        {
            const string query = @"
                UPDATE Inventario
                SET cantidadDisponible = @CantidadDisponible
                WHERE IdInventario = @IdInventario;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdInventario", idInventario);
            comando.Parameters.AddWithValue("@CantidadDisponible", nuevaCantidad);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool RegistrarSalida(int idInventario, int cantidadSalida)
        {
            if (cantidadSalida <= 0) return false;

            const string query = @"
                UPDATE Inventario
                SET cantidadDisponible = cantidadDisponible - @CantidadSalida
                WHERE IdInventario = @IdInventario
                  AND cantidadDisponible >= @CantidadSalida;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdInventario", idInventario);
            comando.Parameters.AddWithValue("@CantidadSalida", cantidadSalida);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int idInventario)
        {
            const string query = "DELETE FROM Inventario WHERE IdInventario = @IdInventario;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdInventario", idInventario);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        private static InventarioDTO MapearInventario(SqlDataReader reader)
        {
            int idxMed = reader.GetOrdinal("nombreMedicamento");
            return new InventarioDTO
            {
                IdInventario = reader.GetInt32(reader.GetOrdinal("IdInventario")),
                IdMedicamento = reader.IsDBNull(reader.GetOrdinal("IdMedicamento")) ? 0 : reader.GetInt32(reader.GetOrdinal("IdMedicamento")),
                NombreMedicamento = reader.IsDBNull(idxMed) ? null : reader.GetString(idxMed),
                CantidadDisponible = reader.GetInt32(reader.GetOrdinal("cantidadDisponible")),
                FechaVencimiento = reader.IsDBNull(reader.GetOrdinal("fechaVencimiento")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("fechaVencimiento")),
                Dosis = reader.IsDBNull(reader.GetOrdinal("dosis")) ? 0 : reader.GetInt32(reader.GetOrdinal("dosis"))
            };
        }
    }
}