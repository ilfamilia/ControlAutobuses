using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ControlAutobuses.Presentacion.Estilos
{
    internal static class Iconos
    {
        private static readonly Dictionary<string, Image>
            _cacheAcciones =
                new Dictionary<string, Image>();

        private static readonly object
            _bloqueoCacheAcciones =
                new object();

        internal enum RolVisual
        {
            Principal,
            Secundario,
            Peligro
        }

        internal static class Navegacion
        {
            internal static Image Dashboard
            {
                get
                {
                    return Properties.Resources.IconoDashboard;
                }
            }

            internal static Image Asignaciones
            {
                get
                {
                    return Properties.Resources.IconoAsignaciones;
                }
            }

            internal static Image Choferes
            {
                get
                {
                    return Properties.Resources.IconoChoferes;
                }
            }

            internal static Image Autobuses
            {
                get
                {
                    return Properties.Resources.IconoAutobuses;
                }
            }

            internal static Image Rutas
            {
                get
                {
                    return Properties.Resources.IconoRutas;
                }
            }

            internal static Image Usuarios
            {
                get
                {
                    return Properties.Resources.IconoUsuarios;
                }
            }

            internal static Image CambiarContrasena
            {
                get
                {
                    return Properties.Resources.IconoCambiarContrasena;
                }
            }

            internal static Image CerrarSesion
            {
                get
                {
                    return Properties.Resources.IconoCerrarSesion;
                }
            }
        }

        internal static class Ventana
        {
            internal static Image Minimizar
            {
                get
                {
                    return Properties.Resources.IconoMinimizar;
                }
            }

            internal static Image Maximizar
            {
                get
                {
                    return Properties.Resources.IconoMaximizar;
                }
            }

            internal static Image Restaurar
            {
                get
                {
                    return Properties.Resources.IconoRestaurar;
                }
            }

            internal static Image Cerrar
            {
                get
                {
                    return Properties.Resources.IconoCerrar;
                }
            }
        }

        internal static class Acciones
        {
            internal static Image Actualizar(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "Actualizar",
                    Properties.Resources.IconoActualizar,
                    rol);
            }

            internal static Image Nuevo(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "Nuevo",
                    Properties.Resources.IconoNuevo,
                    rol);
            }

            internal static Image Editar(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "Editar",
                    Properties.Resources.IconoEditar,
                    rol);
            }

            internal static Image CambiarEstado(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "CambiarEstado",
                    Properties.Resources.IconoCambiarEstado,
                    rol);
            }

            internal static Image Historial(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "Historial",
                    Properties.Resources.IconoHistorial,
                    rol);
            }

            internal static Image Finalizar(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "Finalizar",
                    Properties.Resources.IconoFinalizar,
                    rol);
            }

            internal static Image Cancelar(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "Cancelar",
                    Properties.Resources.IconoCancelar,
                    rol);
            }

            internal static Image EstadoOperativo(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "EstadoOperativo",
                    Properties.Resources.IconoEstadoOperativo,
                    rol);
            }

            internal static Image RestablecerContrasena(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "RestablecerContrasena",
                    Properties.Resources.IconoRestablecerContrasena,
                    rol);
            }
        }

        private static Image ObtenerIconoAccion(
            string nombre,
            Image iconoMaestro,
            RolVisual rol)
        {
            string clave =
                nombre +
                "|" +
                rol.ToString();

            lock (_bloqueoCacheAcciones)
            {
                Image iconoCacheado;

                if (_cacheAcciones.TryGetValue(
                        clave,
                        out iconoCacheado))
                {
                    return iconoCacheado;
                }

                Color color =
                    ObtenerColorRol(rol);

                Image icono =
                    Recolorear(
                        iconoMaestro,
                        color);

                _cacheAcciones.Add(
                    clave,
                    icono);

                return icono;
            }
        }

        private static Image Recolorear(
            Image imagenOriginal,
            Color color)
        {
            using (Bitmap origen =
                new Bitmap(imagenOriginal))
            {
                Bitmap resultado =
                    new Bitmap(
                        origen.Width,
                        origen.Height,
                        PixelFormat.Format32bppArgb);

                for (int y = 0;
                    y < origen.Height;
                    y++)
                {
                    for (int x = 0;
                        x < origen.Width;
                        x++)
                    {
                        Color pixel =
                            origen.GetPixel(
                                x,
                                y);

                        if (pixel.A == 0)
                        {
                            resultado.SetPixel(
                                x,
                                y,
                                Color.Transparent);

                            continue;
                        }

                        resultado.SetPixel(
                            x,
                            y,
                            Color.FromArgb(
                                pixel.A,
                                color.R,
                                color.G,
                                color.B));
                    }
                }

                return resultado;
            }
        }

        private static Color ObtenerColorRol(
            RolVisual rol)
        {
            switch (rol)
            {
                case RolVisual.Principal:
                    return Color.FromArgb(
                        13,
                        13,
                        13);

                case RolVisual.Secundario:
                    return Color.FromArgb(
                        20,
                        33,
                        61);

                case RolVisual.Peligro:
                    return Color.FromArgb(
                        198,
                        40,
                        40);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(rol),
                        rol,
                        "El rol visual especificado no es válido.");
            }
        }
    }
}