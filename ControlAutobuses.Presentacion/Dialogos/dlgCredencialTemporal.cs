using ControlAutobuses.Entidades.DTOs;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgCredencialTemporal : KryptonForm
    {
        private readonly string _nombreUsuario;
        private readonly CredencialTemporalDto _credencialTemporal;

        public dlgCredencialTemporal()
        {
            InitializeComponent();
            ConfigurarEstilos();
        }

        public dlgCredencialTemporal(
            string nombreUsuario,
            CredencialTemporalDto credencialTemporal)
            : this()
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                throw new ArgumentException(
                    "Debe proporcionar el nombre de usuario.",
                    nameof(nombreUsuario));
            }

            _nombreUsuario =
                nombreUsuario.Trim();

            _credencialTemporal =
                credencialTemporal
                ?? throw new ArgumentNullException(
                    nameof(credencialTemporal));

            MostrarCredencial();
        }

        private void btnCopiarContrasena_Click(
            object sender,
            EventArgs e)
        {
            CopiarContrasena();
        }

        private void btnCerrar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.OK;

            Close();
        }

        private void MostrarCredencial()
        {
            txtNombreUsuario.Text =
                _nombreUsuario;

            txtContrasenaTemporal.Text =
                _credencialTemporal.ContrasenaTemporal;
        }

        private void CopiarContrasena()
        {
            string contrasena =
                txtContrasenaTemporal.Text;

            if (string.IsNullOrWhiteSpace(
                    contrasena))
            {
                MostrarEstado(
                    "No hay una contraseña temporal disponible.",
                    false);

                return;
            }

            try
            {
                Clipboard.SetText(
                    contrasena);

                MostrarEstado(
                    "Contraseña copiada al portapapeles.",
                    true);
            }
            catch (ExternalException)
            {
                MostrarEstado(
                    "No fue posible copiar la contraseña al portapapeles.",
                    false);
            }
        }

        private void MostrarEstado(
            string mensaje,
            bool esExito)
        {
            lblEstadoCopia.Text =
                mensaje;

            lblEstadoCopia.ForeColor =
                esExito
                    ? Color.FromArgb(
                        46,
                        125,
                        50)
                    : Color.FromArgb(
                        198,
                        40,
                        40);

            lblEstadoCopia.Visible =
                true;
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnCerrar);

            ConfigurarBotonSecundario(
                btnCopiarContrasena);

            txtNombreUsuario.BackColor =
                Color.FromArgb(
                    242,
                    242,
                    242);

            txtContrasenaTemporal.BackColor =
                Color.FromArgb(
                    255,
                    243,
                    214);

            lblEstadoCopia.Visible =
                false;
        }

        private static void ConfigurarBotonPrincipal(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            boton.StateCommon.Back.Color2 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                0;

            boton.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    13,
                    13,
                    13);

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                Color.FromArgb(
                    232,
                    146,
                    0);

            boton.StateTracking.Back.Color2 =
                Color.FromArgb(
                    232,
                    146,
                    0);
        }

        private static void ConfigurarBotonSecundario(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                Color.White;

            boton.StateCommon.Back.Color2 =
                Color.White;

            boton.StateCommon.Border.Color1 =
                Color.FromArgb(
                    197,
                    208,
                    217);

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    20,
                    33,
                    61);

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                Color.FromArgb(
                    229,
                    229,
                    229);

            boton.StateTracking.Back.Color2 =
                Color.FromArgb(
                    229,
                    229,
                    229);
        }
    }
}