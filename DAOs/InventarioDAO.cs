using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.DAOs
{
    internal class InventarioDAO
    {
        public int RegistrarInventario(InventarioDTO item)
        {
            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            int idMedicamentoFinal = ResolverOInsertarMedicamento(con, item);

            const string sql = @"
                INSERT INTO Inventario (IdMedicamento, cantidadDisponible, fechaVencimiento, dosis)
                VALUES (@IdMedicamento, @CantidadDisponible, @FechaVencimiento, @Dosis);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdMedicamento", idMedicamentoFinal);
            cmd.Parameters.AddWithValue("@CantidadDisponible", item.CantidadDisponible);
            cmd.Parameters.AddWithValue("@FechaVencimiento", item.FechaVencimiento.Date);
            cmd.Parameters.AddWithValue("@Dosis", item.Dosis);

            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        private static int ResolverOInsertarMedicamento(SqlConnection con, InventarioDTO item)
        {
            string nombre = string.IsNullOrWhiteSpace(item.NombreMedicamento)
                ? $"Medicamento #{item.IdMedicamento}"
                : item.NombreMedicamento.Trim();

            string lab = string.IsNullOrWhiteSpace(item.LaboratorioFabricante)
                ? "General"
                : item.LaboratorioFabricante.Trim();

            if (item.IdMedicamento > 0)
            {
                const string checkSql = "SELECT COUNT(1) FROM Medicamentos WHERE IdMedicamento = @IdMedicamento;";
                using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                {
                    checkCmd.Parameters.AddWithValue("@IdMedicamento", item.IdMedicamento);
                    int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (existe > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(item.NombreMedicamento))
                        {
                            const string updSql = @"
                                UPDATE Medicamentos
                                SET nombreMedicamento = @NombreMedicamento,
                                    laboratorioFabricante = CASE WHEN @Lab = '' THEN laboratorioFabricante ELSE @Lab END
                                WHERE IdMedicamento = @IdMedicamento;";
                            using SqlCommand updCmd = new SqlCommand(updSql, con);
                            updCmd.Parameters.AddWithValue("@IdMedicamento", item.IdMedicamento);
                            updCmd.Parameters.AddWithValue("@NombreMedicamento", nombre);
                            updCmd.Parameters.AddWithValue("@Lab", string.IsNullOrWhiteSpace(item.LaboratorioFabricante) ? "" : lab);
                            updCmd.ExecuteNonQuery();
                        }
                        return item.IdMedicamento;
                    }
                }

                const string insertConIdSql = @"
                    SET IDENTITY_INSERT Medicamentos ON;
                    INSERT INTO Medicamentos (IdMedicamento, nombreMedicamento, laboratorioFabricante)
                    VALUES (@IdMedicamento, @NombreMedicamento, @LaboratorioFabricante);
                    SET IDENTITY_INSERT Medicamentos OFF;";

                using SqlCommand insIdCmd = new SqlCommand(insertConIdSql, con);
                insIdCmd.Parameters.AddWithValue("@IdMedicamento", item.IdMedicamento);
                insIdCmd.Parameters.AddWithValue("@NombreMedicamento", nombre);
                insIdCmd.Parameters.AddWithValue("@LaboratorioFabricante", lab);
                insIdCmd.ExecuteNonQuery();

                return item.IdMedicamento;
            }

            const string insertNuevoSql = @"
                INSERT INTO Medicamentos (nombreMedicamento, laboratorioFabricante)
                VALUES (@NombreMedicamento, @LaboratorioFabricante);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand insCmd = new SqlCommand(insertNuevoSql, con);
            insCmd.Parameters.AddWithValue("@NombreMedicamento", nombre);
            insCmd.Parameters.AddWithValue("@LaboratorioFabricante", lab);

            object? nuevoId = insCmd.ExecuteScalar();
            return nuevoId != null && nuevoId != DBNull.Value ? Convert.ToInt32(nuevoId) : 0;
        }

        public List<InventarioDTO> ListarInventario()
        {
            var lista = new List<InventarioDTO>();
            const string sql = @"
                SELECT i.IdInventario,
                       i.IdMedicamento,
                       ISNULL(m.nombreMedicamento, '') AS nombreMedicamento,
                       ISNULL(m.laboratorioFabricante, '') AS laboratorioFabricante,
                       i.cantidadDisponible,
                       i.fechaVencimiento,
                       i.dosis
                FROM Inventario i
                LEFT JOIN Medicamentos m ON i.IdMedicamento = m.IdMedicamento
                ORDER BY i.IdInventario;";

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

        public InventarioDTO? ObtenerPorId(int idInventario)
        {
            const string sql = @"
                SELECT i.IdInventario,
                       i.IdMedicamento,
                       ISNULL(m.nombreMedicamento, '') AS nombreMedicamento,
                       ISNULL(m.laboratorioFabricante, '') AS laboratorioFabricante,
                       i.cantidadDisponible,
                       i.fechaVencimiento,
                       i.dosis
                FROM Inventario i
                LEFT JOIN Medicamentos m ON i.IdMedicamento = m.IdMedicamento
                WHERE i.IdInventario = @IdInventario;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdInventario", idInventario);

            using SqlDataReader r = cmd.ExecuteReader();
            return r.Read() ? Mapear(r) : null;
        }

        public bool ActualizarCantidadDisponible(int idInventario, int nuevaCantidad)
        {
            if (nuevaCantidad < 0) return false;

            const string sql = @"
                UPDATE Inventario
                SET cantidadDisponible = @CantidadDisponible
                WHERE IdInventario = @IdInventario;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdInventario", idInventario);
            cmd.Parameters.AddWithValue("@CantidadDisponible", nuevaCantidad);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool RegistrarSalidaInventario(int idInventario, int cantidadSalida)
        {
            if (cantidadSalida <= 0) return false;

            const string sql = @"
                UPDATE Inventario
                SET cantidadDisponible = cantidadDisponible - @CantidadSalida
                WHERE IdInventario = @IdInventario
                  AND cantidadDisponible >= @CantidadSalida;";

            using SqlConnection con = ConexionBD.ObtenerConexion();
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdInventario", idInventario);
            cmd.Parameters.AddWithValue("@CantidadSalida", cantidadSalida);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ActualizarCantidadDisp(int idInventario, int nuevaCantidad)
        {
            return ActualizarCantidadDisponible(idInventario, nuevaCantidad);
        }

        private static InventarioDTO Mapear(SqlDataReader r)
        {
            return new InventarioDTO
            {
                IdInventario = r["IdInventario"] != DBNull.Value ? Convert.ToInt32(r["IdInventario"]) : 0,
                IdMedicamento = r["IdMedicamento"] != DBNull.Value ? Convert.ToInt32(r["IdMedicamento"]) : 0,
                NombreMedicamento = r["nombreMedicamento"] != DBNull.Value ? r["nombreMedicamento"].ToString()! : string.Empty,
                LaboratorioFabricante = r["laboratorioFabricante"] != DBNull.Value ? r["laboratorioFabricante"].ToString()! : string.Empty,
                CantidadDisponible = r["cantidadDisponible"] != DBNull.Value ? Convert.ToInt32(r["cantidadDisponible"]) : 0,
                FechaVencimiento = r["fechaVencimiento"] != DBNull.Value ? Convert.ToDateTime(r["fechaVencimiento"]) : DateTime.MinValue,
                Dosis = r["dosis"] != DBNull.Value ? Convert.ToInt32(r["dosis"]) : 0
            };
        }
    }
}