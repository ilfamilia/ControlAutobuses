using System;

namespace ControlAutobuses.Entidades.DTOs
{
    public class DashboardAsignacionRecienteDto
    {
        public int IdAsignacion { get; set; }
        public string NombreChofer { get; set; }
        public string PlacaAutobus { get; set; }
        public string CodigoRuta { get; set; }
        public string NombreRuta { get; set; }
        public string Estado { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
    }
}