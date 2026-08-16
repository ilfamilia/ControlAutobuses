using System.Collections.Generic;
using ControlAutobuses.Entidades.DTOs;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IHistorialAsignacionRepositorio
    {
        List<HistorialAsignacionDto> ListarPorAsignacion(
            int idAsignacion);

        List<HistorialAsignacionRecienteDto> ListarRecientes(
            int cantidad = 20);
    }
}