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

        public UsuarioServicio(
            IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio
                ?? throw new ArgumentNullException(
                    nameof(usuarioRepositorio));
        }

        public CredencialTemporalDto Insertar(
            Usuario usuario)
        {
            ValidarUsuario(usuario);

            string contrasenaTemporal =
                ContrasenaTemporal.Generar();

            usuario.ContrasenaHash =
                ContrasenaHash.Generar(
                    contrasenaTemporal);

            usuario.DebeCambiarContrasena = true;

            int idUsuario =
                _usuarioRepositorio.Insertar(usuario);

            return new CredencialTemporalDto
            {
                IdUsuario = idUsuario,
                ContrasenaTemporal =
                    contrasenaTemporal
            };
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

        public void CambiarMiContrasena(
            int idUsuario,
            string contrasenaActual,
            string nuevaContrasena)
        {
            ValidarIdUsuario(idUsuario);
            ValidarContrasena(contrasenaActual);
            ValidarContrasena(nuevaContrasena);

            UsuarioCredencialesDto usuario =
                ObtenerCredenciales(idUsuario);

            if (usuario.DebeCambiarContrasena)
            {
                throw new ExcepcionNegocio(
                    "Debe completar el cambio obligatorio de contraseña.");
            }

            if (!ContrasenaHash.Verificar(
                contrasenaActual,
                usuario.ContrasenaHash))
            {
                throw new ExcepcionNegocio(
                    "La contraseña actual es incorrecta.");
            }

            if (ContrasenaHash.Verificar(
                nuevaContrasena,
                usuario.ContrasenaHash))
            {
                throw new ExcepcionNegocio(
                    "La nueva contraseña debe ser diferente de la contraseña actual.");
            }

            string nuevoHash =
                ContrasenaHash.Generar(
                    nuevaContrasena);

            _usuarioRepositorio.CambiarContrasena(
                idUsuario,
                nuevoHash);
        }

        public void CambiarContrasenaObligatoria(
            int idUsuario,
            string nuevaContrasena)
        {
            ValidarIdUsuario(idUsuario);
            ValidarContrasena(nuevaContrasena);

            UsuarioCredencialesDto usuario =
                ObtenerCredenciales(idUsuario);

            if (!usuario.DebeCambiarContrasena)
            {
                throw new ExcepcionNegocio(
                    "El usuario no tiene un cambio obligatorio de contraseña pendiente.");
            }

            if (ContrasenaHash.Verificar(
                nuevaContrasena,
                usuario.ContrasenaHash))
            {
                throw new ExcepcionNegocio(
                    "La nueva contraseña debe ser diferente de la contraseña temporal.");
            }

            string nuevoHash =
                ContrasenaHash.Generar(
                    nuevaContrasena);

            _usuarioRepositorio.CambiarContrasena(
                idUsuario,
                nuevoHash);
        }

        public CredencialTemporalDto RestablecerContrasena(
            int idUsuario)
        {
            ValidarIdUsuario(idUsuario);

            ObtenerCredenciales(idUsuario);

            string contrasenaTemporal =
                ContrasenaTemporal.Generar();

            string hashTemporal =
                ContrasenaHash.Generar(
                    contrasenaTemporal);

            _usuarioRepositorio.RestablecerContrasena(
                idUsuario,
                hashTemporal);

            return new CredencialTemporalDto
            {
                IdUsuario = idUsuario,
                ContrasenaTemporal =
                    contrasenaTemporal
            };
        }

        public UsuarioListadoDto ObtenerPorId(
            int idUsuario)
        {
            ValidarIdUsuario(idUsuario);

            return _usuarioRepositorio.ObtenerPorId(
                idUsuario);
        }

        public List<UsuarioListadoDto> Listar()
        {
            return _usuarioRepositorio.Listar();
        }

        public UsuarioAutenticacionDto Autenticar(
            string nombreUsuario,
            string contrasena)
        {
            nombreUsuario =
                nombreUsuario?.Trim();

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
                _usuarioRepositorio
                    .ObtenerPorNombreUsuario(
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

            _usuarioRepositorio
                .ActualizarUltimoAcceso(
                    usuario.IdUsuario);

            return new UsuarioAutenticacionDto
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario =
                    usuario.NombreUsuario,
                NombreCompleto =
                    usuario.NombreCompleto,
                IdRol = usuario.IdRol,
                NombreRol = usuario.NombreRol,
                EstaActivo = usuario.EstaActivo,
                DebeCambiarContrasena =
                    usuario.DebeCambiarContrasena
            };
        }

        public bool ExisteAlgunUsuario()
        {
            return _usuarioRepositorio.ExisteAlgunUsuario();
        }

        public CredencialTemporalDto CrearAdministradorInicial(
            string nombreUsuario,
            string nombreCompleto)
        {
            nombreUsuario = nombreUsuario?.Trim();
            nombreCompleto = nombreCompleto?.Trim();

            ValidarDatosAdministradorInicial(
                nombreUsuario,
                nombreCompleto);

            if (_usuarioRepositorio.ExisteAlgunUsuario())
            {
                throw new ExcepcionNegocio(
                    "La configuración inicial ya fue completada.");
            }

            string contrasenaTemporal =
                ContrasenaTemporal.Generar();

            string contrasenaHash =
                ContrasenaHash.Generar(
                    contrasenaTemporal);

            Usuario usuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                NombreCompleto = nombreCompleto,
                ContrasenaHash = contrasenaHash,
                EstaActivo = true,
                DebeCambiarContrasena = true
            };

            int idUsuario =
                _usuarioRepositorio
                    .CrearAdministradorInicial(usuario);

            return new CredencialTemporalDto
            {
                IdUsuario = idUsuario,
                ContrasenaTemporal =
                    contrasenaTemporal
            };
        }

        private UsuarioCredencialesDto ObtenerCredenciales(
            int idUsuario)
        {
            UsuarioCredencialesDto usuario =
                _usuarioRepositorio
                    .ObtenerCredencialesPorId(
                        idUsuario);

            if (usuario == null)
            {
                throw new ExcepcionNegocio(
                    "El usuario especificado no existe.");
            }

            return usuario;
        }

        private static void ValidarUsuario(
            Usuario usuario)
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

        private static void ValidarDatosAdministradorInicial(
            string nombreUsuario,
            string nombreCompleto)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                throw new ExcepcionNegocio(
                    "El nombre de usuario es obligatorio.");
            }

            if (nombreUsuario.Length > 50)
            {
                throw new ExcepcionNegocio(
                    "El nombre de usuario no puede exceder los 50 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(nombreCompleto))
            {
                throw new ExcepcionNegocio(
                    "El nombre completo es obligatorio.");
            }

            if (nombreCompleto.Length > 120)
            {
                throw new ExcepcionNegocio(
                    "El nombre completo no puede exceder los 120 caracteres.");
            }
        }

        private static void ValidarContrasena(
            string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena))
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

        private static void ValidarIdUsuario(
            int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del usuario debe ser mayor que cero.");
            }
        }
    }
}