using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class ChoferControlador
    {
        private readonly ChoferServicio _choferServicio;

        public ChoferControlador(ChoferServicio choferServicio)
        {
            _choferServicio = choferServicio
                ?? throw new ArgumentNullException(nameof(choferServicio));
        }

        public int Insertar(Chofer chofer)
        {
            return _choferServicio.Insertar(chofer);
        }

        public void Actualizar(Chofer chofer)
        {
            _choferServicio.Actualizar(chofer);
        }

        public void CambiarEstado(int idChofer, bool estaActivo)
        {
            _choferServicio.CambiarEstado(idChofer, estaActivo);
        }

        public Chofer ObtenerPorId(int idChofer)
        {
            return _choferServicio.ObtenerPorId(idChofer);
        }

        public List<Chofer> Listar()
        {
            return _choferServicio.Listar();
        }

        public List<Chofer> Buscar(string busqueda)
        {
            return _choferServicio.Buscar(busqueda);
        }

        public List<Chofer> ListarDisponibles()
        {
            return _choferServicio.ListarDisponibles();
        }
    }
}