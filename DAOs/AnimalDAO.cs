using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    internal class AnimalDAO
    {
        public int Insertar(AnimalDTO animal)
        {
            const string sql = @"
                INSERT INTO Animales (nombre, IdEspecie, sexo, raza, edad, peso, color, fechaNacimiento, estadoSalud)
                VALUES (@Nombre, @IdEspecie, @Sexo, @Raza, @Edad, @Peso, @Color, @FechaNacimiento, @EstadoSalud);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            AgregarParametros(cmd, animal);

            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public List<AnimalDTO> ListarTodos()
        {
            var lista = new List<AnimalDTO>();
            const string sql = @"
                SELECT a.IdAnimal, a.nombre, a.IdEspecie, c.nombreCategoria,
                       a.sexo, a.raza, a.edad, a.peso, a.color, a.fechaNacimiento, a.estadoSalud
                FROM Animales a
                LEFT JOIN Categoria c ON a.IdEspecie = c.IdEspecie
                ORDER BY a.IdAnimal;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                lista.Add(Mapear(r));
            }

            return lista;
        }

        public AnimalDTO? ObtenerPorId(int idAnimal)
        {
            const string sql = @"
                SELECT a.IdAnimal, a.nombre, a.IdEspecie, c.nombreCategoria,
                       a.sexo, a.raza, a.edad, a.peso, a.color, a.fechaNacimiento, a.estadoSalud
                FROM Animales a
                LEFT JOIN Categoria c ON a.IdEspecie = c.IdEspecie
                WHERE a.IdAnimal = @IdAnimal;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdAnimal", idAnimal);

            using SqlDataReader r = cmd.ExecuteReader();
            return r.Read() ? Mapear(r) : null;
        }

        public bool Actualizar(AnimalDTO animal)
        {
            const string sql = @"
                UPDATE Animales
                SET nombre = @Nombre,
                    IdEspecie = @IdEspecie,
                    sexo = @Sexo,
                    raza = @Raza,
                    edad = @Edad,
                    peso = @Peso,
                    color = @Color,
                    fechaNacimiento = @FechaNacimiento,
                    estadoSalud = @EstadoSalud
                WHERE IdAnimal = @IdAnimal;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdAnimal", animal.IdAnimal);
            AgregarParametros(cmd, animal);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int idAnimal)
        {
            const string sql = "DELETE FROM Animales WHERE IdAnimal = @IdAnimal;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdAnimal", idAnimal);

            return cmd.ExecuteNonQuery() > 0;
        }

        private static void AgregarParametros(SqlCommand cmd, AnimalDTO animal)
        {
            cmd.Parameters.AddWithValue("@Nombre", animal.Nombre);
            cmd.Parameters.AddWithValue("@IdEspecie", animal.IdEspecie > 0 ? animal.IdEspecie : DBNull.Value);
            cmd.Parameters.AddWithValue("@Sexo", animal.Sexo);
            cmd.Parameters.AddWithValue("@Raza", animal.Raza);
            cmd.Parameters.AddWithValue("@Edad", animal.Edad);
            cmd.Parameters.AddWithValue("@Peso", animal.Peso);
            cmd.Parameters.AddWithValue("@Color", animal.Color);
            cmd.Parameters.AddWithValue("@FechaNacimiento",
                animal.FechaNacimiento == default ? DBNull.Value : animal.FechaNacimiento.Date);
            cmd.Parameters.AddWithValue("@EstadoSalud", animal.EstadoSalud);
        }

        private static AnimalDTO Mapear(SqlDataReader r)
        {
            return new AnimalDTO
            {
                IdAnimal = r["IdAnimal"] != DBNull.Value ? Convert.ToInt32(r["IdAnimal"]) : 0,
                Nombre = r["nombre"] != DBNull.Value ? r["nombre"].ToString()! : string.Empty,
                IdEspecie = r["IdEspecie"] != DBNull.Value ? Convert.ToInt32(r["IdEspecie"]) : 0,
                NombreCategoria = r["nombreCategoria"] != DBNull.Value ? r["nombreCategoria"].ToString() : null,
                Sexo = r["sexo"] != DBNull.Value ? r["sexo"].ToString()! : string.Empty,
                Raza = r["raza"] != DBNull.Value ? r["raza"].ToString()! : string.Empty,
                Edad = r["edad"] != DBNull.Value ? Convert.ToInt32(r["edad"]) : 0,
                Peso = r["peso"] != DBNull.Value ? Convert.ToSingle(r["peso"]) : 0f,
                Color = r["color"] != DBNull.Value ? r["color"].ToString()! : string.Empty,
                FechaNacimiento = r["fechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(r["fechaNacimiento"]) : DateTime.MinValue,
                EstadoSalud = r["estadoSalud"] != DBNull.Value && Convert.ToBoolean(r["estadoSalud"])
            };
        }
    }
}