using System.Data.SqlClient;
using ControlAutobuses.Entidades.Entidades;

namespace ControlAutobuses.AccesoDatos.Mapeadores
{
    public static class RolMapeador
    {
        public static Rol Mapear(SqlDataReader lector)
        {
            int ordinalIdRol = lector.GetOrdinal("IdRol");
            int ordinalNombre = lector.GetOrdinal("Nombre");
            int ordinalDescripcion = lector.GetOrdinal("Descripcion");

            return new Rol
            {
                IdRol = lector.GetInt32(ordinalIdRol),
                Nombre = lector.GetString(ordinalNombre),
                Descripcion = lector.IsDBNull(ordinalDescripcion)
                    ? null
                    : lector.GetString(ordinalDescripcion)
            };
        }
    }
}