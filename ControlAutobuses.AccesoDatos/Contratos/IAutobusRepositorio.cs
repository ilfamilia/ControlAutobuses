using System.Collections.Generic;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IAutobusRepositorio
    {
        int Insertar(Autobus autobus);

        void Actualizar(Autobus autobus);

        void CambiarEstadoOperativo(int idAutobus, string estado);

        void CambiarEstadoActivo(int idAutobus, bool estaActivo);

        Autobus ObtenerPorId(int idAutobus);

        List<Autobus> Listar();

        List<Autobus> Buscar(string busqueda);

        List<Autobus> ListarDisponibles();

        bool ExistePlaca(string placa, int? idAutobusExcluir = null);

        bool ExisteNumeroChasis(
            string numeroChasis,
            int? idAutobusExcluir = null);
    }
}