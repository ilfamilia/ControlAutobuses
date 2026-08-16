using System;
using System.Collections.Generic;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.LogicaNegocio.Seguridad;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class UsuarioServicio
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioServicio(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio
                ?? throw new ArgumentNullException(nameof(usuarioRepositorio));
        }

        public int Insertar(Usuario usuario, string contrasena)
        {
            ValidarUsuario(usuario);
            ValidarContrasena(contrasena);

            usuario.ContrasenaHash = ContrasenaHash.Generar(contrasena);

            return _usuarioRepositorio.Insertar(usuario);
        }

        public void Actualizar(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos del usuario.");
            }

            ValidarIdUsuario(usuario.IdUsuario);
            ValidarUsuario(usuario);

            _usuarioRepositorio.Actualizar(usuario);
        }

        public void CambiarEstado(
            int idUsuario,
            bool estaActivo)
        {
            ValidarIdUsuario(idUsuario);

            _usuarioRepositorio.CambiarEstado(
                idUsuario,
                estaActivo);
        }

        public void CambiarContrasena(
            int idUsuario,
            string nuevaContrasena)
        {
            ValidarIdUsuario(idUsuario);
            ValidarContrasena(nuevaContrasena);

            string hash =
                ContrasenaHash.Generar(nuevaContrasena);

            _usuarioRepositorio.CambiarContrasena(
                idUsuario,
                hash);
        }

        public UsuarioListadoDto ObtenerPorId(int idUsuario)
        {
            ValidarIdUsuario(idUsuario);

            return _usuarioRepositorio.ObtenerPorId(idUsuario);
        }

        public List<UsuarioListadoDto> Listar()
        {
            return _usuarioRepositorio.Listar();
        }

        public UsuarioAutenticacionDto Autenticar(
            string nombreUsuario,
            string contrasena)
        {
            nombreUsuario = nombreUsuario?.Trim();

            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrEmpty(contrasena))
            {
                throw new ExcepcionNegocio(
                    "El nombre de usuario o la contraseña son incorrectos.");
            }

            if (nombreUsuario.Length > 50)
            {
                throw new ExcepcionNegocio(
                    "El nombre de usuario o la contraseña son incorrectos.");
            }

            UsuarioCredencialesDto usuario =
                _usuarioRepositorio.ObtenerPorNombreUsuario(
                    nombreUsuario);

            if (usuario == null ||
                !ContrasenaHash.Verificar(
                    contrasena,
                    usuario.ContrasenaHash))
            {
                throw new ExcepcionNegocio(
                    "El nombre de usuario o la contraseña son incorrectos.");
            }

            if (!usuario.EstaActivo)
            {
                throw new ExcepcionNegocio(
                    "El usuario se encuentra inactivo.");
            }

            _usuarioRepositorio.ActualizarUltimoAcceso(
                usuario.IdUsuario);

            return new UsuarioAutenticacionDto
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                IdRol = usuario.IdRol,
                NombreRol = usuario.NombreRol,
                EstaActivo = usuario.EstaActivo
            };
        }

        private static void ValidarUsuario(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos del usuario.");
            }

            usuario.NombreUsuario =
                usuario.NombreUsuario?.Trim();

            usuario.NombreCompleto =
                usuario.NombreCompleto?.Trim();

            if (string.IsNullOrWhiteSpace(
                usuario.NombreUsuario))
            {
                throw new ExcepcionNegocio(
                    "El nombre de usuario es obligatorio.");
            }

            if (usuario.NombreUsuario.Length > 50)
            {
                throw new ExcepcionNegocio(
                    "El nombre de usuario no puede exceder los 50 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(
                usuario.NombreCompleto))
            {
                throw new ExcepcionNegocio(
                    "El nombre completo es obligatorio.");
            }

            if (usuario.NombreCompleto.Length > 120)
            {
                throw new ExcepcionNegocio(
                    "El nombre completo no puede exceder los 120 caracteres.");
            }

            if (usuario.IdRol <= 0)
            {
                throw new ExcepcionNegocio(
                    "Debe seleccionar un rol válido.");
            }
        }

        private static void ValidarContrasena(
            string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
            {
                throw new ExcepcionNegocio(
                    "La contraseña es obligatoria.");
            }

            if (contrasena.Length < 8)
            {
                throw new ExcepcionNegocio(
                    "La contraseña debe contener al menos 8 caracteres.");
            }

            if (contrasena.Length > 128)
            {
                throw new ExcepcionNegocio(
                    "La contraseña no puede exceder los 128 caracteres.");
            }
        }

        private static void ValidarIdUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del usuario debe ser mayor que cero.");
            }
        }
    }
}