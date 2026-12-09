using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria
{
    internal class InventarioDAO
    {
        public void RegistrarInventario(InventarioDTO inv)
        {
            string sql = @"INSERT INTO Inventario (IdMedicamento, cantidadDisponible, fechaVencimiento, dosis)
                   VALUES (@IdMed, @Cant, @FechaVenc, @Dosis)";

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IdMed", inv.IdMedicamento);
                    cmd.Parameters.AddWithValue("@Cant", inv.CantidadDisponible);
                    cmd.Parameters.AddWithValue("@FechaVenc", inv.FechaVencimiento);
                    cmd.Parameters.AddWithValue("@Dosis", inv.Dosis);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<InventarioDTO> ConsultarInventario()
        {
            List<InventarioDTO> lista = new List<InventarioDTO>();
            string sql = "SELECT IdInventario, IdMedicamento, CantidadDisponible, FechaVencimiento, Dosis FROM Inventario";

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new InventarioDTO
                        {
                            IdInventario = Convert.ToInt32(r["IdInventario"]),
                            IdMedicamento = Convert.ToInt32(r["IdMedicamento"]),
                            CantidadDisponible = Convert.ToInt32(r["CantidadDisponible"]),
                            FechaVencimiento = Convert.ToDateTime(r["FechaVencimiento"]),
                            Dosis = Convert.ToInt32(r["Dosis"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool DescontarStock(int idInventario, int cantidad)
        {
            string sql = @"UPDATE Inventario
                           SET CantidadDisponible = CantidadDisponible - @Cant
                           WHERE IdInventario = @IdInv AND CantidadDisponible >= @Cant";

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Cant", cantidad);
                    cmd.Parameters.AddWithValue("@IdInv", idInventario);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}