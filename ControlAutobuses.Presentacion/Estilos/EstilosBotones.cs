using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Estilos
{
    public static class EstilosBotones
    {
        private static readonly HashSet<KryptonButton>
            BotonesSoloIconoRegistrados =
                new HashSet<KryptonButton>();

        private static readonly Font FuenteBoton =
            new Font(
                "Segoe UI Semibold",
                9F,
                FontStyle.Bold);

        private static readonly Font FuenteNavegacion =
            new Font(
                "Segoe UI Semibold",
                9.5F,
                FontStyle.Bold);

        public static void AplicarPrincipal(
            KryptonButton boton)
        {
            ValidarBoton(
                boton);

            ConfigurarBase(
                boton);

            boton.StateCommon.Back.Color1 =
                PaletaColores.AccionPrincipal;

            boton.StateCommon.Back.Color2 =
                PaletaColores.AccionPrincipal;

            boton.StateCommon.Border.Color1 =
                PaletaColores.AccionPrincipal;

            boton.StateCommon.Border.Color2 =
                PaletaColores.AccionPrincipal;

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                0;

            boton.StateCommon.Content
                .ShortText.Color1 =
                PaletaColores.TextoPrincipal;

            boton.StateCommon.Content
                .ShortText.Color2 =
                PaletaColores.TextoPrincipal;

            boton.StateTracking.Back.Color1 =
                PaletaColores.AccionPrincipalHover;

            boton.StateTracking.Back.Color2 =
                PaletaColores.AccionPrincipalHover;

            boton.StateTracking.Border.Color1 =
                PaletaColores.AccionPrincipalHover;

            boton.StateTracking.Border.Color2 =
                PaletaColores.AccionPrincipalHover;

            boton.StateTracking.Border.Rounding =
                8F;

            boton.StateTracking.Border.Width =
                0;

            boton.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateTracking.Content
                .ShortText.Color1 =
                PaletaColores.TextoPrincipal;

            boton.StateTracking.Content
                .ShortText.Color2 =
                PaletaColores.TextoPrincipal;

            boton.StatePressed.Back.Color1 =
                PaletaColores.AccionPrincipalPresionado;

            boton.StatePressed.Back.Color2 =
                PaletaColores.AccionPrincipalPresionado;

            boton.StatePressed.Border.Color1 =
                PaletaColores.AccionPrincipalPresionado;

            boton.StatePressed.Border.Color2 =
                PaletaColores.AccionPrincipalPresionado;

            boton.StatePressed.Border.Rounding =
                8F;

            boton.StatePressed.Border.Width =
                0;

            boton.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StatePressed.Content
                .ShortText.Color1 =
                PaletaColores.TextoPrincipal;

            boton.StatePressed.Content
                .ShortText.Color2 =
                PaletaColores.TextoPrincipal;

            ConfigurarDeshabilitado(
                boton);

            TemaAplicacion.ActualizarBoton(
                boton);
        }

        public static void AplicarSecundario(
            KryptonButton boton)
        {
            ValidarBoton(
                boton);

            ConfigurarBase(
                boton);

            boton.StateCommon.Back.Color1 =
                PaletaColores.Superficie;

            boton.StateCommon.Back.Color2 =
                PaletaColores.Superficie;

            boton.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            boton.StateCommon.Border.Color2 =
                PaletaColores.Borde;

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                PaletaColores.Navy;

            boton.StateCommon.Content
                .ShortText.Color2 =
                PaletaColores.Navy;

            boton.StateTracking.Back.Color1 =
                PaletaColores.FondoHover;

            boton.StateTracking.Back.Color2 =
                PaletaColores.FondoHover;

            boton.StateTracking.Border.Color1 =
                PaletaColores.Borde;

            boton.StateTracking.Border.Color2 =
                PaletaColores.Borde;

            boton.StateTracking.Border.Rounding =
                8F;

            boton.StateTracking.Border.Width =
                1;

            boton.StateTracking.Content
                .ShortText.Color1 =
                PaletaColores.Navy;

            boton.StateTracking.Content
                .ShortText.Color2 =
                PaletaColores.Navy;

            boton.StatePressed.Back.Color1 =
                PaletaColores.FondoHover;

            boton.StatePressed.Back.Color2 =
                PaletaColores.FondoHover;

            boton.StatePressed.Border.Color1 =
                PaletaColores.Navy;

            boton.StatePressed.Border.Color2 =
                PaletaColores.Navy;

            boton.StatePressed.Border.Rounding =
                8F;

            boton.StatePressed.Border.Width =
                1;

            boton.StatePressed.Content
                .ShortText.Color1 =
                PaletaColores.Navy;

            boton.StatePressed.Content
                .ShortText.Color2 =
                PaletaColores.Navy;

            ConfigurarDeshabilitado(
                boton);

            TemaAplicacion.ActualizarBoton(
                boton);
        }

        public static void AplicarSoloIcono(
            KryptonButton boton,
            Color fondoNormal)
        {
            ValidarBoton(
                boton);

            boton.Cursor =
                Cursors.Hand;

            boton.TabStop =
                false;

            boton.CausesValidation =
                false;

            boton.Values.Text =
                string.Empty;

            boton.StateCommon.Back.Color1 =
                fondoNormal;

            boton.StateCommon.Back.Color2 =
                fondoNormal;

            boton.StateCommon.Border.Color1 =
                fondoNormal;

            boton.StateCommon.Border.Color2 =
                fondoNormal;

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                0;

            boton.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateCommon.Content
                .Image.ImageH =
                PaletteRelativeAlign.Center;

            boton.StateCommon.Content
                .Image.ImageV =
                PaletteRelativeAlign.Center;

            boton.StateCommon.Content.Padding =
                Padding.Empty;

            boton.StateNormal.Back.Color1 =
                fondoNormal;

            boton.StateNormal.Back.Color2 =
                fondoNormal;

            boton.StateNormal.Border.Color1 =
                fondoNormal;

            boton.StateNormal.Border.Color2 =
                fondoNormal;

            boton.StateNormal.Border.Width =
                0;

            boton.StateNormal.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateTracking.Back.Color1 =
                PaletaColores.FondoAplicacion;

            boton.StateTracking.Back.Color2 =
                PaletaColores.FondoAplicacion;

            boton.StateTracking.Border.Color1 =
                PaletaColores.FondoAplicacion;

            boton.StateTracking.Border.Color2 =
                PaletaColores.FondoAplicacion;

            boton.StateTracking.Border.Rounding =
                8F;

            boton.StateTracking.Border.Width =
                0;

            boton.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StatePressed.Back.Color1 =
                PaletaColores.FondoHover;

            boton.StatePressed.Back.Color2 =
                PaletaColores.FondoHover;

            boton.StatePressed.Border.Color1 =
                PaletaColores.FondoHover;

            boton.StatePressed.Border.Color2 =
                PaletaColores.FondoHover;

            boton.StatePressed.Border.Rounding =
                8F;

            boton.StatePressed.Border.Width =
                0;

            boton.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateDisabled.Back.Color1 =
                fondoNormal;

            boton.StateDisabled.Back.Color2 =
                fondoNormal;

            boton.StateDisabled.Border.Color1 =
                fondoNormal;

            boton.StateDisabled.Border.Color2 =
                fondoNormal;

            boton.StateDisabled.Border.Width =
                0;

            boton.StateDisabled.Border.DrawBorders =
                PaletteDrawBorders.None;

            TemaAplicacion.ActualizarBoton(
                boton);

            RegistrarBotonSoloIcono(
                boton);

            QuitarBordesBotonSoloIcono(
                boton);
        }

        public static void AplicarPeligro(
            KryptonButton boton)
        {
            ValidarBoton(
                boton);

            ConfigurarBase(
                boton);

            boton.StateCommon.Back.Color1 =
                PaletaColores.Superficie;

            boton.StateCommon.Back.Color2 =
                PaletaColores.Superficie;

            boton.StateCommon.Border.Color1 =
                PaletaColores.Error;

            boton.StateCommon.Border.Color2 =
                PaletaColores.Error;

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                PaletaColores.Error;

            boton.StateCommon.Content
                .ShortText.Color2 =
                PaletaColores.Error;

            boton.StateTracking.Back.Color1 =
                PaletaColores.FondoError;

            boton.StateTracking.Back.Color2 =
                PaletaColores.FondoError;

            boton.StateTracking.Border.Color1 =
                PaletaColores.Error;

            boton.StateTracking.Border.Color2 =
                PaletaColores.Error;

            boton.StateTracking.Border.Rounding =
                8F;

            boton.StateTracking.Border.Width =
                1;

            boton.StateTracking.Content
                .ShortText.Color1 =
                PaletaColores.Error;

            boton.StateTracking.Content
                .ShortText.Color2 =
                PaletaColores.Error;

            boton.StatePressed.Back.Color1 =
                PaletaColores.FondoError;

            boton.StatePressed.Back.Color2 =
                PaletaColores.FondoError;

            boton.StatePressed.Border.Color1 =
                PaletaColores.Error;

            boton.StatePressed.Border.Color2 =
                PaletaColores.Error;

            boton.StatePressed.Border.Rounding =
                8F;

            boton.StatePressed.Border.Width =
                1;

            boton.StatePressed.Content
                .ShortText.Color1 =
                PaletaColores.Error;

            boton.StatePressed.Content
                .ShortText.Color2 =
                PaletaColores.Error;

            ConfigurarDeshabilitado(
                boton);

            TemaAplicacion.ActualizarBoton(
                boton);
        }

        public static void AplicarNavegacion(
            KryptonButton boton)
        {
            ValidarBoton(
                boton);

            ConfigurarNavegacionBase(
                boton);

            ConfigurarEstadosNavegacion(
                boton,
                PaletaColores.Navy,
                PaletaColores.TextoSecundario,
                PaletaColores.TextoSecundario,
                PaletaColores.TextoSobreOscuro);

            TemaAplicacion.ActualizarBotonNavegacion(
                boton);
        }

        public static void AplicarNavegacionSeleccionada(
            KryptonButton boton)
        {
            ValidarBoton(
                boton);

            ConfigurarNavegacionBase(
                boton);

            ConfigurarEstadosNavegacion(
                boton,
                PaletaColores.AccionPrincipal,
                PaletaColores.AccionPrincipalHover,
                PaletaColores.AccionPrincipalPresionado,
                PaletaColores.TextoPrincipal);

            TemaAplicacion.ActualizarBotonNavegacion(
                boton);
        }

        public static void AplicarControlVentana(
            KryptonButton boton)
        {
            ValidarBoton(
                boton);

            ConfigurarControlVentanaBase(
                boton);

            ConfigurarEstadosControlVentana(
                boton,
                PaletaColores.FondoHover,
                PaletaColores.FondoHover);

            TemaAplicacion.ActualizarBotonControlVentana(
                boton);
        }

        public static void AplicarCerrarVentana(
            KryptonButton boton)
        {
            ValidarBoton(
                boton);

            ConfigurarControlVentanaBase(
                boton);

            ConfigurarEstadosControlVentana(
                boton,
                PaletaColores.FondoError,
                PaletaColores.FondoError);

            TemaAplicacion.ActualizarBotonControlVentana(
                boton);
        }

        private static void ConfigurarNavegacionBase(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateNormal.Border.Width =
                1;

            boton.StateNormal.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateTracking.Border.Width =
                1;

            boton.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StatePressed.Border.Width =
                1;

            boton.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateDisabled.Border.Width =
                1;

            boton.StateDisabled.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateCommon.Content
                .ShortText.Font =
                FuenteNavegacion;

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
        }

        private static void ConfigurarEstadosNavegacion(
            KryptonButton boton,
            Color fondoNormal,
            Color fondoHover,
            Color fondoPresionado,
            Color texto)
        {
            boton.StateCommon.Back.Color1 =
                fondoNormal;

            boton.StateCommon.Back.Color2 =
                fondoNormal;

            boton.StateCommon.Border.Color1 =
                fondoNormal;

            boton.StateCommon.Border.Color2 =
                fondoNormal;

            boton.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.ColorStyle =
                PaletteColorStyle.Solid;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                texto;

            boton.StateCommon.Content
                .ShortText.Color2 =
                texto;

            boton.StateTracking.Back.Color1 =
                fondoHover;

            boton.StateTracking.Back.Color2 =
                fondoHover;

            boton.StateTracking.Border.Color1 =
                fondoHover;

            boton.StateTracking.Border.Color2 =
                fondoHover;

            boton.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateTracking.Border.Rounding =
                8F;

            boton.StateTracking.Border.ColorStyle =
                PaletteColorStyle.Solid;

            boton.StateTracking.Border.Width =
                1;

            boton.StateTracking.Content
                .ShortText.Color1 =
                texto;

            boton.StateTracking.Content
                .ShortText.Color2 =
                texto;

            boton.StatePressed.Back.Color1 =
                fondoPresionado;

            boton.StatePressed.Back.Color2 =
                fondoPresionado;

            boton.StatePressed.Border.Color1 =
                fondoPresionado;

            boton.StatePressed.Border.Color2 =
                fondoPresionado;

            boton.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StatePressed.Border.Rounding =
                8F;

            boton.StatePressed.Border.ColorStyle =
                PaletteColorStyle.Solid;

            boton.StatePressed.Border.Width =
                1;

            boton.StatePressed.Content
                .ShortText.Color1 =
                texto;

            boton.StatePressed.Content
                .ShortText.Color2 =
                texto;
        }

        private static void ConfigurarControlVentanaBase(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.TabStop =
                false;

            boton.CausesValidation =
                false;

            boton.StateCommon.Back.Color1 =
                PaletaColores.BarraSuperior;

            boton.StateCommon.Back.Color2 =
                PaletaColores.BarraSuperior;

            boton.StateCommon.Border.Color1 =
                PaletaColores.BarraSuperior;

            boton.StateCommon.Border.Color2 =
                PaletaColores.BarraSuperior;

            boton.StateCommon.Border.ColorStyle =
                PaletteColorStyle.Solid;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateNormal.Border.Width =
                1;

            boton.StateNormal.Border.Color1 =
                PaletaColores.BarraSuperior;

            boton.StateNormal.Border.Color2 =
                PaletaColores.BarraSuperior;

            boton.StateNormal.Border.ColorStyle =
                PaletteColorStyle.Solid;

            boton.StateNormal.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateTracking.Border.Width =
                1;

            boton.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StatePressed.Border.Width =
                1;

            boton.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StateDisabled.Border.Width =
                1;

            boton.StateDisabled.Border.Color1 =
                PaletaColores.BarraSuperior;

            boton.StateDisabled.Border.Color2 =
                PaletaColores.BarraSuperior;

            boton.StateDisabled.Border.DrawBorders =
                PaletteDrawBorders.All;
        }

        private static void ConfigurarEstadosControlVentana(
            KryptonButton boton,
            Color fondoHover,
            Color fondoPresionado)
        {
            boton.StateTracking.Back.Color1 =
                fondoHover;

            boton.StateTracking.Back.Color2 =
                fondoHover;

            boton.StateTracking.Border.Color1 =
                fondoHover;

            boton.StateTracking.Border.Color2 =
                fondoHover;

            boton.StateTracking.Border.ColorStyle =
                PaletteColorStyle.Solid;

            boton.StateTracking.Border.Width =
                1;

            boton.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.All;

            boton.StatePressed.Back.Color1 =
                fondoPresionado;

            boton.StatePressed.Back.Color2 =
                fondoPresionado;

            boton.StatePressed.Border.Color1 =
                fondoPresionado;

            boton.StatePressed.Border.Color2 =
                fondoPresionado;

            boton.StatePressed.Border.ColorStyle =
                PaletteColorStyle.Solid;

            boton.StatePressed.Border.Width =
                1;

            boton.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.All;
        }

        private static void RegistrarBotonSoloIcono(
            KryptonButton boton)
        {
            if (!BotonesSoloIconoRegistrados.Add(
                    boton))
            {
                return;
            }

            boton.Enter +=
                BotonSoloIcono_ActualizarBorde;

            boton.Leave +=
                BotonSoloIcono_ActualizarBorde;

            boton.MouseEnter +=
                BotonSoloIcono_ActualizarBorde;

            boton.MouseLeave +=
                BotonSoloIcono_ActualizarBorde;

            boton.MouseDown +=
                BotonSoloIcono_ActualizarBordeMouse;

            boton.MouseUp +=
                BotonSoloIcono_ActualizarBordeMouse;

            boton.KeyDown +=
                BotonSoloIcono_ActualizarBordeTecla;

            boton.KeyUp +=
                BotonSoloIcono_ActualizarBordeTecla;

            boton.EnabledChanged +=
                BotonSoloIcono_ActualizarBorde;

            boton.Disposed +=
                BotonSoloIcono_Disposed;
        }

        private static void BotonSoloIcono_ActualizarBorde(
            object sender,
            EventArgs e)
        {
            QuitarBordesBotonSoloIcono(
                sender as KryptonButton);
        }

        private static void BotonSoloIcono_ActualizarBordeMouse(
            object sender,
            MouseEventArgs e)
        {
            QuitarBordesBotonSoloIcono(
                sender as KryptonButton);
        }

        private static void BotonSoloIcono_ActualizarBordeTecla(
            object sender,
            KeyEventArgs e)
        {
            QuitarBordesBotonSoloIcono(
                sender as KryptonButton);
        }

        private static void BotonSoloIcono_Disposed(
            object sender,
            EventArgs e)
        {
            KryptonButton boton =
                sender as KryptonButton;

            if (boton != null)
            {
                BotonesSoloIconoRegistrados.Remove(
                    boton);
            }
        }

        private static void QuitarBordesBotonSoloIcono(
            KryptonButton boton)
        {
            if (boton == null)
            {
                return;
            }

            boton.OverrideDefault.Border.Width =
                0;

            boton.OverrideDefault.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.OverrideFocus.Border.Width =
                0;

            boton.OverrideFocus.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateCommon.Border.Width =
                0;

            boton.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateNormal.Border.Width =
                0;

            boton.StateNormal.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateTracking.Border.Width =
                0;

            boton.StateTracking.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StatePressed.Border.Width =
                0;

            boton.StatePressed.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.StateDisabled.Border.Width =
                0;

            boton.StateDisabled.Border.DrawBorders =
                PaletteDrawBorders.None;

            boton.Invalidate();
        }

        private static void ConfigurarBase(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.StateCommon.Content
                .ShortText.Font =
                FuenteBoton;
        }

        private static void ConfigurarDeshabilitado(
            KryptonButton boton)
        {
            boton.StateDisabled.Back.Color1 =
                PaletaColores.Superficie;

            boton.StateDisabled.Back.Color2 =
                PaletaColores.Superficie;

            boton.StateDisabled.Border.Color1 =
                PaletaColores.Borde;

            boton.StateDisabled.Border.Color2 =
                PaletaColores.Borde;

            boton.StateDisabled.Border.Rounding =
                8F;

            boton.StateDisabled.Border.Width =
                1;

            boton.StateDisabled.Content
                .ShortText.Color1 =
                PaletaColores.TextoDeshabilitado;

            boton.StateDisabled.Content
                .ShortText.Color2 =
                PaletaColores.TextoDeshabilitado;
        }

        private static void ValidarBoton(
            KryptonButton boton)
        {
            if (boton == null)
            {
                throw new ArgumentNullException(
                    nameof(boton));
            }
        }
    }
}