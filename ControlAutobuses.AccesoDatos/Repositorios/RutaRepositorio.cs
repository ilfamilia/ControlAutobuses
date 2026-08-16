using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.AccesoDatos.Infraestructura;
using ControlAutobuses.AccesoDatos.Mapeadores;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Repositorios
{
    public class RutaRepositorio : IRutaRepositorio
    {
        public int Insertar(Ruta ruta)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Ruta_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                AgregarParametrosDatos(comando, ruta);

                conexion.Open();

                return (int)comando.ExecuteScalar();
            }
        }

        public void Actualizar(Ruta ruta)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Ruta_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdRuta", SqlDbType.Int)
                    .Value = ruta.IdRuta;

                AgregarParametrosDatos(comando, ruta);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void CambiarEstado(int idRuta, bool estaActiva)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Ruta_CambiarEstado", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdRuta", SqlDbType.Int)
                    .Value = idRuta;

                comando.Parameters.Add("@EstaActiva", SqlDbType.Bit)
                    .Value = estaActiva;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public Ruta ObtenerPorId(int idRuta)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Ruta_ObtenerPorId", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdRuta", SqlDbType.Int)
                    .Value = idRuta;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return RutaMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }

        public List<Ruta> Listar()
        {
            List<Ruta> rutas = new List<Ruta>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Ruta_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        rutas.Add(RutaMapeador.Mapear(lector));
                    }
                }
            }

            return rutas;
        }

        public List<Ruta> Buscar(string busqueda)
        {
            List<Ruta> rutas = new List<Ruta>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Ruta_Buscar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100)
                    .Value = (object)busqueda ?? DBNull.Value;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        rutas.Add(RutaMapeador.Mapear(lector));
                    }
                }
            }

            return rutas;
        }

        public List<Ruta> ListarDisponibles()
        {
            List<Ruta> rutas = new List<Ruta>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Ruta_ListarDisponibles", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        rutas.Add(RutaMapeador.MapearDisponible(lector));
                    }
                }
            }

            return rutas;
        }

        public bool ExisteCodigo(string codigo, int? idRutaExcluir = null)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Ruta_ExisteCodigo", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@Codigo", SqlDbType.VarChar, 20)
                    .Value = codigo;

                comando.Parameters.Add("@IdRutaExcluir", SqlDbType.Int)
                    .Value = (object)idRutaExcluir ?? DBNull.Value;

                conexion.Open();

                return (bool)comando.ExecuteScalar();
            }
        }

        private static void AgregarParametrosDatos(
            SqlCommand comando,
            Ruta ruta)
        {
            comando.Parameters.Add("@Codigo", SqlDbType.VarChar, 20)
                .Value = ruta.Codigo;

            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100)
                .Value = ruta.Nombre;

            comando.Parameters.Add("@Origen", SqlDbType.NVarChar, 100)
                .Value = ruta.Origen;

            comando.Parameters.Add("@Destino", SqlDbType.NVarChar, 100)
                .Value = ruta.Destino;

            comando.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250)
                .Value = (object)ruta.Descripcion ?? DBNull.Value;

            SqlParameter parametroDistancia =
                comando.Parameters.Add("@DistanciaKm", SqlDbType.Decimal);

            parametroDistancia.Precision = 8;
            parametroDistancia.Scale = 2;
            parametroDistancia.Value =
                (object)ruta.DistanciaKm ?? DBNull.Value;

            comando.Parameters.Add("@DuracionEstimadaMinutos", SqlDbType.SmallInt)
                .Value = (object)ruta.DuracionEstimadaMinutos ?? DBNull.Value;
        }
    }
}