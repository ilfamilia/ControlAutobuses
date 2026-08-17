using System;

namespace ControlAutobuses.Entidades.Entidades
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string ContrasenaHash { get; set; }
        public string NombreCompleto { get; set; }
        public int IdRol { get; set; }
        public bool EstaActivo { get; set; }
        public bool DebeCambiarContrasena { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaUltimoAcceso { get; set; }
    }
}