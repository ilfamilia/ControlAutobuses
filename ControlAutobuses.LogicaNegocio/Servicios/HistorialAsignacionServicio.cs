using System;
using System.Collections.Generic;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class HistorialAsignacionServicio
    {
        private readonly IHistorialAsignacionRepositorio _historialRepositorio;

        public HistorialAsignacionServicio(
            IHistorialAsignacionRepositorio historialRepositorio)
        {
            _historialRepositorio = historialRepositorio
                ?? throw new ArgumentNullException(
                    nameof(historialRepositorio));
        }

        public List<HistorialAsignacionDto> ListarPorAsignacion(
            int idAsignacion)
        {
            if (idAsignacion <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador de la asignación debe ser mayor que cero.");
            }

            return _historialRepositorio.ListarPorAsignacion(
                idAsignacion);
        }

        public List<HistorialAsignacionRecienteDto> ListarRecientes(
            int cantidad = 20)
        {
            if (cantidad < 1 || cantidad > 100)
            {
                throw new ExcepcionNegocio(
                    "La cantidad de registros debe estar entre 1 y 100.");
            }

            return _historialRepositorio.ListarRecientes(
                cantidad);
        }
    }
}