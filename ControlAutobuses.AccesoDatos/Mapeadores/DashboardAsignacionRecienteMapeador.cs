using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class DashboardAsignacionRecienteMapeador
    {
        public static DashboardAsignacionRecienteDto Mapear(
            SqlDataReader lector)
        {
            int ordinalIdAsignacion =
                lector.GetOrdinal("IdAsignacion");

            int ordinalNombreChofer =
                lector.GetOrdinal("NombreChofer");

            int ordinalPlacaAutobus =
                lector.GetOrdinal("PlacaAutobus");

            int ordinalCodigoRuta =
                lector.GetOrdinal("CodigoRuta");

            int ordinalNombreRuta =
                lector.GetOrdinal("NombreRuta");

            int ordinalEstado =
                lector.GetOrdinal("Estado");

            int ordinalFechaHoraInicio =
                lector.GetOrdinal("FechaHoraInicio");

            int ordinalFechaHoraFin =
                lector.GetOrdinal("FechaHoraFin");

            return new DashboardAsignacionRecienteDto
            {
                IdAsignacion =
                    lector.GetInt32(ordinalIdAsignacion),

                NombreChofer =
                    lector.GetString(ordinalNombreChofer),

                PlacaAutobus =
                    lector.GetString(ordinalPlacaAutobus),

                CodigoRuta =
                    lector.GetString(ordinalCodigoRuta),

                NombreRuta =
                    lector.GetString(ordinalNombreRuta),

                Estado =
                    lector.GetString(ordinalEstado),

                FechaHoraInicio =
                    lector.GetDateTime(ordinalFechaHoraInicio),

                FechaHoraFin =
                    lector.IsDBNull(ordinalFechaHoraFin)
                        ? (DateTime?)null
                        : lector.GetDateTime(ordinalFechaHoraFin)
            };
        }
    }
}