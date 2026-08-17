using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class DashboardControlador
    {
        private readonly DashboardServicio _dashboardServicio;
        private readonly AutorizacionUsuario _autorizacion;

        public DashboardControlador(
            DashboardServicio dashboardServicio,
            AutorizacionUsuario autorizacion)
        {
            _dashboardServicio = dashboardServicio
                ?? throw new ArgumentNullException(
                    nameof(dashboardServicio));

            _autorizacion = autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));
        }

        public DashboardContadoresDto ObtenerContadores()
        {
            _autorizacion.ExigirPermiso(Permiso.VerDashboard);

            return _dashboardServicio.ObtenerContadores();
        }

        public List<DashboardAsignacionRecienteDto>
            ListarAsignacionesRecientes(int cantidad = 5)
        {
            _autorizacion.ExigirPermiso(Permiso.VerDashboard);

            return _dashboardServicio
                .ListarAsignacionesRecientes(cantidad);
        }

        public List<DashboardAutobusNoDisponibleDto>
            ListarAutobusesNoDisponibles()
        {
            _autorizacion.ExigirPermiso(Permiso.VerDashboard);

            return _dashboardServicio
                .ListarAutobusesNoDisponibles();
        }
    }
}