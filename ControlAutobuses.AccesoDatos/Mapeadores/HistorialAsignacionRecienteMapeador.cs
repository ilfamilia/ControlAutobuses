using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class HistorialAsignacionRecienteMapeador
    {
        public static HistorialAsignacionRecienteDto Mapear(
            SqlDataReader lector)
        {
            int ordinalIdHistorialAsignacion =
                lector.GetOrdinal("IdHistorialAsignacion");

            int ordinalIdAsignacion =
                lector.GetOrdinal("IdAsignacion");

            int ordinalEstadoAnterior =
                lector.GetOrdinal("EstadoAnterior");

            int ordinalEstadoNuevo =
                lector.GetOrdinal("EstadoNuevo");

            int ordinalObservacion =
                lector.GetOrdinal("Observacion");

            int ordinalFechaCambio =
                lector.GetOrdinal("FechaCambio");

            int ordinalIdUsuario =
                lector.GetOrdinal("IdUsuario");

            int ordinalNombreUsuario =
                lector.GetOrdinal("NombreUsuario");

            int ordinalNombreUsuarioCompleto =
                lector.GetOrdinal("NombreUsuarioCompleto");

            int ordinalIdChofer =
                lector.GetOrdinal("IdChofer");

            int ordinalNombreChofer =
                lector.GetOrdinal("NombreChofer");

            int ordinalIdAutobus =
                lector.GetOrdinal("IdAutobus");

            int ordinalPlacaAutobus =
                lector.GetOrdinal("PlacaAutobus");

            int ordinalAutobus =
                lector.GetOrdinal("Autobus");

            int ordinalIdRuta =
                lector.GetOrdinal("IdRuta");

            int ordinalCodigoRuta =
                lector.GetOrdinal("CodigoRuta");

            int ordinalNombreRuta =
                lector.GetOrdinal("NombreRuta");

            return new HistorialAsignacionRecienteDto
            {
                IdHistorialAsignacion =
                    lector.GetInt32(ordinalIdHistorialAsignacion),

                IdAsignacion =
                    lector.GetInt32(ordinalIdAsignacion),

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
                    lector.GetDateTime(ordinalFechaCambio),

                IdUsuario =
                    lector.GetInt32(ordinalIdUsuario),

                NombreUsuario =
                    lector.GetString(ordinalNombreUsuario),

                NombreUsuarioCompleto =
                    lector.GetString(ordinalNombreUsuarioCompleto),

                IdChofer =
                    lector.GetInt32(ordinalIdChofer),

                NombreChofer =
                    lector.GetString(ordinalNombreChofer),

                IdAutobus =
                    lector.GetInt32(ordinalIdAutobus),

                PlacaAutobus =
                    lector.GetString(ordinalPlacaAutobus),

                Autobus =
                    lector.GetString(ordinalAutobus),

                IdRuta =
                    lector.GetInt32(ordinalIdRuta),

                CodigoRuta =
                    lector.GetString(ordinalCodigoRuta),

                NombreRuta =
                    lector.GetString(ordinalNombreRuta)
            };
        }
    }
}