using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.LogicaNegocio.Excepciones;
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
        }

        public dlgCambioContrasenaObligatorio(
            UsuarioControlador usuarioControlador)
            : this()
        {
            _usuarioControlador = usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));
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