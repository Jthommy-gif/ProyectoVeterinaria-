using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria.Conexiones
{
    internal static class ConexionBD
    {
        public static readonly string CadenaConexion =
            "Server=localhost\\SQLEXPRESS02;Database=VeterinariaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }
    }
}