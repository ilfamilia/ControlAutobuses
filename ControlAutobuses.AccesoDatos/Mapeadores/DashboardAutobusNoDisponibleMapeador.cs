using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class DashboardAutobusNoDisponibleMapeador
    {
        public static DashboardAutobusNoDisponibleDto Mapear(
            SqlDataReader lector)
        {
            int ordinalIdAutobus =
                lector.GetOrdinal("IdAutobus");

            int ordinalMarca =
                lector.GetOrdinal("Marca");

            int ordinalModelo =
                lector.GetOrdinal("Modelo");

            int ordinalPlaca =
                lector.GetOrdinal("Placa");

            int ordinalEstado =
                lector.GetOrdinal("Estado");

            int ordinalMotivoNoDisponibilidad =
                lector.GetOrdinal("MotivoNoDisponibilidad");

            return new DashboardAutobusNoDisponibleDto
            {
                IdAutobus =
                    lector.GetInt32(ordinalIdAutobus),

                Marca =
                    lector.GetString(ordinalMarca),

                Modelo =
                    lector.GetString(ordinalModelo),

                Placa =
                    lector.GetString(ordinalPlaca),

                Estado =
                    lector.GetString(ordinalEstado),

                MotivoNoDisponibilidad =
                    lector.GetString(ordinalMotivoNoDisponibilidad)
            };
        }
    }
}