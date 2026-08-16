using System;
using System.Collections.Generic;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class AsignacionServicio
    {
        private readonly IAsignacionRepositorio _asignacionRepositorio;

        public AsignacionServicio(
            IAsignacionRepositorio asignacionRepositorio)
        {
            _asignacionRepositorio = asignacionRepositorio
                ?? throw new ArgumentNullException(
                    nameof(asignacionRepositorio));
        }

        public int Insertar(Asignacion asignacion)
        {
            ValidarAsignacion(asignacion);

            AsignacionDisponibilidadDto disponibilidad =
                _asignacionRepositorio.ValidarDisponibilidad(
                    asignacion.IdChofer,
                    asignacion.IdAutobus,
                    asignacion.IdRuta);

            ValidarResultadoDisponibilidad(disponibilidad);

            return _asignacionRepositorio.Insertar(asignacion);
        }

        public AsignacionDetalleDto ObtenerPorId(
            int idAsignacion)
        {
            ValidarIdAsignacion(idAsignacion);

            return _asignacionRepositorio.ObtenerPorId(
                idAsignacion);
        }

        public List<AsignacionListadoDto> Listar()
        {
            return _asignacionRepositorio.Listar();
        }

        public List<AsignacionListadoDto> ListarActivas()
        {
            return _asignacionRepositorio.ListarActivas();
        }

        public List<AsignacionListadoDto> ListarPorChofer(
            int idChofer)
        {
            ValidarId(
                idChofer,
                "El identificador del chofer debe ser mayor que cero.");

            return _asignacionRepositorio.ListarPorChofer(
                idChofer);
        }

        public List<AsignacionListadoDto> ListarPorAutobus(
            int idAutobus)
        {
            ValidarId(
                idAutobus,
                "El identificador del autobús debe ser mayor que cero.");

            return _asignacionRepositorio.ListarPorAutobus(
                idAutobus);
        }

        public List<AsignacionListadoDto> ListarPorRuta(
            int idRuta)
        {
            ValidarId(
                idRuta,
                "El identificador de la ruta debe ser mayor que cero.");

            return _asignacionRepositorio.ListarPorRuta(
                idRuta);
        }

        public void Finalizar(
            int idAsignacion,
            int idUsuario,
            string observacion)
        {
            ValidarIdAsignacion(idAsignacion);
            ValidarIdUsuario(idUsuario);

            observacion = NormalizarObservacion(
                observacion,
                false);

            _asignacionRepositorio.Finalizar(
                idAsignacion,
                idUsuario,
                observacion);
        }

        public void Cancelar(
            int idAsignacion,
            int idUsuario,
            string observacion)
        {
            ValidarIdAsignacion(idAsignacion);
            ValidarIdUsuario(idUsuario);

            observacion = NormalizarObservacion(
                observacion,
                true);

            _asignacionRepositorio.Cancelar(
                idAsignacion,
                idUsuario,
                observacion);
        }

        public AsignacionDisponibilidadDto ValidarDisponibilidad(
            int idChofer,
            int idAutobus,
            int idRuta)
        {
            ValidarId(
                idChofer,
                "El identificador del chofer debe ser mayor que cero.");

            ValidarId(
                idAutobus,
                "El identificador del autobús debe ser mayor que cero.");

            ValidarId(
                idRuta,
                "El identificador de la ruta debe ser mayor que cero.");

            return _asignacionRepositorio.ValidarDisponibilidad(
                idChofer,
                idAutobus,
                idRuta);
        }

        private static void ValidarAsignacion(
            Asignacion asignacion)
        {
            if (asignacion == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos de la asignación.");
            }

            ValidarId(
                asignacion.IdChofer,
                "Debe seleccionar un chofer válido.");

            ValidarId(
                asignacion.IdAutobus,
                "Debe seleccionar un autobús válido.");

            ValidarId(
                asignacion.IdRuta,
                "Debe seleccionar una ruta válida.");

            ValidarIdUsuario(
                asignacion.IdUsuario);

            asignacion.Observaciones =
                NormalizarObservacion(
                    asignacion.Observaciones,
                    false);
        }

        private static void ValidarResultadoDisponibilidad(
            AsignacionDisponibilidadDto disponibilidad)
        {
            if (disponibilidad == null)
            {
                throw new ExcepcionNegocio(
                    "No fue posible validar la disponibilidad de los recursos.");
            }

            if (!disponibilidad.ChoferDisponible)
            {
                throw new ExcepcionNegocio(
                    "El chofer seleccionado no se encuentra disponible.");
            }

            if (!disponibilidad.AutobusDisponible)
            {
                throw new ExcepcionNegocio(
                    "El autobús seleccionado no se encuentra disponible.");
            }

            if (!disponibilidad.RutaDisponible)
            {
                throw new ExcepcionNegocio(
                    "La ruta seleccionada no se encuentra disponible.");
            }

            if (!disponibilidad.Disponible)
            {
                throw new ExcepcionNegocio(
                    "No es posible realizar la asignación con los recursos seleccionados.");
            }
        }

        private static string NormalizarObservacion(
            string observacion,
            bool obligatoria)
        {
            if (string.IsNullOrWhiteSpace(observacion))
            {
                if (obligatoria)
                {
                    throw new ExcepcionNegocio(
                        "Debe indicar el motivo de la cancelación.");
                }

                return null;
            }

            observacion = observacion.Trim();

            if (observacion.Length > 500)
            {
                throw new ExcepcionNegocio(
                    "La observación no puede exceder los 500 caracteres.");
            }

            return observacion;
        }

        private static void ValidarIdAsignacion(
            int idAsignacion)
        {
            ValidarId(
                idAsignacion,
                "El identificador de la asignación debe ser mayor que cero.");
        }

        private static void ValidarIdUsuario(
            int idUsuario)
        {
            ValidarId(
                idUsuario,
                "El identificador del usuario debe ser mayor que cero.");
        }

        private static void ValidarId(
            int id,
            string mensaje)
        {
            if (id <= 0)
            {
                throw new ExcepcionNegocio(
                    mensaje);
            }
        }
    }
}