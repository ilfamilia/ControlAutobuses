using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class UsuarioListadoMapeador
    {
        public static UsuarioListadoDto Mapear(SqlDataReader lector)
        {
            int ordinalIdUsuario = lector.GetOrdinal("IdUsuario");
            int ordinalNombreUsuario = lector.GetOrdinal("NombreUsuario");
            int ordinalNombreCompleto = lector.GetOrdinal("NombreCompleto");
            int ordinalIdRol = lector.GetOrdinal("IdRol");
            int ordinalNombreRol = lector.GetOrdinal("NombreRol");
            int ordinalEstaActivo = lector.GetOrdinal("EstaActivo");
            int ordinalDebeCambiarContrasena =
                lector.GetOrdinal("DebeCambiarContrasena");
            int ordinalFechaCreacion = lector.GetOrdinal("FechaCreacion");
            int ordinalFechaUltimoAcceso =
                lector.GetOrdinal("FechaUltimoAcceso");

            return new UsuarioListadoDto
            {
                IdUsuario = lector.GetInt32(ordinalIdUsuario),
                NombreUsuario = lector.GetString(ordinalNombreUsuario),
                NombreCompleto = lector.GetString(ordinalNombreCompleto),
                IdRol = lector.GetInt32(ordinalIdRol),
                NombreRol = lector.GetString(ordinalNombreRol),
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