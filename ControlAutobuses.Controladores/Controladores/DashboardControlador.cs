using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class DashboardControlador
    {
        private readonly DashboardServicio _dashboardServicio;

        public DashboardControlador(
            DashboardServicio dashboardServicio)
        {
            _dashboardServicio = dashboardServicio
                ?? throw new ArgumentNullException(
                    nameof(dashboardServicio));
        }

        public DashboardContadoresDto ObtenerContadores()
        {
            return _dashboardServicio.ObtenerContadores();
        }

        public List<DashboardAsignacionRecienteDto>
            ListarAsignacionesRecientes(int cantidad = 5)
        {
            return _dashboardServicio
                .ListarAsignacionesRecientes(cantidad);
        }

        public List<DashboardAutobusNoDisponibleDto>
            ListarAutobusesNoDisponibles()
        {
            return _dashboardServicio
                .ListarAutobusesNoDisponibles();
        }
    }
}