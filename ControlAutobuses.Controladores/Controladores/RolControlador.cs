using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class RolControlador
    {
        private readonly RolServicio _rolServicio;
        private readonly AutorizacionUsuario _autorizacion;

        public RolControlador(
            RolServicio rolServicio,
            AutorizacionUsuario autorizacion)
        {
            _rolServicio = rolServicio
                ?? throw new ArgumentNullException(nameof(rolServicio));

            _autorizacion = autorizacion
                ?? throw new ArgumentNullException(nameof(autorizacion));
        }

        public List<Rol> Listar()
        {
            _autorizacion.ExigirPermiso(Permiso.AdministrarUsuarios);

            return _rolServicio.Listar();
        }

        public Rol ObtenerPorId(int idRol)
        {
            _autorizacion.ExigirPermiso(Permiso.AdministrarUsuarios);

            return _rolServicio.ObtenerPorId(idRol);
        }
    }
}