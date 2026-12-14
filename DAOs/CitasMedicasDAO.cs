using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    public class CitasMedicasDAO
    {
        public List<VeterinarioDTO> ObtenerVeterinarios()
        {
            var lista = new List<VeterinarioDTO>();
            string query = @"
                SELECT IdVeterinario, IdCodigoVeterinario, nombre, especialidad, horario,
                       anhosExperiencia, salario, telefono, correo
                FROM Veterinarios
                ORDER BY IdCodigoVeterinario;";

            using var conexion = ConexionBD.ObtenerConexion();
            using var cmd = new SqlCommand(query, conexion);
            conexion.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new VeterinarioDTO
                {
                    IdVeterinario = Convert.ToInt32(reader["IdVeterinario"]),
                    IdCodigoVeterinario = reader["IdCodigoVeterinario"].ToString() ?? string.Empty,
                    Nombre = reader["nombre"].ToString() ?? string.Empty,
                    Especialidad = reader["especialidad"] == DBNull.Value ? string.Empty : reader["especialidad"].ToString() ?? string.Empty,
                    Horario = reader["horario"] == DBNull.Value ? string.Empty : reader["horario"].ToString() ?? string.Empty,
                    AnhosExperiencia = reader["anhosExperiencia"] == DBNull.Value ? 0 : Convert.ToInt32(reader["anhosExperiencia"]),
                    Salario = reader["salario"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["salario"]),
                    Telefono = reader["telefono"] == DBNull.Value ? string.Empty : reader["telefono"].ToString() ?? string.Empty,
                    Correo = reader["correo"] == DBNull.Value ? string.Empty : reader["correo"].ToString() ?? string.Empty
                });
            }

            return lista;
        }

        public void ProgramarCita(CitaMedicaDTO cita)
        {
            string query = @"
                INSERT INTO CitasMedicas (IdCodigoVeterinario, IdAnimal, IdTratamiento, fecha, hora, motivoConsulta, estadoCita)
                VALUES (@IdCodigoVeterinario, @IdAnimal, @IdTratamiento, @Fecha, @Hora, @MotivoConsulta, @EstadoCita);";

            using var conexion = ConexionBD.ObtenerConexion();
            using var cmd = new SqlCommand(query, conexion);

            cmd.Parameters.AddWithValue("@IdCodigoVeterinario", cita.IdCodigoVeterinario);
            cmd.Parameters.AddWithValue("@IdAnimal", (object?)cita.IdAnimal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IdTratamiento", (object?)cita.IdTratamiento ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Fecha", cita.Fecha.Date);
            cmd.Parameters.AddWithValue("@Hora", cita.Hora);
            cmd.Parameters.AddWithValue("@MotivoConsulta", cita.MotivoConsulta);
            cmd.Parameters.AddWithValue("@EstadoCita", cita.EstadoCita);

            conexion.Open();
            cmd.ExecuteNonQuery();
        }

        public List<CitaMedicaDTO> ListarCitas(bool soloActivas = false, string? codigoVeterinario = null)
        {
            var lista = new List<CitaMedicaDTO>();
            string query = @"
                SELECT c.IdCita, c.IdCodigoVeterinario, v.nombre AS NombreVeterinario,
                       c.IdAnimal, a.nombre AS NombreAnimal, cat.nombreCategoria AS NombreCategoriaAnimal,
                       a.IdCliente, cp.nombre AS NombreCliente,
                       c.IdTratamiento, c.fecha, c.hora, c.motivoConsulta, c.estadoCita
                FROM CitasMedicas c
                LEFT JOIN Veterinarios v ON c.IdCodigoVeterinario = v.IdCodigoVeterinario
                LEFT JOIN Animales a ON c.IdAnimal = a.IdAnimal
                LEFT JOIN Categoria cat ON a.IdEspecie = cat.IdEspecie
                LEFT JOIN ClientePropietario cp ON a.IdCliente = cp.IdCliente
                WHERE 1 = 1";

            if (soloActivas)
                query += " AND c.estadoCita = 1";

            if (!string.IsNullOrWhiteSpace(codigoVeterinario))
                query += " AND c.IdCodigoVeterinario = @CodigoVeterinario";

            query += " ORDER BY c.fecha, c.hora;";

            using var conexion = ConexionBD.ObtenerConexion();
            using var cmd = new SqlCommand(query, conexion);

            if (!string.IsNullOrWhiteSpace(codigoVeterinario))
                cmd.Parameters.AddWithValue("@CodigoVeterinario", codigoVeterinario);

            conexion.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new CitaMedicaDTO
                {
                    IdCita = Convert.ToInt32(reader["IdCita"]),
                    IdCodigoVeterinario = reader["IdCodigoVeterinario"] == DBNull.Value ? string.Empty : reader["IdCodigoVeterinario"].ToString() ?? string.Empty,
                    NombreVeterinario = reader["NombreVeterinario"] == DBNull.Value ? "N/D" : reader["NombreVeterinario"].ToString() ?? "N/D",
                    IdAnimal = reader["IdAnimal"] == DBNull.Value ? null : Convert.ToInt32(reader["IdAnimal"]),
                    NombreAnimal = reader["NombreAnimal"] == DBNull.Value ? "Sin animal" : reader["NombreAnimal"].ToString() ?? "Sin animal",
                    NombreCategoriaAnimal = reader["NombreCategoriaAnimal"] == DBNull.Value ? string.Empty : reader["NombreCategoriaAnimal"].ToString() ?? string.Empty,
                    IdCliente = reader["IdCliente"] == DBNull.Value ? null : Convert.ToInt32(reader["IdCliente"]),
                    NombreCliente = reader["NombreCliente"] == DBNull.Value ? "Sin propietario" : reader["NombreCliente"].ToString() ?? "Sin propietario",
                    IdTratamiento = reader["IdTratamiento"] == DBNull.Value ? null : Convert.ToInt32(reader["IdTratamiento"]),
                    Fecha = Convert.ToDateTime(reader["fecha"]),
                    Hora = (TimeSpan)reader["hora"],
                    MotivoConsulta = reader["motivoConsulta"] == DBNull.Value ? string.Empty : reader["motivoConsulta"].ToString() ?? string.Empty,
                    EstadoCita = reader["estadoCita"] != DBNull.Value && Convert.ToBoolean(reader["estadoCita"])
                });
            }

            return lista;
        }

        public bool ActualizarEstadoCita(int idCita, bool nuevoEstado)
        {
            string query = "UPDATE CitasMedicas SET estadoCita = @EstadoCita WHERE IdCita = @IdCita;";

            using var conexion = ConexionBD.ObtenerConexion();
            using var cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@EstadoCita", nuevoEstado);
            cmd.Parameters.AddWithValue("@IdCita", idCita);

            conexion.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ActualizarMotivoCita(int idCita, string nuevoMotivo)
        {
            string query = "UPDATE CitasMedicas SET motivoConsulta = @MotivoConsulta WHERE IdCita = @IdCita;";

            using var conexion = ConexionBD.ObtenerConexion();
            using var cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@MotivoConsulta", nuevoMotivo);
            cmd.Parameters.AddWithValue("@IdCita", idCita);

            conexion.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}