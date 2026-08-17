using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class UsuarioAutenticacionMapeador
    {
        public static UsuarioCredencialesDto Mapear(SqlDataReader lector)
        {
            int ordinalIdUsuario = lector.GetOrdinal("IdUsuario");
            int ordinalNombreUsuario = lector.GetOrdinal("NombreUsuario");
            int ordinalContrasenaHash = lector.GetOrdinal("ContrasenaHash");
            int ordinalNombreCompleto = lector.GetOrdinal("NombreCompleto");
            int ordinalIdRol = lector.GetOrdinal("IdRol");
            int ordinalNombreRol = lector.GetOrdinal("NombreRol");
            int ordinalEstaActivo = lector.GetOrdinal("EstaActivo");
            int ordinalDebeCambiarContrasena =
                lector.GetOrdinal("DebeCambiarContrasena");

            return new UsuarioCredencialesDto
            {
                IdUsuario = lector.GetInt32(ordinalIdUsuario),
                NombreUsuario = lector.GetString(ordinalNombreUsuario),
                ContrasenaHash = lector.GetString(ordinalContrasenaHash),
                NombreCompleto = lector.GetString(ordinalNombreCompleto),
                IdRol = lector.GetInt32(ordinalIdRol),
                NombreRol = lector.GetString(ordinalNombreRol),
                EstaActivo = lector.GetBoolean(ordinalEstaActivo),
                DebeCambiarContrasena =
                    lector.GetBoolean(ordinalDebeCambiarContrasena)
            };
        }
    }
}