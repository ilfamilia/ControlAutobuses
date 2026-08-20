using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgCambiarContrasena : KryptonForm
    {
        private readonly UsuarioControlador _usuarioControlador;

        public dlgCambiarContrasena()
        {
            InitializeComponent();
            ConfigurarEstilos();
            ConfigurarBarraTitulo();
        }

        public dlgCambiarContrasena(
            UsuarioControlador usuarioControlador)
            : this()
        {
            _usuarioControlador =
                usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void btnCerrarVentana_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void btnCambiarContrasena_Click(
            object sender,
            EventArgs e)
        {
            CambiarContrasena();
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

        private void CambiarContrasena()
        {
            if (_usuarioControlador == null)
            {
                MostrarError(
                    "No se pudo inicializar el controlador de usuarios.");

                return;
            }

            string contrasenaActual =
                txtContrasenaActual.Text;

            string nuevaContrasena =
                txtNuevaContrasena.Text;

            string confirmacion =
                txtConfirmarContrasena.Text;

            if (string.IsNullOrWhiteSpace(
                    contrasenaActual))
            {
                MostrarError(
                    "Debes ingresar tu contraseña actual.");

                txtContrasenaActual.Focus();

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    nuevaContrasena))
            {
                MostrarError(
                    "Debes ingresar la nueva contraseña.");

                txtNuevaContrasena.Focus();

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    confirmacion))
            {
                MostrarError(
                    "Debes confirmar la nueva contraseña.");

                txtConfirmarContrasena.Focus();

                return;
            }

            if (!string.Equals(
                    nuevaContrasena,
                    confirmacion,
                    StringComparison.Ordinal))
            {
                MostrarError(
                    "La nueva contraseña y su confirmación no coinciden.");

                txtConfirmarContrasena.SelectAll();
                txtConfirmarContrasena.Focus();

                return;
            }

            OcultarError();

            try
            {
                Cursor =
                    Cursors.WaitCursor;

                btnCambiarContrasena.Enabled =
                    false;

                _usuarioControlador.CambiarMiContrasena(
                    contrasenaActual,
                    nuevaContrasena);

                DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(
                    ex.Message);

                btnCambiarContrasena.Enabled =
                    true;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(
                    ex.Message);

                btnCambiarContrasena.Enabled =
                    true;
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar la contraseña.");

                btnCambiarContrasena.Enabled =
                    true;
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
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

            pnlAcciones.BackColor =
                PaletaColores.Superficie;

            lblTitulo.ForeColor =
                PaletaColores.TextoSobreOscuro;

            lblDescripcionTitulo.ForeColor =
                PaletaColores.Borde;

            lblNotaSeguridad.ForeColor =
                PaletaColores.TextoSecundario;

            lblContrasenaActual.ForeColor =
                PaletaColores.TextoSecundario;

            lblNuevaContrasena.ForeColor =
                PaletaColores.TextoSecundario;

            lblConfirmarContrasena.ForeColor =
                PaletaColores.TextoSecundario;

            lblError.BackColor =
                PaletaColores.FondoError;

            lblError.ForeColor =
                PaletaColores.Error;

            EstilosBotones.AplicarPrincipal(
                btnCambiarContrasena);

            EstilosBotones.AplicarSecundario(
                btnCancelar);

            lblError.Visible =
                false;
        }

        private void MostrarError(
            string mensaje)
        {
            lblError.Text =
                mensaje;

            lblError.Visible =
                true;
        }

        private void OcultarError()
        {
            lblError.Visible =
                false;
        }
    }
}