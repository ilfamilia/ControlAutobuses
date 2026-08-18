using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Drawing;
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
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnCambiarContrasena_Click(
            object sender,
            EventArgs e)
        {
            CambiarContrasena();
        }

        private void CambiarContrasena()
        {
            if (_usuarioControlador == null)
            {
                MostrarError(
                    "No se pudo inicializar el controlador de usuarios.");
                return;
            }

            string contrasenaActual = txtContrasenaActual.Text;
            string nuevaContrasena = txtNuevaContrasena.Text;
            string confirmacion = txtConfirmarContrasena.Text;

            if (string.IsNullOrWhiteSpace(contrasenaActual))
            {
                MostrarError("Debes ingresar tu contraseña actual.");
                txtContrasenaActual.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(nuevaContrasena))
            {
                MostrarError("Debes ingresar la nueva contraseña.");
                txtNuevaContrasena.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(confirmacion))
            {
                MostrarError("Debes confirmar la nueva contraseña.");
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
                Cursor = Cursors.WaitCursor;
                btnCambiarContrasena.Enabled = false;

                _usuarioControlador.CambiarMiContrasena(
                    contrasenaActual,
                    nuevaContrasena);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                btnCambiarContrasena.Enabled = true;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                btnCambiarContrasena.Enabled = true;
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar la contraseña.");

                btnCambiarContrasena.Enabled = true;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(btnCambiarContrasena);
            ConfigurarBotonSecundario(btnCancelar);
            lblError.Visible = false;
        }

        private static void ConfigurarBotonPrincipal(
            KryptonButton boton)
        {
            boton.Cursor = Cursors.Hand;
            boton.StateCommon.Back.Color1 = Color.FromArgb(252, 163, 17);
            boton.StateCommon.Back.Color2 = Color.FromArgb(252, 163, 17);
            boton.StateCommon.Border.Rounding = 8F;
            boton.StateCommon.Border.Width = 0;
            boton.StateCommon.Content.ShortText.Color1 = Color.FromArgb(13, 13, 13);
            boton.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            boton.StateTracking.Back.Color1 = Color.FromArgb(232, 146, 0);
            boton.StateTracking.Back.Color2 = Color.FromArgb(232, 146, 0);
        }

        private static void ConfigurarBotonSecundario(
            KryptonButton boton)
        {
            boton.Cursor = Cursors.Hand;
            boton.StateCommon.Back.Color1 = Color.White;
            boton.StateCommon.Back.Color2 = Color.White;
            boton.StateCommon.Border.Color1 = Color.FromArgb(197, 208, 217);
            boton.StateCommon.Border.Rounding = 8F;
            boton.StateCommon.Border.Width = 1;
            boton.StateCommon.Content.ShortText.Color1 = Color.FromArgb(20, 33, 61);
            boton.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            boton.StateTracking.Back.Color1 = Color.FromArgb(229, 229, 229);
            boton.StateTracking.Back.Color2 = Color.FromArgb(229, 229, 229);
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
    }
}