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
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        public int Insertar(Usuario usuario)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Usuario_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@NombreUsuario",
                    SqlDbType.NVarChar,
                    50).Value = usuario.NombreUsuario;

                comando.Parameters.Add(
                    "@ContrasenaHash",
                    SqlDbType.VarChar,
                    255).Value = usuario.ContrasenaHash;

                comando.Parameters.Add(
                    "@NombreCompleto",
                    SqlDbType.NVarChar,
                    120).Value = usuario.NombreCompleto;

                comando.Parameters.Add(
                    "@IdRol",
                    SqlDbType.Int).Value = usuario.IdRol;

                conexion.Open();

                return (int)comando.ExecuteScalar();
            }
        }

        public void Actualizar(Usuario usuario)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Usuario_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int).Value = usuario.IdUsuario;

                comando.Parameters.Add(
                    "@NombreUsuario",
                    SqlDbType.NVarChar,
                    50).Value = usuario.NombreUsuario;

                comando.Parameters.Add(
                    "@NombreCompleto",
                    SqlDbType.NVarChar,
                    120).Value = usuario.NombreCompleto;

                comando.Parameters.Add(
                    "@IdRol",
                    SqlDbType.Int).Value = usuario.IdRol;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void CambiarEstado(
            int idUsuario,
            bool estaActivo)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Usuario_CambiarEstado", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int).Value = idUsuario;

                comando.Parameters.Add(
                    "@EstaActivo",
                    SqlDbType.Bit).Value = estaActivo;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void CambiarContrasena(
            int idUsuario,
            string contrasenaHash)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Usuario_CambiarContrasena", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int).Value = idUsuario;

                comando.Parameters.Add(
                    "@ContrasenaHash",
                    SqlDbType.VarChar,
                    255).Value = contrasenaHash;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void RestablecerContrasena(
            int idUsuario,
            string contrasenaHash)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Usuario_RestablecerContrasena",
                    conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int).Value = idUsuario;

                comando.Parameters.Add(
                    "@ContrasenaHash",
                    SqlDbType.VarChar,
                    255).Value = contrasenaHash;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public UsuarioListadoDto ObtenerPorId(int idUsuario)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Usuario_ObtenerPorId", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int).Value = idUsuario;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return UsuarioListadoMapeador.Mapear(lector);
                    }
                }
            }

            return null;
        }

        public List<UsuarioListadoDto> Listar()
        {
            List<UsuarioListadoDto> usuarios =
                new List<UsuarioListadoDto>();

            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand("sp_Usuario_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        usuarios.Add(
                            UsuarioListadoMapeador.Mapear(lector));
                    }
                }
            }

            return usuarios;
        }

        public UsuarioCredencialesDto ObtenerPorNombreUsuario(
            string nombreUsuario)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Usuario_ObtenerPorNombreUsuario",
                    conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@NombreUsuario",
                    SqlDbType.NVarChar,
                    50).Value = nombreUsuario;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return UsuarioAutenticacionMapeador.Mapear(
                            lector);
                    }
                }
            }

            return null;
        }

        public UsuarioCredencialesDto ObtenerCredencialesPorId(
            int idUsuario)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Usuario_ObtenerCredencialesPorId",
                    conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int).Value = idUsuario;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return UsuarioAutenticacionMapeador.Mapear(
                            lector);
                    }
                }
            }

            return null;
        }

        public void ActualizarUltimoAcceso(int idUsuario)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Usuario_ActualizarUltimoAcceso",
                    conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public bool ExisteAlgunUsuario()
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Usuario_ExisteAlguno",
                    conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                return (bool)comando.ExecuteScalar();
            }
        }

        public int CrearAdministradorInicial(
            Usuario usuario)
        {
            using (SqlConnection conexion = BaseDatosConexion.CrearConexion())
            using (SqlCommand comando =
                new SqlCommand(
                    "sp_Usuario_CrearAdministradorInicial",
                    conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@NombreUsuario",
                    SqlDbType.NVarChar,
                    50).Value = usuario.NombreUsuario;

                comando.Parameters.Add(
                    "@ContrasenaHash",
                    SqlDbType.VarChar,
                    255).Value = usuario.ContrasenaHash;

                comando.Parameters.Add(
                    "@NombreCompleto",
                    SqlDbType.NVarChar,
                    120).Value = usuario.NombreCompleto;

                conexion.Open();

                return (int)comando.ExecuteScalar();
            }
        }
    }
}