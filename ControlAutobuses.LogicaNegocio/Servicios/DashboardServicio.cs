using System;
using System.Collections.Generic;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class DashboardServicio
    {
        private readonly IDashboardRepositorio _dashboardRepositorio;

        public DashboardServicio(
            IDashboardRepositorio dashboardRepositorio)
        {
            _dashboardRepositorio = dashboardRepositorio
                ?? throw new ArgumentNullException(
                    nameof(dashboardRepositorio));
        }

        public DashboardContadoresDto ObtenerContadores()
        {
            return _dashboardRepositorio.ObtenerContadores();
        }

        public List<DashboardAsignacionRecienteDto>
            ListarAsignacionesRecientes(int cantidad = 5)
        {
            if (cantidad < 1 || cantidad > 20)
            {
                throw new ExcepcionNegocio(
                    "La cantidad de asignaciones recientes debe estar entre 1 y 20.");
            }

            return _dashboardRepositorio
                .ListarAsignacionesRecientes(cantidad);
        }

        public List<DashboardAutobusNoDisponibleDto>
            ListarAutobusesNoDisponibles()
        {
            return _dashboardRepositorio
                .ListarAutobusesNoDisponibles();
        }
    }
}