using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Formularios
{
    public partial class frmConfiguracionInicial : KryptonForm
    {
        private readonly UsuarioControlador _usuarioControlador;
        private CredencialTemporalDto _credencialTemporal;

        public frmConfiguracionInicial()
        {
            InitializeComponent();
            ConfigurarEstilos();
            ConfigurarBarraTitulo();
        }

        public frmConfiguracionInicial(
            UsuarioControlador usuarioControlador)
            : this()
        {
            _usuarioControlador = usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));
        }

        private void btnCrearAdministrador_Click(
            object sender,
            EventArgs e)
        {
            lblError.Visible = false;

            try
            {
                btnCrearAdministrador.Enabled = false;

                _credencialTemporal =
                    _usuarioControlador.CrearAdministradorInicial(
                        txtNombreUsuario.Text,
                        txtNombreCompleto.Text);

                MostrarResultado();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                btnCrearAdministrador.Enabled = true;
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible completar la configuración inicial. Verifica la conexión con la base de datos e inténtalo nuevamente.");

                btnCrearAdministrador.Enabled = true;
            }
        }

        private void btnCerrarVentana_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }

        private void ConfigurarBarraTitulo()
        {
            ComportamientoVentanaDialogo
                .AplicarSinElevacion(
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

        private void ConfigurarEstilos()
        {
            Icon =
                Properties.Resources.IconoAplicacion;

            picLogo.Image =
                Properties.Resources.LogoAplicacion;

            BackColor =
                PaletaColores.FondoAplicacion;

            pnlBarraTitulo.BackColor =
                PaletaColores.BarraSuperior;

            lblNombreAplicacion.ForeColor =
                PaletaColores.Navy;

            pnlMarca.BackColor =
                PaletaColores.Navy;

            pnlContenido.BackColor =
                PaletaColores.FondoAplicacion;

            pnlTarjeta.BackColor =
                PaletaColores.Superficie;

            pnlDatos.BackColor =
                PaletaColores.Superficie;

            pnlResultado.BackColor =
                PaletaColores.Superficie;

            lblMarcaSistema.ForeColor =
                PaletaColores.AccionPrincipal;

            lblMarcaTitulo.ForeColor =
                PaletaColores.TextoSobreOscuro;

            lblMarcaSubtitulo.ForeColor =
                PaletaColores.Borde;

            lblTitulo.ForeColor =
                PaletaColores.TextoPrincipal;

            lblDescripcion.ForeColor =
                PaletaColores.TextoSecundario;

            lblNombreCompleto.ForeColor =
                PaletaColores.TextoPrincipal;

            lblNombreUsuario.ForeColor =
                PaletaColores.TextoPrincipal;

            lblError.BackColor =
                PaletaColores.FondoError;

            lblError.ForeColor =
                PaletaColores.Error;

            lblResultadoTitulo.ForeColor =
                PaletaColores.Exito;

            lblResultadoDescripcion.ForeColor =
                PaletaColores.TextoSecundario;

            lblTemporalTitulo.ForeColor =
                PaletaColores.TextoPrincipal;

            lblContrasenaTemporal.BackColor =
                PaletaColores.FondoAdvertencia;

            lblContrasenaTemporal.ForeColor =
                PaletaColores.Navy;

            lblAdvertencia.BackColor =
                PaletaColores.FondoAdvertencia;

            lblAdvertencia.ForeColor =
                PaletaColores.Advertencia;

            txtNombreCompleto.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            txtNombreCompleto.StateCommon.Border.Color2 =
                PaletaColores.Borde;

            txtNombreUsuario.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            txtNombreUsuario.StateCommon.Border.Color2 =
                PaletaColores.Borde;

            EstilosBotones.AplicarPrincipal(
                btnCrearAdministrador);

            EstilosBotones.AplicarSecundario(
                btnCopiar);

            EstilosBotones.AplicarPrincipal(
                btnFinalizar);

            lblError.Visible =
                false;
        }

        private void MostrarResultado()
        {
            lblContrasenaTemporal.Text =
                _credencialTemporal.ContrasenaTemporal;

            pnlDatos.Visible = false;
            pnlResultado.Visible = true;

            AcceptButton = btnFinalizar;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void btnCopiar_Click(
            object sender,
            EventArgs e)
        {
            if (_credencialTemporal == null ||
                string.IsNullOrWhiteSpace(
                    _credencialTemporal.ContrasenaTemporal))
            {
                return;
            }

            try
            {
                Clipboard.SetText(
                    _credencialTemporal.ContrasenaTemporal);

                btnCopiar.Values.Text = "Copiada";
            }
            catch (ExternalException)
            {
                MessageBox.Show(
                    this,
                    "No fue posible copiar la contraseña temporal al portapapeles.",
                    "No se pudo copiar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnFinalizar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (_credencialTemporal != null &&
                DialogResult != DialogResult.OK)
            {
                MessageBox.Show(
                    this,
                    "Debes guardar la contraseña temporal y finalizar la configuración antes de cerrar esta ventana.",
                    "Configuración inicial pendiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                e.Cancel = true;
                return;
            }

            base.OnFormClosing(e);
        }
    }
}