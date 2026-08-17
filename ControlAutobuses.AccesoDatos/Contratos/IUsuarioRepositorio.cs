using System.Collections.Generic;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IUsuarioRepositorio
    {
        int Insertar(Usuario usuario);

        void Actualizar(Usuario usuario);

        void CambiarEstado(int idUsuario, bool estaActivo);

        void CambiarContrasena(int idUsuario, string contrasenaHash);

        void RestablecerContrasena(int idUsuario, string contrasenaHash);

        UsuarioListadoDto ObtenerPorId(int idUsuario);

        List<UsuarioListadoDto> Listar();

        UsuarioCredencialesDto ObtenerPorNombreUsuario(string nombreUsuario);

        UsuarioCredencialesDto ObtenerCredencialesPorId(int idUsuario);

        void ActualizarUltimoAcceso(int idUsuario);

        bool ExisteAlgunUsuario();

        int CrearAdministradorInicial(Usuario usuario);
    }
}