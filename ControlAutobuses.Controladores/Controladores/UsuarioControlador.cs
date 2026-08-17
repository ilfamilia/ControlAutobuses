using ControlAutobuses.Controladores.Seguridad;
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
        private readonly AutorizacionUsuario _autorizacion;

        public UsuarioControlador(
            UsuarioServicio usuarioServicio,
            SesionUsuario sesionUsuario,
            AutorizacionUsuario autorizacion)
        {
            _usuarioServicio = usuarioServicio
                ?? throw new ArgumentNullException(
                    nameof(usuarioServicio));

            _sesionUsuario = sesionUsuario
                ?? throw new ArgumentNullException(
                    nameof(sesionUsuario));

            _autorizacion = autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));
        }

        public CredencialTemporalDto Insertar(
            Usuario usuario)
        {
            _autorizacion.ExigirPermiso(
                Permiso.AdministrarUsuarios);

            return _usuarioServicio.Insertar(usuario);
        }

        public void Actualizar(
            Usuario usuario)
        {
            _autorizacion.ExigirPermiso(
                Permiso.AdministrarUsuarios);

            if (usuario != null &&
                usuario.IdUsuario ==
                _sesionUsuario.UsuarioActual.IdUsuario &&
                usuario.IdRol !=
                _sesionUsuario.UsuarioActual.IdRol)
            {
                throw new UnauthorizedAccessException(
                    "No puede cambiar su propio rol.");
            }

            _usuarioServicio.Actualizar(usuario);
        }

        public void CambiarEstado(
            int idUsuario,
            bool estaActivo)
        {
            _autorizacion.ExigirPermiso(
                Permiso.AdministrarUsuarios);

            if (idUsuario ==
                _sesionUsuario.UsuarioActual.IdUsuario)
            {
                throw new UnauthorizedAccessException(
                    "No puede cambiar el estado de su propia cuenta.");
            }

            _usuarioServicio.CambiarEstado(
                idUsuario,
                estaActivo);
        }

        public void CambiarMiContrasena(
            string contrasenaActual,
            string nuevaContrasena)
        {
            ValidarSesionActiva();

            _usuarioServicio.CambiarMiContrasena(
                _sesionUsuario.UsuarioActual.IdUsuario,
                contrasenaActual,
                nuevaContrasena);
        }

        public void CambiarContrasenaObligatoria(
            string nuevaContrasena)
        {
            ValidarSesionActiva();

            _usuarioServicio.CambiarContrasenaObligatoria(
                _sesionUsuario.UsuarioActual.IdUsuario,
                nuevaContrasena);

            _sesionUsuario.CompletarCambioContrasena();
        }

        public CredencialTemporalDto RestablecerContrasena(
            int idUsuario)
        {
            _autorizacion.ExigirPermiso(
                Permiso.AdministrarUsuarios);

            if (idUsuario ==
                _sesionUsuario.UsuarioActual.IdUsuario)
            {
                throw new UnauthorizedAccessException(
                    "No puede restablecer la contraseña de su propia cuenta.");
            }

            return _usuarioServicio.RestablecerContrasena(
                idUsuario);
        }

        public UsuarioListadoDto ObtenerPorId(
            int idUsuario)
        {
            _autorizacion.ExigirPermiso(
                Permiso.AdministrarUsuarios);

            return _usuarioServicio.ObtenerPorId(
                idUsuario);
        }

        public List<UsuarioListadoDto> Listar()
        {
            _autorizacion.ExigirPermiso(
                Permiso.AdministrarUsuarios);

            return _usuarioServicio.Listar();
        }

        public bool ExisteAlgunUsuario()
        {
            return _usuarioServicio.ExisteAlgunUsuario();
        }

        public CredencialTemporalDto CrearAdministradorInicial(
            string nombreUsuario,
            string nombreCompleto)
        {
            return _usuarioServicio.CrearAdministradorInicial(
                nombreUsuario,
                nombreCompleto);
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

        private void ValidarSesionActiva()
        {
            if (!_sesionUsuario.HaySesionActiva)
            {
                throw new InvalidOperationException(
                    "No existe una sesión de usuario activa.");
            }
        }
    }
}