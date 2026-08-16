using System;

namespace ControlAutobuses.Entidades.DTOs
{
    public class AsignacionListadoDto
    {
        public int IdAsignacion { get; set; }

        public int IdChofer { get; set; }
        public string NombreChofer { get; set; }

        public int IdAutobus { get; set; }
        public string Autobus { get; set; }
        public string PlacaAutobus { get; set; }

        public int IdRuta { get; set; }
        public string CodigoRuta { get; set; }
        public string NombreRuta { get; set; }

        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }

        public DateTime FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}