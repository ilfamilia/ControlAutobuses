using System;

namespace ControlAutobuses.Entidades.Entidades
{
    public class Autobus
    {
        public int IdAutobus { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Placa { get; set; }
        public string Color { get; set; }
        public short Anio { get; set; }
        public string NumeroChasis { get; set; }
        public short CapacidadPasajeros { get; set; }
        public DateTime? FechaAdquisicion { get; set; }
        public decimal Kilometraje { get; set; }
        public string Estado { get; set; }
        public bool EstaActivo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}