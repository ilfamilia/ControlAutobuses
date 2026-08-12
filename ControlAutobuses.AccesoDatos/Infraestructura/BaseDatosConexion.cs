using System;
using System.Configuration;
using System.Data.SqlClient;

namespace ControlAutobuses.AccesoDatos.Infraestructura
{
    public static class BaseDatosConexion
    {
        private const string NombreCadenaConexion = "ControlAutobusesDB";

        public static SqlConnection CrearConexion()
        {
            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings[NombreCadenaConexion];

            if (configuracion == null ||
                string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                throw new InvalidOperationException(
                    $"No se encontró la cadena de conexión '{NombreCadenaConexion}' en el archivo de configuración.");
            }

            return new SqlConnection(configuracion.ConnectionString);
        }
    }
}