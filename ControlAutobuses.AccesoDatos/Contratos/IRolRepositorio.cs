using System.Collections.Generic;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Contratos
{
    public interface IRolRepositorio
    {
        List<Rol> Listar();

        Rol ObtenerPorId(int idRol);
    }
}