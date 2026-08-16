using System;
using System.Collections.Generic;
using System.Linq;
using ControlAutobuses.AccesoDatos.Contratos;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;

namespace ControlAutobuses.LogicaNegocio.Servicios
{
    public class ChoferServicio
    {
        private readonly IChoferRepositorio _choferRepositorio;

        public ChoferServicio(IChoferRepositorio choferRepositorio)
        {
            _choferRepositorio = choferRepositorio
                ?? throw new ArgumentNullException(nameof(choferRepositorio));
        }

        public int Insertar(Chofer chofer)
        {
            ValidarChofer(chofer);

            if (_choferRepositorio.ExisteCedula(chofer.Cedula))
            {
                throw new ExcepcionNegocio(
                    "Ya existe un chofer registrado con esta cédula.");
            }

            if (_choferRepositorio.ExisteNumeroLicencia(chofer.NumeroLicencia))
            {
                throw new ExcepcionNegocio(
                    "Ya existe un chofer registrado con este número de licencia.");
            }

            return _choferRepositorio.Insertar(chofer);
        }

        public void Actualizar(Chofer chofer)
        {
            if (chofer == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos del chofer.");
            }

            if (chofer.IdChofer <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del chofer debe ser mayor que cero.");
            }

            ValidarChofer(chofer);

            if (_choferRepositorio.ExisteCedula(
                chofer.Cedula,
                chofer.IdChofer))
            {
                throw new ExcepcionNegocio(
                    "Ya existe otro chofer registrado con esta cédula.");
            }

            if (_choferRepositorio.ExisteNumeroLicencia(
                chofer.NumeroLicencia,
                chofer.IdChofer))
            {
                throw new ExcepcionNegocio(
                    "Ya existe otro chofer registrado con este número de licencia.");
            }

            _choferRepositorio.Actualizar(chofer);
        }

        public void CambiarEstado(int idChofer, bool estaActivo)
        {
            ValidarIdChofer(idChofer);

            _choferRepositorio.CambiarEstado(idChofer, estaActivo);
        }

        public Chofer ObtenerPorId(int idChofer)
        {
            ValidarIdChofer(idChofer);

            return _choferRepositorio.ObtenerPorId(idChofer);
        }

        public List<Chofer> Listar()
        {
            return _choferRepositorio.Listar();
        }

        public List<Chofer> Buscar(string busqueda)
        {
            busqueda = busqueda?.Trim();

            if (!string.IsNullOrEmpty(busqueda) &&
                busqueda.Length > 100)
            {
                throw new ExcepcionNegocio(
                    "El criterio de búsqueda no puede exceder los 100 caracteres.");
            }

            return _choferRepositorio.Buscar(busqueda);
        }

        public List<Chofer> ListarDisponibles()
        {
            return _choferRepositorio.ListarDisponibles();
        }

        private static void ValidarChofer(Chofer chofer)
        {
            if (chofer == null)
            {
                throw new ExcepcionNegocio(
                    "Debe proporcionar los datos del chofer.");
            }

            chofer.Nombres = chofer.Nombres?.Trim();
            chofer.Apellidos = chofer.Apellidos?.Trim();
            chofer.Cedula = chofer.Cedula?.Trim();
            chofer.NumeroLicencia = chofer.NumeroLicencia?.Trim();
            chofer.Telefono = NormalizarOpcional(chofer.Telefono);
            chofer.Direccion = NormalizarOpcional(chofer.Direccion);

            if (string.IsNullOrWhiteSpace(chofer.Nombres))
            {
                throw new ExcepcionNegocio(
                    "Los nombres del chofer son obligatorios.");
            }

            if (chofer.Nombres.Length > 80)
            {
                throw new ExcepcionNegocio(
                    "Los nombres del chofer no pueden exceder los 80 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(chofer.Apellidos))
            {
                throw new ExcepcionNegocio(
                    "Los apellidos del chofer son obligatorios.");
            }

            if (chofer.Apellidos.Length > 80)
            {
                throw new ExcepcionNegocio(
                    "Los apellidos del chofer no pueden exceder los 80 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(chofer.Cedula))
            {
                throw new ExcepcionNegocio(
                    "La cédula del chofer es obligatoria.");
            }

            if (chofer.Cedula.Length != 11 ||
                !chofer.Cedula.All(char.IsDigit))
            {
                throw new ExcepcionNegocio(
                    "La cédula del chofer debe contener exactamente 11 dígitos.");
            }

            if (chofer.FechaNacimiento.Date > DateTime.Today)
            {
                throw new ExcepcionNegocio(
                    "La fecha de nacimiento del chofer no puede ser futura.");
            }

            if (string.IsNullOrWhiteSpace(chofer.NumeroLicencia))
            {
                throw new ExcepcionNegocio(
                    "El número de licencia del chofer es obligatorio.");
            }

            if (chofer.NumeroLicencia.Length > 30)
            {
                throw new ExcepcionNegocio(
                    "El número de licencia no puede exceder los 30 caracteres.");
            }

            if (chofer.Telefono != null &&
                chofer.Telefono.Length > 20)
            {
                throw new ExcepcionNegocio(
                    "El teléfono no puede exceder los 20 caracteres.");
            }

            if (chofer.Direccion != null &&
                chofer.Direccion.Length > 200)
            {
                throw new ExcepcionNegocio(
                    "La dirección no puede exceder los 200 caracteres.");
            }
        }

        private static void ValidarIdChofer(int idChofer)
        {
            if (idChofer <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del chofer debe ser mayor que cero.");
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