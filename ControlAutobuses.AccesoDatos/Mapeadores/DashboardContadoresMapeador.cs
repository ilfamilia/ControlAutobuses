using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class DashboardContadoresMapeador
    {
        public static DashboardContadoresDto Mapear(SqlDataReader lector)
        {
            int ordinalTotalChoferes =
                lector.GetOrdinal("TotalChoferes");

            int ordinalChoferesDisponibles =
                lector.GetOrdinal("ChoferesDisponibles");

            int ordinalTotalAutobuses =
                lector.GetOrdinal("TotalAutobuses");

            int ordinalAutobusesDisponibles =
                lector.GetOrdinal("AutobusesDisponibles");

            int ordinalTotalRutas =
                lector.GetOrdinal("TotalRutas");

            int ordinalRutasDisponibles =
                lector.GetOrdinal("RutasDisponibles");

            int ordinalAsignacionesActivas =
                lector.GetOrdinal("AsignacionesActivas");

            return new DashboardContadoresDto
            {
                TotalChoferes =
                    lector.GetInt32(ordinalTotalChoferes),

                ChoferesDisponibles =
                    lector.GetInt32(ordinalChoferesDisponibles),

                TotalAutobuses =
                    lector.GetInt32(ordinalTotalAutobuses),

                AutobusesDisponibles =
                    lector.GetInt32(ordinalAutobusesDisponibles),

                TotalRutas =
                    lector.GetInt32(ordinalTotalRutas),

                RutasDisponibles =
                    lector.GetInt32(ordinalRutasDisponibles),

                AsignacionesActivas =
                    lector.GetInt32(ordinalAsignacionesActivas)
            };
        }
    }
}