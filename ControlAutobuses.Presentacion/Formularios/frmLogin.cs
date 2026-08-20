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
            ConfigurarBarraTitulo();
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

        private void txtContrasena_TextChanged(
            object sender,
            EventArgs e)
        {
            bool hayContrasena =
                txtContrasena.TextLength > 0;

            if (!hayContrasena)
            {
                OcultarContrasena();
            }

            btnMostrarContrasena.Visible =
                hayContrasena;

            ActualizarIconoContrasena();
        }

        private void btnMostrarContrasena_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left
                ||
                txtContrasena.TextLength == 0)
            {
                return;
            }

            txtContrasena.UseSystemPasswordChar =
                false;

            ActualizarIconoContrasena();
        }

        private void btnMostrarContrasena_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            OcultarContrasena();

            txtContrasena.Focus();

            txtContrasena.SelectionStart =
                txtContrasena.TextLength;
        }

        private void btnMostrarContrasena_MouseLeave(
            object sender,
            EventArgs e)
        {
            OcultarContrasena();
        }

        private void OcultarContrasena()
        {
            txtContrasena.UseSystemPasswordChar =
                true;

            ActualizarIconoContrasena();
        }

        private void ActualizarIconoContrasena()
        {
            bool contrasenaOculta =
                txtContrasena.UseSystemPasswordChar;

            btnMostrarContrasena.Values.Text =
                string.Empty;

            btnMostrarContrasena.Values.Image =
                contrasenaOculta
                    ? Iconos.Acciones.Ojo(
                        Iconos.RolVisual.Secundario)
                    : Iconos.Acciones.OjoCerrado(
                        Iconos.RolVisual.Secundario);

            btnMostrarContrasena.AccessibleName =
                contrasenaOculta
                    ? "Mantener presionado para mostrar la contraseña"
                    : "Suelta para ocultar la contraseña";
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

            EstilosBotones.AplicarSoloIcono(
                btnMostrarContrasena,
                PaletaColores.Superficie);

            btnMostrarContrasena.Visible =
                false;

            AjustarBotonMostrarContrasena();

            ActualizarIconoContrasena();

            EstilosBotones.AplicarPrincipal(
                btnIniciarSesion);

            lblError.Visible =
                false;
        }

        protected override void OnShown(
            EventArgs e)
        {
            base.OnShown(e);

            AjustarBotonMostrarContrasena();
        }

        private void AjustarBotonMostrarContrasena()
        {
            if (txtContrasena == null
                ||
                btnMostrarContrasena == null)
            {
                return;
            }

            int margenVertical =
                Math.Max(
                    1,
                    txtContrasena.Height / 24);

            int margenDerecho =
                Math.Max(
                    5,
                    (int)Math.Round(
                        txtContrasena.Height *
                        0.12F));

            int ladoBoton =
                Math.Max(
                    24,
                    txtContrasena.Height -
                    (margenVertical * 2));

            btnMostrarContrasena.Width =
                ladoBoton;

            btnMostrarContrasena.Height =
                ladoBoton;

            btnMostrarContrasena.Left =
                txtContrasena.Right -
                ladoBoton -
                margenDerecho;

            btnMostrarContrasena.Top =
                txtContrasena.Top +
                margenVertical;

            txtContrasena.StateCommon.Content.Padding =
                new Padding(
                    0,
                    0,
                    ladoBoton +
                    margenDerecho +
                    6,
                    0);

            btnMostrarContrasena.BringToFront();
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