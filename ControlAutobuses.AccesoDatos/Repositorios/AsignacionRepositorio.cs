using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.AccesoDatos.Infraestructura;
using ControlAutobuses.AccesoDatos.Mapeadores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Repositorios
{
    public class AsignacionRepositorio : IAsignacionRepositorio
    {
        public int Insertar(Asignacion asignacion)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Asignacion_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdChofer", SqlDbType.Int)
                    .Value = asignacion.IdChofer;

                comando.Parameters.Add("@IdAutobus", SqlDbType.Int)
                    .Value = asignacion.IdAutobus;

                comando.Parameters.Add("@IdRuta", SqlDbType.Int)
                    .Value = asignacion.IdRuta;

                comando.Parameters.Add("@IdUsuario", SqlDbType.Int)
                    .Value = asignacion.IdUsuario;

                comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500)
                    .Value = (object)asignacion.Observaciones ?? DBNull.Value;

                conexion.Open();

                return (int)comando.ExecuteScalar();
            }
        }

        public AsignacionDetalleDto ObtenerPorId(int idAsignacion)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Asignacion_ObtenerPorId", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAsignacion", SqlDbType.Int)
                    .Value = idAsignacion;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return AsignacionDetalleMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }

        public List<AsignacionListadoDto> Listar()
        {
            return EjecutarListado("sp_Asignacion_Listar");
        }

        public List<AsignacionListadoDto> ListarActivas()
        {
            return EjecutarListado("sp_Asignacion_ListarActivas");
        }

        public List<AsignacionListadoDto> ListarPorChofer(int idChofer)
        {
            return EjecutarListadoPorParametro(
                "sp_Asignacion_ListarPorChofer",
                "@IdChofer",
                idChofer);
        }

        public List<AsignacionListadoDto> ListarPorAutobus(int idAutobus)
        {
            return EjecutarListadoPorParametro(
                "sp_Asignacion_ListarPorAutobus",
                "@IdAutobus",
                idAutobus);
        }

        public List<AsignacionListadoDto> ListarPorRuta(int idRuta)
        {
            return EjecutarListadoPorParametro(
                "sp_Asignacion_ListarPorRuta",
                "@IdRuta",
                idRuta);
        }

        public void Finalizar(
            int idAsignacion,
            int idUsuario,
            string observacion)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Asignacion_Finalizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAsignacion", SqlDbType.Int)
                    .Value = idAsignacion;

                comando.Parameters.Add("@IdUsuario", SqlDbType.Int)
                    .Value = idUsuario;

                comando.Parameters.Add("@Observacion", SqlDbType.NVarChar, 500)
                    .Value = (object)observacion ?? DBNull.Value;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Cancelar(
            int idAsignacion,
            int idUsuario,
            string observacion)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Asignacion_Cancelar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAsignacion", SqlDbType.Int)
                    .Value = idAsignacion;

                comando.Parameters.Add("@IdUsuario", SqlDbType.Int)
                    .Value = idUsuario;

                comando.Parameters.Add("@Observacion", SqlDbType.NVarChar, 500)
                    .Value = observacion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public AsignacionDisponibilidadDto ValidarDisponibilidad(
            int idChofer,
            int idAutobus,
            int idRuta)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Asignacion_ValidarDisponibilidad", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdChofer", SqlDbType.Int)
                    .Value = idChofer;

                comando.Parameters.Add("@IdAutobus", SqlDbType.Int)
                    .Value = idAutobus;

                comando.Parameters.Add("@IdRuta", SqlDbType.Int)
                    .Value = idRuta;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return AsignacionDisponibilidadMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }

        private static List<AsignacionListadoDto> EjecutarListado(
            string procedimiento)
        {
            List<AsignacionListadoDto> asignaciones =
                new List<AsignacionListadoDto>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(procedimiento, conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        asignaciones.Add(
                            AsignacionListadoMapeador.Mapear(lector));
                    }
                }
            }

            return asignaciones;
        }

        private static List<AsignacionListadoDto> EjecutarListadoPorParametro(
            string procedimiento,
            string nombreParametro,
            int valorParametro)
        {
            List<AsignacionListadoDto> asignaciones =
                new List<AsignacionListadoDto>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(procedimiento, conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(nombreParametro, SqlDbType.Int)
                    .Value = valorParametro;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        asignaciones.Add(
                            AsignacionListadoMapeador.Mapear(lector));
                    }
                }
            }

            return asignaciones;
        }
    }
}