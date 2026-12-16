using System;
using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria.Conexiones
{
    internal static class ConexionBD
    {
        private const string CadenaPorDefecto =
            "Server=localhost\\SQLEXPRESS;Database=VeterinariaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static readonly string CadenaConexion =
            Environment.GetEnvironmentVariable("VETERINARIA_DB_CONN") ?? CadenaPorDefecto;

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }
    }
}
