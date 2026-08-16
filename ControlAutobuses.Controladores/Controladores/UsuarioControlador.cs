using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class UsuarioControlador
    {
        private readonly UsuarioServicio _usuarioServicio;
        private readonly SesionUsuario _sesionUsuario;

        public UsuarioControlador(
            UsuarioServicio usuarioServicio,
            SesionUsuario sesionUsuario)
        {
            _usuarioServicio = usuarioServicio
                ?? throw new ArgumentNullException(nameof(usuarioServicio));

            _sesionUsuario = sesionUsuario
                ?? throw new ArgumentNullException(nameof(sesionUsuario));
        }

        public int Insertar(
            Usuario usuario,
            string contrasena)
        {
            return _usuarioServicio.Insertar(
                usuario,
                contrasena);
        }

        public void Actualizar(Usuario usuario)
        {
            _usuarioServicio.Actualizar(usuario);
        }

        public void CambiarEstado(
            int idUsuario,
            bool estaActivo)
        {
            _usuarioServicio.CambiarEstado(
                idUsuario,
                estaActivo);
        }

        public void CambiarContrasena(
            int idUsuario,
            string nuevaContrasena)
        {
            _usuarioServicio.CambiarContrasena(
                idUsuario,
                nuevaContrasena);
        }

        public UsuarioListadoDto ObtenerPorId(int idUsuario)
        {
            return _usuarioServicio.ObtenerPorId(idUsuario);
        }

        public List<UsuarioListadoDto> Listar()
        {
            return _usuarioServicio.Listar();
        }

        public UsuarioAutenticacionDto Autenticar(
            string nombreUsuario,
            string contrasena)
        {
            UsuarioAutenticacionDto usuario =
                _usuarioServicio.Autenticar(
                    nombreUsuario,
                    contrasena);

            _sesionUsuario.Iniciar(usuario);

            return usuario;
        }

        public void CerrarSesion()
        {
            _sesionUsuario.Cerrar();
        }
    }
}