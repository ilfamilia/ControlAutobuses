namespace ControlAutobuses.Entidades.DTOs
{
    public class DashboardContadoresDto
    {
        public int TotalChoferes { get; set; }
        public int ChoferesDisponibles { get; set; }
        public int TotalAutobuses { get; set; }
        public int AutobusesDisponibles { get; set; }
        public int TotalRutas { get; set; }
        public int RutasDisponibles { get; set; }
        public int AsignacionesActivas { get; set; }
    }
}