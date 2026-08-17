namespace ControlAutobuses.Presentacion.Formularios
{
    partial class frmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBarraTitulo =
                new System.Windows.Forms.Panel();

            this.lblNombreAplicacion =
                new System.Windows.Forms.Label();

            this.lblNombreUsuario =
                new System.Windows.Forms.Label();

            this.lblRolUsuario =
                new System.Windows.Forms.Label();

            this.btnMinimizar =
                new Krypton.Toolkit.KryptonButton();

            this.btnMaximizar =
                new Krypton.Toolkit.KryptonButton();

            this.btnCerrar =
                new Krypton.Toolkit.KryptonButton();

            this.pnlSidebar =
                new System.Windows.Forms.Panel();

            this.lblMarca =
                new System.Windows.Forms.Label();

            this.lblSeccionOperacion =
                new System.Windows.Forms.Label();

            this.lblSeccionRecursos =
                new System.Windows.Forms.Label();

            this.lblSeccionAdministracion =
                new System.Windows.Forms.Label();

            this.btnDashboard =
                new Krypton.Toolkit.KryptonButton();

            this.btnAsignaciones =
                new Krypton.Toolkit.KryptonButton();

            this.btnChoferes =
                new Krypton.Toolkit.KryptonButton();

            this.btnAutobuses =
                new Krypton.Toolkit.KryptonButton();

            this.btnRutas =
                new Krypton.Toolkit.KryptonButton();

            this.btnUsuarios =
                new Krypton.Toolkit.KryptonButton();

            this.btnCambiarContrasena =
                new Krypton.Toolkit.KryptonButton();

            this.btnCerrarSesion =
                new Krypton.Toolkit.KryptonButton();

            this.pnlPrincipal =
                new System.Windows.Forms.Panel();

            this.pnlEncabezadoVista =
                new System.Windows.Forms.Panel();

            this.lblTituloVista =
                new System.Windows.Forms.Label();

            this.lblDescripcionVista =
                new System.Windows.Forms.Label();

            this.pnlContenido =
                new System.Windows.Forms.Panel();

            this.lblContenidoPendiente =
                new System.Windows.Forms.Label();

            this.pnlBarraTitulo.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlPrincipal.SuspendLayout();
            this.pnlEncabezadoVista.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();

            // pnlBarraTitulo
            this.pnlBarraTitulo.BackColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.pnlBarraTitulo.Controls.Add(
                this.lblNombreAplicacion);

            this.pnlBarraTitulo.Controls.Add(
                this.lblNombreUsuario);

            this.pnlBarraTitulo.Controls.Add(
                this.lblRolUsuario);

            this.pnlBarraTitulo.Controls.Add(
                this.btnMinimizar);

            this.pnlBarraTitulo.Controls.Add(
                this.btnMaximizar);

            this.pnlBarraTitulo.Controls.Add(
                this.btnCerrar);

            this.pnlBarraTitulo.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlBarraTitulo.Location =
                new System.Drawing.Point(0, 0);

            this.pnlBarraTitulo.Name =
                "pnlBarraTitulo";

            this.pnlBarraTitulo.Size =
                new System.Drawing.Size(1280, 48);

            this.pnlBarraTitulo.TabIndex = 0;

            this.pnlBarraTitulo.MouseDown +=
                new System.Windows.Forms.MouseEventHandler(
                    this.pnlBarraTitulo_MouseDown);

            this.pnlBarraTitulo.MouseDoubleClick +=
                new System.Windows.Forms.MouseEventHandler(
                    this.pnlBarraTitulo_MouseDoubleClick);

            // lblNombreAplicacion
            this.lblNombreAplicacion.AutoSize = true;

            this.lblNombreAplicacion.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblNombreAplicacion.ForeColor =
                System.Drawing.Color.White;

            this.lblNombreAplicacion.Location =
                new System.Drawing.Point(18, 14);

            this.lblNombreAplicacion.Name =
                "lblNombreAplicacion";

            this.lblNombreAplicacion.Text =
                "Control de Autobuses";

            this.lblNombreAplicacion.MouseDown +=
                new System.Windows.Forms.MouseEventHandler(
                    this.pnlBarraTitulo_MouseDown);

            this.lblNombreAplicacion.MouseDoubleClick +=
                new System.Windows.Forms.MouseEventHandler(
                    this.pnlBarraTitulo_MouseDoubleClick);

            // lblNombreUsuario
            this.lblNombreUsuario.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.lblNombreUsuario.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblNombreUsuario.ForeColor =
                System.Drawing.Color.White;

            this.lblNombreUsuario.Location =
                new System.Drawing.Point(794, 7);

            this.lblNombreUsuario.Name =
                "lblNombreUsuario";

            this.lblNombreUsuario.Size =
                new System.Drawing.Size(285, 18);

            this.lblNombreUsuario.Text =
                "Usuario";

            this.lblNombreUsuario.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            // lblRolUsuario
            this.lblRolUsuario.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.lblRolUsuario.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8F);

            this.lblRolUsuario.ForeColor =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.lblRolUsuario.Location =
                new System.Drawing.Point(794, 25);

            this.lblRolUsuario.Name =
                "lblRolUsuario";

            this.lblRolUsuario.Size =
                new System.Drawing.Size(285, 17);

            this.lblRolUsuario.Text =
                "Rol";

            this.lblRolUsuario.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            // btnMinimizar
            this.btnMinimizar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnMinimizar.Location =
                new System.Drawing.Point(1090, 0);

            this.btnMinimizar.Name =
                "btnMinimizar";

            this.btnMinimizar.Size =
                new System.Drawing.Size(62, 48);

            this.btnMinimizar.StateCommon.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.btnMinimizar.StateCommon.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.btnMinimizar.StateCommon.Border.DrawBorders =
                Krypton.Toolkit.PaletteDrawBorders.None;

            this.btnMinimizar.StateCommon.Content
                .ShortText.Color1 =
                System.Drawing.Color.White;

            this.btnMinimizar.StateCommon.Content
                .ShortText.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    13F);

            this.btnMinimizar.StateTracking.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.btnMinimizar.StateTracking.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.btnMinimizar.Values.Text = "—";

            this.btnMinimizar.Click +=
                new System.EventHandler(
                    this.btnMinimizar_Click);

            // btnMaximizar
            this.btnMaximizar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnMaximizar.Location =
                new System.Drawing.Point(1152, 0);

            this.btnMaximizar.Name =
                "btnMaximizar";

            this.btnMaximizar.Size =
                new System.Drawing.Size(62, 48);

            this.btnMaximizar.StateCommon.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.btnMaximizar.StateCommon.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.btnMaximizar.StateCommon.Border.DrawBorders =
                Krypton.Toolkit.PaletteDrawBorders.None;

            this.btnMaximizar.StateCommon.Content
                .ShortText.Color1 =
                System.Drawing.Color.White;

            this.btnMaximizar.StateCommon.Content
                .ShortText.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    12F);

            this.btnMaximizar.StateTracking.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.btnMaximizar.StateTracking.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.btnMaximizar.Values.Text = "□";

            this.btnMaximizar.Click +=
                new System.EventHandler(
                    this.btnMaximizar_Click);

            // btnCerrar
            this.btnCerrar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCerrar.Location =
                new System.Drawing.Point(1214, 0);

            this.btnCerrar.Name =
                "btnCerrar";

            this.btnCerrar.Size =
                new System.Drawing.Size(66, 48);

            this.btnCerrar.StateCommon.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.btnCerrar.StateCommon.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.btnCerrar.StateCommon.Border.DrawBorders =
                Krypton.Toolkit.PaletteDrawBorders.None;

            this.btnCerrar.StateCommon.Content
                .ShortText.Color1 =
                System.Drawing.Color.White;

            this.btnCerrar.StateCommon.Content
                .ShortText.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F);

            this.btnCerrar.StateTracking.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    198,
                    40,
                    40);

            this.btnCerrar.StateTracking.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    198,
                    40,
                    40);

            this.btnCerrar.Values.Text = "X";

            this.btnCerrar.Click +=
                new System.EventHandler(
                    this.btnCerrar_Click);

            // pnlSidebar
            this.pnlSidebar.BackColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.pnlSidebar.Controls.Add(
                this.lblMarca);

            this.pnlSidebar.Controls.Add(
                this.btnDashboard);

            this.pnlSidebar.Controls.Add(
                this.lblSeccionOperacion);

            this.pnlSidebar.Controls.Add(
                this.btnAsignaciones);

            this.pnlSidebar.Controls.Add(
                this.lblSeccionRecursos);

            this.pnlSidebar.Controls.Add(
                this.btnChoferes);

            this.pnlSidebar.Controls.Add(
                this.btnAutobuses);

            this.pnlSidebar.Controls.Add(
                this.btnRutas);

            this.pnlSidebar.Controls.Add(
                this.lblSeccionAdministracion);

            this.pnlSidebar.Controls.Add(
                this.btnUsuarios);

            this.pnlSidebar.Controls.Add(
                this.btnCambiarContrasena);

            this.pnlSidebar.Controls.Add(
                this.btnCerrarSesion);

            this.pnlSidebar.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlSidebar.Location =
                new System.Drawing.Point(0, 48);

            this.pnlSidebar.Name =
                "pnlSidebar";

            this.pnlSidebar.Size =
                new System.Drawing.Size(240, 672);

            this.pnlSidebar.TabIndex = 1;

            // lblMarca
            this.lblMarca.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    15F,
                    System.Drawing.FontStyle.Bold);

            this.lblMarca.ForeColor =
                System.Drawing.Color.FromArgb(
                    252,
                    163,
                    17);

            this.lblMarca.Location =
                new System.Drawing.Point(20, 24);

            this.lblMarca.Name =
                "lblMarca";

            this.lblMarca.Size =
                new System.Drawing.Size(195, 38);

            this.lblMarca.Text =
                "AUTOBUSES";

            // btnDashboard
            this.btnDashboard.Location =
                new System.Drawing.Point(16, 78);

            this.btnDashboard.Name =
                "btnDashboard";

            this.btnDashboard.Size =
                new System.Drawing.Size(208, 42);

            this.btnDashboard.Values.Text =
                "Dashboard";

            this.btnDashboard.Click +=
                new System.EventHandler(
                    this.btnDashboard_Click);

            // lblSeccionOperacion
            this.lblSeccionOperacion.AutoSize = true;

            this.lblSeccionOperacion.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8F,
                    System.Drawing.FontStyle.Bold);

            this.lblSeccionOperacion.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblSeccionOperacion.Location =
                new System.Drawing.Point(22, 142);

            this.lblSeccionOperacion.Name =
                "lblSeccionOperacion";

            this.lblSeccionOperacion.Text =
                "OPERACIÓN";

            // btnAsignaciones
            this.btnAsignaciones.Location =
                new System.Drawing.Point(16, 166);

            this.btnAsignaciones.Name =
                "btnAsignaciones";

            this.btnAsignaciones.Size =
                new System.Drawing.Size(208, 42);

            this.btnAsignaciones.Values.Text =
                "Asignaciones";

            this.btnAsignaciones.Click +=
                new System.EventHandler(
                    this.btnAsignaciones_Click);

            // lblSeccionRecursos
            this.lblSeccionRecursos.AutoSize = true;

            this.lblSeccionRecursos.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8F,
                    System.Drawing.FontStyle.Bold);

            this.lblSeccionRecursos.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblSeccionRecursos.Location =
                new System.Drawing.Point(22, 232);

            this.lblSeccionRecursos.Name =
                "lblSeccionRecursos";

            this.lblSeccionRecursos.Text =
                "RECURSOS";

            // btnChoferes
            this.btnChoferes.Location =
                new System.Drawing.Point(16, 256);

            this.btnChoferes.Name =
                "btnChoferes";

            this.btnChoferes.Size =
                new System.Drawing.Size(208, 42);

            this.btnChoferes.Values.Text =
                "Choferes";

            this.btnChoferes.Click +=
                new System.EventHandler(
                    this.btnChoferes_Click);

            // btnAutobuses
            this.btnAutobuses.Location =
                new System.Drawing.Point(16, 306);

            this.btnAutobuses.Name =
                "btnAutobuses";

            this.btnAutobuses.Size =
                new System.Drawing.Size(208, 42);

            this.btnAutobuses.Values.Text =
                "Autobuses";

            this.btnAutobuses.Click +=
                new System.EventHandler(
                    this.btnAutobuses_Click);

            // btnRutas
            this.btnRutas.Location =
                new System.Drawing.Point(16, 356);

            this.btnRutas.Name =
                "btnRutas";

            this.btnRutas.Size =
                new System.Drawing.Size(208, 42);

            this.btnRutas.Values.Text =
                "Rutas";

            this.btnRutas.Click +=
                new System.EventHandler(
                    this.btnRutas_Click);

            // lblSeccionAdministracion
            this.lblSeccionAdministracion.AutoSize = true;

            this.lblSeccionAdministracion.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8F,
                    System.Drawing.FontStyle.Bold);

            this.lblSeccionAdministracion.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblSeccionAdministracion.Location =
                new System.Drawing.Point(22, 422);

            this.lblSeccionAdministracion.Name =
                "lblSeccionAdministracion";

            this.lblSeccionAdministracion.Text =
                "ADMINISTRACIÓN";

            // btnUsuarios
            this.btnUsuarios.Location =
                new System.Drawing.Point(16, 446);

            this.btnUsuarios.Name =
                "btnUsuarios";

            this.btnUsuarios.Size =
                new System.Drawing.Size(208, 42);

            this.btnUsuarios.Values.Text =
                "Usuarios";

            this.btnUsuarios.Click +=
                new System.EventHandler(
                    this.btnUsuarios_Click);

            // btnCambiarContrasena
            this.btnCambiarContrasena.Anchor =
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Bottom;

            this.btnCambiarContrasena.Location =
                new System.Drawing.Point(16, 562);

            this.btnCambiarContrasena.Name =
                "btnCambiarContrasena";

            this.btnCambiarContrasena.Size =
                new System.Drawing.Size(208, 42);

            this.btnCambiarContrasena.Values.Text =
                "Cambiar contraseña";

            this.btnCambiarContrasena.Click +=
                new System.EventHandler(
                    this.btnCambiarContrasena_Click);

            // btnCerrarSesion
            this.btnCerrarSesion.Anchor =
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Bottom;

            this.btnCerrarSesion.Location =
                new System.Drawing.Point(16, 612);

            this.btnCerrarSesion.Name =
                "btnCerrarSesion";

            this.btnCerrarSesion.Size =
                new System.Drawing.Size(208, 42);

            this.btnCerrarSesion.Values.Text =
                "Cerrar sesión";

            this.btnCerrarSesion.Click +=
                new System.EventHandler(
                    this.btnCerrarSesion_Click);

            // pnlPrincipal
            this.pnlPrincipal.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.pnlPrincipal.Controls.Add(
                this.pnlContenido);

            this.pnlPrincipal.Controls.Add(
                this.pnlEncabezadoVista);

            this.pnlPrincipal.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlPrincipal.Location =
                new System.Drawing.Point(240, 48);

            this.pnlPrincipal.Name =
                "pnlPrincipal";

            this.pnlPrincipal.Size =
                new System.Drawing.Size(1040, 672);

            this.pnlPrincipal.TabIndex = 2;

            // pnlEncabezadoVista
            this.pnlEncabezadoVista.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.pnlEncabezadoVista.Controls.Add(
                this.lblTituloVista);

            this.pnlEncabezadoVista.Controls.Add(
                this.lblDescripcionVista);

            this.pnlEncabezadoVista.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlEncabezadoVista.Location =
                new System.Drawing.Point(0, 0);

            this.pnlEncabezadoVista.Name =
                "pnlEncabezadoVista";

            this.pnlEncabezadoVista.Size =
                new System.Drawing.Size(1040, 82);

            this.pnlEncabezadoVista.TabIndex = 0;

            // lblTituloVista
            this.lblTituloVista.AutoSize = true;

            this.lblTituloVista.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    20F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloVista.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblTituloVista.Location =
                new System.Drawing.Point(24, 14);

            this.lblTituloVista.Name =
                "lblTituloVista";

            this.lblTituloVista.Text =
                "Dashboard";

            // lblDescripcionVista
            this.lblDescripcionVista.AutoSize = true;

            this.lblDescripcionVista.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblDescripcionVista.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblDescripcionVista.Location =
                new System.Drawing.Point(27, 52);

            this.lblDescripcionVista.Name =
                "lblDescripcionVista";

            this.lblDescripcionVista.Text =
                "Resumen general de la operación.";

            // pnlContenido
            this.pnlContenido.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.pnlContenido.Controls.Add(
                this.lblContenidoPendiente);

            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlContenido.Location =
                new System.Drawing.Point(0, 82);

            this.pnlContenido.Name =
                "pnlContenido";

            this.pnlContenido.Padding =
                new System.Windows.Forms.Padding(24);

            this.pnlContenido.Size =
                new System.Drawing.Size(1040, 590);

            this.pnlContenido.TabIndex = 1;

            // lblContenidoPendiente
            this.lblContenidoPendiente.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblContenidoPendiente.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F);

            this.lblContenidoPendiente.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblContenidoPendiente.Name =
                "lblContenidoPendiente";

            this.lblContenidoPendiente.Text =
                "El contenido del módulo se cargará aquí.";

            this.lblContenidoPendiente.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // frmPrincipal
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.ClientSize =
                new System.Drawing.Size(1280, 720);

            this.Controls.Add(
                this.pnlPrincipal);

            this.Controls.Add(
                this.pnlSidebar);

            this.Controls.Add(
                this.pnlBarraTitulo);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;

            this.MinimumSize =
                new System.Drawing.Size(1024, 640);

            this.Name =
                "frmPrincipal";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "Control de Autobuses";

            this.Load +=
                new System.EventHandler(
                    this.frmPrincipal_Load);

            this.LocationChanged +=
                new System.EventHandler(
                    this.frmPrincipal_LocationChanged);

            this.pnlBarraTitulo.ResumeLayout(false);
            this.pnlBarraTitulo.PerformLayout();

            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();

            this.pnlPrincipal.ResumeLayout(false);

            this.pnlEncabezadoVista.ResumeLayout(false);
            this.pnlEncabezadoVista.PerformLayout();

            this.pnlContenido.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBarraTitulo;
        private System.Windows.Forms.Label lblNombreAplicacion;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.Label lblRolUsuario;

        private Krypton.Toolkit.KryptonButton btnMinimizar;
        private Krypton.Toolkit.KryptonButton btnMaximizar;
        private Krypton.Toolkit.KryptonButton btnCerrar;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblSeccionOperacion;
        private System.Windows.Forms.Label lblSeccionRecursos;
        private System.Windows.Forms.Label lblSeccionAdministracion;

        private Krypton.Toolkit.KryptonButton btnDashboard;
        private Krypton.Toolkit.KryptonButton btnAsignaciones;
        private Krypton.Toolkit.KryptonButton btnChoferes;
        private Krypton.Toolkit.KryptonButton btnAutobuses;
        private Krypton.Toolkit.KryptonButton btnRutas;
        private Krypton.Toolkit.KryptonButton btnUsuarios;
        private Krypton.Toolkit.KryptonButton btnCambiarContrasena;
        private Krypton.Toolkit.KryptonButton btnCerrarSesion;

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlEncabezadoVista;
        private System.Windows.Forms.Label lblTituloVista;
        private System.Windows.Forms.Label lblDescripcionVista;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblContenidoPendiente;
    }
}