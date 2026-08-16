using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class AsignacionDisponibilidadMapeador
    {
        public static AsignacionDisponibilidadDto Mapear(SqlDataReader lector)
        {
            int ordinalChoferDisponible =
                lector.GetOrdinal("ChoferDisponible");

            int ordinalAutobusDisponible =
                lector.GetOrdinal("AutobusDisponible");

            int ordinalRutaDisponible =
                lector.GetOrdinal("RutaDisponible");

            int ordinalDisponible =
                lector.GetOrdinal("Disponible");

            return new AsignacionDisponibilidadDto
            {
                ChoferDisponible =
                    lector.GetBoolean(ordinalChoferDisponible),

                AutobusDisponible =
                    lector.GetBoolean(ordinalAutobusDisponible),

                RutaDisponible =
                    lector.GetBoolean(ordinalRutaDisponible),

                Disponible =
                    lector.GetBoolean(ordinalDisponible)
            };
        }
    }
}