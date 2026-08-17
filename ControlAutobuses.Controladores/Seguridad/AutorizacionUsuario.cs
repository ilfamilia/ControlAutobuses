using ControlAutobuses.Controladores.Sesion;
using System;

namespace ControlAutobuses.Controladores.Seguridad
{
    public class AutorizacionUsuario
    {
        private const string RolAdministrador = "Administrador";
        private const string RolOperador = "Operador";

        private readonly SesionUsuario _sesionUsuario;

        public AutorizacionUsuario(
            SesionUsuario sesionUsuario)
        {
            _sesionUsuario = sesionUsuario
                ?? throw new ArgumentNullException(
                    nameof(sesionUsuario));
        }

        public bool TienePermiso(
            Permiso permiso)
        {
            if (!_sesionUsuario.HaySesionActiva)
            {
                return false;
            }

            if (_sesionUsuario.UsuarioActual
                .DebeCambiarContrasena)
            {
                return false;
            }

            string nombreRol =
                _sesionUsuario.UsuarioActual.NombreRol;

            if (string.Equals(
                nombreRol,
                RolAdministrador,
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(
                nombreRol,
                RolOperador,
                StringComparison.OrdinalIgnoreCase))
            {
                return TienePermisoOperador(
                    permiso);
            }

            return false;
        }

        public void ExigirPermiso(
            Permiso permiso)
        {
            if (!_sesionUsuario.HaySesionActiva)
            {
                throw new InvalidOperationException(
                    "No existe una sesión de usuario activa.");
            }

            if (_sesionUsuario.UsuarioActual
                .DebeCambiarContrasena)
            {
                throw new UnauthorizedAccessException(
                    "Debe completar el cambio obligatorio de contraseña antes de continuar.");
            }

            if (!TienePermiso(permiso))
            {
                throw new UnauthorizedAccessException(
                    "No tiene permisos para realizar esta operación.");
            }
        }

        private static bool TienePermisoOperador(
            Permiso permiso)
        {
            switch (permiso)
            {
                case Permiso.VerDashboard:
                case Permiso.VerAsignaciones:
                case Permiso.CrearAsignacion:
                case Permiso.FinalizarAsignacion:
                case Permiso.VerHistorialAsignacion:
                case Permiso.VerChoferes:
                case Permiso.VerAutobuses:
                case Permiso.CambiarEstadoOperativoAutobus:
                case Permiso.VerRutas:
                    return true;

                default:
                    return false;
            }
        }
    }
}