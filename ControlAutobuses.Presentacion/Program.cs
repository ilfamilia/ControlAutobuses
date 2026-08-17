using ControlAutobuses.AccesoDatos.Repositorios;
using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.LogicaNegocio.Servicios;
using ControlAutobuses.Presentacion.Formularios;
using System;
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

            // Sesión y autorización
            SesionUsuario sesionUsuario =
                new SesionUsuario();

            AutorizacionUsuario autorizacionUsuario =
                new AutorizacionUsuario(sesionUsuario);

            // Usuarios
            UsuarioRepositorio usuarioRepositorio =
                new UsuarioRepositorio();

            UsuarioServicio usuarioServicio =
                new UsuarioServicio(usuarioRepositorio);

            UsuarioControlador usuarioControlador =
                new UsuarioControlador(
                    usuarioServicio,
                    sesionUsuario,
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
                    new frmLogin(usuarioControlador))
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
                        autorizacionUsuario,
                        dashboardControlador,
                        asignacionControlador))
                {
                    DialogResult resultado =
                        principal.ShowDialog();

                    if (resultado != DialogResult.Retry)
                    {
                        break;
                    }
                }
            }
        }
    }
}