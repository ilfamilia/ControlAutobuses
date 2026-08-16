using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class ChoferMapeador
    {
        public static Chofer Mapear(SqlDataReader lector)
        {
            int ordinalIdChofer = lector.GetOrdinal("IdChofer");
            int ordinalNombres = lector.GetOrdinal("Nombres");
            int ordinalApellidos = lector.GetOrdinal("Apellidos");
            int ordinalCedula = lector.GetOrdinal("Cedula");
            int ordinalFechaNacimiento = lector.GetOrdinal("FechaNacimiento");
            int ordinalNumeroLicencia = lector.GetOrdinal("NumeroLicencia");
            int ordinalFechaVencimientoLicencia = lector.GetOrdinal("FechaVencimientoLicencia");
            int ordinalTelefono = lector.GetOrdinal("Telefono");
            int ordinalDireccion = lector.GetOrdinal("Direccion");
            int ordinalEstaActivo = lector.GetOrdinal("EstaActivo");
            int ordinalFechaCreacion = lector.GetOrdinal("FechaCreacion");
            int ordinalFechaModificacion = lector.GetOrdinal("FechaModificacion");

            return new Chofer
            {
                IdChofer = lector.GetInt32(ordinalIdChofer),
                Nombres = lector.GetString(ordinalNombres),
                Apellidos = lector.GetString(ordinalApellidos),
                Cedula = lector.GetString(ordinalCedula),
                FechaNacimiento = lector.GetDateTime(ordinalFechaNacimiento),
                NumeroLicencia = lector.GetString(ordinalNumeroLicencia),
                FechaVencimientoLicencia = lector.GetDateTime(ordinalFechaVencimientoLicencia),
                Telefono = lector.IsDBNull(ordinalTelefono)
                    ? null
                    : lector.GetString(ordinalTelefono),
                Direccion = lector.IsDBNull(ordinalDireccion)
                    ? null
                    : lector.GetString(ordinalDireccion),
                EstaActivo = lector.GetBoolean(ordinalEstaActivo),
                FechaCreacion = lector.GetDateTime(ordinalFechaCreacion),
                FechaModificacion = lector.IsDBNull(ordinalFechaModificacion)
                    ? (DateTime?)null
                    : lector.GetDateTime(ordinalFechaModificacion)
            };
        }

        public static Chofer MapearDisponible(SqlDataReader lector)
        {
            int ordinalIdChofer = lector.GetOrdinal("IdChofer");
            int ordinalNombres = lector.GetOrdinal("Nombres");
            int ordinalApellidos = lector.GetOrdinal("Apellidos");
            int ordinalCedula = lector.GetOrdinal("Cedula");
            int ordinalNumeroLicencia = lector.GetOrdinal("NumeroLicencia");
            int ordinalFechaVencimientoLicencia = lector.GetOrdinal("FechaVencimientoLicencia");

            return new Chofer
            {
                IdChofer = lector.GetInt32(ordinalIdChofer),
                Nombres = lector.GetString(ordinalNombres),
                Apellidos = lector.GetString(ordinalApellidos),
                Cedula = lector.GetString(ordinalCedula),
                NumeroLicencia = lector.GetString(ordinalNumeroLicencia),
                FechaVencimientoLicencia = lector.GetDateTime(ordinalFechaVencimientoLicencia)
            };
        }
    }
}