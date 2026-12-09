using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria
{
    internal class LineaVentaDAO
    {
        public void RegistrarLineaVenta(LineaVentaDTO linea)
        {
            string sql = @"INSERT INTO LineaVenta (IdVenta, IdAnimal, cantidad, totalLinea)
                           VALUES (@IdVenta, @IdAnimal, @Cantidad, @TotalLinea)";

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IdVenta", linea.IdVenta);
                    cmd.Parameters.AddWithValue("@IdAnimal", linea.IdAnimal);
                    cmd.Parameters.AddWithValue("@Cantidad", linea.Cantidad);
                    cmd.Parameters.AddWithValue("@TotalLinea", linea.TotalLinea);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<LineaVentaDTO> ListarPorVenta(int idVenta)
        {
            var lista = new List<LineaVentaDTO>();
            string sql = @"SELECT IdDetalle, IdVenta, IdAnimal, cantidad, totalLinea
                           FROM LineaVenta
                           WHERE IdVenta = @IdVenta";

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IdVenta", idVenta);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            lista.Add(new LineaVentaDTO
                            {
                                IdDetalle = r["IdDetalle"] != DBNull.Value ? Convert.ToInt32(r["IdDetalle"]) : 0,
                                IdVenta = r["IdVenta"] != DBNull.Value ? Convert.ToInt32(r["IdVenta"]) : 0,
                                IdAnimal = r["IdAnimal"] != DBNull.Value ? Convert.ToInt32(r["IdAnimal"]) : 0,
                                Cantidad = r["cantidad"] != DBNull.Value ? Convert.ToInt32(r["cantidad"]) : 0,
                                TotalLinea = r["totalLinea"] != DBNull.Value ? Convert.ToDecimal(r["totalLinea"]) : 0m
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }
}