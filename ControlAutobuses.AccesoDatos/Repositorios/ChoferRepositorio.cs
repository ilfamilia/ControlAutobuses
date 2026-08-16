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
    public class ChoferRepositorio : IChoferRepositorio
    {
        public int Insertar(Chofer chofer)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Chofer_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                AgregarParametrosDatos(comando, chofer);

                conexion.Open();

                return (int)comando.ExecuteScalar();
            }
        }

        public void Actualizar(Chofer chofer)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Chofer_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdChofer", SqlDbType.Int)
                    .Value = chofer.IdChofer;

                AgregarParametrosDatos(comando, chofer);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void CambiarEstado(int idChofer, bool estaActivo)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Chofer_CambiarEstado", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdChofer", SqlDbType.Int)
                    .Value = idChofer;

                comando.Parameters.Add("@EstaActivo", SqlDbType.Bit)
                    .Value = estaActivo;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public Chofer ObtenerPorId(int idChofer)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Chofer_ObtenerPorId", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdChofer", SqlDbType.Int)
                    .Value = idChofer;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return ChoferMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }

        public List<Chofer> Listar()
        {
            List<Chofer> choferes = new List<Chofer>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Chofer_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        choferes.Add(ChoferMapeador.Mapear(lector));
                    }
                }
            }

            return choferes;
        }

        public List<Chofer> Buscar(string busqueda)
        {
            List<Chofer> choferes = new List<Chofer>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Chofer_Buscar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100)
                    .Value = (object)busqueda ?? DBNull.Value;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        choferes.Add(ChoferMapeador.Mapear(lector));
                    }
                }
            }

            return choferes;
        }

        public List<Chofer> ListarDisponibles()
        {
            List<Chofer> choferes = new List<Chofer>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Chofer_ListarDisponibles", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        choferes.Add(ChoferMapeador.MapearDisponible(lector));
                    }
                }
            }

            return choferes;
        }

        public bool ExisteCedula(string cedula, int? idChoferExcluir = null)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Chofer_ExisteCedula", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@Cedula", SqlDbType.VarChar, 11)
                    .Value = cedula;

                comando.Parameters.Add("@IdChoferExcluir", SqlDbType.Int)
                    .Value = (object)idChoferExcluir ?? DBNull.Value;

                conexion.Open();

                return (bool)comando.ExecuteScalar();
            }
        }

        public bool ExisteNumeroLicencia(
            string numeroLicencia,
            int? idChoferExcluir = null)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Chofer_ExisteNumeroLicencia", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@NumeroLicencia", SqlDbType.VarChar, 30)
                    .Value = numeroLicencia;

                comando.Parameters.Add("@IdChoferExcluir", SqlDbType.Int)
                    .Value = (object)idChoferExcluir ?? DBNull.Value;

                conexion.Open();

                return (bool)comando.ExecuteScalar();
            }
        }

        private static void AgregarParametrosDatos(
            SqlCommand comando,
            Chofer chofer)
        {
            comando.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80)
                .Value = chofer.Nombres;

            comando.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 80)
                .Value = chofer.Apellidos;

            comando.Parameters.Add("@Cedula", SqlDbType.VarChar, 11)
                .Value = chofer.Cedula;

            comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date)
                .Value = chofer.FechaNacimiento;

            comando.Parameters.Add("@NumeroLicencia", SqlDbType.VarChar, 30)
                .Value = chofer.NumeroLicencia;

            comando.Parameters.Add("@FechaVencimientoLicencia", SqlDbType.Date)
                .Value = chofer.FechaVencimientoLicencia;

            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 20)
                .Value = (object)chofer.Telefono ?? DBNull.Value;

            comando.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200)
                .Value = (object)chofer.Direccion ?? DBNull.Value;
        }
    }
}