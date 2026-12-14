using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DTOs;
using System;
using System.Collections.Generic;
using System.Data;

namespace ProyectoVeterinaria.DAOs
{
    public class VeterinarioDAO
    {
        private readonly string _connectionString;

        public VeterinarioDAO(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public List<VeterinarioDTO> ObtenerTodos()
        {
            var lista = new List<VeterinarioDTO>();
            const string sql = @"
                SELECT IdVeterinario, IdCodigoVeterinario, Nombre, Especialidad,
                       Horario, AnhosExperiencia, Salario, Telefono, Correo
                FROM Veterinarios";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(Mapear(reader));
            }

            return lista;
        }

        public VeterinarioDTO? ObtenerPorId(int idVeterinario)
        {
            const string sql = @"
                SELECT IdVeterinario, IdCodigoVeterinario, Nombre, Especialidad,
                       Horario, AnhosExperiencia, Salario, Telefono, Correo
                FROM Veterinarios
                WHERE IdVeterinario = @IdVeterinario";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@IdVeterinario", SqlDbType.Int).Value = idVeterinario;

            connection.Open();
            using var reader = command.ExecuteReader();

            return reader.Read() ? Mapear(reader) : null;
        }

        public int Insertar(VeterinarioDTO veterinario)
        {
            const string sql = @"
                INSERT INTO Veterinarios
                    (IdCodigoVeterinario, Nombre, Especialidad, Horario, AnhosExperiencia, Salario, Telefono, Correo)
                VALUES
                    (@IdCodigoVeterinario, @Nombre, @Especialidad, @Horario, @AnhosExperiencia, @Salario, @Telefono, @Correo);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            AgregarParametros(command, veterinario, incluirId: false);

            connection.Open();
            object? result = command.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public bool Actualizar(VeterinarioDTO veterinario)
        {
            const string sql = @"
                UPDATE Veterinarios
                SET IdCodigoVeterinario = @IdCodigoVeterinario,
                    Nombre = @Nombre,
                    Especialidad = @Especialidad,
                    Horario = @Horario,
                    AnhosExperiencia = @AnhosExperiencia,
                    Salario = @Salario,
                    Telefono = @Telefono,
                    Correo = @Correo
                WHERE IdVeterinario = @IdVeterinario";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            AgregarParametros(command, veterinario, incluirId: true);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int idVeterinario)
        {
            const string sql = "DELETE FROM Veterinarios WHERE IdVeterinario = @IdVeterinario";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@IdVeterinario", SqlDbType.Int).Value = idVeterinario;

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }

        private static void AgregarParametros(SqlCommand command, VeterinarioDTO v, bool incluirId)
        {
            if (incluirId)
            {
                command.Parameters.Add("@IdVeterinario", SqlDbType.Int).Value = v.IdVeterinario;
            }

            command.Parameters.Add("@IdCodigoVeterinario", SqlDbType.VarChar, 50).Value =
                (object?)v.IdCodigoVeterinario ?? DBNull.Value;
            command.Parameters.Add("@Nombre", SqlDbType.VarChar, 150).Value =
                (object?)v.Nombre ?? DBNull.Value;
            command.Parameters.Add("@Especialidad", SqlDbType.VarChar, 100).Value =
                (object?)v.Especialidad ?? DBNull.Value;
            command.Parameters.Add("@Horario", SqlDbType.VarChar, 100).Value =
                (object?)v.Horario ?? DBNull.Value;
            command.Parameters.Add("@AnhosExperiencia", SqlDbType.Int).Value = v.AnhosExperiencia;
            command.Parameters.Add("@Salario", SqlDbType.Decimal).Value = v.Salario;
            command.Parameters["@Salario"].Precision = 18;
            command.Parameters["@Salario"].Scale = 2;
            command.Parameters.Add("@Telefono", SqlDbType.VarChar, 30).Value =
                (object?)v.Telefono ?? DBNull.Value;
            command.Parameters.Add("@Correo", SqlDbType.VarChar, 150).Value =
                (object?)v.Correo ?? DBNull.Value;
        }

        private static VeterinarioDTO Mapear(SqlDataReader reader)
        {
            return new VeterinarioDTO
            {
                IdVeterinario = reader.GetInt32(reader.GetOrdinal("IdVeterinario")),
                IdCodigoVeterinario = reader.IsDBNull(reader.GetOrdinal("IdCodigoVeterinario"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("IdCodigoVeterinario")),
                Nombre = reader.IsDBNull(reader.GetOrdinal("Nombre"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Nombre")),
                Especialidad = reader.IsDBNull(reader.GetOrdinal("Especialidad"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Especialidad")),
                Horario = reader.IsDBNull(reader.GetOrdinal("Horario"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Horario")),
                AnhosExperiencia = reader.IsDBNull(reader.GetOrdinal("AnhosExperiencia"))
                    ? 0
                    : reader.GetInt32(reader.GetOrdinal("AnhosExperiencia")),
                Salario = reader.IsDBNull(reader.GetOrdinal("Salario"))
                    ? 0m
                    : reader.GetDecimal(reader.GetOrdinal("Salario")),
                Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Telefono")),
                Correo = reader.IsDBNull(reader.GetOrdinal("Correo"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Correo"))
            };
        }
    }
}