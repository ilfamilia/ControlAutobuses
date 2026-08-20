using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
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
            ConfigurarBarraTitulo();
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

        private void btnCerrarVentana_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.OK;

            Close();
        }

        private void ConfigurarBarraTitulo()
        {
            ComportamientoVentanaDialogo.AplicarFijo(
                this,
                pnlBarraTitulo,
                lblNombreAplicacion);

            EstilosBotones.AplicarCerrarVentana(
                btnCerrarVentana);

            btnCerrarVentana.Values.Text =
                string.Empty;

            btnCerrarVentana.Values.Image =
                Iconos.Ventana.Cerrar;

            btnCerrarVentana.StateCommon
                .Content.Image.ImageH =
                PaletteRelativeAlign.Center;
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
                    ? PaletaColores.Exito
                    : PaletaColores.Error;

            lblEstadoCopia.Visible =
                true;
        }

        private void ConfigurarEstilos()
        {
            BackColor =
                PaletaColores.TextoDeshabilitado;

            pnlBarraTitulo.BackColor =
                PaletaColores.BarraSuperior;

            lblNombreAplicacion.ForeColor =
                PaletaColores.Navy;

            pnlEncabezado.BackColor =
                PaletaColores.Navy;

            pnlContenido.BackColor =
                PaletaColores.Superficie;

            pnlAdvertencia.BackColor =
                PaletaColores.FondoAdvertencia;

            pnlAcciones.BackColor =
                PaletaColores.Superficie;

            lblTitulo.ForeColor =
                PaletaColores.TextoSobreOscuro;

            lblDescripcionTitulo.ForeColor =
                PaletaColores.Borde;

            lblNombreUsuario.ForeColor =
                PaletaColores.TextoSecundario;

            lblContrasenaTemporal.ForeColor =
                PaletaColores.TextoSecundario;

            lblAdvertencia.ForeColor =
                PaletaColores.Advertencia;

            txtNombreUsuario.BackColor =
                PaletaColores.FondoAplicacion;

            txtNombreUsuario.ForeColor =
                PaletaColores.TextoPrincipal;

            txtContrasenaTemporal.BackColor =
                PaletaColores.FondoAdvertencia;

            txtContrasenaTemporal.ForeColor =
                PaletaColores.TextoPrincipal;

            EstilosBotones.AplicarPrincipal(
                btnCerrar);

            EstilosBotones.AplicarSecundario(
                btnCopiarContrasena);

            lblEstadoCopia.Visible =
                false;
        }
    }
}