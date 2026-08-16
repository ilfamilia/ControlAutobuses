using System;

namespace ControlAutobuses.Entidades.DTOs
{
    public class HistorialAsignacionRecienteDto
    {
        public int IdHistorialAsignacion { get; set; }
        public int IdAsignacion { get; set; }

        public string EstadoAnterior { get; set; }
        public string EstadoNuevo { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaCambio { get; set; }

        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreUsuarioCompleto { get; set; }

        public int IdChofer { get; set; }
        public string NombreChofer { get; set; }

        public int IdAutobus { get; set; }
        public string PlacaAutobus { get; set; }
        public string Autobus { get; set; }

        public int IdRuta { get; set; }
        public string CodigoRuta { get; set; }
        public string NombreRuta { get; set; }
    }
}