using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class HistorialAsignacionControlador
    {
        private readonly HistorialAsignacionServicio
            _historialAsignacionServicio;

        private readonly AutorizacionUsuario _autorizacion;

        public HistorialAsignacionControlador(
            HistorialAsignacionServicio historialAsignacionServicio,
            AutorizacionUsuario autorizacion)
        {
            _historialAsignacionServicio =
                historialAsignacionServicio
                ?? throw new ArgumentNullException(
                    nameof(historialAsignacionServicio));

            _autorizacion = autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));
        }

        public List<HistorialAsignacionDto> ListarPorAsignacion(
            int idAsignacion)
        {
            _autorizacion.ExigirPermiso(
                Permiso.VerHistorialAsignacion);

            return _historialAsignacionServicio
                .ListarPorAsignacion(idAsignacion);
        }

        public List<HistorialAsignacionRecienteDto> ListarRecientes(
            int cantidad = 20)
        {
            _autorizacion.ExigirPermiso(
                Permiso.VerHistorialAsignacion);

            return _historialAsignacionServicio
                .ListarRecientes(cantidad);
        }
    }
}