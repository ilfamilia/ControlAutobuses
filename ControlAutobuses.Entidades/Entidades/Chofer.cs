using System;

namespace ControlAutobuses.Entidades.Entidades
{
    public class Chofer
    {
        public int IdChofer { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Cedula { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string NumeroLicencia { get; set; }
        public DateTime FechaVencimientoLicencia { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public bool EstaActivo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}