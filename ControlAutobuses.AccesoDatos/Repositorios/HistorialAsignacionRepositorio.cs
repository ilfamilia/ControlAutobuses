using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.AccesoDatos.Infraestructura;
using ControlAutobuses.AccesoDatos.Mapeadores;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Repositorios
{
    public class HistorialAsignacionRepositorio
    : IHistorialAsignacionRepositorio
    {
        public List<HistorialAsignacionDto> ListarPorAsignacion(
            int idAsignacion)
        {
            List<HistorialAsignacionDto> historial =
                new List<HistorialAsignacionDto>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_HistorialAsignacion_ListarPorAsignacion",
                conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAsignacion", SqlDbType.Int)
                    .Value = idAsignacion;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        historial.Add(
                            HistorialAsignacionMapeador.Mapear(lector));
                    }
                }
            }

            return historial;
        }

        public List<HistorialAsignacionRecienteDto> ListarRecientes(
            int cantidad = 20)
        {
            List<HistorialAsignacionRecienteDto> historial =
                new List<HistorialAsignacionRecienteDto>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_HistorialAsignacion_ListarRecientes",
                conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@Cantidad", SqlDbType.Int)
                    .Value = cantidad;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        historial.Add(
                            HistorialAsignacionRecienteMapeador.Mapear(lector));
                    }
                }
            }

            return historial;
        }
    }
}