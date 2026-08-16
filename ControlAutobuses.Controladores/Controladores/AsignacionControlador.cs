using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class AsignacionControlador
    {
        private readonly AsignacionServicio _asignacionServicio;
        private readonly SesionUsuario _sesionUsuario;

        public AsignacionControlador(
            AsignacionServicio asignacionServicio,
            SesionUsuario sesionUsuario)
        {
            _asignacionServicio = asignacionServicio
                ?? throw new ArgumentNullException(nameof(asignacionServicio));

            _sesionUsuario = sesionUsuario
                ?? throw new ArgumentNullException(nameof(sesionUsuario));
        }

        public int Insertar(Asignacion asignacion)
        {
            if (asignacion == null)
            {
                return _asignacionServicio.Insertar(asignacion);
            }

            asignacion.IdUsuario = ObtenerIdUsuarioActual();

            return _asignacionServicio.Insertar(asignacion);
        }

        public AsignacionDetalleDto ObtenerPorId(int idAsignacion)
        {
            return _asignacionServicio.ObtenerPorId(idAsignacion);
        }

        public List<AsignacionListadoDto> Listar()
        {
            return _asignacionServicio.Listar();
        }

        public List<AsignacionListadoDto> ListarActivas()
        {
            return _asignacionServicio.ListarActivas();
        }

        public List<AsignacionListadoDto> ListarPorChofer(int idChofer)
        {
            return _asignacionServicio.ListarPorChofer(idChofer);
        }

        public List<AsignacionListadoDto> ListarPorAutobus(int idAutobus)
        {
            return _asignacionServicio.ListarPorAutobus(idAutobus);
        }

        public List<AsignacionListadoDto> ListarPorRuta(int idRuta)
        {
            return _asignacionServicio.ListarPorRuta(idRuta);
        }

        public void Finalizar(
            int idAsignacion,
            string observacion)
        {
            int idUsuario = ObtenerIdUsuarioActual();

            _asignacionServicio.Finalizar(
                idAsignacion,
                idUsuario,
                observacion);
        }

        public void Cancelar(
            int idAsignacion,
            string observacion)
        {
            int idUsuario = ObtenerIdUsuarioActual();

            _asignacionServicio.Cancelar(
                idAsignacion,
                idUsuario,
                observacion);
        }

        public AsignacionDisponibilidadDto ValidarDisponibilidad(
            int idChofer,
            int idAutobus,
            int idRuta)
        {
            return _asignacionServicio.ValidarDisponibilidad(
                idChofer,
                idAutobus,
                idRuta);
        }

        private int ObtenerIdUsuarioActual()
        {
            if (!_sesionUsuario.HaySesionActiva)
            {
                throw new InvalidOperationException(
                    "No existe una sesión de usuario activa.");
            }

            return _sesionUsuario.UsuarioActual.IdUsuario;
        }
    }
}