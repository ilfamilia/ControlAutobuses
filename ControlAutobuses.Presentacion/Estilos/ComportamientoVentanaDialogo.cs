using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Estilos
{
    public static class ComportamientoVentanaDialogo
    {
        private const int WmNcLButtonDown =
            0x00A1;

        private const int HtCaption =
            0x0002;

        private const int DwmwaNcRenderingPolicy =
            2;

        private const int DwmncrpEnabled =
            2;

        private const int GrosorBorde =
            2;

        private const int MargenRedimensionBase =
            7;

        [StructLayout(LayoutKind.Sequential)]
        private struct MargenesDwm
        {
            public int Izquierdo;
            public int Derecho;
            public int Superior;
            public int Inferior;
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hWnd,
            int atributo,
            ref int valorAtributo,
            int tamanoAtributo);

        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(
            IntPtr hWnd,
            ref MargenesDwm margenes);

        public static void AplicarFijo(
            Form formulario,
            params Control[] controlesArrastrables)
        {
            if (formulario == null)
            {
                throw new ArgumentNullException(
                    nameof(formulario));
            }

            formulario.FormBorderStyle =
                FormBorderStyle.None;

            AplicarBorde(
                formulario);

            formulario.HandleCreated +=
                delegate
                {
                    AplicarSombraNativa(
                        formulario);
                };

            if (formulario.IsHandleCreated)
            {
                AplicarSombraNativa(
                    formulario);
            }

            if (controlesArrastrables == null)
            {
                return;
            }

            foreach (Control control
                in controlesArrastrables)
            {
                if (control == null)
                {
                    continue;
                }

                control.MouseDown +=
                    delegate (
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
                            formulario.Handle,
                            WmNcLButtonDown,
                            new IntPtr(HtCaption),
                            IntPtr.Zero);
                    };
            }
        }


        public static void AplicarSinElevacion(
            Form formulario,
            params Control[] controlesArrastrables)
        {
            if (formulario == null)
            {
                throw new ArgumentNullException(
                    nameof(formulario));
            }

            formulario.FormBorderStyle =
                FormBorderStyle.None;

            if (controlesArrastrables == null)
            {
                return;
            }

            foreach (Control control
                in controlesArrastrables)
            {
                if (control == null)
                {
                    continue;
                }

                control.MouseDown +=
                    delegate (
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
                            formulario.Handle,
                            WmNcLButtonDown,
                            new IntPtr(HtCaption),
                            IntPtr.Zero);
                    };
            }
        }


        public static VentanaRedimensionable
            AplicarRedimensionable(
                Form formulario,
                params Control[] controlesArrastrables)
        {
            if (formulario == null)
            {
                throw new ArgumentNullException(
                    nameof(formulario));
            }

            formulario.FormBorderStyle =
                FormBorderStyle.None;

            AplicarBorde(
                formulario);

            formulario.HandleCreated +=
                delegate
                {
                    AplicarSombraNativa(
                        formulario);
                };

            if (formulario.IsHandleCreated)
            {
                AplicarSombraNativa(
                    formulario);
            }

            return new VentanaRedimensionable(
                formulario,
                controlesArrastrables);
        }

        private static void AplicarBorde(
            Form formulario)
        {
            Padding nuevoPadding =
                new Padding(
                    GrosorBorde);

            Padding paddingAnterior =
                formulario.Padding;

            if (paddingAnterior !=
                nuevoPadding)
            {
                Size tamanoCliente =
                    formulario.ClientSize;

                formulario.ClientSize =
                    new Size(
                        tamanoCliente.Width +
                        nuevoPadding.Horizontal -
                        paddingAnterior.Horizontal,

                        tamanoCliente.Height +
                        nuevoPadding.Vertical -
                        paddingAnterior.Vertical);

                formulario.Padding =
                    nuevoPadding;
            }

            formulario.BackColor =
                PaletaColores.TextoDeshabilitado;
        }

        private static void AplicarSombraNativa(
            Form formulario)
        {
            if (formulario == null ||
                formulario.IsDisposed ||
                !formulario.IsHandleCreated)
            {
                return;
            }

            try
            {
                int politica =
                    DwmncrpEnabled;

                DwmSetWindowAttribute(
                    formulario.Handle,
                    DwmwaNcRenderingPolicy,
                    ref politica,
                    Marshal.SizeOf(
                        typeof(int)));

                MargenesDwm margenes =
                    new MargenesDwm
                    {
                        Izquierdo = 1,
                        Derecho = 1,
                        Superior = 1,
                        Inferior = 1
                    };

                DwmExtendFrameIntoClientArea(
                    formulario.Handle,
                    ref margenes);
            }
            catch (DllNotFoundException)
            {
                // El borde personalizado permanece
                // como alternativa visual.
            }
            catch (EntryPointNotFoundException)
            {
                // El borde personalizado permanece
                // como alternativa visual.
            }
        }

        public sealed class VentanaRedimensionable
            : IDisposable
        {
            private readonly Form _formulario;
            private readonly Control[] _controlesArrastrables;

            private Rectangle _limitesRestaurados;

            private bool _estaMaximizado;
            private bool _arrastrandoVentana;
            private bool _arrastreActivado;
            private bool _maximizadoAlIniciarArrastre;
            private bool _ajustandoLimitesVentana;
            private bool _redimensionandoVentana;
            private bool _disposed;

            private Point _puntoInicioArrastrePantalla;
            private Rectangle _limitesInicioArrastre;
            private double _proporcionHorizontalArrastre;
            private int _desplazamientoVerticalArrastre;

            private ZonaRedimension
                _zonaRedimensionActiva;

            private Point _puntoInicioRedimension;
            private Rectangle _limitesInicioRedimension;

            private readonly FiltroRedimensionVentana
                _filtroRedimensionVentana;

            private const int WmMouseMove =
                0x0200;

            private const int WmLButtonDown =
                0x0201;

            private const int WmLButtonUp =
                0x0202;

            internal VentanaRedimensionable(
                Form formulario,
                Control[] controlesArrastrables)
            {
                _formulario =
                    formulario
                    ?? throw new ArgumentNullException(
                        nameof(formulario));

                _controlesArrastrables =
                    controlesArrastrables
                    ?? new Control[0];

                _limitesRestaurados =
                    _formulario.Bounds;

                foreach (Control control
                    in _controlesArrastrables)
                {
                    ConfigurarControlArrastrable(
                        control);
                }

                _formulario.Shown +=
                    formulario_Shown;

                _formulario.LocationChanged +=
                    formulario_LocationChanged;

                _formulario.Resize +=
                    formulario_Resize;

                _formulario.FormClosed +=
                    formulario_FormClosed;

                _filtroRedimensionVentana =
                    new FiltroRedimensionVentana(
                        this);

                Application.AddMessageFilter(
                    _filtroRedimensionVentana);
            }

            public event EventHandler
                EstadoMaximizadoCambiado;

            public bool EstaMaximizado
            {
                get
                {
                    return _estaMaximizado;
                }
            }

            public void Minimizar()
            {
                if (_disposed ||
                    _formulario.IsDisposed)
                {
                    return;
                }

                _formulario.WindowState =
                    FormWindowState.Minimized;
            }

            public void AlternarMaximizado()
            {
                if (_disposed ||
                    _formulario.IsDisposed)
                {
                    return;
                }

                if (_estaMaximizado)
                {
                    RestaurarVentana();
                }
                else
                {
                    MaximizarVentana();
                }

                NotificarEstadoMaximizadoCambiado();
            }

            private void ConfigurarControlArrastrable(
                Control control)
            {
                if (control == null)
                {
                    return;
                }

                control.MouseDown +=
                    controlArrastrable_MouseDown;

                control.MouseMove +=
                    controlArrastrable_MouseMove;

                control.MouseUp +=
                    controlArrastrable_MouseUp;

                control.MouseDoubleClick +=
                    controlArrastrable_MouseDoubleClick;
            }

            private void DesconfigurarControlArrastrable(
                Control control)
            {
                if (control == null)
                {
                    return;
                }

                control.MouseDown -=
                    controlArrastrable_MouseDown;

                control.MouseMove -=
                    controlArrastrable_MouseMove;

                control.MouseUp -=
                    controlArrastrable_MouseUp;

                control.MouseDoubleClick -=
                    controlArrastrable_MouseDoubleClick;
            }

            private void formulario_Shown(
                object sender,
                EventArgs e)
            {
                AjustarVentanaInicialAlAreaTrabajo();

                _limitesRestaurados =
                    _formulario.Bounds;

                _estaMaximizado =
                    false;

                NotificarEstadoMaximizadoCambiado();
            }

            private void AjustarVentanaInicialAlAreaTrabajo()
            {
                Screen pantalla =
                    Screen.FromRectangle(
                        _formulario.Bounds);

                Rectangle limitesAjustados =
                    AjustarLimitesVisibles(
                        _formulario.Bounds,
                        pantalla.WorkingArea);

                if (limitesAjustados ==
                    _formulario.Bounds)
                {
                    return;
                }

                _ajustandoLimitesVentana =
                    true;

                try
                {
                    _formulario.WindowState =
                        FormWindowState.Normal;

                    _formulario.Bounds =
                        limitesAjustados;
                }
                finally
                {
                    _ajustandoLimitesVentana =
                        false;
                }
            }

            private void formulario_LocationChanged(
                object sender,
                EventArgs e)
            {
                ActualizarLimitesRestaurados();
            }

            private void formulario_Resize(
                object sender,
                EventArgs e)
            {
                ActualizarLimitesRestaurados();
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
                    _formulario.WindowState !=
                    FormWindowState.Normal)
                {
                    return;
                }

                _limitesRestaurados =
                    _formulario.Bounds;
            }

            private void controlArrastrable_MouseDown(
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
                    _formulario.Bounds;

                _proporcionHorizontalArrastre =
                    _formulario.ClientSize.Width > 0
                        ? (double)(
                            puntoPantalla.X -
                            _formulario.Left) /
                            _formulario.ClientSize.Width
                        : 0.5D;

                _desplazamientoVerticalArrastre =
                    puntoPantalla.Y -
                    _formulario.Top;

                origen.Capture =
                    true;
            }

            private void controlArrastrable_MouseMove(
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
                            _formulario.Bounds;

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

                _formulario.Location =
                    new Point(
                        _limitesInicioArrastre.Left +
                        desplazamientoX,
                        _limitesInicioArrastre.Top +
                        desplazamientoY);
            }

            private void controlArrastrable_MouseUp(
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

            private void controlArrastrable_MouseDoubleClick(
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

            private void MaximizarVentana()
            {
                if (_estaMaximizado)
                {
                    return;
                }

                if (_formulario.WindowState ==
                    FormWindowState.Minimized)
                {
                    _formulario.WindowState =
                        FormWindowState.Normal;
                }

                if (_limitesRestaurados.Width <= 0
                    ||
                    _limitesRestaurados.Height <= 0)
                {
                    _limitesRestaurados =
                        _formulario.Bounds;
                }

                Screen pantalla =
                    Screen.FromRectangle(
                        _formulario.Bounds);

                _ajustandoLimitesVentana =
                    true;

                try
                {
                    _estaMaximizado =
                        true;

                    _formulario.WindowState =
                        FormWindowState.Normal;

                    _formulario.Bounds =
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

                    _formulario.WindowState =
                        FormWindowState.Normal;

                    _formulario.Bounds =
                        limites;
                }
                finally
                {
                    _ajustandoLimitesVentana =
                        false;
                }

                _limitesRestaurados =
                    _formulario.Bounds;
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
                        Math.Max(
                            0,
                            ObtenerAlturaBarraTitulo() -
                            1));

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

                    _formulario.WindowState =
                        FormWindowState.Normal;

                    _formulario.Bounds =
                        restaurado;
                }
                finally
                {
                    _ajustandoLimitesVentana =
                        false;
                }

                _limitesRestaurados =
                    _formulario.Bounds;

                NotificarEstadoMaximizadoCambiado();
            }

            private int ObtenerAlturaBarraTitulo()
            {
                foreach (Control control
                    in _controlesArrastrables)
                {
                    if (control != null &&
                        control.Height > 0)
                    {
                        return control.Height;
                    }
                }

                return 48;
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
                            _formulario.Location,
                            _formulario.Size);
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

            private bool ProcesarMensajeRedimension(
                ref Message mensaje)
            {
                if (_disposed
                    ||
                    _formulario.IsDisposed
                    ||
                    !_formulario.IsHandleCreated
                    ||
                    !_formulario.Visible)
                {
                    return false;
                }

                if (mensaje.Msg ==
                    WmMouseMove)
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
                    WmLButtonDown)
                {
                    if (_estaMaximizado
                        ||
                        _formulario.WindowState !=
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
                    WmLButtonUp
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

                return control ==
                    _formulario
                    ||
                    _formulario.Contains(
                        control);
            }

            private ZonaRedimension ObtenerZonaRedimension(
                Point puntoPantalla)
            {
                if (_estaMaximizado
                    ||
                    _formulario.WindowState !=
                    FormWindowState.Normal)
                {
                    return ZonaRedimension.Ninguna;
                }

                Rectangle limites =
                    _formulario.Bounds;

                int margen =
                    Math.Max(
                        5,
                        (int)Math.Round(
                            MargenRedimensionBase *
                            _formulario.DeviceDpi /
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
                    return ZonaRedimension
                        .SuperiorIzquierda;
                }

                if (arriba &&
                    derecha)
                {
                    return ZonaRedimension
                        .SuperiorDerecha;
                }

                if (abajo &&
                    izquierda)
                {
                    return ZonaRedimension
                        .InferiorIzquierda;
                }

                if (abajo &&
                    derecha)
                {
                    return ZonaRedimension
                        .InferiorDerecha;
                }

                if (izquierda)
                {
                    return ZonaRedimension
                        .Izquierda;
                }

                if (derecha)
                {
                    return ZonaRedimension
                        .Derecha;
                }

                if (arriba)
                {
                    return ZonaRedimension
                        .Superior;
                }

                if (abajo)
                {
                    return ZonaRedimension
                        .Inferior;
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
                    _formulario.Bounds;

                _formulario.Capture =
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
                        _formulario.MinimumSize.Width);

                int altoMinimo =
                    Math.Max(
                        1,
                        _formulario.MinimumSize.Height);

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
                    _formulario.Bounds =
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
                _formulario.Capture =
                    false;

                _redimensionandoVentana =
                    false;

                _zonaRedimensionActiva =
                    ZonaRedimension.Ninguna;

                _limitesRestaurados =
                    _formulario.Bounds;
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

            private void NotificarEstadoMaximizadoCambiado()
            {
                EventHandler manejador =
                    EstadoMaximizadoCambiado;

                if (manejador != null)
                {
                    manejador(
                        this,
                        EventArgs.Empty);
                }
            }

            private void formulario_FormClosed(
                object sender,
                FormClosedEventArgs e)
            {
                Dispose();
            }

            public void Dispose()
            {
                if (_disposed)
                {
                    return;
                }

                _disposed =
                    true;

                Application.RemoveMessageFilter(
                    _filtroRedimensionVentana);

                foreach (Control control
                    in _controlesArrastrables)
                {
                    DesconfigurarControlArrastrable(
                        control);
                }

                _formulario.Shown -=
                    formulario_Shown;

                _formulario.LocationChanged -=
                    formulario_LocationChanged;

                _formulario.Resize -=
                    formulario_Resize;

                _formulario.FormClosed -=
                    formulario_FormClosed;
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
                private readonly VentanaRedimensionable
                    _comportamiento;

                internal FiltroRedimensionVentana(
                    VentanaRedimensionable comportamiento)
                {
                    _comportamiento =
                        comportamiento;
                }

                public bool PreFilterMessage(
                    ref Message m)
                {
                    return _comportamiento != null
                        &&
                        _comportamiento
                            .ProcesarMensajeRedimension(
                                ref m);
                }
            }
        }

    }
}