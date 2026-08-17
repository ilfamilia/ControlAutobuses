using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.Entidades.Enumeraciones;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class AutobusControlador
    {
        private readonly AutobusServicio _autobusServicio;
        private readonly AutorizacionUsuario _autorizacion;

        public AutobusControlador(
            AutobusServicio autobusServicio,
            AutorizacionUsuario autorizacion)
        {
            _autobusServicio = autobusServicio
                ?? throw new ArgumentNullException(nameof(autobusServicio));

            _autorizacion = autorizacion
                ?? throw new ArgumentNullException(nameof(autorizacion));
        }

        public int Insertar(Autobus autobus)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarAutobuses);

            return _autobusServicio.Insertar(autobus);
        }

        public void Actualizar(Autobus autobus)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarAutobuses);

            _autobusServicio.Actualizar(autobus);
        }

        public void CambiarEstadoOperativo(
            int idAutobus,
            EstadoAutobus estado)
        {
            _autorizacion.ExigirPermiso(
                Permiso.CambiarEstadoOperativoAutobus);

            _autobusServicio.CambiarEstadoOperativo(
                idAutobus,
                estado);
        }

        public void CambiarEstadoActivo(
            int idAutobus,
            bool estaActivo)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarAutobuses);

            _autobusServicio.CambiarEstadoActivo(
                idAutobus,
                estaActivo);
        }

        public Autobus ObtenerPorId(int idAutobus)
        {
            _autorizacion.ExigirPermiso(Permiso.VerAutobuses);

            return _autobusServicio.ObtenerPorId(idAutobus);
        }

        public List<Autobus> Listar()
        {
            _autorizacion.ExigirPermiso(Permiso.VerAutobuses);

            return _autobusServicio.Listar();
        }

        public List<Autobus> Buscar(string busqueda)
        {
            _autorizacion.ExigirPermiso(Permiso.VerAutobuses);

            return _autobusServicio.Buscar(busqueda);
        }

        public List<Autobus> ListarDisponibles()
        {
            _autorizacion.ExigirPermiso(Permiso.VerAutobuses);

            return _autobusServicio.ListarDisponibles();
        }
    }
}