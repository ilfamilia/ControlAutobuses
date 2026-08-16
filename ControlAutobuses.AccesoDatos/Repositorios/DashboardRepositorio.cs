using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.AccesoDatos.Infraestructura;
using ControlAutobuses.AccesoDatos.Mapeadores;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Repositorios
{
    public class DashboardRepositorio : IDashboardRepositorio
    {
        public DashboardContadoresDto ObtenerContadores()
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Dashboard_ObtenerContadores", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return DashboardContadoresMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }

        public List<DashboardAsignacionRecienteDto> ListarAsignacionesRecientes(
            int cantidad = 5)
        {
            List<DashboardAsignacionRecienteDto> asignaciones =
                new List<DashboardAsignacionRecienteDto>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Dashboard_ListarAsignacionesRecientes",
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
                        asignaciones.Add(
                            DashboardAsignacionRecienteMapeador.Mapear(lector));
                    }
                }
            }

            return asignaciones;
        }

        public List<DashboardAutobusNoDisponibleDto>
            ListarAutobusesNoDisponibles()
        {
            List<DashboardAutobusNoDisponibleDto> autobuses =
                new List<DashboardAutobusNoDisponibleDto>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Dashboard_ListarAutobusesNoDisponibles",
                    conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        autobuses.Add(
                            DashboardAutobusNoDisponibleMapeador.Mapear(lector));
                    }
                }
            }

            return autobuses;
        }
    }
}