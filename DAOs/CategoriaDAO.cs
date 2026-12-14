using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    internal class CategoriaDAO
    {
        public int Insertar(CategoriaDTO categoria)
        {
            const string sql = @"
                INSERT INTO Categoria (nombreCategoria)
                VALUES (@NombreCategoria);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);

            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public List<CategoriaDTO> ListarTodas()
        {
            var lista = new List<CategoriaDTO>();
            const string sql = @"
                SELECT IdEspecie, nombreCategoria
                FROM Categoria
                ORDER BY nombreCategoria;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                lista.Add(new CategoriaDTO
                {
                    IdEspecie = r["IdEspecie"] != DBNull.Value ? Convert.ToInt32(r["IdEspecie"]) : 0,
                    NombreCategoria = r["nombreCategoria"] != DBNull.Value ? r["nombreCategoria"].ToString()! : string.Empty
                });
            }

            return lista;
        }

        public CategoriaDTO? ObtenerPorId(int idEspecie)
        {
            const string sql = @"
                SELECT IdEspecie, nombreCategoria
                FROM Categoria
                WHERE IdEspecie = @IdEspecie;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdEspecie", idEspecie);

            using SqlDataReader r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new CategoriaDTO
            {
                IdEspecie = r["IdEspecie"] != DBNull.Value ? Convert.ToInt32(r["IdEspecie"]) : 0,
                NombreCategoria = r["nombreCategoria"] != DBNull.Value ? r["nombreCategoria"].ToString()! : string.Empty
            };
        }

        public bool Actualizar(CategoriaDTO categoria)
        {
            const string sql = @"
                UPDATE Categoria
                SET nombreCategoria = @NombreCategoria
                WHERE IdEspecie = @IdEspecie;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdEspecie", categoria.IdEspecie);
            cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int idEspecie)
        {
            const string sql = "DELETE FROM Categoria WHERE IdEspecie = @IdEspecie;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdEspecie", idEspecie);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}