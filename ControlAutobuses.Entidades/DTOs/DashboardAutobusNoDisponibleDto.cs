namespace ControlAutobuses.Entidades.DTOs
{
    public class DashboardAutobusNoDisponibleDto
    {
        public int IdAutobus { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Placa { get; set; }
        public string Estado { get; set; }
        public string MotivoNoDisponibilidad { get; set; }
    }
}