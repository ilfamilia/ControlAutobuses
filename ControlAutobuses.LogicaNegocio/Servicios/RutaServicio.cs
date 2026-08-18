using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class RutaServicio
    {
        private readonly IRutaRepositorio _rutaRepositorio;

        public RutaServicio(IRutaRepositorio rutaRepositorio)
        {
            _rutaRepositorio = rutaRepositorio
                ?? throw new ArgumentNullException(nameof(rutaRepositorio));
        }

        public int Insertar(Ruta ruta)
        {
            ValidarRuta(ruta);

            if (_rutaRepositorio.ExisteCodigo(ruta.Codigo))
            {
                throw new ExcepcionNegocio(
                    "Ya existe una ruta registrada con este código.");
            }

            return _rutaRepositorio.Insertar(ruta);
        }

        public void Actualizar(Ruta ruta)
        {
            if (ruta == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos de la ruta.");
            }

            ValidarIdRuta(ruta.IdRuta);

            ValidarRuta(ruta);

            if (_rutaRepositorio.ExisteCodigo(
                ruta.Codigo,
                ruta.IdRuta))
            {
                throw new ExcepcionNegocio(
                    "Ya existe otra ruta registrada con este código.");
            }

            _rutaRepositorio.Actualizar(ruta);
        }

        public void CambiarEstado(int idRuta, bool estaActiva)
        {
            ValidarIdRuta(idRuta);

            try
            {
                _rutaRepositorio.CambiarEstado(
                    idRuta,
                    estaActiva);
            }
            catch (SqlException ex)
                when (ex.Number == 50317)
            {
                throw new ExcepcionNegocio(
                    "No se puede desactivar la ruta porque tiene una asignación activa.");
            }
        }

        public Ruta ObtenerPorId(int idRuta)
        {
            ValidarIdRuta(idRuta);

            return _rutaRepositorio.ObtenerPorId(idRuta);
        }

        public List<Ruta> Listar()
        {
            return _rutaRepositorio.Listar();
        }

        public List<Ruta> Buscar(string busqueda)
        {
            busqueda = busqueda?.Trim();

            if (!string.IsNullOrEmpty(busqueda) &&
                busqueda.Length > 100)
            {
                throw new ExcepcionNegocio(
                    "El criterio de búsqueda no puede exceder los 100 caracteres.");
            }

            return _rutaRepositorio.Buscar(busqueda);
        }

        public List<Ruta> ListarDisponibles()
        {
            return _rutaRepositorio.ListarDisponibles();
        }

        private static void ValidarRuta(Ruta ruta)
        {
            if (ruta == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos de la ruta.");
            }

            ruta.Codigo = ruta.Codigo?.Trim();
            ruta.Nombre = ruta.Nombre?.Trim();
            ruta.Origen = ruta.Origen?.Trim();
            ruta.Destino = ruta.Destino?.Trim();
            ruta.Descripcion = NormalizarOpcional(ruta.Descripcion);

            if (string.IsNullOrWhiteSpace(ruta.Codigo))
            {
                throw new ExcepcionNegocio(
                    "El código de la ruta es obligatorio.");
            }

            if (ruta.Codigo.Length > 20)
            {
                throw new ExcepcionNegocio(
                    "El código de la ruta no puede exceder los 20 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(ruta.Nombre))
            {
                throw new ExcepcionNegocio(
                    "El nombre de la ruta es obligatorio.");
            }

            if (ruta.Nombre.Length > 100)
            {
                throw new ExcepcionNegocio(
                    "El nombre de la ruta no puede exceder los 100 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(ruta.Origen))
            {
                throw new ExcepcionNegocio(
                    "El origen de la ruta es obligatorio.");
            }

            if (ruta.Origen.Length > 100)
            {
                throw new ExcepcionNegocio(
                    "El origen de la ruta no puede exceder los 100 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(ruta.Destino))
            {
                throw new ExcepcionNegocio(
                    "El destino de la ruta es obligatorio.");
            }

            if (ruta.Destino.Length > 100)
            {
                throw new ExcepcionNegocio(
                    "El destino de la ruta no puede exceder los 100 caracteres.");
            }

            if (ruta.Descripcion != null &&
                ruta.Descripcion.Length > 250)
            {
                throw new ExcepcionNegocio(
                    "La descripción de la ruta no puede exceder los 250 caracteres.");
            }

            if (ruta.DistanciaKm.HasValue &&
                ruta.DistanciaKm.Value <= 0)
            {
                throw new ExcepcionNegocio(
                    "La distancia de la ruta debe ser mayor que cero.");
            }

            if (ruta.DuracionEstimadaMinutos.HasValue &&
                ruta.DuracionEstimadaMinutos.Value <= 0)
            {
                throw new ExcepcionNegocio(
                    "La duración estimada de la ruta debe ser mayor que cero.");
            }
        }

        private static void ValidarIdRuta(int idRuta)
        {
            if (idRuta <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador de la ruta debe ser mayor que cero.");
            }
        }

        private static string NormalizarOpcional(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return null;
            }

            return valor.Trim();
        }
    }
}