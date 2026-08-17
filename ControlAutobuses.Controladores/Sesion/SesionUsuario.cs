using ControlAutobuses.Entidades.DTOs;
using System;

namespace ControlAutobuses.Controladores.Sesion
{
    public class SesionUsuario
    {
        public UsuarioAutenticacionDto UsuarioActual { get; private set; }

        public bool HaySesionActiva
        {
            get
            {
                return UsuarioActual != null;
            }
        }

        public void Iniciar(UsuarioAutenticacionDto usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            UsuarioActual = usuario;
        }

        public void CompletarCambioContrasena()
        {
            if (UsuarioActual == null)
            {
                throw new InvalidOperationException(
                    "No existe una sesión de usuario activa.");
            }

            UsuarioActual.DebeCambiarContrasena = false;
        }

        public void Cerrar()
        {
            UsuarioActual = null;
        }
    }
}