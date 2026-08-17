using System.Data.SqlClient;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class UsuarioMapeador
    {
        public static Usuario Mapear(SqlDataReader lector)
        {
            int ordinalIdUsuario = lector.GetOrdinal("IdUsuario");
            int ordinalNombreUsuario = lector.GetOrdinal("NombreUsuario");
            int ordinalContrasenaHash = lector.GetOrdinal("ContrasenaHash");
            int ordinalNombreCompleto = lector.GetOrdinal("NombreCompleto");
            int ordinalIdRol = lector.GetOrdinal("IdRol");
            int ordinalEstaActivo = lector.GetOrdinal("EstaActivo");
            int ordinalDebeCambiarContrasena =
                lector.GetOrdinal("DebeCambiarContrasena");
            int ordinalFechaCreacion = lector.GetOrdinal("FechaCreacion");
            int ordinalFechaUltimoAcceso =
                lector.GetOrdinal("FechaUltimoAcceso");

            return new Usuario
            {
                IdUsuario = lector.GetInt32(ordinalIdUsuario),
                NombreUsuario = lector.GetString(ordinalNombreUsuario),
                ContrasenaHash = lector.GetString(ordinalContrasenaHash),
                NombreCompleto = lector.GetString(ordinalNombreCompleto),
                IdRol = lector.GetInt32(ordinalIdRol),
                EstaActivo = lector.GetBoolean(ordinalEstaActivo),
                DebeCambiarContrasena =
                    lector.GetBoolean(ordinalDebeCambiarContrasena),
                FechaCreacion = lector.GetDateTime(ordinalFechaCreacion),
                FechaUltimoAcceso = lector.IsDBNull(ordinalFechaUltimoAcceso)
                    ? (System.DateTime?)null
                    : lector.GetDateTime(ordinalFechaUltimoAcceso)
            };
        }
    }
}