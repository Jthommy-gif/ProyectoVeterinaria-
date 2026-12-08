using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    public class ClientePropietarioDAO
    {
        private readonly string _cadenaConexion;

        public ClientePropietarioDAO(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion;
        }

        public int Insertar(ClientePropietarioDTO cliente)
        {
            const string query = @"
                INSERT INTO ClientePropietario (Identificacion, nombre, telefono, correo, direccion, fechaRegistro)
                VALUES (@Identificacion, @Nombre, @Telefono, @Correo, @Direccion, @FechaRegistro);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Identificacion", cliente.Identificacion);
            comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            comando.Parameters.AddWithValue("@Correo", cliente.Correo);
            comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);
            comando.Parameters.AddWithValue("@FechaRegistro",
                cliente.FechaRegistro == default ? DateTime.Now : cliente.FechaRegistro);

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        public List<ClientePropietarioDTO> ObtenerTodos()
        {
            var lista = new List<ClientePropietarioDTO>();
            const string query = @"
                SELECT IdCliente, Identificacion, nombre, telefono, correo, direccion, fechaRegistro
                FROM ClientePropietario
                ORDER BY nombre;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);

            conexion.Open();
            using var reader = comando.ExecuteReader();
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

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Identificacion", identificacion);

            conexion.Open();
            using var reader = comando.ExecuteReader();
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

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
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

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Identificacion", identificacion);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        private static ClientePropietarioDTO MapearCliente(SqlDataReader reader)
        {
            return new ClientePropietarioDTO
            {
                IdCliente = reader.GetInt32(reader.GetOrdinal("IdCliente")),
                Identificacion = reader.GetString(reader.GetOrdinal("Identificacion")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? string.Empty : reader.GetString(reader.GetOrdinal("telefono")),
                Correo = reader.IsDBNull(reader.GetOrdinal("correo")) ? string.Empty : reader.GetString(reader.GetOrdinal("correo")),
                Direccion = reader.IsDBNull(reader.GetOrdinal("direccion")) ? string.Empty : reader.GetString(reader.GetOrdinal("direccion")),
                FechaRegistro = reader.IsDBNull(reader.GetOrdinal("fechaRegistro")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("fechaRegistro"))
            };
        }
    }
}