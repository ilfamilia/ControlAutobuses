using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class AutobusMapeador
    {
        public static Autobus Mapear(SqlDataReader lector)
        {
            int ordinalIdAutobus = lector.GetOrdinal("IdAutobus");
            int ordinalMarca = lector.GetOrdinal("Marca");
            int ordinalModelo = lector.GetOrdinal("Modelo");
            int ordinalPlaca = lector.GetOrdinal("Placa");
            int ordinalColor = lector.GetOrdinal("Color");
            int ordinalAnio = lector.GetOrdinal("Anio");
            int ordinalNumeroChasis = lector.GetOrdinal("NumeroChasis");
            int ordinalCapacidadPasajeros = lector.GetOrdinal("CapacidadPasajeros");
            int ordinalFechaAdquisicion = lector.GetOrdinal("FechaAdquisicion");
            int ordinalKilometraje = lector.GetOrdinal("Kilometraje");
            int ordinalEstado = lector.GetOrdinal("Estado");
            int ordinalEstaActivo = lector.GetOrdinal("EstaActivo");
            int ordinalFechaCreacion = lector.GetOrdinal("FechaCreacion");
            int ordinalFechaModificacion = lector.GetOrdinal("FechaModificacion");

            return new Autobus
            {
                IdAutobus = lector.GetInt32(ordinalIdAutobus),
                Marca = lector.GetString(ordinalMarca),
                Modelo = lector.GetString(ordinalModelo),
                Placa = lector.GetString(ordinalPlaca),
                Color = lector.IsDBNull(ordinalColor)
                    ? null
                    : lector.GetString(ordinalColor),
                Anio = lector.GetInt16(ordinalAnio),
                NumeroChasis = lector.GetString(ordinalNumeroChasis),
                CapacidadPasajeros = lector.GetInt16(ordinalCapacidadPasajeros),
                FechaAdquisicion = lector.IsDBNull(ordinalFechaAdquisicion)
                    ? (DateTime?)null
                    : lector.GetDateTime(ordinalFechaAdquisicion),
                Kilometraje = lector.GetDecimal(ordinalKilometraje),
                Estado = lector.GetString(ordinalEstado),
                EstaActivo = lector.GetBoolean(ordinalEstaActivo),
                FechaCreacion = lector.GetDateTime(ordinalFechaCreacion),
                FechaModificacion = lector.IsDBNull(ordinalFechaModificacion)
                    ? (DateTime?)null
                    : lector.GetDateTime(ordinalFechaModificacion)
            };
        }

        public static Autobus MapearDisponible(SqlDataReader lector)
        {
            int ordinalIdAutobus = lector.GetOrdinal("IdAutobus");
            int ordinalMarca = lector.GetOrdinal("Marca");
            int ordinalModelo = lector.GetOrdinal("Modelo");
            int ordinalPlaca = lector.GetOrdinal("Placa");
            int ordinalColor = lector.GetOrdinal("Color");
            int ordinalAnio = lector.GetOrdinal("Anio");
            int ordinalCapacidadPasajeros = lector.GetOrdinal("CapacidadPasajeros");
            int ordinalKilometraje = lector.GetOrdinal("Kilometraje");

            return new Autobus
            {
                IdAutobus = lector.GetInt32(ordinalIdAutobus),
                Marca = lector.GetString(ordinalMarca),
                Modelo = lector.GetString(ordinalModelo),
                Placa = lector.GetString(ordinalPlaca),
                Color = lector.IsDBNull(ordinalColor)
                    ? null
                    : lector.GetString(ordinalColor),
                Anio = lector.GetInt16(ordinalAnio),
                CapacidadPasajeros = lector.GetInt16(ordinalCapacidadPasajeros),
                Kilometraje = lector.GetDecimal(ordinalKilometraje)
            };
        }
    }
}