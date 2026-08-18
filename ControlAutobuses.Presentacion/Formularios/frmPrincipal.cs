using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.Presentacion.Dialogos;
using ControlAutobuses.Presentacion.Estilos;
using ControlAutobuses.Presentacion.Vistas;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Formularios
{
    public partial class frmPrincipal : KryptonForm
    {
        private readonly SesionUsuario _sesionUsuario;
        private readonly UsuarioControlador _usuarioControlador;
        private readonly RolControlador _rolControlador;
        private readonly AutorizacionUsuario _autorizacion;

        private readonly DashboardControlador _dashboardControlador;
        private readonly AsignacionControlador _asignacionControlador;
        private readonly HistorialAsignacionControlador
            _historialAsignacionControlador;

        private readonly ChoferControlador _choferControlador;
        private readonly AutobusControlador _autobusControlador;
        private readonly RutaControlador _rutaControlador;

        private ucDashboard _vistaDashboard;
        private ucAsignaciones _vistaAsignaciones;
        private ucChoferes _vistaChoferes;
        private ucAutobuses _vistaAutobuses;
        private ucRutas _vistaRutas;
        private ucUsuarios _vistaUsuarios;

        private bool _cerrarAplicacion;

        public frmPrincipal()
        {
            InitializeComponent();
            ConfigurarBotonesNavegacion();
            ConfigurarIconos();
        }

        public frmPrincipal(
            SesionUsuario sesionUsuario,
            UsuarioControlador usuarioControlador,
            RolControlador rolControlador,
            AutorizacionUsuario autorizacion,
            DashboardControlador dashboardControlador,
            AsignacionControlador asignacionControlador,
            HistorialAsignacionControlador historialAsignacionControlador,
            ChoferControlador choferControlador,
            AutobusControlador autobusControlador,
            RutaControlador rutaControlador)
            : this()
        {
            _sesionUsuario =
                sesionUsuario
                ?? throw new ArgumentNullException(
                    nameof(sesionUsuario));

            _usuarioControlador =
                usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));

            _rolControlador =
                rolControlador
                ?? throw new ArgumentNullException(
                    nameof(rolControlador));

            _autorizacion =
                autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));

            _dashboardControlador =
                dashboardControlador
                ?? throw new ArgumentNullException(
                    nameof(dashboardControlador));

            _asignacionControlador =
                asignacionControlador
                ?? throw new ArgumentNullException(
                    nameof(asignacionControlador));

            _historialAsignacionControlador =
                historialAsignacionControlador
                ?? throw new ArgumentNullException(
                    nameof(historialAsignacionControlador));

            _choferControlador =
                choferControlador
                ?? throw new ArgumentNullException(
                    nameof(choferControlador));

            _autobusControlador =
                autobusControlador
                ?? throw new ArgumentNullException(
                    nameof(autobusControlador));

            _rutaControlador =
                rutaControlador
                ?? throw new ArgumentNullException(
                    nameof(rutaControlador));

            InicializarSesion();
        }

        public bool CerrarAplicacion
        {
            get
            {
                return _cerrarAplicacion;
            }
        }

        private void InicializarSesion()
        {
            if (!_sesionUsuario.HaySesionActiva)
            {
                throw new InvalidOperationException(
                    "No existe una sesión de usuario activa.");
            }

            lblNombreUsuario.Text =
                _sesionUsuario.UsuarioActual.NombreCompleto;

            lblRolUsuario.Text =
                _sesionUsuario.UsuarioActual.NombreRol;

            ConfigurarNavegacion();
            MostrarDashboard();
        }

        private void ConfigurarNavegacion()
        {
            btnDashboard.Visible =
                _autorizacion.TienePermiso(
                    Permiso.VerDashboard);

            btnAsignaciones.Visible =
                _autorizacion.TienePermiso(
                    Permiso.VerAsignaciones);

            btnChoferes.Visible =
                _autorizacion.TienePermiso(
                    Permiso.VerChoferes);

            btnAutobuses.Visible =
                _autorizacion.TienePermiso(
                    Permiso.VerAutobuses);

            btnRutas.Visible =
                _autorizacion.TienePermiso(
                    Permiso.VerRutas);

            bool administrarUsuarios =
                _autorizacion.TienePermiso(
                    Permiso.AdministrarUsuarios);

            btnUsuarios.Visible =
                administrarUsuarios;

            lblSeccionAdministracion.Visible =
                administrarUsuarios;
        }

        private void ConfigurarBotonesNavegacion()
        {
            KryptonButton[] botones =
            {
                btnDashboard,
                btnAsignaciones,
                btnChoferes,
                btnAutobuses,
                btnRutas,
                btnUsuarios,
                btnCambiarContrasena,
                btnCerrarSesion
            };

            foreach (KryptonButton boton in botones)
            {
                boton.Cursor =
                    Cursors.Hand;

                boton.StateCommon.Back.Color1 =
                    Color.FromArgb(
                        20,
                        33,
                        61);

                boton.StateCommon.Back.Color2 =
                    Color.FromArgb(
                        20,
                        33,
                        61);

                boton.StateCommon.Border.Rounding =
                    8F;

                boton.StateCommon.Border.Width =
                    0;

                boton.StateCommon.Content
                    .ShortText.Color1 =
                    Color.White;

                boton.StateCommon.Content
                    .ShortText.Font =
                    new Font(
                        "Segoe UI Semibold",
                        9.5F,
                        FontStyle.Bold);

                boton.StateCommon.Content
                    .ShortText.TextH =
                    PaletteRelativeAlign.Near;

                boton.StateCommon.Content
                    .Image.ImageH =
                    PaletteRelativeAlign.Near;

                boton.StateCommon.Content.Padding =
                    new Padding(
                        12,
                        0,
                        0,
                        0);

                boton.StateTracking.Back.Color1 =
                    Color.FromArgb(
                        64,
                        91,
                        115);

                boton.StateTracking.Back.Color2 =
                    Color.FromArgb(
                        64,
                        91,
                        115);
            }

            btnCerrarSesion.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    197,
                    208,
                    217);
        }

        private void ConfigurarIconos()
        {
            btnDashboard.Values.Image =
                Iconos.Navegacion.Dashboard;

            btnAsignaciones.Values.Image =
                Iconos.Navegacion.Asignaciones;

            btnChoferes.Values.Image =
                Iconos.Navegacion.Choferes;

            btnAutobuses.Values.Image =
                Iconos.Navegacion.Autobuses;

            btnRutas.Values.Image =
                Iconos.Navegacion.Rutas;

            btnUsuarios.Values.Image =
                Iconos.Navegacion.Usuarios;

            btnCambiarContrasena.Values.Image =
                Iconos.Navegacion.CambiarContrasena;

            btnCerrarSesion.Values.Image =
                Iconos.Navegacion.CerrarSesion;

            btnMinimizar.Values.Text =
                string.Empty;

            btnMaximizar.Values.Text =
                string.Empty;

            btnCerrar.Values.Text =
                string.Empty;

            btnMinimizar.Values.Image =
                Iconos.Ventana.Minimizar;

            btnCerrar.Values.Image =
                Iconos.Ventana.Cerrar;

            btnMinimizar.StateCommon.Content
                .Image.ImageH =
                PaletteRelativeAlign.Center;

            btnMaximizar.StateCommon.Content
                .Image.ImageH =
                PaletteRelativeAlign.Center;

            btnCerrar.StateCommon.Content
                .Image.ImageH =
                PaletteRelativeAlign.Center;

            ActualizarBotonMaximizar();
        }

        private void frmPrincipal_Load(
            object sender,
            EventArgs e)
        {
            ActualizarMaximizedBounds();
        }

        private void frmPrincipal_LocationChanged(
            object sender,
            EventArgs e)
        {
            ActualizarMaximizedBounds();
        }

        private void ActualizarMaximizedBounds()
        {
            Screen pantalla =
                Screen.FromControl(this);

            MaximizedBounds =
                pantalla.WorkingArea;
        }

        private void pnlBarraTitulo_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button !=
                MouseButtons.Left)
            {
                return;
            }

            ReleaseCapture();

            SendMessage(
                Handle,
                WM_NCLBUTTONDOWN,
                HT_CAPTION,
                0);
        }

        private void pnlBarraTitulo_MouseDoubleClick(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button ==
                MouseButtons.Left)
            {
                AlternarMaximizado();
            }
        }

        private void btnMinimizar_Click(
            object sender,
            EventArgs e)
        {
            WindowState =
                FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(
            object sender,
            EventArgs e)
        {
            AlternarMaximizado();
        }

        private void AlternarMaximizado()
        {
            if (WindowState ==
                FormWindowState.Maximized)
            {
                WindowState =
                    FormWindowState.Normal;
            }
            else
            {
                ActualizarMaximizedBounds();

                WindowState =
                    FormWindowState.Maximized;
            }

            ActualizarBotonMaximizar();
        }

        private void ActualizarBotonMaximizar()
        {
            btnMaximizar.Values.Image =
                WindowState ==
                FormWindowState.Maximized
                    ? Iconos.Ventana.Restaurar
                    : Iconos.Ventana.Maximizar;
        }

        private void btnCerrar_Click(
            object sender,
            EventArgs e)
        {
            _cerrarAplicacion = true;
            Close();
        }

        private void btnCambiarContrasena_Click(
            object sender,
            EventArgs e)
        {
            using (dlgCambiarContrasena dialogo =
                new dlgCambiarContrasena(
                    _usuarioControlador))
            {
                if (dialogo.ShowDialog(this) !=
                    DialogResult.OK)
                {
                    return;
                }
            }

            MessageBox.Show(
                this,
                "La contraseña se cambió correctamente.",
                "Contraseña actualizada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnCerrarSesion_Click(
            object sender,
            EventArgs e)
        {
            _usuarioControlador.CerrarSesion();

            _cerrarAplicacion =
                false;

            DialogResult =
                DialogResult.Retry;

            Close();
        }

        private void btnDashboard_Click(
            object sender,
            EventArgs e)
        {
            MostrarDashboard();
        }

        private void btnAsignaciones_Click(
            object sender,
            EventArgs e)
        {
            MostrarAsignaciones();
        }

        private void btnChoferes_Click(
            object sender,
            EventArgs e)
        {
            MostrarChoferes();
        }

        private void btnAutobuses_Click(
            object sender,
            EventArgs e)
        {
            MostrarAutobuses();
        }

        private void btnRutas_Click(
            object sender,
            EventArgs e)
        {
            MostrarRutas();
        }

        private void btnUsuarios_Click(
            object sender,
            EventArgs e)
        {
            MostrarUsuarios();
        }

        private void MostrarDashboard()
        {
            SeleccionarModulo(
                btnDashboard,
                "Dashboard",
                "Resumen general de la operación.");

            if (_vistaDashboard == null ||
                _vistaDashboard.IsDisposed)
            {
                _vistaDashboard =
                    new ucDashboard(
                        _dashboardControlador);

                _vistaDashboard.Dock =
                    DockStyle.Fill;
            }

            CargarVista(
                _vistaDashboard);

            _vistaDashboard.Recargar();
        }

        private void MostrarAsignaciones()
        {
            SeleccionarModulo(
                btnAsignaciones,
                "Asignaciones",
                "Gestión de asignaciones de choferes, autobuses y rutas.");

            if (_vistaAsignaciones == null ||
                _vistaAsignaciones.IsDisposed)
            {
                _vistaAsignaciones =
                    new ucAsignaciones(
                        _asignacionControlador,
                        _historialAsignacionControlador,
                        _autorizacion,
                        _choferControlador,
                        _autobusControlador,
                        _rutaControlador);

                _vistaAsignaciones.Dock =
                    DockStyle.Fill;
            }

            CargarVista(
                _vistaAsignaciones);

            _vistaAsignaciones.Recargar();
        }

        private void MostrarChoferes()
        {
            SeleccionarModulo(
                btnChoferes,
                "Choferes",
                "Consulta y administración de los choferes registrados.");

            if (_vistaChoferes == null ||
                _vistaChoferes.IsDisposed)
            {
                _vistaChoferes =
                    new ucChoferes(
                        _choferControlador,
                        _autorizacion);

                _vistaChoferes.Dock =
                    DockStyle.Fill;
            }

            CargarVista(
                _vistaChoferes);

            _vistaChoferes.Recargar();
        }

        private void MostrarAutobuses()
        {
            SeleccionarModulo(
                btnAutobuses,
                "Autobuses",
                "Consulta y administración de la flota de autobuses.");

            if (_vistaAutobuses == null ||
                _vistaAutobuses.IsDisposed)
            {
                _vistaAutobuses =
                    new ucAutobuses(
                        _autobusControlador,
                        _autorizacion);

                _vistaAutobuses.Dock =
                    DockStyle.Fill;
            }

            CargarVista(
                _vistaAutobuses);

            _vistaAutobuses.Recargar();
        }

        private void MostrarRutas()
        {
            SeleccionarModulo(
                btnRutas,
                "Rutas",
                "Consulta y administración de las rutas disponibles.");

            if (_vistaRutas == null ||
                _vistaRutas.IsDisposed)
            {
                _vistaRutas =
                    new ucRutas(
                        _rutaControlador,
                        _autorizacion);

                _vistaRutas.Dock =
                    DockStyle.Fill;
            }

            CargarVista(
                _vistaRutas);

            _vistaRutas.Recargar();
        }

        private void MostrarUsuarios()
        {
            SeleccionarModulo(
                btnUsuarios,
                "Usuarios",
                "Administración de usuarios y accesos al sistema.");

            if (_vistaUsuarios == null ||
                _vistaUsuarios.IsDisposed)
            {
                _vistaUsuarios =
                    new ucUsuarios(
                        _usuarioControlador,
                        _rolControlador,
                        _sesionUsuario,
                        _autorizacion);

                _vistaUsuarios.Dock =
                    DockStyle.Fill;
            }

            CargarVista(
                _vistaUsuarios);

            _vistaUsuarios.Recargar();
        }

        private void MostrarModuloPendiente(
            KryptonButton boton,
            string titulo,
            string descripcion)
        {
            SeleccionarModulo(
                boton,
                titulo,
                descripcion);

            Label mensaje =
                new Label();

            mensaje.Dock =
                DockStyle.Fill;

            mensaje.Font =
                new Font(
                    "Segoe UI",
                    11F);

            mensaje.ForeColor =
                Color.FromArgb(
                    123,
                    146,
                    166);

            mensaje.Text =
                "El contenido de este módulo se implementará en el siguiente bloque.";

            mensaje.TextAlign =
                ContentAlignment.MiddleCenter;

            CargarVista(
                mensaje);
        }

        private void CargarVista(
            Control vista)
        {
            pnlContenido.SuspendLayout();

            pnlContenido.Controls.Clear();

            vista.Dock =
                DockStyle.Fill;

            pnlContenido.Controls.Add(
                vista);

            pnlContenido.ResumeLayout();

            vista.BringToFront();
        }

        private void SeleccionarModulo(
            KryptonButton botonSeleccionado,
            string titulo,
            string descripcion)
        {
            RestablecerBotonesNavegacion();

            botonSeleccionado.StateCommon.Back.Color1 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            botonSeleccionado.StateCommon.Back.Color2 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            botonSeleccionado.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    13,
                    13,
                    13);

            lblTituloVista.Text =
                titulo;

            lblDescripcionVista.Text =
                descripcion;
        }

        private void RestablecerBotonesNavegacion()
        {
            KryptonButton[] botones =
            {
                btnDashboard,
                btnAsignaciones,
                btnChoferes,
                btnAutobuses,
                btnRutas,
                btnUsuarios
            };

            foreach (KryptonButton boton in botones)
            {
                boton.StateCommon.Back.Color1 =
                    Color.FromArgb(
                        20,
                        33,
                        61);

                boton.StateCommon.Back.Color2 =
                    Color.FromArgb(
                        20,
                        33,
                        61);

                boton.StateCommon.Content
                    .ShortText.Color1 =
                    Color.White;
            }
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (!_cerrarAplicacion &&
                DialogResult !=
                DialogResult.Retry)
            {
                _cerrarAplicacion =
                    true;
            }

            base.OnFormClosing(e);
        }

        private const int WM_NCLBUTTONDOWN =
            0x00A1;

        private const int HT_CAPTION =
            0x0002;

        [DllImport("user32.dll")]
        private static extern bool
            ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr
            SendMessage(
                IntPtr hWnd,
                int msg,
                int wParam,
                int lParam);
    }
}