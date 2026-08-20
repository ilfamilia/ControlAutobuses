using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.Presentacion.Dialogos;
using ControlAutobuses.Presentacion.Estilos;
using ControlAutobuses.Presentacion.Vistas;
using Krypton.Toolkit;
using System;
using System.Drawing;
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

        private Rectangle _limitesRestaurados;
        private bool _estaMaximizado;
        private bool _arrastrandoVentana;
        private bool _arrastreActivado;
        private bool _maximizadoAlIniciarArrastre;
        private bool _ajustandoLimitesVentana;

        private Point _puntoInicioArrastrePantalla;
        private Rectangle _limitesInicioArrastre;
        private double _proporcionHorizontalArrastre;
        private int _desplazamientoVerticalArrastre;

        private ToolTip _toolTipNavegacion;
        private bool _sidebarResponsivoInicializado;
        private bool _sidebarCompacto;

        private FiltroRedimensionVentana
            _filtroRedimensionVentana;

        private bool _redimensionandoVentana;
        private ZonaRedimension _zonaRedimensionActiva;
        private Point _puntoInicioRedimension;
        private Rectangle _limitesInicioRedimension;

        private const int AnchoSidebarExpandido =
            240;

        private const int AnchoSidebarCompacto =
            72;

        private const int AnchoBreakpointSidebar =
            1200;

        private const int MargenHorizontalSidebarExpandido =
            16;

        private const int MargenHorizontalSidebarCompacto =
            8;

        private const int SeparacionBotonesSidebar =
            4;

        private const int PosicionInicialBotonesSidebar =
            78;

        private const int MargenRedimensionBase =
            7;

        public frmPrincipal()
        {
            InitializeComponent();
            ConfigurarBranding();
            ConfigurarBarraTitulo();
            ConfigurarBotonesNavegacion();
            ConfigurarBotonesVentana();
            ConfigurarIconos();
            ConfigurarSidebarResponsivo();
            ConfigurarRedimensionVentana();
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

            ActualizarDistribucionBotonesSidebar();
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
                EstilosBotones.AplicarNavegacion(
                    boton);
            }

            btnCerrarSesion.StateCommon.Content
                .ShortText.Color1 =
                PaletaColores.Borde;

            btnCerrarSesion.StateCommon.Content
                .ShortText.Color2 =
                PaletaColores.Borde;
        }

        private void ConfigurarSidebarResponsivo()
        {
            _toolTipNavegacion =
                new ToolTip();

            _toolTipNavegacion.InitialDelay =
                350;

            _toolTipNavegacion.ReshowDelay =
                100;

            _toolTipNavegacion.AutoPopDelay =
                5000;

            _sidebarResponsivoInicializado =
                true;

            ActualizarModoSidebar(
                true);
        }

        private void ActualizarModoSidebar(
            bool forzar = false)
        {
            if (!_sidebarResponsivoInicializado
                ||
                pnlSidebar == null)
            {
                return;
            }

            bool compacto =
                ClientSize.Width <
                AnchoBreakpointSidebar;

            int anchoObjetivo =
                compacto
                    ? AnchoSidebarCompacto
                    : AnchoSidebarExpandido;

            if (!forzar
                &&
                _sidebarCompacto ==
                compacto
                &&
                pnlSidebar.Width ==
                anchoObjetivo)
            {
                return;
            }

            _sidebarCompacto =
                compacto;

            pnlSidebar.SuspendLayout();

            try
            {
                pnlSidebar.Width =
                    anchoObjetivo;

                ActualizarMarcaSidebar();
                ActualizarPresentacionBotonesSidebar();
                ActualizarDistribucionBotonesSidebar();
            }
            finally
            {
                pnlSidebar.ResumeLayout(
                    true);
            }
        }

        private void ActualizarMarcaSidebar()
        {
            picLogo.Visible =
                true;

            if (_sidebarCompacto)
            {
                picLogo.Location =
                    new Point(
                        (AnchoSidebarCompacto -
                         picLogo.Width) / 2,
                        24);

                lblMarca.Visible =
                    false;
            }
            else
            {
                picLogo.Location =
                    new Point(
                        20,
                        24);

                lblMarca.Visible =
                    true;

                lblMarca.Text =
                    "AUTOBUSES";

                lblMarca.Location =
                    new Point(
                        60,
                        24);

                lblMarca.Size =
                    new Size(
                        155,
                        38);

                lblMarca.TextAlign =
                    ContentAlignment.MiddleLeft;
            }
        }

        private void ActualizarPresentacionBotonesSidebar()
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
                AplicarPresentacionBotonSidebar(
                    boton);
            }
        }

        private void AplicarPresentacionBotonSidebar(
            KryptonButton boton)
        {
            string texto =
                ObtenerTextoBotonSidebar(
                    boton);

            int margenHorizontal =
                _sidebarCompacto
                    ? MargenHorizontalSidebarCompacto
                    : MargenHorizontalSidebarExpandido;

            boton.Left =
                margenHorizontal;

            boton.Width =
                pnlSidebar.Width -
                (margenHorizontal * 2);

            boton.Values.Text =
                _sidebarCompacto
                    ? string.Empty
                    : texto;

            boton.StateCommon.Content.Image.ImageH =
                _sidebarCompacto
                    ? PaletteRelativeAlign.Center
                    : PaletteRelativeAlign.Near;

            _toolTipNavegacion.SetToolTip(
                boton,
                _sidebarCompacto
                    ? texto
                    : string.Empty);
        }

        private void ActualizarDistribucionBotonesSidebar()
        {
            if (pnlSidebar == null)
            {
                return;
            }

            KryptonButton[] botonesPrincipales =
            {
                btnDashboard,
                btnAsignaciones,
                btnChoferes,
                btnAutobuses,
                btnRutas,
                btnUsuarios
            };

            int y =
                PosicionInicialBotonesSidebar;

            foreach (KryptonButton boton
                in botonesPrincipales)
            {
                if (!boton.Visible)
                {
                    continue;
                }

                boton.Top =
                    y;

                y +=
                    boton.Height +
                    SeparacionBotonesSidebar;
            }

            int margenHorizontal =
                _sidebarCompacto
                    ? MargenHorizontalSidebarCompacto
                    : MargenHorizontalSidebarExpandido;

            int anchoBoton =
                pnlSidebar.Width -
                (margenHorizontal * 2);

            btnCambiarContrasena.Left =
                margenHorizontal;

            btnCambiarContrasena.Width =
                anchoBoton;

            btnCerrarSesion.Left =
                margenHorizontal;

            btnCerrarSesion.Width =
                anchoBoton;
        }

        private static string ObtenerTextoBotonSidebar(
            KryptonButton boton)
        {
            if (boton.Name ==
                "btnDashboard")
            {
                return "Dashboard";
            }

            if (boton.Name ==
                "btnAsignaciones")
            {
                return "Asignaciones";
            }

            if (boton.Name ==
                "btnChoferes")
            {
                return "Choferes";
            }

            if (boton.Name ==
                "btnAutobuses")
            {
                return "Autobuses";
            }

            if (boton.Name ==
                "btnRutas")
            {
                return "Rutas";
            }

            if (boton.Name ==
                "btnUsuarios")
            {
                return "Usuarios";
            }

            if (boton.Name ==
                "btnCambiarContrasena")
            {
                return "Cambiar contraseña";
            }

            if (boton.Name ==
                "btnCerrarSesion")
            {
                return "Cerrar sesión";
            }

            return boton.Values.Text;
        }

        private void ConfigurarBotonesVentana()
        {
            EstilosBotones.AplicarControlVentana(
                btnMinimizar);

            EstilosBotones.AplicarControlVentana(
                btnMaximizar);

            EstilosBotones.AplicarCerrarVentana(
                btnCerrar);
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

        private void ActualizarIconoNavegacion(
            KryptonButton boton,
            bool seleccionado)
        {
            if (boton == btnDashboard)
            {
                boton.Values.Image =
                    seleccionado
                        ? Iconos.Navegacion.DashboardSeleccionado
                        : Iconos.Navegacion.Dashboard;

                return;
            }

            if (boton == btnAsignaciones)
            {
                boton.Values.Image =
                    seleccionado
                        ? Iconos.Navegacion.AsignacionesSeleccionado
                        : Iconos.Navegacion.Asignaciones;

                return;
            }

            if (boton == btnChoferes)
            {
                boton.Values.Image =
                    seleccionado
                        ? Iconos.Navegacion.ChoferesSeleccionado
                        : Iconos.Navegacion.Choferes;

                return;
            }

            if (boton == btnAutobuses)
            {
                boton.Values.Image =
                    seleccionado
                        ? Iconos.Navegacion.AutobusesSeleccionado
                        : Iconos.Navegacion.Autobuses;

                return;
            }

            if (boton == btnRutas)
            {
                boton.Values.Image =
                    seleccionado
                        ? Iconos.Navegacion.RutasSeleccionado
                        : Iconos.Navegacion.Rutas;

                return;
            }

            if (boton == btnUsuarios)
            {
                boton.Values.Image =
                    seleccionado
                        ? Iconos.Navegacion.UsuariosSeleccionado
                        : Iconos.Navegacion.Usuarios;
            }
        }

        private void ConfigurarRedimensionVentana()
        {
            if (_filtroRedimensionVentana != null)
            {
                return;
            }

            _filtroRedimensionVentana =
                new FiltroRedimensionVentana(
                    this);

            Application.AddMessageFilter(
                _filtroRedimensionVentana);
        }

        private bool ProcesarMensajeRedimension(
            ref Message mensaje)
        {
            if (IsDisposed
                ||
                !IsHandleCreated
                ||
                !Visible)
            {
                return false;
            }

            if (mensaje.Msg ==
                WM_MOUSEMOVE)
            {
                if (_redimensionandoVentana)
                {
                    AplicarRedimension(
                        Cursor.Position);

                    return true;
                }

                if (!MensajePerteneceAlFormulario(
                        mensaje.HWnd))
                {
                    return false;
                }

                ZonaRedimension zona =
                    ObtenerZonaRedimension(
                        Cursor.Position);

                ActualizarCursorRedimension(
                    zona);

                return false;
            }

            if (mensaje.Msg ==
                WM_LBUTTONDOWN)
            {
                if (_estaMaximizado
                    ||
                    WindowState !=
                    FormWindowState.Normal
                    ||
                    !MensajePerteneceAlFormulario(
                        mensaje.HWnd))
                {
                    return false;
                }

                ZonaRedimension zona =
                    ObtenerZonaRedimension(
                        Cursor.Position);

                if (zona ==
                    ZonaRedimension.Ninguna)
                {
                    return false;
                }

                IniciarRedimension(
                    zona,
                    Cursor.Position);

                return true;
            }

            if (mensaje.Msg ==
                WM_LBUTTONUP
                &&
                _redimensionandoVentana)
            {
                FinalizarRedimension();

                return true;
            }

            return false;
        }

        private bool MensajePerteneceAlFormulario(
            IntPtr handle)
        {
            Control control =
                Control.FromHandle(
                    handle);

            if (control == null)
            {
                return false;
            }

            return control == this
                ||
                Contains(
                    control);
        }

        private ZonaRedimension ObtenerZonaRedimension(
            Point puntoPantalla)
        {
            if (_estaMaximizado
                ||
                WindowState !=
                FormWindowState.Normal)
            {
                return ZonaRedimension.Ninguna;
            }

            Rectangle limites =
                Bounds;

            int margen =
                Math.Max(
                    5,
                    (int)Math.Round(
                        MargenRedimensionBase *
                        DeviceDpi /
                        96F));

            Rectangle zonaExterior =
                Rectangle.Inflate(
                    limites,
                    margen,
                    margen);

            if (!zonaExterior.Contains(
                    puntoPantalla))
            {
                return ZonaRedimension.Ninguna;
            }

            bool izquierda =
                puntoPantalla.X >=
                    limites.Left - margen
                &&
                puntoPantalla.X <=
                    limites.Left + margen;

            bool derecha =
                puntoPantalla.X >=
                    limites.Right - margen
                &&
                puntoPantalla.X <=
                    limites.Right + margen;

            bool arriba =
                puntoPantalla.Y >=
                    limites.Top - margen
                &&
                puntoPantalla.Y <=
                    limites.Top + margen;

            bool abajo =
                puntoPantalla.Y >=
                    limites.Bottom - margen
                &&
                puntoPantalla.Y <=
                    limites.Bottom + margen;

            if (arriba &&
                izquierda)
            {
                return ZonaRedimension.SuperiorIzquierda;
            }

            if (arriba &&
                derecha)
            {
                return ZonaRedimension.SuperiorDerecha;
            }

            if (abajo &&
                izquierda)
            {
                return ZonaRedimension.InferiorIzquierda;
            }

            if (abajo &&
                derecha)
            {
                return ZonaRedimension.InferiorDerecha;
            }

            if (izquierda)
            {
                return ZonaRedimension.Izquierda;
            }

            if (derecha)
            {
                return ZonaRedimension.Derecha;
            }

            if (arriba)
            {
                return ZonaRedimension.Superior;
            }

            if (abajo)
            {
                return ZonaRedimension.Inferior;
            }

            return ZonaRedimension.Ninguna;
        }

        private void IniciarRedimension(
            ZonaRedimension zona,
            Point puntoPantalla)
        {
            _redimensionandoVentana =
                true;

            _zonaRedimensionActiva =
                zona;

            _puntoInicioRedimension =
                puntoPantalla;

            _limitesInicioRedimension =
                Bounds;

            Capture =
                true;
        }

        private void AplicarRedimension(
            Point puntoPantalla)
        {
            if (!_redimensionandoVentana
                ||
                _zonaRedimensionActiva ==
                ZonaRedimension.Ninguna)
            {
                return;
            }

            int diferenciaX =
                puntoPantalla.X -
                _puntoInicioRedimension.X;

            int diferenciaY =
                puntoPantalla.Y -
                _puntoInicioRedimension.Y;

            int izquierda =
                _limitesInicioRedimension.Left;

            int arriba =
                _limitesInicioRedimension.Top;

            int derecha =
                _limitesInicioRedimension.Right;

            int abajo =
                _limitesInicioRedimension.Bottom;

            bool modificaIzquierda =
                _zonaRedimensionActiva ==
                    ZonaRedimension.Izquierda
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.SuperiorIzquierda
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.InferiorIzquierda;

            bool modificaDerecha =
                _zonaRedimensionActiva ==
                    ZonaRedimension.Derecha
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.SuperiorDerecha
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.InferiorDerecha;

            bool modificaArriba =
                _zonaRedimensionActiva ==
                    ZonaRedimension.Superior
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.SuperiorIzquierda
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.SuperiorDerecha;

            bool modificaAbajo =
                _zonaRedimensionActiva ==
                    ZonaRedimension.Inferior
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.InferiorIzquierda
                ||
                _zonaRedimensionActiva ==
                    ZonaRedimension.InferiorDerecha;

            if (modificaIzquierda)
            {
                izquierda +=
                    diferenciaX;
            }

            if (modificaDerecha)
            {
                derecha +=
                    diferenciaX;
            }

            if (modificaArriba)
            {
                arriba +=
                    diferenciaY;
            }

            if (modificaAbajo)
            {
                abajo +=
                    diferenciaY;
            }

            int anchoMinimo =
                Math.Max(
                    1,
                    MinimumSize.Width);

            int altoMinimo =
                Math.Max(
                    1,
                    MinimumSize.Height);

            if (derecha -
                izquierda <
                anchoMinimo)
            {
                if (modificaIzquierda)
                {
                    izquierda =
                        derecha -
                        anchoMinimo;
                }
                else
                {
                    derecha =
                        izquierda +
                        anchoMinimo;
                }
            }

            if (abajo -
                arriba <
                altoMinimo)
            {
                if (modificaArriba)
                {
                    arriba =
                        abajo -
                        altoMinimo;
                }
                else
                {
                    abajo =
                        arriba +
                        altoMinimo;
                }
            }

            _ajustandoLimitesVentana =
                true;

            try
            {
                Bounds =
                    Rectangle.FromLTRB(
                        izquierda,
                        arriba,
                        derecha,
                        abajo);
            }
            finally
            {
                _ajustandoLimitesVentana =
                    false;
            }
        }

        private void FinalizarRedimension()
        {
            Capture =
                false;

            _redimensionandoVentana =
                false;

            _zonaRedimensionActiva =
                ZonaRedimension.Ninguna;

            _limitesRestaurados =
                Bounds;

            ActualizarModoSidebar(
                true);
        }

        private static void ActualizarCursorRedimension(
            ZonaRedimension zona)
        {
            switch (zona)
            {
                case ZonaRedimension.Izquierda:
                case ZonaRedimension.Derecha:
                    Cursor.Current =
                        Cursors.SizeWE;
                    break;

                case ZonaRedimension.Superior:
                case ZonaRedimension.Inferior:
                    Cursor.Current =
                        Cursors.SizeNS;
                    break;

                case ZonaRedimension.SuperiorIzquierda:
                case ZonaRedimension.InferiorDerecha:
                    Cursor.Current =
                        Cursors.SizeNWSE;
                    break;

                case ZonaRedimension.SuperiorDerecha:
                case ZonaRedimension.InferiorIzquierda:
                    Cursor.Current =
                        Cursors.SizeNESW;
                    break;
            }
        }

        private void ConfigurarBranding()
        {
            AplicarIconoVentana();

            picLogo.Image =
                Properties.Resources.LogoAplicacion;
        }

        private void AplicarIconoVentana()
        {
            ShowIcon =
                true;

            ShowInTaskbar =
                true;

            Icon =
                Properties.Resources.IconoAplicacion;
        }

        protected override void OnShown(
            EventArgs e)
        {
            base.OnShown(e);

            AplicarIconoVentana();
        }

        private void ConfigurarBarraTitulo()
        {
            pnlBarraTitulo.MouseMove +=
                pnlBarraTitulo_MouseMove;

            pnlBarraTitulo.MouseUp +=
                pnlBarraTitulo_MouseUp;

            lblNombreAplicacion.MouseMove +=
                pnlBarraTitulo_MouseMove;

            lblNombreAplicacion.MouseUp +=
                pnlBarraTitulo_MouseUp;

            ConfigurarControlArrastrable(
                lblNombreUsuario);

            ConfigurarControlArrastrable(
                lblRolUsuario);
        }

        private void ConfigurarControlArrastrable(
            Control control)
        {
            control.MouseDown +=
                pnlBarraTitulo_MouseDown;

            control.MouseMove +=
                pnlBarraTitulo_MouseMove;

            control.MouseUp +=
                pnlBarraTitulo_MouseUp;

            control.MouseDoubleClick +=
                pnlBarraTitulo_MouseDoubleClick;
        }

        private void frmPrincipal_Load(
            object sender,
            EventArgs e)
        {
            AjustarVentanaInicialAlAreaTrabajo();

            _limitesRestaurados =
                Bounds;

            _estaMaximizado =
                false;

            ActualizarBotonMaximizar();
        }

        private void AjustarVentanaInicialAlAreaTrabajo()
        {
            Screen pantalla =
                Screen.FromRectangle(
                    Bounds);

            Rectangle areaTrabajo =
                pantalla.WorkingArea;

            int margen =
                Math.Max(
                    16,
                    (int)Math.Round(
                        24F *
                        DeviceDpi /
                        96F));

            int anchoDisponible =
                Math.Max(
                    1,
                    areaTrabajo.Width -
                    (margen * 2));

            int altoDisponible =
                Math.Max(
                    1,
                    areaTrabajo.Height -
                    (margen * 2));

            int ancho =
                Math.Max(
                    MinimumSize.Width,
                    Math.Min(
                        Width,
                        anchoDisponible));

            int alto =
                Math.Max(
                    MinimumSize.Height,
                    Math.Min(
                        Height,
                        altoDisponible));

            int x =
                areaTrabajo.Left +
                (areaTrabajo.Width -
                 ancho) / 2;

            int y =
                areaTrabajo.Top +
                (areaTrabajo.Height -
                 alto) / 2;

            _ajustandoLimitesVentana =
                true;

            try
            {
                WindowState =
                    FormWindowState.Normal;

                Bounds =
                    new Rectangle(
                        x,
                        y,
                        ancho,
                        alto);
            }
            finally
            {
                _ajustandoLimitesVentana =
                    false;
            }
        }

        private void frmPrincipal_LocationChanged(
            object sender,
            EventArgs e)
        {
            ActualizarLimitesRestaurados();
        }

        protected override void OnResize(
            EventArgs e)
        {
            base.OnResize(
                e);

            ActualizarLimitesRestaurados();
            ActualizarBotonMaximizar();
            ActualizarModoSidebar();
        }

        private void ActualizarLimitesRestaurados()
        {
            if (_ajustandoLimitesVentana
                ||
                _estaMaximizado
                ||
                _arrastrandoVentana
                ||
                _redimensionandoVentana
                ||
                WindowState !=
                FormWindowState.Normal)
            {
                return;
            }

            _limitesRestaurados =
                Bounds;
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

            Control origen =
                sender as Control;

            if (origen == null)
            {
                return;
            }

            Point puntoPantalla =
                origen.PointToScreen(
                    e.Location);

            _arrastrandoVentana =
                true;

            _arrastreActivado =
                false;

            _maximizadoAlIniciarArrastre =
                _estaMaximizado;

            _puntoInicioArrastrePantalla =
                puntoPantalla;

            _limitesInicioArrastre =
                Bounds;

            _proporcionHorizontalArrastre =
                ClientSize.Width > 0
                    ? (double)(
                        puntoPantalla.X -
                        Left) /
                        ClientSize.Width
                    : 0.5D;

            _desplazamientoVerticalArrastre =
                puntoPantalla.Y -
                Top;

            origen.Capture =
                true;
        }

        private void pnlBarraTitulo_MouseMove(
            object sender,
            MouseEventArgs e)
        {
            if (!_arrastrandoVentana
                ||
                (Control.MouseButtons &
                 MouseButtons.Left) !=
                MouseButtons.Left)
            {
                return;
            }

            Control origen =
                sender as Control;

            if (origen == null)
            {
                return;
            }

            Point puntoPantalla =
                origen.PointToScreen(
                    e.Location);

            int desplazamientoX =
                puntoPantalla.X -
                _puntoInicioArrastrePantalla.X;

            int desplazamientoY =
                puntoPantalla.Y -
                _puntoInicioArrastrePantalla.Y;

            if (!_arrastreActivado)
            {
                Size zonaArrastre =
                    SystemInformation.DragSize;

                if (Math.Abs(
                        desplazamientoX) <
                    zonaArrastre.Width / 2
                    &&
                    Math.Abs(
                        desplazamientoY) <
                    zonaArrastre.Height / 2)
                {
                    return;
                }

                _arrastreActivado =
                    true;

                if (_maximizadoAlIniciarArrastre)
                {
                    RestaurarParaArrastre(
                        puntoPantalla);

                    _puntoInicioArrastrePantalla =
                        puntoPantalla;

                    _limitesInicioArrastre =
                        Bounds;

                    desplazamientoX =
                        0;

                    desplazamientoY =
                        0;
                }
            }

            if (_estaMaximizado)
            {
                return;
            }

            Location =
                new Point(
                    _limitesInicioArrastre.Left +
                    desplazamientoX,
                    _limitesInicioArrastre.Top +
                    desplazamientoY);
        }

        private void pnlBarraTitulo_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            Control origen =
                sender as Control;

            if (origen != null)
            {
                origen.Capture =
                    false;
            }

            _arrastrandoVentana =
                false;

            _arrastreActivado =
                false;

            _maximizadoAlIniciarArrastre =
                false;

            ActualizarLimitesRestaurados();
        }

        private void pnlBarraTitulo_MouseDoubleClick(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button !=
                MouseButtons.Left)
            {
                return;
            }

            _arrastrandoVentana =
                false;

            _arrastreActivado =
                false;

            AlternarMaximizado();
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
            if (_estaMaximizado)
            {
                RestaurarVentana();
            }
            else
            {
                MaximizarVentana();
            }

            ActualizarBotonMaximizar();
        }

        private void MaximizarVentana()
        {
            if (_estaMaximizado)
            {
                return;
            }

            if (WindowState ==
                FormWindowState.Minimized)
            {
                WindowState =
                    FormWindowState.Normal;
            }

            if (_limitesRestaurados.Width <= 0
                ||
                _limitesRestaurados.Height <= 0)
            {
                _limitesRestaurados =
                    Bounds;
            }

            Screen pantalla =
                Screen.FromRectangle(
                    Bounds);

            _ajustandoLimitesVentana =
                true;

            try
            {
                _estaMaximizado =
                    true;

                Bounds =
                    pantalla.WorkingArea;
            }
            finally
            {
                _ajustandoLimitesVentana =
                    false;
            }
        }

        private void RestaurarVentana()
        {
            if (!_estaMaximizado)
            {
                return;
            }

            Rectangle limites =
                ObtenerLimitesRestauradosValidos(
                    _limitesRestaurados);

            _ajustandoLimitesVentana =
                true;

            try
            {
                _estaMaximizado =
                    false;

                WindowState =
                    FormWindowState.Normal;

                Bounds =
                    limites;
            }
            finally
            {
                _ajustandoLimitesVentana =
                    false;
            }

            _limitesRestaurados =
                Bounds;
        }

        private void RestaurarParaArrastre(
            Point puntoPantalla)
        {
            Rectangle limites =
                ObtenerLimitesRestauradosValidos(
                    _limitesRestaurados);

            int ancho =
                limites.Width;

            int alto =
                limites.Height;

            int x =
                puntoPantalla.X -
                (int)Math.Round(
                    ancho *
                    _proporcionHorizontalArrastre);

            int desplazamientoY =
                Math.Min(
                    _desplazamientoVerticalArrastre,
                    pnlBarraTitulo.Height -
                    1);

            int y =
                puntoPantalla.Y -
                desplazamientoY;

            Rectangle restaurado =
                new Rectangle(
                    x,
                    y,
                    ancho,
                    alto);

            Screen pantalla =
                Screen.FromPoint(
                    puntoPantalla);

            restaurado =
                AjustarLimitesVisibles(
                    restaurado,
                    pantalla.WorkingArea);

            _ajustandoLimitesVentana =
                true;

            try
            {
                _estaMaximizado =
                    false;

                WindowState =
                    FormWindowState.Normal;

                Bounds =
                    restaurado;
            }
            finally
            {
                _ajustandoLimitesVentana =
                    false;
            }

            _limitesRestaurados =
                Bounds;

            ActualizarBotonMaximizar();
        }

        private Rectangle ObtenerLimitesRestauradosValidos(
            Rectangle limites)
        {
            if (limites.Width <= 0
                ||
                limites.Height <= 0)
            {
                limites =
                    new Rectangle(
                        Location,
                        Size);
            }

            Screen pantalla =
                Screen.FromRectangle(
                    limites);

            return AjustarLimitesVisibles(
                limites,
                pantalla.WorkingArea);
        }

        private static Rectangle AjustarLimitesVisibles(
            Rectangle limites,
            Rectangle areaTrabajo)
        {
            int ancho =
                Math.Min(
                    limites.Width,
                    areaTrabajo.Width);

            int alto =
                Math.Min(
                    limites.Height,
                    areaTrabajo.Height);

            int x =
                limites.X;

            int y =
                limites.Y;

            if (x <
                areaTrabajo.Left)
            {
                x =
                    areaTrabajo.Left;
            }

            if (y <
                areaTrabajo.Top)
            {
                y =
                    areaTrabajo.Top;
            }

            if (x + ancho >
                areaTrabajo.Right)
            {
                x =
                    areaTrabajo.Right -
                    ancho;
            }

            if (y + alto >
                areaTrabajo.Bottom)
            {
                y =
                    areaTrabajo.Bottom -
                    alto;
            }

            return new Rectangle(
                x,
                y,
                ancho,
                alto);
        }

        private void ActualizarBotonMaximizar()
        {
            if (btnMaximizar == null
                ||
                btnMaximizar.IsDisposed)
            {
                return;
            }

            btnMaximizar.Values.Image =
                _estaMaximizado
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

                _vistaDashboard.UltimaActualizacionCambiada +=
                    vistaDashboard_UltimaActualizacionCambiada;
            }

            lblUltimaActualizacionVista.Text =
                _vistaDashboard.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;

            CargarVista(
                _vistaDashboard);

            _vistaDashboard.ReiniciarVista();
        }

        private void vistaDashboard_UltimaActualizacionCambiada(
            object sender,
            EventArgs e)
        {
            if (_vistaDashboard == null
                ||
                _vistaDashboard.IsDisposed)
            {
                return;
            }

            lblUltimaActualizacionVista.Text =
                _vistaDashboard.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;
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

                _vistaAsignaciones.UltimaActualizacionCambiada +=
                    vistaAsignaciones_UltimaActualizacionCambiada;
            }

            lblUltimaActualizacionVista.Text =
                _vistaAsignaciones.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;

            CargarVista(
                _vistaAsignaciones);

            _vistaAsignaciones.ReiniciarVista();
        }

        private void vistaAsignaciones_UltimaActualizacionCambiada(
            object sender,
            EventArgs e)
        {
            if (_vistaAsignaciones == null
                ||
                _vistaAsignaciones.IsDisposed)
            {
                return;
            }

            lblUltimaActualizacionVista.Text =
                _vistaAsignaciones.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;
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

                _vistaChoferes.UltimaActualizacionCambiada +=
                    vistaChoferes_UltimaActualizacionCambiada;
            }

            lblUltimaActualizacionVista.Text =
                _vistaChoferes.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;

            CargarVista(
                _vistaChoferes);

            _vistaChoferes.ReiniciarVista();
        }

        private void vistaChoferes_UltimaActualizacionCambiada(
            object sender,
            EventArgs e)
        {
            if (_vistaChoferes == null
                ||
                _vistaChoferes.IsDisposed)
            {
                return;
            }

            lblUltimaActualizacionVista.Text =
                _vistaChoferes.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;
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

                _vistaAutobuses.UltimaActualizacionCambiada +=
                    vistaAutobuses_UltimaActualizacionCambiada;
            }

            lblUltimaActualizacionVista.Text =
                _vistaAutobuses.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;

            CargarVista(
                _vistaAutobuses);

            _vistaAutobuses.ReiniciarVista();
        }

        private void vistaAutobuses_UltimaActualizacionCambiada(
            object sender,
            EventArgs e)
        {
            if (_vistaAutobuses == null
                ||
                _vistaAutobuses.IsDisposed)
            {
                return;
            }

            lblUltimaActualizacionVista.Text =
                _vistaAutobuses.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;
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

                _vistaRutas.UltimaActualizacionCambiada +=
                    vistaRutas_UltimaActualizacionCambiada;
            }

            lblUltimaActualizacionVista.Text =
                _vistaRutas.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;

            CargarVista(
                _vistaRutas);

            _vistaRutas.ReiniciarVista();
        }

        private void vistaRutas_UltimaActualizacionCambiada(
            object sender,
            EventArgs e)
        {
            if (_vistaRutas == null
                ||
                _vistaRutas.IsDisposed)
            {
                return;
            }

            lblUltimaActualizacionVista.Text =
                _vistaRutas.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;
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

                _vistaUsuarios.UltimaActualizacionCambiada +=
                    vistaUsuarios_UltimaActualizacionCambiada;
            }

            lblUltimaActualizacionVista.Text =
                _vistaUsuarios.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;

            CargarVista(
                _vistaUsuarios);

            _vistaUsuarios.ReiniciarVista();
        }

        private void vistaUsuarios_UltimaActualizacionCambiada(
            object sender,
            EventArgs e)
        {
            if (_vistaUsuarios == null
                ||
                _vistaUsuarios.IsDisposed)
            {
                return;
            }

            lblUltimaActualizacionVista.Text =
                _vistaUsuarios.UltimaActualizacion;

            lblUltimaActualizacionVista.Visible =
                true;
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

            EstilosBotones.AplicarNavegacionSeleccionada(
                botonSeleccionado);

            ActualizarIconoNavegacion(
                botonSeleccionado,
                true);

            AplicarPresentacionBotonSidebar(
                botonSeleccionado);

            lblTituloVista.Text =
                titulo;

            lblDescripcionVista.Text =
                descripcion;

            lblUltimaActualizacionVista.Text =
                "Sin actualizar";

            lblUltimaActualizacionVista.Visible =
                false;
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
                EstilosBotones.AplicarNavegacion(
                    boton);

                ActualizarIconoNavegacion(
                    boton,
                    false);

                AplicarPresentacionBotonSidebar(
                    boton);
            }
        }

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            if (_filtroRedimensionVentana != null)
            {
                Application.RemoveMessageFilter(
                    _filtroRedimensionVentana);

                _filtroRedimensionVentana =
                    null;
            }

            if (_toolTipNavegacion != null)
            {
                _toolTipNavegacion.Dispose();
                _toolTipNavegacion = null;
            }

            base.OnFormClosed(
                e);
        }

        private enum ZonaRedimension
        {
            Ninguna,
            Izquierda,
            Derecha,
            Superior,
            Inferior,
            SuperiorIzquierda,
            SuperiorDerecha,
            InferiorIzquierda,
            InferiorDerecha
        }

        private sealed class FiltroRedimensionVentana
            : IMessageFilter
        {
            private readonly frmPrincipal
                _formulario;

            internal FiltroRedimensionVentana(
                frmPrincipal formulario)
            {
                _formulario =
                    formulario;
            }

            public bool PreFilterMessage(
                ref Message m)
            {
                return _formulario != null
                    &&
                    _formulario.ProcesarMensajeRedimension(
                        ref m);
            }
        }

        private const int WM_MOUSEMOVE =
            0x0200;

        private const int WM_LBUTTONDOWN =
            0x0201;

        private const int WM_LBUTTONUP =
            0x0202;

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

    }
}