using System.Collections.Generic;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IChoferRepositorio
    {
        int Insertar(Chofer chofer);

        void Actualizar(Chofer chofer);

        void CambiarEstado(int idChofer, bool estaActivo);

        Chofer ObtenerPorId(int idChofer);

        List<Chofer> Listar();

        List<Chofer> Buscar(string busqueda);

        List<Chofer> ListarDisponibles();

        bool ExisteCedula(string cedula, int? idChoferExcluir = null);

        bool ExisteNumeroLicencia(
            string numeroLicencia,
            int? idChoferExcluir = null);
    }
}