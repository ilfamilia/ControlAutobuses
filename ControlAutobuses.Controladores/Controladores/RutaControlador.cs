using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class RutaControlador
    {
        private readonly RutaServicio _rutaServicio;

        public RutaControlador(RutaServicio rutaServicio)
        {
            _rutaServicio = rutaServicio
                ?? throw new ArgumentNullException(nameof(rutaServicio));
        }

        public int Insertar(Ruta ruta)
        {
            return _rutaServicio.Insertar(ruta);
        }

        public void Actualizar(Ruta ruta)
        {
            _rutaServicio.Actualizar(ruta);
        }

        public void CambiarEstado(int idRuta, bool estaActiva)
        {
            _rutaServicio.CambiarEstado(idRuta, estaActiva);
        }

        public Ruta ObtenerPorId(int idRuta)
        {
            return _rutaServicio.ObtenerPorId(idRuta);
        }

        public List<Ruta> Listar()
        {
            return _rutaServicio.Listar();
        }

        public List<Ruta> Buscar(string busqueda)
        {
            return _rutaServicio.Buscar(busqueda);
        }

        public List<Ruta> ListarDisponibles()
        {
            return _rutaServicio.ListarDisponibles();
        }
    }
}