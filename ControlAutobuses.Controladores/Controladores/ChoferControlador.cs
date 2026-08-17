using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class ChoferControlador
    {
        private readonly ChoferServicio _choferServicio;
        private readonly AutorizacionUsuario _autorizacion;

        public ChoferControlador(
            ChoferServicio choferServicio,
            AutorizacionUsuario autorizacion)
        {
            _choferServicio = choferServicio
                ?? throw new ArgumentNullException(nameof(choferServicio));

            _autorizacion = autorizacion
                ?? throw new ArgumentNullException(nameof(autorizacion));
        }

        public int Insertar(Chofer chofer)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarChoferes);

            return _choferServicio.Insertar(chofer);
        }

        public void Actualizar(Chofer chofer)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarChoferes);

            _choferServicio.Actualizar(chofer);
        }

        public void CambiarEstado(
            int idChofer,
            bool estaActivo)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarChoferes);

            _choferServicio.CambiarEstado(
                idChofer,
                estaActivo);
        }

        public Chofer ObtenerPorId(int idChofer)
        {
            _autorizacion.ExigirPermiso(Permiso.VerChoferes);

            return _choferServicio.ObtenerPorId(idChofer);
        }

        public List<Chofer> Listar()
        {
            _autorizacion.ExigirPermiso(Permiso.VerChoferes);

            return _choferServicio.Listar();
        }

        public List<Chofer> Buscar(string busqueda)
        {
            _autorizacion.ExigirPermiso(Permiso.VerChoferes);

            return _choferServicio.Buscar(busqueda);
        }

        public List<Chofer> ListarDisponibles()
        {
            _autorizacion.ExigirPermiso(Permiso.VerChoferes);

            return _choferServicio.ListarDisponibles();
        }
    }
}