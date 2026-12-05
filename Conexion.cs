
using Microsoft.Data.SqlClient;

namespace PATITAS_OFICIAL
{
    public static class Conexion
    {
        private const string CadenaConexion =
            "Server=localhost;" +
            "Database=PATITAS;" +
            "Integrated Security=True;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion =
                new SqlConnection(CadenaConexion);

            conexion.Open();
            return conexion;
        }

        public static bool Probar()
        {
            try
            {
                using (SqlConnection con = ObtenerConexion())
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error de conexión: " + ex.Message,
                    "PATITAS UNIDAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }
    }
}

