using System;

namespace ControlAutobuses.Entidades.Entidades
{
    public class Ruta
    {
        public int IdRuta { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string Descripcion { get; set; }
        public decimal? DistanciaKm { get; set; }
        public short? DuracionEstimadaMinutos { get; set; }
        public bool EstaActiva { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}