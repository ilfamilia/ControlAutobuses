using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Servicios;
using System;
using System.Collections.Generic;

namespace ControlAutobuses.Controladores.Controladores
{
    public class RutaControlador
    {
        private readonly RutaServicio _rutaServicio;
        private readonly AutorizacionUsuario _autorizacion;

        public RutaControlador(
            RutaServicio rutaServicio,
            AutorizacionUsuario autorizacion)
        {
            _rutaServicio = rutaServicio
                ?? throw new ArgumentNullException(nameof(rutaServicio));

            _autorizacion = autorizacion
                ?? throw new ArgumentNullException(nameof(autorizacion));
        }

        public int Insertar(Ruta ruta)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarRutas);

            return _rutaServicio.Insertar(ruta);
        }

        public void Actualizar(Ruta ruta)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarRutas);

            _rutaServicio.Actualizar(ruta);
        }

        public void CambiarEstado(
            int idRuta,
            bool estaActiva)
        {
            _autorizacion.ExigirPermiso(Permiso.GestionarRutas);

            _rutaServicio.CambiarEstado(
                idRuta,
                estaActiva);
        }

        public Ruta ObtenerPorId(int idRuta)
        {
            _autorizacion.ExigirPermiso(Permiso.VerRutas);

            return _rutaServicio.ObtenerPorId(idRuta);
        }

        public List<Ruta> Listar()
        {
            _autorizacion.ExigirPermiso(Permiso.VerRutas);

            return _rutaServicio.Listar();
        }

        public List<Ruta> Buscar(string busqueda)
        {
            _autorizacion.ExigirPermiso(Permiso.VerRutas);

            return _rutaServicio.Buscar(busqueda);
        }

        public List<Ruta> ListarDisponibles()
        {
            _autorizacion.ExigirPermiso(Permiso.VerRutas);

            return _rutaServicio.ListarDisponibles();
        }
    }
}