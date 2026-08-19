using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Dialogos;
using ControlAutobuses.Presentacion.Estilos;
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
            ConfigurarEstilos();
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

        private void ConfigurarEstilos()
        {
            Icon =
                Properties.Resources.IconoAplicacion;

            picLogo.Image =
                Properties.Resources.LogoAplicacion;

            BackColor =
                PaletaColores.FondoAplicacion;

            pnlMarca.BackColor =
                PaletaColores.Navy;

            pnlContenido.BackColor =
                PaletaColores.FondoAplicacion;

            pnlTarjeta.BackColor =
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

            lblNombreUsuario.ForeColor =
                PaletaColores.TextoPrincipal;

            lblContrasena.ForeColor =
                PaletaColores.TextoPrincipal;

            lblPie.ForeColor =
                PaletaColores.TextoDeshabilitado;

            lblError.BackColor =
                PaletaColores.FondoError;

            lblError.ForeColor =
                PaletaColores.Error;

            txtNombreUsuario.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            txtNombreUsuario.StateCommon.Border.Color2 =
                PaletaColores.Borde;

            txtContrasena.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            txtContrasena.StateCommon.Border.Color2 =
                PaletaColores.Borde;

            EstilosBotones.AplicarSecundario(
                btnMostrarContrasena);

            EstilosBotones.AplicarPrincipal(
                btnIniciarSesion);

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
    }
}