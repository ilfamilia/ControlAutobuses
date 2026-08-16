using System;

namespace ControlAutobuses.LogicaNegocio.Excepciones
{
    public class ExcepcionNegocio : Exception
    {
        public ExcepcionNegocio(string mensaje)
            : base(mensaje)
        {
        }

        public ExcepcionNegocio(string mensaje, Exception innerException)
            : base(mensaje, innerException)
        {
        }
    }
}