using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Estilos
{
    internal static class TemaAplicacion
    {
        private static readonly HashSet<KryptonButton>
            BotonesRegistrados =
                new HashSet<KryptonButton>();

        private static readonly HashSet<KryptonButton>
            BotonesNavegacion =
                new HashSet<KryptonButton>();

        private static readonly HashSet<KryptonButton>
            BotonesControlVentana =
                new HashSet<KryptonButton>();

        private static readonly Dictionary
            <KryptonButton, EstadoInteraccionBoton>
            EstadosInteraccion =
                new Dictionary
                    <KryptonButton, EstadoInteraccionBoton>();

        private static readonly FiltroBotones
            FiltroGlobal =
                new FiltroBotones();

        private static bool _inicializado;

        internal static void Inicializar()
        {
            if (_inicializado)
            {
                return;
            }

            _inicializado = true;

            Application.AddMessageFilter(
                FiltroGlobal);
        }

        internal static void ActualizarBoton(
            KryptonButton boton)
        {
            if (boton == null)
            {
                return;
            }

            RegistrarBoton(
                boton);

            AplicarSobrescrituras(
                boton);

            boton.Invalidate();
        }

        internal static void ActualizarBotonNavegacion(
            KryptonButton boton)
        {
            if (boton == null)
            {
                return;
            }

            BotonesNavegacion.Add(
                boton);

            ActualizarBoton(
                boton);
        }

        internal static void ActualizarBotonControlVentana(
            KryptonButton boton)
        {
            if (boton == null)
            {
                return;
            }

            BotonesControlVentana.Add(
                boton);

            ActualizarBoton(
                boton);
        }

        private static void RegistrarBoton(
            KryptonButton boton)
        {
            if (!BotonesRegistrados.Add(
                    boton))
            {
                return;
            }

            EstadosInteraccion[boton] =
                new EstadoInteraccionBoton();

            boton.Enter +=
                Boton_Enter;

            boton.Leave +=
                Boton_Leave;

            boton.MouseEnter +=
                Boton_MouseEnter;

            boton.MouseLeave +=
                Boton_MouseLeave;

            boton.MouseDown +=
                Boton_MouseDown;

            boton.MouseUp +=
                Boton_MouseUp;

            boton.KeyDown +=
                Boton_KeyDown;

            boton.KeyUp +=
                Boton_KeyUp;

            boton.EnabledChanged +=
                Boton_EnabledChanged;

            boton.Disposed +=
                Boton_Disposed;

            AplicarSobrescrituras(
                boton);
        }

        private static void Boton_Enter(
            object sender,
            EventArgs e)
        {
            ActualizarDesdeEvento(
                sender);
        }

        private static void Boton_Leave(
            object sender,
            EventArgs e)
        {
            KryptonButton boton =
                sender as KryptonButton;

            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            if (estado != null)
            {
                estado.MousePresionado =
                    false;

                estado.TeclaPresionada =
                    false;
            }

            ActualizarBoton(
                boton);
        }

        private static void Boton_MouseEnter(
            object sender,
            EventArgs e)
        {
            KryptonButton boton =
                sender as KryptonButton;

            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            if (estado != null)
            {
                estado.MouseDentro =
                    true;
            }

            ActualizarBoton(
                boton);
        }

        private static void Boton_MouseLeave(
            object sender,
            EventArgs e)
        {
            KryptonButton boton =
                sender as KryptonButton;

            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            if (estado != null)
            {
                estado.MouseDentro =
                    false;

                estado.MousePresionado =
                    false;
            }

            ActualizarBoton(
                boton);
        }

        private static void Boton_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button !=
                MouseButtons.Left)
            {
                return;
            }

            KryptonButton boton =
                sender as KryptonButton;

            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            if (estado != null)
            {
                estado.MousePresionado =
                    true;
            }

            ActualizarBoton(
                boton);
        }

        private static void Boton_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button !=
                MouseButtons.Left)
            {
                return;
            }

            KryptonButton boton =
                sender as KryptonButton;

            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            if (estado != null)
            {
                estado.MousePresionado =
                    false;
            }

            ActualizarBoton(
                boton);
        }

        private static void Boton_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space &&
                e.KeyCode != Keys.Enter)
            {
                return;
            }

            KryptonButton boton =
                sender as KryptonButton;

            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            if (estado != null)
            {
                estado.TeclaPresionada =
                    true;
            }

            ActualizarBoton(
                boton);
        }

        private static void Boton_KeyUp(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space &&
                e.KeyCode != Keys.Enter)
            {
                return;
            }

            KryptonButton boton =
                sender as KryptonButton;

            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            if (estado != null)
            {
                estado.TeclaPresionada =
                    false;
            }

            ActualizarBoton(
                boton);
        }

        private static void Boton_EnabledChanged(
            object sender,
            EventArgs e)
        {
            ActualizarDesdeEvento(
                sender);
        }

        private static void Boton_Disposed(
            object sender,
            EventArgs e)
        {
            KryptonButton boton =
                sender as KryptonButton;

            if (boton == null)
            {
                return;
            }

            BotonesRegistrados.Remove(
                boton);

            BotonesNavegacion.Remove(
                boton);

            BotonesControlVentana.Remove(
                boton);

            EstadosInteraccion.Remove(
                boton);
        }

        private static void ActualizarDesdeEvento(
            object sender)
        {
            ActualizarBoton(
                sender as KryptonButton);
        }

        private static EstadoInteraccionBoton
            ObtenerEstado(
                KryptonButton boton)
        {
            if (boton == null)
            {
                return null;
            }

            EstadoInteraccionBoton estado;

            if (EstadosInteraccion.TryGetValue(
                    boton,
                    out estado))
            {
                return estado;
            }

            return null;
        }

        private static void AplicarSobrescrituras(
            KryptonButton boton)
        {
            EstadoInteraccionBoton estado =
                ObtenerEstado(
                    boton);

            bool esNavegacion =
                BotonesNavegacion.Contains(
                    boton);

            bool esControlVentana =
                BotonesControlVentana.Contains(
                    boton);

            AparienciaBoton aparienciaNormal =
                ObtenerApariencia(
                    boton,
                    EstadoVisual.Normal);

            AparienciaBoton aparienciaFocus =
                ObtenerAparienciaFocus(
                    boton,
                    estado,
                    esNavegacion);

            bool mostrarIndicadorFoco =
                !esNavegacion
                &&
                !esControlVentana;

            ConfigurarOverride(
                boton,
                boton.OverrideDefault,
                aparienciaNormal,
                mostrarIndicadorFoco);

            ConfigurarOverride(
                boton,
                boton.OverrideFocus,
                aparienciaFocus,
                mostrarIndicadorFoco);
        }

        private static AparienciaBoton
            ObtenerAparienciaFocus(
                KryptonButton boton,
                EstadoInteraccionBoton estado,
                bool esNavegacion)
        {
            if (!boton.Enabled)
            {
                return ObtenerApariencia(
                    boton,
                    EstadoVisual.Deshabilitado);
            }

            if (estado != null &&
                (estado.MousePresionado ||
                 estado.TeclaPresionada))
            {
                return ObtenerApariencia(
                    boton,
                    EstadoVisual.Presionado);
            }

            if (estado != null &&
                estado.MouseDentro)
            {
                return ObtenerApariencia(
                    boton,
                    EstadoVisual.Hover);
            }

            if (boton.Focused)
            {
                return ObtenerApariencia(
                    boton,
                    EstadoVisual.Hover);
            }

            return ObtenerApariencia(
                boton,
                EstadoVisual.Normal);
        }

        private static AparienciaBoton ObtenerApariencia(
            KryptonButton boton,
            EstadoVisual estado)
        {
            Color fondo1;
            Color fondo2;
            Color texto;
            float redondeo;

            switch (estado)
            {
                case EstadoVisual.Hover:
                    fondo1 =
                        PrimerColorValido(
                            boton.StateTracking.Back.Color1,
                            boton.StateNormal.Back.Color1,
                            boton.StateCommon.Back.Color1,
                            PaletaColores.Superficie);

                    fondo2 =
                        PrimerColorValido(
                            boton.StateTracking.Back.Color2,
                            boton.StateNormal.Back.Color2,
                            boton.StateCommon.Back.Color2,
                            fondo1);

                    texto =
                        PrimerColorValido(
                            boton.StateTracking.Content
                                .ShortText.Color1,
                            boton.StateNormal.Content
                                .ShortText.Color1,
                            boton.StateCommon.Content
                                .ShortText.Color1,
                            PaletaColores.TextoPrincipal);

                    redondeo =
                        PrimerRedondeoValido(
                            boton.StateTracking.Border.Rounding,
                            boton.StateNormal.Border.Rounding,
                            boton.StateCommon.Border.Rounding);
                    break;

                case EstadoVisual.Presionado:
                    fondo1 =
                        PrimerColorValido(
                            boton.StatePressed.Back.Color1,
                            boton.StateTracking.Back.Color1,
                            boton.StateNormal.Back.Color1,
                            boton.StateCommon.Back.Color1,
                            PaletaColores.Superficie);

                    fondo2 =
                        PrimerColorValido(
                            boton.StatePressed.Back.Color2,
                            boton.StateTracking.Back.Color2,
                            boton.StateNormal.Back.Color2,
                            boton.StateCommon.Back.Color2,
                            fondo1);

                    texto =
                        PrimerColorValido(
                            boton.StatePressed.Content
                                .ShortText.Color1,
                            boton.StateTracking.Content
                                .ShortText.Color1,
                            boton.StateNormal.Content
                                .ShortText.Color1,
                            boton.StateCommon.Content
                                .ShortText.Color1,
                            PaletaColores.TextoPrincipal);

                    redondeo =
                        PrimerRedondeoValido(
                            boton.StatePressed.Border.Rounding,
                            boton.StateTracking.Border.Rounding,
                            boton.StateNormal.Border.Rounding,
                            boton.StateCommon.Border.Rounding);
                    break;

                case EstadoVisual.Deshabilitado:
                    fondo1 =
                        PrimerColorValido(
                            boton.StateDisabled.Back.Color1,
                            boton.StateCommon.Back.Color1,
                            PaletaColores.Superficie);

                    fondo2 =
                        PrimerColorValido(
                            boton.StateDisabled.Back.Color2,
                            boton.StateCommon.Back.Color2,
                            fondo1);

                    texto =
                        PrimerColorValido(
                            boton.StateDisabled.Content
                                .ShortText.Color1,
                            boton.StateCommon.Content
                                .ShortText.Color1,
                            PaletaColores.TextoDeshabilitado);

                    redondeo =
                        PrimerRedondeoValido(
                            boton.StateDisabled.Border.Rounding,
                            boton.StateCommon.Border.Rounding);
                    break;

                default:
                    fondo1 =
                        PrimerColorValido(
                            boton.StateNormal.Back.Color1,
                            boton.StateCommon.Back.Color1,
                            PaletaColores.Superficie);

                    fondo2 =
                        PrimerColorValido(
                            boton.StateNormal.Back.Color2,
                            boton.StateCommon.Back.Color2,
                            fondo1);

                    texto =
                        PrimerColorValido(
                            boton.StateNormal.Content
                                .ShortText.Color1,
                            boton.StateCommon.Content
                                .ShortText.Color1,
                            PaletaColores.TextoPrincipal);

                    redondeo =
                        PrimerRedondeoValido(
                            boton.StateNormal.Border.Rounding,
                            boton.StateCommon.Border.Rounding);
                    break;
            }

            return new AparienciaBoton(
                fondo1,
                fondo2,
                texto,
                redondeo,
                ObtenerColorIndicadorFoco(
                    fondo1));
        }

        private static void ConfigurarOverride(
            KryptonButton boton,
            PaletteTripleRedirect overrideVisual,
            AparienciaBoton apariencia,
            bool mostrarIndicadorFoco)
        {
            overrideVisual.Back.Color1 =
                apariencia.Fondo1;

            overrideVisual.Back.Color2 =
                apariencia.Fondo2;

            overrideVisual.Back.ColorStyle =
                PaletteColorStyle.Solid;

            if (mostrarIndicadorFoco)
            {
                overrideVisual.Border.Color1 =
                    apariencia.ColorFoco;

                overrideVisual.Border.Color2 =
                    apariencia.ColorFoco;

                overrideVisual.Border.ColorStyle =
                    PaletteColorStyle.Solid;

                overrideVisual.Border.DrawBorders =
                    PaletteDrawBorders.All;

                overrideVisual.Border.Rounding =
                    apariencia.Redondeo;

                overrideVisual.Border.Width =
                    1;
            }
            else
            {
                overrideVisual.Border.Color1 =
                    apariencia.Fondo1;

                overrideVisual.Border.Color2 =
                    apariencia.Fondo2;

                overrideVisual.Border.ColorStyle =
                    PaletteColorStyle.Solid;

                overrideVisual.Border.DrawBorders =
                    PaletteDrawBorders.All;

                overrideVisual.Border.Rounding =
                    apariencia.Redondeo;

                overrideVisual.Border.Width =
                    1;
            }

            overrideVisual.Content
                .ShortText.Color1 =
                apariencia.Texto;

            overrideVisual.Content
                .ShortText.Color2 =
                apariencia.Texto;

            Font fuente =
                boton.StateCommon.Content
                    .ShortText.Font;

            if (fuente != null)
            {
                overrideVisual.Content
                    .ShortText.Font =
                    fuente;
            }
        }

        private static Color ObtenerColorIndicadorFoco(
            Color fondo)
        {
            if (EsColorDeAccionPrincipal(
                    fondo))
            {
                return PaletaColores.Navy;
            }

            return PaletaColores.AccionPrincipal;
        }

        private static bool EsColorDeAccionPrincipal(
            Color color)
        {
            return color.ToArgb() ==
                    PaletaColores.AccionPrincipal.ToArgb()
                ||
                color.ToArgb() ==
                    PaletaColores.AccionPrincipalHover.ToArgb()
                ||
                color.ToArgb() ==
                    PaletaColores
                        .AccionPrincipalPresionado
                        .ToArgb();
        }

        private static Color PrimerColorValido(
            params Color[] colores)
        {
            foreach (Color color in colores)
            {
                if (!color.IsEmpty)
                {
                    return color;
                }
            }

            return PaletaColores.Superficie;
        }

        private static float PrimerRedondeoValido(
            params float[] valores)
        {
            foreach (float valor in valores)
            {
                if (valor >= 0F)
                {
                    return valor;
                }
            }

            return 0F;
        }

        private sealed class FiltroBotones :
            IMessageFilter
        {
            public bool PreFilterMessage(
                ref Message m)
            {
                Control control =
                    Control.FromHandle(
                        m.HWnd);

                KryptonButton boton =
                    control as KryptonButton;

                if (boton != null)
                {
                    RegistrarBoton(
                        boton);
                }

                return false;
            }
        }

        private sealed class EstadoInteraccionBoton
        {
            internal bool MouseDentro
            {
                get;
                set;
            }

            internal bool MousePresionado
            {
                get;
                set;
            }

            internal bool TeclaPresionada
            {
                get;
                set;
            }
        }

        private sealed class AparienciaBoton
        {
            internal AparienciaBoton(
                Color fondo1,
                Color fondo2,
                Color texto,
                float redondeo,
                Color colorFoco)
            {
                Fondo1 =
                    fondo1;

                Fondo2 =
                    fondo2;

                Texto =
                    texto;

                Redondeo =
                    redondeo;

                ColorFoco =
                    colorFoco;
            }

            internal Color Fondo1
            {
                get;
                private set;
            }

            internal Color Fondo2
            {
                get;
                private set;
            }

            internal Color Texto
            {
                get;
                private set;
            }

            internal float Redondeo
            {
                get;
                private set;
            }

            internal Color ColorFoco
            {
                get;
                private set;
            }
        }

        private enum EstadoVisual
        {
            Normal,
            Hover,
            Presionado,
            Deshabilitado
        }
    }
}