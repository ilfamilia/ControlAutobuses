using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class RolServicio
    {
        private readonly IRolRepositorio _rolRepositorio;

        public RolServicio(IRolRepositorio rolRepositorio)
        {
            _rolRepositorio = rolRepositorio
                ?? throw new ArgumentNullException(nameof(rolRepositorio));
        }

        public List<Rol> Listar()
        {
            return _rolRepositorio.Listar();
        }

        public Rol ObtenerPorId(int idRol)
        {
            if (idRol <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del rol debe ser mayor que cero.");
            }

            return _rolRepositorio.ObtenerPorId(idRol);
        }
    }
}