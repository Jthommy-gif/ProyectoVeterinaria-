using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria
{
    internal static class ConexionBD
    {
        // Ajusta el servidor si tu instancia es SQLEXPRESS02 en lugar de SQLEXPRESS
        private static readonly string CadenaConexion =
            "Server=localhost\\SQLEXPRESS02;Database=VeterinariaDB;Trusted_Connection=True;Trust Server Certificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }
    }
}