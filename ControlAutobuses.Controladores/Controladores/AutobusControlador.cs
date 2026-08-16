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

        public AutobusControlador(AutobusServicio autobusServicio)
        {
            _autobusServicio = autobusServicio
                ?? throw new ArgumentNullException(nameof(autobusServicio));
        }

        public int Insertar(Autobus autobus)
        {
            return _autobusServicio.Insertar(autobus);
        }

        public void Actualizar(Autobus autobus)
        {
            _autobusServicio.Actualizar(autobus);
        }

        public void CambiarEstadoOperativo(
            int idAutobus,
            EstadoAutobus estado)
        {
            _autobusServicio.CambiarEstadoOperativo(
                idAutobus,
                estado);
        }

        public void CambiarEstadoActivo(
            int idAutobus,
            bool estaActivo)
        {
            _autobusServicio.CambiarEstadoActivo(
                idAutobus,
                estaActivo);
        }

        public Autobus ObtenerPorId(int idAutobus)
        {
            return _autobusServicio.ObtenerPorId(idAutobus);
        }

        public List<Autobus> Listar()
        {
            return _autobusServicio.Listar();
        }

        public List<Autobus> Buscar(string busqueda)
        {
            return _autobusServicio.Buscar(busqueda);
        }

        public List<Autobus> ListarDisponibles()
        {
            return _autobusServicio.ListarDisponibles();
        }
    }
}