using System;
using System.Data.SqlClient;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class AsignacionDetalleMapeador
    {
        public static AsignacionDetalleDto Mapear(SqlDataReader lector)
        {
            int ordinalIdAsignacion = lector.GetOrdinal("IdAsignacion");
            int ordinalIdChofer = lector.GetOrdinal("IdChofer");
            int ordinalNombreChofer = lector.GetOrdinal("NombreChofer");
            int ordinalCedulaChofer = lector.GetOrdinal("CedulaChofer");
            int ordinalNumeroLicencia = lector.GetOrdinal("NumeroLicencia");

            int ordinalIdAutobus = lector.GetOrdinal("IdAutobus");
            int ordinalMarcaAutobus = lector.GetOrdinal("MarcaAutobus");
            int ordinalModeloAutobus = lector.GetOrdinal("ModeloAutobus");
            int ordinalPlacaAutobus = lector.GetOrdinal("PlacaAutobus");

            int ordinalIdRuta = lector.GetOrdinal("IdRuta");
            int ordinalCodigoRuta = lector.GetOrdinal("CodigoRuta");
            int ordinalNombreRuta = lector.GetOrdinal("NombreRuta");
            int ordinalOrigen = lector.GetOrdinal("Origen");
            int ordinalDestino = lector.GetOrdinal("Destino");

            int ordinalIdUsuario = lector.GetOrdinal("IdUsuario");
            int ordinalNombreUsuario = lector.GetOrdinal("NombreUsuario");
            int ordinalNombreUsuarioCompleto =
                lector.GetOrdinal("NombreUsuarioCompleto");

            int ordinalFechaHoraInicio = lector.GetOrdinal("FechaHoraInicio");
            int ordinalFechaHoraFin = lector.GetOrdinal("FechaHoraFin");
            int ordinalEstado = lector.GetOrdinal("Estado");
            int ordinalObservaciones = lector.GetOrdinal("Observaciones");
            int ordinalFechaCreacion = lector.GetOrdinal("FechaCreacion");

            return new AsignacionDetalleDto
            {
                IdAsignacion = lector.GetInt32(ordinalIdAsignacion),

                IdChofer = lector.GetInt32(ordinalIdChofer),
                NombreChofer = lector.GetString(ordinalNombreChofer),
                CedulaChofer = lector.GetString(ordinalCedulaChofer),
                NumeroLicencia = lector.GetString(ordinalNumeroLicencia),

                IdAutobus = lector.GetInt32(ordinalIdAutobus),
                MarcaAutobus = lector.GetString(ordinalMarcaAutobus),
                ModeloAutobus = lector.GetString(ordinalModeloAutobus),
                PlacaAutobus = lector.GetString(ordinalPlacaAutobus),

                IdRuta = lector.GetInt32(ordinalIdRuta),
                CodigoRuta = lector.GetString(ordinalCodigoRuta),
                NombreRuta = lector.GetString(ordinalNombreRuta),
                Origen = lector.GetString(ordinalOrigen),
                Destino = lector.GetString(ordinalDestino),

                IdUsuario = lector.GetInt32(ordinalIdUsuario),
                NombreUsuario = lector.GetString(ordinalNombreUsuario),
                NombreUsuarioCompleto =
                    lector.GetString(ordinalNombreUsuarioCompleto),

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