namespace ControlAutobuses.Entidades.DTOs
{
    public class UsuarioCredencialesDto
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string ContrasenaHash { get; set; }
        public string NombreCompleto { get; set; }
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        public bool EstaActivo { get; set; }
        public bool DebeCambiarContrasena { get; set; }
    }
}