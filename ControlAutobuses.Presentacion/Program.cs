using ControlAutobuses.AccesoDatos.Repositorios;
using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.LogicaNegocio.Servicios;
using ControlAutobuses.Presentacion.Formularios;
using ControlAutobuses.Presentacion.Estilos;
using System;
using System.Threading;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.SetUnhandledExceptionMode(
                UnhandledExceptionMode.CatchException);

            Application.ThreadException +=
                Application_ThreadException;

            AppDomain.CurrentDomain.UnhandledException +=
                CurrentDomain_UnhandledException;

            try
            {
                TemaAplicacion.Inicializar();
                EjecutarAplicacion();
            }
            catch (Exception ex)
            {
                MostrarErrorTecnico(ex);
            }
        }

        private static void EjecutarAplicacion()
        {
            // Sesión y autorización
            SesionUsuario sesionUsuario =
                new SesionUsuario();

            AutorizacionUsuario autorizacionUsuario =
                new AutorizacionUsuario(sesionUsuario);

            // Usuarios
            UsuarioRepositorio usuarioRepositorio =
                new UsuarioRepositorio();

            UsuarioServicio usuarioServicio =
                new UsuarioServicio(
                    usuarioRepositorio);

            UsuarioControlador usuarioControlador =
                new UsuarioControlador(
                    usuarioServicio,
                    sesionUsuario,
                    autorizacionUsuario);

            // Roles
            RolRepositorio rolRepositorio =
                new RolRepositorio();

            RolServicio rolServicio =
                new RolServicio(
                    rolRepositorio);

            RolControlador rolControlador =
                new RolControlador(
                    rolServicio,
                    autorizacionUsuario);

            // Dashboard
            DashboardRepositorio dashboardRepositorio =
                new DashboardRepositorio();

            DashboardServicio dashboardServicio =
                new DashboardServicio(
                    dashboardRepositorio);

            DashboardControlador dashboardControlador =
                new DashboardControlador(
                    dashboardServicio,
                    autorizacionUsuario);

            // Choferes
            ChoferRepositorio choferRepositorio =
                new ChoferRepositorio();

            ChoferServicio choferServicio =
                new ChoferServicio(
                    choferRepositorio);

            ChoferControlador choferControlador =
                new ChoferControlador(
                    choferServicio,
                    autorizacionUsuario);

            // Autobuses
            AutobusRepositorio autobusRepositorio =
                new AutobusRepositorio();

            AutobusServicio autobusServicio =
                new AutobusServicio(
                    autobusRepositorio);

            AutobusControlador autobusControlador =
                new AutobusControlador(
                    autobusServicio,
                    autorizacionUsuario);

            // Rutas
            RutaRepositorio rutaRepositorio =
                new RutaRepositorio();

            RutaServicio rutaServicio =
                new RutaServicio(
                    rutaRepositorio);

            RutaControlador rutaControlador =
                new RutaControlador(
                    rutaServicio,
                    autorizacionUsuario);

            // Asignaciones
            AsignacionRepositorio asignacionRepositorio =
                new AsignacionRepositorio();

            AsignacionServicio asignacionServicio =
                new AsignacionServicio(
                    asignacionRepositorio);

            AsignacionControlador asignacionControlador =
                new AsignacionControlador(
                    asignacionServicio,
                    sesionUsuario,
                    autorizacionUsuario);

            // Historial de asignaciones
            HistorialAsignacionRepositorio
                historialAsignacionRepositorio =
                    new HistorialAsignacionRepositorio();

            HistorialAsignacionServicio
                historialAsignacionServicio =
                    new HistorialAsignacionServicio(
                        historialAsignacionRepositorio);

            HistorialAsignacionControlador
                historialAsignacionControlador =
                    new HistorialAsignacionControlador(
                        historialAsignacionServicio,
                        autorizacionUsuario);

            // Configuración inicial
            if (!usuarioControlador.ExisteAlgunUsuario())
            {
                using (frmConfiguracionInicial configuracion =
                    new frmConfiguracionInicial(
                        usuarioControlador))
                {
                    if (configuracion.ShowDialog() !=
                        DialogResult.OK)
                    {
                        return;
                    }
                }
            }

            // Ciclo principal
            while (true)
            {
                using (frmLogin login =
                    new frmLogin(
                        usuarioControlador))
                {
                    if (login.ShowDialog() !=
                        DialogResult.OK)
                    {
                        break;
                    }
                }

                using (frmPrincipal principal =
                    new frmPrincipal(
                        sesionUsuario,
                        usuarioControlador,
                        rolControlador,
                        autorizacionUsuario,
                        dashboardControlador,
                        asignacionControlador,
                        historialAsignacionControlador,
                        choferControlador,
                        autobusControlador,
                        rutaControlador))
                {
                    DialogResult resultado =
                        principal.ShowDialog();

                    if (resultado !=
                        DialogResult.Retry)
                    {
                        break;
                    }
                }
            }
        }

        private static void Application_ThreadException(
            object sender,
            ThreadExceptionEventArgs e)
        {
            MostrarErrorTecnico(
                e.Exception);

            Application.Exit();
        }

        private static void CurrentDomain_UnhandledException(
            object sender,
            UnhandledExceptionEventArgs e)
        {
            MostrarErrorTecnico(
                e.ExceptionObject as Exception);
        }

        private static void MostrarErrorTecnico(
            Exception excepcion)
        {
            MessageBox.Show(
                "Ocurrió un error inesperado y no fue posible completar la operación."
                + Environment.NewLine
                + Environment.NewLine
                + "La aplicación se cerrará para evitar un estado inconsistente.",
                "Error inesperado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}