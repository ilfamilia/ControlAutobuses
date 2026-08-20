using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Estilos
{
    public static class EstilosTablas
    {
        public static void AplicarEstado(
            DataGridViewCellStyle estilo,
            Color textoEstado)
        {
            if (estilo == null)
            {
                throw new ArgumentNullException(
                    nameof(estilo));
            }

            estilo.BackColor =
                PaletaColores.Superficie;

            estilo.ForeColor =
                textoEstado;

            estilo.SelectionBackColor =
                PaletaColores.Seleccion;

            estilo.SelectionForeColor =
                textoEstado;
        }
    }
}