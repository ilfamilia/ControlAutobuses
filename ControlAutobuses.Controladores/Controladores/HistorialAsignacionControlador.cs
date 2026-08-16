using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class HistorialAsignacionControlador
    {
        private readonly HistorialAsignacionServicio _historialAsignacionServicio;

        public HistorialAsignacionControlador(
            HistorialAsignacionServicio historialAsignacionServicio)
        {
            _historialAsignacionServicio = historialAsignacionServicio
                ?? throw new ArgumentNullException(
                    nameof(historialAsignacionServicio));
        }

        public List<HistorialAsignacionDto> ListarPorAsignacion(
            int idAsignacion)
        {
            return _historialAsignacionServicio.ListarPorAsignacion(
                idAsignacion);
        }

        public List<HistorialAsignacionRecienteDto> ListarRecientes(
            int cantidad = 20)
        {
            return _historialAsignacionServicio.ListarRecientes(
                cantidad);
        }
    }
}