using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.AccesoDatos.Infraestructura;
using ControlAutobuses.AccesoDatos.Mapeadores;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Repositorios
{
    public class RolRepositorio : IRolRepositorio
    {
        public List<Rol> Listar()
        {
            List<Rol> roles = new List<Rol>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Rol_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        roles.Add(RolMapeador.Mapear(lector));
                    }
                }
            }

            return roles;
        }

        public Rol ObtenerPorId(int idRol)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand("sp_Rol_ObtenerPorId", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@IdRol", SqlDbType.Int).Value = idRol;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return RolMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }
    }
}