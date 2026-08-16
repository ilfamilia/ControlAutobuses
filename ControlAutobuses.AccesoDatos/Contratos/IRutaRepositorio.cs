using System.Collections.Generic;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IRutaRepositorio
    {
        int Insertar(Ruta ruta);

        void Actualizar(Ruta ruta);

        void CambiarEstado(int idRuta, bool estaActiva);

        Ruta ObtenerPorId(int idRuta);

        List<Ruta> Listar();

        List<Ruta> Buscar(string busqueda);

        List<Ruta> ListarDisponibles();

        bool ExisteCodigo(string codigo, int? idRutaExcluir = null);
    }
}