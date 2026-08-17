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

            UsuarioRepositorio usuarioRepositorio =
                new UsuarioRepositorio();

            UsuarioServicio usuarioServicio =
                new UsuarioServicio(usuarioRepositorio);

            SesionUsuario sesionUsuario =
                new SesionUsuario();

            AutorizacionUsuario autorizacionUsuario =
                new AutorizacionUsuario(sesionUsuario);

            UsuarioControlador usuarioControlador =
                new UsuarioControlador(
                    usuarioServicio,
                    sesionUsuario,
                    autorizacionUsuario);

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
                        autorizacionUsuario))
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