using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgCambioContrasenaObligatorio : KryptonForm
    {
        private readonly UsuarioControlador _usuarioControlador;
        private bool _cambioCompletado;

        public dlgCambioContrasenaObligatorio()
        {
            InitializeComponent();
            ConfigurarEstilos();
            ConfigurarBarraTitulo();
        }

        public dlgCambioContrasenaObligatorio(
            UsuarioControlador usuarioControlador)
            : this()
        {
            _usuarioControlador = usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));
        }

        private void btnCerrarVentana_Click(
            object sender,
            EventArgs e)
        {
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

        private void btnCambiarContrasena_Click(
            object sender,
            EventArgs e)
        {
            OcultarError();

            if (txtNuevaContrasena.Text !=
                txtConfirmarContrasena.Text)
            {
                MostrarError(
                    "Las contraseñas no coinciden.");

                txtConfirmarContrasena.Clear();
                txtConfirmarContrasena.Focus();

                return;
            }

            try
            {
                btnCambiarContrasena.Enabled = false;

                _usuarioControlador
                    .CambiarContrasenaObligatoria(
                        txtNuevaContrasena.Text);

                _cambioCompletado = true;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                btnCambiarContrasena.Enabled = true;
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar la contraseña. Inténtalo nuevamente.");

                btnCambiarContrasena.Enabled = true;
            }
        }

        private void btnMostrarContrasenas_Click(
            object sender,
            EventArgs e)
        {
            bool ocultar =
                !txtNuevaContrasena.UseSystemPasswordChar;

            txtNuevaContrasena.UseSystemPasswordChar =
                ocultar;

            txtConfirmarContrasena.UseSystemPasswordChar =
                ocultar;

            btnMostrarContrasenas.Values.Text =
                ocultar
                    ? "Mostrar"
                    : "Ocultar";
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

            lblEncabezado.ForeColor =
                PaletaColores.AccionPrincipal;

            lblTitulo.ForeColor =
                PaletaColores.TextoPrincipal;

            lblDescripcion.ForeColor =
                PaletaColores.TextoSecundario;

            lblNuevaContrasena.ForeColor =
                PaletaColores.TextoPrincipal;

            lblConfirmarContrasena.ForeColor =
                PaletaColores.TextoPrincipal;

            lblAyuda.ForeColor =
                PaletaColores.TextoDeshabilitado;

            lblError.BackColor =
                PaletaColores.FondoError;

            lblError.ForeColor =
                PaletaColores.Error;

            txtNuevaContrasena.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            txtNuevaContrasena.StateCommon.Border.Color2 =
                PaletaColores.Borde;

            txtConfirmarContrasena.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            txtConfirmarContrasena.StateCommon.Border.Color2 =
                PaletaColores.Borde;

            EstilosBotones.AplicarSecundario(
                btnMostrarContrasenas);

            EstilosBotones.AplicarPrincipal(
                btnCambiarContrasena);

            lblError.Visible =
                false;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void OcultarError()
        {
            lblError.Visible = false;
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (!_cambioCompletado &&
                DialogResult != DialogResult.OK)
            {
                DialogResult = DialogResult.Cancel;
            }

            base.OnFormClosing(e);
        }
    }
}