using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class AsignacionListadoMapeador
    {
        public static AsignacionListadoDto Mapear(SqlDataReader lector)
        {
            int ordinalIdAsignacion = lector.GetOrdinal("IdAsignacion");
            int ordinalIdChofer = lector.GetOrdinal("IdChofer");
            int ordinalNombreChofer = lector.GetOrdinal("NombreChofer");

            int ordinalIdAutobus = lector.GetOrdinal("IdAutobus");
            int ordinalAutobus = lector.GetOrdinal("Autobus");
            int ordinalPlacaAutobus = lector.GetOrdinal("PlacaAutobus");

            int ordinalIdRuta = lector.GetOrdinal("IdRuta");
            int ordinalCodigoRuta = lector.GetOrdinal("CodigoRuta");
            int ordinalNombreRuta = lector.GetOrdinal("NombreRuta");

            int ordinalIdUsuario = lector.GetOrdinal("IdUsuario");
            int ordinalNombreUsuario = lector.GetOrdinal("NombreUsuario");

            int ordinalFechaHoraInicio = lector.GetOrdinal("FechaHoraInicio");
            int ordinalFechaHoraFin = lector.GetOrdinal("FechaHoraFin");
            int ordinalEstado = lector.GetOrdinal("Estado");
            int ordinalObservaciones = lector.GetOrdinal("Observaciones");
            int ordinalFechaCreacion = lector.GetOrdinal("FechaCreacion");

            return new AsignacionListadoDto
            {
                IdAsignacion = lector.GetInt32(ordinalIdAsignacion),

                IdChofer = lector.GetInt32(ordinalIdChofer),
                NombreChofer = lector.GetString(ordinalNombreChofer),

                IdAutobus = lector.GetInt32(ordinalIdAutobus),
                Autobus = lector.GetString(ordinalAutobus),
                PlacaAutobus = lector.GetString(ordinalPlacaAutobus),

                IdRuta = lector.GetInt32(ordinalIdRuta),
                CodigoRuta = lector.GetString(ordinalCodigoRuta),
                NombreRuta = lector.GetString(ordinalNombreRuta),

                IdUsuario = lector.GetInt32(ordinalIdUsuario),
                NombreUsuario = lector.GetString(ordinalNombreUsuario),

                FechaHoraInicio = lector.GetDateTime(ordinalFechaHoraInicio),
                FechaHoraFin = lector.IsDBNull(ordinalFechaHoraFin)
                    ? (DateTime?)null
                    : lector.GetDateTime(ordinalFechaHoraFin),
                Estado = lector.GetString(ordinalEstado),
                Observaciones = lector.IsDBNull(ordinalObservaciones)
                    ? null
                    : lector.GetString(ordinalObservaciones),
                FechaCreacion = lector.GetDateTime(ordinalFechaCreacion)
            };
        }
    }
}