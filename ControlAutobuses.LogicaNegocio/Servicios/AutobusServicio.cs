using System;
using System.Collections.Generic;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.Entidades.Enumeraciones;
using ControlAutobuses.LogicaNegocio.Excepciones;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class AutobusServicio
    {
        private readonly IAutobusRepositorio _autobusRepositorio;

        public AutobusServicio(IAutobusRepositorio autobusRepositorio)
        {
            _autobusRepositorio = autobusRepositorio
                ?? throw new ArgumentNullException(nameof(autobusRepositorio));
        }

        public int Insertar(Autobus autobus)
        {
            ValidarAutobus(autobus);

            if (_autobusRepositorio.ExistePlaca(autobus.Placa))
            {
                throw new ExcepcionNegocio(
                    "Ya existe un autobús registrado con esta placa.");
            }

            if (_autobusRepositorio.ExisteNumeroChasis(autobus.NumeroChasis))
            {
                throw new ExcepcionNegocio(
                    "Ya existe un autobús registrado con este número de chasis.");
            }

            return _autobusRepositorio.Insertar(autobus);
        }

        public void Actualizar(Autobus autobus)
        {
            if (autobus == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos del autobús.");
            }

            ValidarIdAutobus(autobus.IdAutobus);

            ValidarAutobus(autobus);

            if (_autobusRepositorio.ExistePlaca(
                autobus.Placa,
                autobus.IdAutobus))
            {
                throw new ExcepcionNegocio(
                    "Ya existe otro autobús registrado con esta placa.");
            }

            if (_autobusRepositorio.ExisteNumeroChasis(
                autobus.NumeroChasis,
                autobus.IdAutobus))
            {
                throw new ExcepcionNegocio(
                    "Ya existe otro autobús registrado con este número de chasis.");
            }

            _autobusRepositorio.Actualizar(autobus);
        }

        public void CambiarEstadoOperativo(
            int idAutobus,
            EstadoAutobus estado)
        {
            ValidarIdAutobus(idAutobus);

            if (!Enum.IsDefined(typeof(EstadoAutobus), estado))
            {
                throw new ExcepcionNegocio(
                    "El estado operativo del autobús no es válido.");
            }

            _autobusRepositorio.CambiarEstadoOperativo(
                idAutobus,
                estado.ToString());
        }

        public void CambiarEstadoActivo(
            int idAutobus,
            bool estaActivo)
        {
            ValidarIdAutobus(idAutobus);

            _autobusRepositorio.CambiarEstadoActivo(
                idAutobus,
                estaActivo);
        }

        public Autobus ObtenerPorId(int idAutobus)
        {
            ValidarIdAutobus(idAutobus);

            return _autobusRepositorio.ObtenerPorId(idAutobus);
        }

        public List<Autobus> Listar()
        {
            return _autobusRepositorio.Listar();
        }

        public List<Autobus> Buscar(string busqueda)
        {
            busqueda = busqueda?.Trim();

            if (!string.IsNullOrEmpty(busqueda) &&
                busqueda.Length > 100)
            {
                throw new ExcepcionNegocio(
                    "El criterio de búsqueda no puede exceder los 100 caracteres.");
            }

            return _autobusRepositorio.Buscar(busqueda);
        }

        public List<Autobus> ListarDisponibles()
        {
            return _autobusRepositorio.ListarDisponibles();
        }

        private static void ValidarAutobus(Autobus autobus)
        {
            if (autobus == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos del autobús.");
            }

            autobus.Marca = autobus.Marca?.Trim();
            autobus.Modelo = autobus.Modelo?.Trim();
            autobus.Placa = autobus.Placa?.Trim();
            autobus.Color = autobus.Color?.Trim();
            autobus.NumeroChasis = autobus.NumeroChasis?.Trim();
            autobus.Estado = autobus.Estado?.Trim();

            if (string.IsNullOrWhiteSpace(autobus.Marca))
            {
                throw new ExcepcionNegocio(
                    "La marca del autobús es obligatoria.");
            }

            if (autobus.Marca.Length > 50)
            {
                throw new ExcepcionNegocio(
                    "La marca del autobús no puede exceder los 50 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(autobus.Modelo))
            {
                throw new ExcepcionNegocio(
                    "El modelo del autobús es obligatorio.");
            }

            if (autobus.Modelo.Length > 50)
            {
                throw new ExcepcionNegocio(
                    "El modelo del autobús no puede exceder los 50 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(autobus.Placa))
            {
                throw new ExcepcionNegocio(
                    "La placa del autobús es obligatoria.");
            }

            if (autobus.Placa.Length > 15)
            {
                throw new ExcepcionNegocio(
                    "La placa del autobús no puede exceder los 15 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(autobus.Color))
            {
                throw new ExcepcionNegocio(
                    "El color del autobús es obligatorio.");
            }

            if (autobus.Color.Length > 30)
            {
                throw new ExcepcionNegocio(
                    "El color del autobús no puede exceder los 30 caracteres.");
            }

            if (autobus.Anio < 1900 ||
                autobus.Anio > DateTime.Today.Year + 1)
            {
                throw new ExcepcionNegocio(
                    $"El año del autobús debe estar entre 1900 y {DateTime.Today.Year + 1}.");
            }

            if (string.IsNullOrWhiteSpace(autobus.NumeroChasis))
            {
                throw new ExcepcionNegocio(
                    "El número de chasis del autobús es obligatorio.");
            }

            if (autobus.NumeroChasis.Length > 50)
            {
                throw new ExcepcionNegocio(
                    "El número de chasis no puede exceder los 50 caracteres.");
            }

            if (autobus.CapacidadPasajeros <= 0)
            {
                throw new ExcepcionNegocio(
                    "La capacidad de pasajeros debe ser mayor que cero.");
            }

            if (autobus.Kilometraje < 0)
            {
                throw new ExcepcionNegocio(
                    "El kilometraje del autobús no puede ser negativo.");
            }

            if (autobus.FechaAdquisicion.HasValue &&
                autobus.FechaAdquisicion.Value.Date > DateTime.Today)
            {
                throw new ExcepcionNegocio(
                    "La fecha de adquisición del autobús no puede ser futura.");
            }

            if (string.IsNullOrWhiteSpace(autobus.Estado))
            {
                throw new ExcepcionNegocio(
                    "El estado operativo del autobús es obligatorio.");
            }

            EstadoAutobus estado;

            if (!Enum.TryParse(
                    autobus.Estado,
                    true,
                    out estado) ||
                !Enum.IsDefined(typeof(EstadoAutobus), estado) ||
                EsValorNumerico(autobus.Estado))
            {
                throw new ExcepcionNegocio(
                    "El estado operativo del autobús no es válido.");
            }

            autobus.Estado = estado.ToString();
        }

        private static void ValidarIdAutobus(int idAutobus)
        {
            if (idAutobus <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del autobús debe ser mayor que cero.");
            }
        }

        private static bool EsValorNumerico(string valor)
        {
            int numero;
            return int.TryParse(valor, out numero);
        }
    }
}