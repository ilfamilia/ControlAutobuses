using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Dialogos;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Formularios
{
    public partial class frmLogin : KryptonForm
    {
        private readonly UsuarioControlador _usuarioControlador;

        public UsuarioAutenticacionDto UsuarioAutenticado
        {
            get;
            private set;
        }

        public frmLogin()
        {
            InitializeComponent();
        }

        public frmLogin(
            UsuarioControlador usuarioControlador)
            : this()
        {
            _usuarioControlador = usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));
        }

        private void btnIniciarSesion_Click(
            object sender,
            EventArgs e)
        {
            OcultarError();

            try
            {
                btnIniciarSesion.Enabled = false;

                UsuarioAutenticado =
                    _usuarioControlador.Autenticar(
                        txtNombreUsuario.Text,
                        txtContrasena.Text);

                if (UsuarioAutenticado.DebeCambiarContrasena)
                {
                    bool cambioCompletado =
                        MostrarCambioContrasenaObligatorio();

                    if (!cambioCompletado)
                    {
                        CancelarAutenticacion();
                        return;
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);

                btnIniciarSesion.Enabled = true;

                txtContrasena.Clear();
                txtContrasena.Focus();
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible iniciar sesión. Verifica la conexión con la base de datos e inténtalo nuevamente.");

                btnIniciarSesion.Enabled = true;

                txtContrasena.Clear();
                txtContrasena.Focus();
            }
        }

        private bool MostrarCambioContrasenaObligatorio()
        {
            using (dlgCambioContrasenaObligatorio dialogo =
                new dlgCambioContrasenaObligatorio(
                    _usuarioControlador))
            {
                return dialogo.ShowDialog(this) ==
                    DialogResult.OK;
            }
        }

        private void CancelarAutenticacion()
        {
            _usuarioControlador.CerrarSesion();

            UsuarioAutenticado = null;

            btnIniciarSesion.Enabled = true;

            txtContrasena.Clear();
            txtContrasena.Focus();

            MostrarError(
                "Debes cambiar tu contraseña para continuar.");
        }

        private void btnMostrarContrasena_Click(
            object sender,
            EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar =
                !txtContrasena.UseSystemPasswordChar;

            btnMostrarContrasena.Values.Text =
                txtContrasena.UseSystemPasswordChar
                    ? "Mostrar"
                    : "Ocultar";

            txtContrasena.Focus();

            txtContrasena.SelectionStart =
                txtContrasena.TextLength;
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