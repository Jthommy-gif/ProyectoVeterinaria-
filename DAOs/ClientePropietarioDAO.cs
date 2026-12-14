using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    internal class ClientePropietarioDAO
    {
        private readonly string? _cadenaConexion;

        public ClientePropietarioDAO()
        {
            _cadenaConexion = null;
        }

        public ClientePropietarioDAO(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion;
        }

        private SqlConnection CrearConexion()
        {
            return string.IsNullOrWhiteSpace(_cadenaConexion)
                ? ConexionBD.ObtenerConexion()
                : new SqlConnection(_cadenaConexion);
        }

        public int Insertar(ClientePropietarioDTO cliente)
        {
            const string query = @"
                INSERT INTO ClientePropietario (Identificacion, nombre, telefono, correo, direccion, fechaRegistro)
                VALUES (@Identificacion, @Nombre, @Telefono, @Correo, @Direccion, @FechaRegistro);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlConnection conexion = CrearConexion();
            using SqlCommand comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Identificacion", cliente.Identificacion);
            comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            comando.Parameters.AddWithValue("@Correo", cliente.Correo);
            comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);
            comando.Parameters.AddWithValue("@FechaRegistro",
                cliente.FechaRegistro == default ? DateTime.Now : cliente.FechaRegistro);

            conexion.Open();
            object? result = comando.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public List<ClientePropietarioDTO> ObtenerTodos()
        {
            var lista = new List<ClientePropietarioDTO>();
            const string query = @"
                SELECT IdCliente, Identificacion, nombre, telefono, correo, direccion, fechaRegistro
                FROM ClientePropietario
                ORDER BY nombre;";

            using SqlConnection conexion = CrearConexion();
            using SqlCommand comando = new SqlCommand(query, conexion);

            conexion.Open();
            using SqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearCliente(reader));
            }
            return lista;
        }

        public ClientePropietarioDTO? ObtenerPorIdentificacion(string identificacion)
        {
            const string query = @"
                SELECT IdCliente, Identificacion, nombre, telefono, correo, direccion, fechaRegistro
                FROM ClientePropietario
                WHERE Identificacion = @Identificacion;";

            using SqlConnection conexion = CrearConexion();
            using SqlCommand comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Identificacion", identificacion);

            conexion.Open();
            using SqlDataReader reader = comando.ExecuteReader();
            return reader.Read() ? MapearCliente(reader) : null;
        }

        public bool Actualizar(ClientePropietarioDTO cliente)
        {
            const string query = @"
                UPDATE ClientePropietario
                SET nombre = @Nombre,
                    telefono = @Telefono,
                    correo = @Correo,
                    direccion = @Direccion
                WHERE Identificacion = @Identificacion;";

            using SqlConnection conexion = CrearConexion();
            using SqlCommand comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Identificacion", cliente.Identificacion);
            comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            comando.Parameters.AddWithValue("@Correo", cliente.Correo);
            comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool EliminarPorIdentificacion(string identificacion)
        {
            const string query = "DELETE FROM ClientePropietario WHERE Identificacion = @Identificacion;";

            using SqlConnection conexion = CrearConexion();
            using SqlCommand comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Identificacion", identificacion);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        private static ClientePropietarioDTO MapearCliente(SqlDataReader reader)
        {
            return new ClientePropietarioDTO
            {
                IdCliente = reader["IdCliente"] != DBNull.Value ? Convert.ToInt32(reader["IdCliente"]) : 0,
                Identificacion = reader["Identificacion"] != DBNull.Value ? reader["Identificacion"].ToString()! : string.Empty,
                Nombre = reader["nombre"] != DBNull.Value ? reader["nombre"].ToString()! : string.Empty,
                Telefono = reader["telefono"] != DBNull.Value ? reader["telefono"].ToString()! : string.Empty,
                Correo = reader["correo"] != DBNull.Value ? reader["correo"].ToString()! : string.Empty,
                Direccion = reader["direccion"] != DBNull.Value ? reader["direccion"].ToString()! : string.Empty,
                FechaRegistro = reader["fechaRegistro"] != DBNull.Value ? Convert.ToDateTime(reader["fechaRegistro"]) : DateTime.MinValue
            };
        }
    }
}