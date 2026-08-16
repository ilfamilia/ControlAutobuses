using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class RutaMapeador
    {
        public static Ruta Mapear(SqlDataReader lector)
        {
            int ordinalIdRuta = lector.GetOrdinal("IdRuta");
            int ordinalCodigo = lector.GetOrdinal("Codigo");
            int ordinalNombre = lector.GetOrdinal("Nombre");
            int ordinalOrigen = lector.GetOrdinal("Origen");
            int ordinalDestino = lector.GetOrdinal("Destino");
            int ordinalDescripcion = lector.GetOrdinal("Descripcion");
            int ordinalDistanciaKm = lector.GetOrdinal("DistanciaKm");
            int ordinalDuracionEstimadaMinutos = lector.GetOrdinal("DuracionEstimadaMinutos");
            int ordinalEstaActiva = lector.GetOrdinal("EstaActiva");
            int ordinalFechaCreacion = lector.GetOrdinal("FechaCreacion");
            int ordinalFechaModificacion = lector.GetOrdinal("FechaModificacion");

            return new Ruta
            {
                IdRuta = lector.GetInt32(ordinalIdRuta),
                Codigo = lector.GetString(ordinalCodigo),
                Nombre = lector.GetString(ordinalNombre),
                Origen = lector.GetString(ordinalOrigen),
                Destino = lector.GetString(ordinalDestino),
                Descripcion = lector.IsDBNull(ordinalDescripcion)
                    ? null
                    : lector.GetString(ordinalDescripcion),
                DistanciaKm = lector.IsDBNull(ordinalDistanciaKm)
                    ? (decimal?)null
                    : lector.GetDecimal(ordinalDistanciaKm),
                DuracionEstimadaMinutos = lector.IsDBNull(ordinalDuracionEstimadaMinutos)
                    ? (short?)null
                    : lector.GetInt16(ordinalDuracionEstimadaMinutos),
                EstaActiva = lector.GetBoolean(ordinalEstaActiva),
                FechaCreacion = lector.GetDateTime(ordinalFechaCreacion),
                FechaModificacion = lector.IsDBNull(ordinalFechaModificacion)
                    ? (DateTime?)null
                    : lector.GetDateTime(ordinalFechaModificacion)
            };
        }

        public static Ruta MapearDisponible(SqlDataReader lector)
        {
            int ordinalIdRuta = lector.GetOrdinal("IdRuta");
            int ordinalCodigo = lector.GetOrdinal("Codigo");
            int ordinalNombre = lector.GetOrdinal("Nombre");
            int ordinalOrigen = lector.GetOrdinal("Origen");
            int ordinalDestino = lector.GetOrdinal("Destino");
            int ordinalDistanciaKm = lector.GetOrdinal("DistanciaKm");
            int ordinalDuracionEstimadaMinutos = lector.GetOrdinal("DuracionEstimadaMinutos");

            return new Ruta
            {
                IdRuta = lector.GetInt32(ordinalIdRuta),
                Codigo = lector.GetString(ordinalCodigo),
                Nombre = lector.GetString(ordinalNombre),
                Origen = lector.GetString(ordinalOrigen),
                Destino = lector.GetString(ordinalDestino),
                DistanciaKm = lector.IsDBNull(ordinalDistanciaKm)
                    ? (decimal?)null
                    : lector.GetDecimal(ordinalDistanciaKm),
                DuracionEstimadaMinutos = lector.IsDBNull(ordinalDuracionEstimadaMinutos)
                    ? (short?)null
                    : lector.GetInt16(ordinalDuracionEstimadaMinutos)
            };
        }
    }
}