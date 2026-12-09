using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria
{
    internal class DiagnosticoDAO
    {
        public void RegistrarDiagnostico(DiagnosticoDTO diag)
        {
            
           
            string sql = @"INSERT INTO Diagnosticos
                           (IdAnimal, tratamientoEspecial, nombreMedicamento, controlPeriodico,
                            nombreTratamineto, precioTratamiento, descripTratamiento,
                            duracionTratamiento, observaciones)
                           VALUES
                           (@IdAnimal, @TratamientoEspecial, @NombreMedicamento, @ControlPeriodico,
                            @NombreTratamiento, @PrecioTratamiento, @DescripTratamiento,
                            @DuracionTratamiento, @Observaciones)";

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IdAnimal", diag.IdAnimal);
                    cmd.Parameters.AddWithValue("@TratamientoEspecial", diag.TratamientoEspecial ?? string.Empty);
                    cmd.Parameters.AddWithValue("@NombreMedicamento", diag.NombreMedicamento ?? string.Empty);
                    cmd.Parameters.AddWithValue("@ControlPeriodico", diag.ControlPeriodico ?? string.Empty);
                    cmd.Parameters.AddWithValue("@NombreTratamiento", diag.NombreTratamiento ?? string.Empty);
                    cmd.Parameters.AddWithValue("@PrecioTratamiento", diag.PrecioTratamiento);
                    cmd.Parameters.AddWithValue("@DescripTratamiento", diag.DescripTratamiento ?? string.Empty);
                    cmd.Parameters.AddWithValue("@DuracionTratamiento", diag.DuracionTratamiento);
                    cmd.Parameters.AddWithValue("@Observaciones", diag.Observaciones ?? string.Empty);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<DiagnosticoDTO> ListarDiagnosticos()
        {
            List<DiagnosticoDTO> lista = new List<DiagnosticoDTO>();

            string sql = @"SELECT IdTratamiento, IdAnimal, tratamientoEspecial, nombreMedicamento,
                                  controlPeriodico, nombreTratamineto, precioTratamiento,
                                  descripTratamiento, duracionTratamiento, observaciones
                           FROM Diagnosticos";

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new DiagnosticoDTO
                        {
                            IdTratamiento = r["IdTratamiento"] != DBNull.Value ? Convert.ToInt32(r["IdTratamiento"]) : 0,
                            IdAnimal = r["IdAnimal"] != DBNull.Value ? Convert.ToInt32(r["IdAnimal"]) : 0,
                            TratamientoEspecial = r["tratamientoEspecial"]?.ToString() ?? string.Empty,
                            NombreMedicamento = r["nombreMedicamento"]?.ToString() ?? string.Empty,
                            ControlPeriodico = r["controlPeriodico"]?.ToString() ?? string.Empty,
                            NombreTratamiento = r["nombreTratamineto"]?.ToString() ?? string.Empty,
                            PrecioTratamiento = r["precioTratamiento"] != DBNull.Value ? Convert.ToDecimal(r["precioTratamiento"]) : 0m,
                            DescripTratamiento = r["descripTratamiento"]?.ToString() ?? string.Empty,
                            DuracionTratamiento = r["duracionTratamiento"] != DBNull.Value ? Convert.ToInt32(r["duracionTratamiento"]) : 0,
                            Observaciones = r["observaciones"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }

            return lista;
        }
    }
}