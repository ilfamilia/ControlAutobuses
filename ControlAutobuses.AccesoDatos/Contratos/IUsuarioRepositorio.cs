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

        UsuarioListadoDto ObtenerPorId(int idUsuario);

        List<UsuarioListadoDto> Listar();

        UsuarioAutenticacionDto ObtenerPorNombreUsuario(string nombreUsuario);

        void ActualizarUltimoAcceso(int idUsuario);
    }
}