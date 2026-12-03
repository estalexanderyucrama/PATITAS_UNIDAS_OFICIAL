using System;
using Microsoft.Data.SqlClient;

namespace PATITAS_OFICIAL
{
    public static class UsuarioService
    {
        public static bool HayUsuarios()
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.USUARIO) THEN 1 ELSE 0 END;", con))
            {
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public static bool Validar(string usuario, string clave, string rolSolicitado, out string nombreCompleto)
        {
            nombreCompleto = "";
            const string sql = @"
                SELECT TOP 1 Nombre_completo, PasswordHash, Rol
                FROM dbo.USUARIO
                WHERE Nombre_usuario = @usuario AND Estado = 1;";

            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@usuario", usuario);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return false;

                    string hash = dr["PasswordHash"].ToString();
                    string rolGuardado = dr["Rol"].ToString();
                    bool coincideRol = rolGuardado.Equals(rolSolicitado, StringComparison.OrdinalIgnoreCase);

                    if (!coincideRol) return false;
                    if (clave != hash) return false;

                    nombreCompleto = dr["Nombre_completo"].ToString();
                    return true;
                }
            }
        }

        public static void CrearUsuario(string nombreCompleto,string nombreUsuario,string clave,string rol)
        {
            string hash = clave;

            const string sql = @"
        INSERT INTO dbo.USUARIO
        (Nombre_completo, Nombre_usuario, PasswordHash, Rol, Estado)
        VALUES
        (@nombre, @usuario, @hash, @rol, 1);";

            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nombre", nombreCompleto);
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@rol", rol);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
