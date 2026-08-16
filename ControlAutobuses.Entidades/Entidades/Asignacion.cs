using System;

namespace ControlAutobuses.Entidades.Entidades
{
    public class Asignacion
    {
        public int IdAsignacion { get; set; }
        public int IdChofer { get; set; }
        public int IdAutobus { get; set; }
        public int IdRuta { get; set; }
        public int IdUsuario { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}