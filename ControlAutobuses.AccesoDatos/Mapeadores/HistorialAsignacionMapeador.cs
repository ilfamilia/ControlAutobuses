using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class HistorialAsignacionMapeador
    {
        public static HistorialAsignacionDto Mapear(SqlDataReader lector)
        {
            int ordinalIdHistorialAsignacion =
                lector.GetOrdinal("IdHistorialAsignacion");

            int ordinalIdAsignacion =
                lector.GetOrdinal("IdAsignacion");

            int ordinalIdUsuario =
                lector.GetOrdinal("IdUsuario");

            int ordinalNombreUsuario =
                lector.GetOrdinal("NombreUsuario");

            int ordinalNombreCompleto =
                lector.GetOrdinal("NombreCompleto");

            int ordinalEstadoAnterior =
                lector.GetOrdinal("EstadoAnterior");

            int ordinalEstadoNuevo =
                lector.GetOrdinal("EstadoNuevo");

            int ordinalObservacion =
                lector.GetOrdinal("Observacion");

            int ordinalFechaCambio =
                lector.GetOrdinal("FechaCambio");

            return new HistorialAsignacionDto
            {
                IdHistorialAsignacion =
                    lector.GetInt32(ordinalIdHistorialAsignacion),

                IdAsignacion =
                    lector.GetInt32(ordinalIdAsignacion),

                IdUsuario =
                    lector.GetInt32(ordinalIdUsuario),

                NombreUsuario =
                    lector.GetString(ordinalNombreUsuario),

                NombreCompleto =
                    lector.GetString(ordinalNombreCompleto),

                EstadoAnterior =
                    lector.IsDBNull(ordinalEstadoAnterior)
                        ? null
                        : lector.GetString(ordinalEstadoAnterior),

                EstadoNuevo =
                    lector.GetString(ordinalEstadoNuevo),

                Observacion =
                    lector.IsDBNull(ordinalObservacion)
                        ? null
                        : lector.GetString(ordinalObservacion),

                FechaCambio =
                    lector.GetDateTime(ordinalFechaCambio)
            };
        }
    }
}