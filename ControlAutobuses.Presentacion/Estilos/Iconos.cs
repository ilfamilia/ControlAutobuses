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

        private static readonly Dictionary<string, Image>
            _cacheNavegacion =
                new Dictionary<string, Image>();

        private static readonly Dictionary<string, Image>
            _cacheVentana =
                new Dictionary<string, Image>();

        private static readonly Dictionary<string, Image>
            _cacheDashboard =
                new Dictionary<string, Image>();

        private static readonly object
            _bloqueoCacheAcciones =
                new object();

        private static readonly object
            _bloqueoCacheNavegacion =
                new object();

        private static readonly object
            _bloqueoCacheVentana =
                new object();

        private static readonly object
            _bloqueoCacheDashboard =
                new object();

        private enum EstadoIconoNavegacion
        {
            Normal,
            Seleccionado
        }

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
                    return ObtenerIconoNavegacion(
                        "Dashboard",
                        Properties.Resources.IconoDashboard,
                        EstadoIconoNavegacion.Normal);
                }
            }

            internal static Image DashboardSeleccionado
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Dashboard",
                        Properties.Resources.IconoDashboard,
                        EstadoIconoNavegacion.Seleccionado);
                }
            }

            internal static Image Asignaciones
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Asignaciones",
                        Properties.Resources.IconoAsignaciones,
                        EstadoIconoNavegacion.Normal);
                }
            }

            internal static Image AsignacionesSeleccionado
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Asignaciones",
                        Properties.Resources.IconoAsignaciones,
                        EstadoIconoNavegacion.Seleccionado);
                }
            }

            internal static Image Choferes
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Choferes",
                        Properties.Resources.IconoChoferes,
                        EstadoIconoNavegacion.Normal);
                }
            }

            internal static Image ChoferesSeleccionado
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Choferes",
                        Properties.Resources.IconoChoferes,
                        EstadoIconoNavegacion.Seleccionado);
                }
            }

            internal static Image Autobuses
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Autobuses",
                        Properties.Resources.IconoAutobuses,
                        EstadoIconoNavegacion.Normal);
                }
            }

            internal static Image AutobusesSeleccionado
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Autobuses",
                        Properties.Resources.IconoAutobuses,
                        EstadoIconoNavegacion.Seleccionado);
                }
            }

            internal static Image Rutas
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Rutas",
                        Properties.Resources.IconoRutas,
                        EstadoIconoNavegacion.Normal);
                }
            }

            internal static Image RutasSeleccionado
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Rutas",
                        Properties.Resources.IconoRutas,
                        EstadoIconoNavegacion.Seleccionado);
                }
            }

            internal static Image Usuarios
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Usuarios",
                        Properties.Resources.IconoUsuarios,
                        EstadoIconoNavegacion.Normal);
                }
            }

            internal static Image UsuariosSeleccionado
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "Usuarios",
                        Properties.Resources.IconoUsuarios,
                        EstadoIconoNavegacion.Seleccionado);
                }
            }

            internal static Image CambiarContrasena
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "CambiarContrasena",
                        Properties.Resources.IconoCambiarContrasena,
                        EstadoIconoNavegacion.Normal);
                }
            }

            internal static Image CerrarSesion
            {
                get
                {
                    return ObtenerIconoNavegacion(
                        "CerrarSesion",
                        Properties.Resources.IconoCerrarSesion,
                        EstadoIconoNavegacion.Normal);
                }
            }
        }

        internal static class Dashboard
        {
            internal static Image Choferes
            {
                get
                {
                    return ObtenerIconoDashboard(
                        "Choferes",
                        Properties.Resources.IconoChoferes);
                }
            }

            internal static Image Autobuses
            {
                get
                {
                    return ObtenerIconoDashboard(
                        "Autobuses",
                        Properties.Resources.IconoAutobuses);
                }
            }

            internal static Image Rutas
            {
                get
                {
                    return ObtenerIconoDashboard(
                        "Rutas",
                        Properties.Resources.IconoRutas);
                }
            }

            internal static Image Asignaciones
            {
                get
                {
                    return ObtenerIconoDashboard(
                        "Asignaciones",
                        Properties.Resources.IconoAsignaciones);
                }
            }
        }

        internal static class Ventana
        {
            internal static Image Minimizar
            {
                get
                {
                    return ObtenerIconoVentana(
                        "Minimizar",
                        Properties.Resources.IconoMinimizar,
                        PaletaColores.Navy);
                }
            }

            internal static Image Maximizar
            {
                get
                {
                    return ObtenerIconoVentana(
                        "Maximizar",
                        Properties.Resources.IconoMaximizar,
                        PaletaColores.Navy);
                }
            }

            internal static Image Restaurar
            {
                get
                {
                    return ObtenerIconoVentana(
                        "Restaurar",
                        Properties.Resources.IconoRestaurar,
                        PaletaColores.Navy);
                }
            }

            internal static Image Cerrar
            {
                get
                {
                    return ObtenerIconoVentana(
                        "Cerrar",
                        Properties.Resources.IconoCerrar,
                        PaletaColores.Error);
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

            internal static Image Ojo(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "Ojo",
                    Properties.Resources.IconoOjo,
                    rol);
            }

            internal static Image OjoCerrado(
                RolVisual rol)
            {
                return ObtenerIconoAccion(
                    "OjoCerrado",
                    Properties.Resources.IconoOjoCerrado,
                    rol);
            }
        }

        private static Image ObtenerIconoNavegacion(
            string nombre,
            Image iconoMaestro,
            EstadoIconoNavegacion estado)
        {
            string clave =
                nombre +
                "|" +
                estado.ToString();

            lock (_bloqueoCacheNavegacion)
            {
                Image iconoCacheado;

                if (_cacheNavegacion.TryGetValue(
                        clave,
                        out iconoCacheado))
                {
                    return iconoCacheado;
                }

                Color color =
                    estado ==
                    EstadoIconoNavegacion.Seleccionado
                        ? PaletaColores.Navy
                        : PaletaColores.TextoSobreOscuro;

                Image icono =
                    Recolorear(
                        iconoMaestro,
                        color);

                _cacheNavegacion.Add(
                    clave,
                    icono);

                return icono;
            }
        }

        private static Image ObtenerIconoDashboard(
            string nombre,
            Image iconoMaestro)
        {
            lock (_bloqueoCacheDashboard)
            {
                Image iconoCacheado;

                if (_cacheDashboard.TryGetValue(
                        nombre,
                        out iconoCacheado))
                {
                    return iconoCacheado;
                }

                Image icono =
                    Recolorear(
                        iconoMaestro,
                        PaletaColores.TextoSecundario);

                _cacheDashboard.Add(
                    nombre,
                    icono);

                return icono;
            }
        }

        private static Image ObtenerIconoVentana(
            string nombre,
            Image iconoMaestro,
            Color color)
        {
            string clave =
                nombre +
                "|" +
                color.ToArgb();

            lock (_bloqueoCacheVentana)
            {
                Image iconoCacheado;

                if (_cacheVentana.TryGetValue(
                        clave,
                        out iconoCacheado))
                {
                    return iconoCacheado;
                }

                Image icono =
                    Recolorear(
                        iconoMaestro,
                        color);

                _cacheVentana.Add(
                    clave,
                    icono);

                return icono;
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