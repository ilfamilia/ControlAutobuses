using System;

namespace ControlAutobuses.Entidades.DTOs
{
    public class HistorialAsignacionDto
    {
        public int IdHistorialAsignacion { get; set; }
        public int IdAsignacion { get; set; }

        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreCompleto { get; set; }

        public string EstadoAnterior { get; set; }
        public string EstadoNuevo { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaCambio { get; set; }
    }
}