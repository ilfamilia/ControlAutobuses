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
    public class AutobusRepositorio : IAutobusRepositorio
    {
        public int Insertar(Autobus autobus)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Autobus_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                AgregarParametrosDatos(comando, autobus);

                conexion.Open();

                return (int)comando.ExecuteScalar();
            }
        }

        public void Actualizar(Autobus autobus)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Autobus_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAutobus", SqlDbType.Int)
                    .Value = autobus.IdAutobus;

                AgregarParametrosDatos(comando, autobus);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void CambiarEstadoOperativo(int idAutobus, string estado)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Autobus_CambiarEstadoOperativo", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAutobus", SqlDbType.Int)
                    .Value = idAutobus;

                comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20)
                    .Value = estado;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void CambiarEstadoActivo(int idAutobus, bool estaActivo)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Autobus_CambiarEstadoActivo", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAutobus", SqlDbType.Int)
                    .Value = idAutobus;

                comando.Parameters.Add("@EstaActivo", SqlDbType.Bit)
                    .Value = estaActivo;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public Autobus ObtenerPorId(int idAutobus)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Autobus_ObtenerPorId", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdAutobus", SqlDbType.Int)
                    .Value = idAutobus;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return AutobusMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }

        public List<Autobus> Listar()
        {
            List<Autobus> autobuses = new List<Autobus>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Autobus_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        autobuses.Add(AutobusMapeador.Mapear(lector));
                    }
                }
            }

            return autobuses;
        }

        public List<Autobus> Buscar(string busqueda)
        {
            List<Autobus> autobuses = new List<Autobus>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Autobus_Buscar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100)
                    .Value = (object)busqueda ?? DBNull.Value;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        autobuses.Add(AutobusMapeador.Mapear(lector));
                    }
                }
            }

            return autobuses;
        }

        public List<Autobus> ListarDisponibles()
        {
            List<Autobus> autobuses = new List<Autobus>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Autobus_ListarDisponibles", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        autobuses.Add(AutobusMapeador.MapearDisponible(lector));
                    }
                }
            }

            return autobuses;
        }

        public bool ExistePlaca(string placa, int? idAutobusExcluir = null)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Autobus_ExistePlaca", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@Placa", SqlDbType.VarChar, 15)
                    .Value = placa;

                comando.Parameters.Add("@IdAutobusExcluir", SqlDbType.Int)
                    .Value = (object)idAutobusExcluir ?? DBNull.Value;

                conexion.Open();

                return (bool)comando.ExecuteScalar();
            }
        }

        public bool ExisteNumeroChasis(
            string numeroChasis,
            int? idAutobusExcluir = null)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Autobus_ExisteNumeroChasis", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@NumeroChasis", SqlDbType.VarChar, 50)
                    .Value = numeroChasis;

                comando.Parameters.Add("@IdAutobusExcluir", SqlDbType.Int)
                    .Value = (object)idAutobusExcluir ?? DBNull.Value;

                conexion.Open();

                return (bool)comando.ExecuteScalar();
            }
        }

        private static void AgregarParametrosDatos(
            SqlCommand comando,
            Autobus autobus)
        {
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50)
                .Value = autobus.Marca;

            comando.Parameters.Add("@Modelo", SqlDbType.NVarChar, 50)
                .Value = autobus.Modelo;

            comando.Parameters.Add("@Placa", SqlDbType.VarChar, 15)
                .Value = autobus.Placa;

            comando.Parameters.Add("@Color", SqlDbType.NVarChar, 30)
                .Value = autobus.Color;

            comando.Parameters.Add("@Anio", SqlDbType.SmallInt)
                .Value = autobus.Anio;

            comando.Parameters.Add("@NumeroChasis", SqlDbType.VarChar, 50)
                .Value = autobus.NumeroChasis;

            comando.Parameters.Add("@CapacidadPasajeros", SqlDbType.SmallInt)
                .Value = autobus.CapacidadPasajeros;

            comando.Parameters.Add("@FechaAdquisicion", SqlDbType.Date)
                .Value = (object)autobus.FechaAdquisicion ?? DBNull.Value;

            SqlParameter parametroKilometraje =
                comando.Parameters.Add("@Kilometraje", SqlDbType.Decimal);

            parametroKilometraje.Precision = 10;
            parametroKilometraje.Scale = 1;
            parametroKilometraje.Value = autobus.Kilometraje;

            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20)
                .Value = autobus.Estado;
        }
    }
}