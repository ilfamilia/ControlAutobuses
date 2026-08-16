using System.Collections.Generic;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IDashboardRepositorio
    {
        DashboardContadoresDto ObtenerContadores();

        List<DashboardAsignacionRecienteDto> ListarAsignacionesRecientes(
            int cantidad = 5);

        List<DashboardAutobusNoDisponibleDto>
            ListarAutobusesNoDisponibles();
    }
}