using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    public class CategoriaDAO
    {
        private readonly string _cadenaConexion;

        public CategoriaDAO(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion;
        }

        public int Insertar(CategoriaDTO categoria)
        {
            const string query = @"
                INSERT INTO Categoria (nombreCategoria)
                VALUES (@NombreCategoria);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        public List<CategoriaDTO> ObtenerTodos()
        {
            var lista = new List<CategoriaDTO>();
            const string query = "SELECT IdEspecie, nombreCategoria FROM Categoria ORDER BY nombreCategoria;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);

            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new CategoriaDTO
                {
                    IdEspecie = reader.GetInt32(reader.GetOrdinal("IdEspecie")),
                    NombreCategoria = reader.GetString(reader.GetOrdinal("nombreCategoria"))
                });
            }
            return lista;
        }

        public CategoriaDTO? ObtenerPorId(int idEspecie)
        {
            const string query = "SELECT IdEspecie, nombreCategoria FROM Categoria WHERE IdEspecie = @IdEspecie;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdEspecie", idEspecie);

            conexion.Open();
            using var reader = comando.ExecuteReader();
            if (!reader.Read()) return null;

            return new CategoriaDTO
            {
                IdEspecie = reader.GetInt32(reader.GetOrdinal("IdEspecie")),
                NombreCategoria = reader.GetString(reader.GetOrdinal("nombreCategoria"))
            };
        }

        public bool Actualizar(CategoriaDTO categoria)
        {
            const string query = "UPDATE Categoria SET nombreCategoria = @NombreCategoria WHERE IdEspecie = @IdEspecie;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdEspecie", categoria.IdEspecie);
            comando.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int idEspecie)
        {
            const string query = "DELETE FROM Categoria WHERE IdEspecie = @IdEspecie;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdEspecie", idEspecie);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }
    }

    public class AnimalDAO
    {
        private readonly string _cadenaConexion;

        public AnimalDAO(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion;
        }

        public int Insertar(AnimalDTO animal)
        {
            const string query = @"
                INSERT INTO Animales (nombre, IdEspecie, sexo, raza, edad, peso, color, fechaNacimiento, estadoSalud)
                VALUES (@Nombre, @IdEspecie, @Sexo, @Raza, @Edad, @Peso, @Color, @FechaNacimiento, @EstadoSalud);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            AgregarParametrosComunes(comando, animal);

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        public List<AnimalDTO> ObtenerTodos()
        {
            var lista = new List<AnimalDTO>();
            const string query = @"
                SELECT a.IdAnimal, a.nombre, a.IdEspecie, c.nombreCategoria, a.sexo, a.raza,
                       a.edad, a.peso, a.color, a.fechaNacimiento, a.estadoSalud
                FROM Animales a
                LEFT JOIN Categoria c ON a.IdEspecie = c.IdEspecie
                ORDER BY a.IdAnimal;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);

            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearAnimal(reader));
            }
            return lista;
        }

        public AnimalDTO? ObtenerPorId(int idAnimal)
        {
            const string query = @"
                SELECT a.IdAnimal, a.nombre, a.IdEspecie, c.nombreCategoria, a.sexo, a.raza,
                       a.edad, a.peso, a.color, a.fechaNacimiento, a.estadoSalud
                FROM Animales a
                LEFT JOIN Categoria c ON a.IdEspecie = c.IdEspecie
                WHERE a.IdAnimal = @IdAnimal;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdAnimal", idAnimal);

            conexion.Open();
            using var reader = comando.ExecuteReader();
            return reader.Read() ? MapearAnimal(reader) : null;
        }

        public bool Actualizar(AnimalDTO animal)
        {
            const string query = @"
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

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdAnimal", animal.IdAnimal);
            AgregarParametrosComunes(comando, animal);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int idAnimal)
        {
            const string query = "DELETE FROM Animales WHERE IdAnimal = @IdAnimal;";

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@IdAnimal", idAnimal);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        private static void AgregarParametrosComunes(SqlCommand comando, AnimalDTO animal)
        {
            comando.Parameters.AddWithValue("@Nombre", animal.Nombre);
            comando.Parameters.AddWithValue("@IdEspecie", animal.IdEspecie);
            comando.Parameters.AddWithValue("@Sexo", animal.Sexo);
            comando.Parameters.AddWithValue("@Raza", animal.Raza);
            comando.Parameters.AddWithValue("@Edad", animal.Edad);
            comando.Parameters.AddWithValue("@Peso", animal.Peso);
            comando.Parameters.AddWithValue("@Color", animal.Color);
            comando.Parameters.AddWithValue("@FechaNacimiento", animal.FechaNacimiento.Date);
            comando.Parameters.AddWithValue("@EstadoSalud", animal.EstadoSalud);
        }

        private static AnimalDTO MapearAnimal(SqlDataReader reader)
        {
            int idxCat = reader.GetOrdinal("nombreCategoria");
            return new AnimalDTO
            {
                IdAnimal = reader.GetInt32(reader.GetOrdinal("IdAnimal")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                IdEspecie = reader.IsDBNull(reader.GetOrdinal("IdEspecie")) ? 0 : reader.GetInt32(reader.GetOrdinal("IdEspecie")),
                NombreCategoria = reader.IsDBNull(idxCat) ? null : reader.GetString(idxCat),
                Sexo = reader.IsDBNull(reader.GetOrdinal("sexo")) ? string.Empty : reader.GetString(reader.GetOrdinal("sexo")),
                Raza = reader.IsDBNull(reader.GetOrdinal("raza")) ? string.Empty : reader.GetString(reader.GetOrdinal("raza")),
                Edad = reader.IsDBNull(reader.GetOrdinal("edad")) ? 0 : reader.GetInt32(reader.GetOrdinal("edad")),
                Peso = reader.IsDBNull(reader.GetOrdinal("peso")) ? 0f : Convert.ToSingle(reader.GetDouble(reader.GetOrdinal("peso"))),
                Color = reader.IsDBNull(reader.GetOrdinal("color")) ? string.Empty : reader.GetString(reader.GetOrdinal("color")),
                FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("fechaNacimiento")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("fechaNacimiento")),
                EstadoSalud = !reader.IsDBNull(reader.GetOrdinal("estadoSalud")) && reader.GetBoolean(reader.GetOrdinal("estadoSalud"))
            };
        }
    }
}