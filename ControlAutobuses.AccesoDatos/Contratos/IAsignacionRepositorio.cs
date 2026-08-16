using System.Collections.Generic;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IAsignacionRepositorio
    {
        int Insertar(Asignacion asignacion);

        AsignacionDetalleDto ObtenerPorId(int idAsignacion);

        List<AsignacionListadoDto> Listar();

        List<AsignacionListadoDto> ListarActivas();

        List<AsignacionListadoDto> ListarPorChofer(int idChofer);

        List<AsignacionListadoDto> ListarPorAutobus(int idAutobus);

        List<AsignacionListadoDto> ListarPorRuta(int idRuta);

        void Finalizar(
            int idAsignacion,
            int idUsuario,
            string observacion);

        void Cancelar(
            int idAsignacion,
            int idUsuario,
            string observacion);

        AsignacionDisponibilidadDto ValidarDisponibilidad(
            int idChofer,
            int idAutobus,
            int idRuta);
    }
}