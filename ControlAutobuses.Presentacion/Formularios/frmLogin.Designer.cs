namespace ControlAutobuses.Presentacion.Formularios
{
    partial class frmLogin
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

            this.btnCerrarVentana =
                new Krypton.Toolkit.KryptonButton();

            this.pnlMarca = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblMarcaSubtitulo = new System.Windows.Forms.Label();
            this.lblMarcaTitulo = new System.Windows.Forms.Label();
            this.lblMarcaSistema = new System.Windows.Forms.Label();

            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlTarjeta = new System.Windows.Forms.Panel();

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();

            this.lblNombreUsuario =
                new System.Windows.Forms.Label();

            this.txtNombreUsuario =
                new Krypton.Toolkit.KryptonTextBox();

            this.lblContrasena =
                new System.Windows.Forms.Label();

            this.txtContrasena =
                new Krypton.Toolkit.KryptonTextBox();

            this.btnMostrarContrasena =
                new Krypton.Toolkit.KryptonButton();

            this.lblError =
                new System.Windows.Forms.Label();

            this.btnIniciarSesion =
                new Krypton.Toolkit.KryptonButton();

            this.lblPie =
                new System.Windows.Forms.Label();

            this.pnlBarraTitulo.SuspendLayout();
            this.pnlMarca.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContenido.SuspendLayout();
            this.pnlTarjeta.SuspendLayout();
            this.SuspendLayout();

            // pnlBarraTitulo
            this.pnlBarraTitulo.BackColor =
                System.Drawing.Color.FromArgb(
                    248,
                    250,
                    252);

            this.pnlBarraTitulo.Controls.Add(
                this.lblNombreAplicacion);

            this.pnlBarraTitulo.Controls.Add(
                this.btnCerrarVentana);

            this.pnlBarraTitulo.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlBarraTitulo.Location =
                new System.Drawing.Point(
                    0,
                    0);

            this.pnlBarraTitulo.Name =
                "pnlBarraTitulo";

            this.pnlBarraTitulo.Size =
                new System.Drawing.Size(
                    580,
                    48);

            this.pnlBarraTitulo.TabIndex =
                0;

            // lblNombreAplicacion
            this.lblNombreAplicacion.AutoSize =
                true;

            this.lblNombreAplicacion.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblNombreAplicacion.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblNombreAplicacion.Location =
                new System.Drawing.Point(
                    18,
                    14);

            this.lblNombreAplicacion.Name =
                "lblNombreAplicacion";

            this.lblNombreAplicacion.Text =
                "Control de Autobuses";

            // btnCerrarVentana
            this.btnCerrarVentana.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCerrarVentana.Location =
                new System.Drawing.Point(
                    514,
                    0);

            this.btnCerrarVentana.Name =
                "btnCerrarVentana";

            this.btnCerrarVentana.Size =
                new System.Drawing.Size(
                    66,
                    48);

            this.btnCerrarVentana.TabIndex =
                1;

            this.btnCerrarVentana.TabStop =
                false;

            this.btnCerrarVentana.Values.Text =
                "";

            this.btnCerrarVentana.Click +=
                new System.EventHandler(
                    this.btnCerrarVentana_Click);

            // pnlMarca
            this.pnlMarca.BackColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.pnlMarca.Controls.Add(
                this.picLogo);

            this.pnlMarca.Controls.Add(
                this.lblMarcaSubtitulo);

            this.pnlMarca.Controls.Add(
                this.lblMarcaTitulo);

            this.pnlMarca.Controls.Add(
                this.lblMarcaSistema);

            this.pnlMarca.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlMarca.Location =
                new System.Drawing.Point(0, 0);

            this.pnlMarca.Name = "pnlMarca";

            this.pnlMarca.Size =
                new System.Drawing.Size(340, 600);

            this.pnlMarca.TabIndex = 0;

            // picLogo
            this.picLogo.BackColor =
                System.Drawing.Color.Transparent;

            this.picLogo.Location =
                new System.Drawing.Point(122, 96);

            this.picLogo.Name =
                "picLogo";

            this.picLogo.Size =
                new System.Drawing.Size(96, 96);

            this.picLogo.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;

            // lblMarcaSistema
            this.lblMarcaSistema.AutoSize = true;

            this.lblMarcaSistema.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblMarcaSistema.ForeColor =
                System.Drawing.Color.FromArgb(
                    252,
                    163,
                    17);

            this.lblMarcaSistema.Location =
                new System.Drawing.Point(42, 210);

            this.lblMarcaSistema.Name =
                "lblMarcaSistema";

            this.lblMarcaSistema.Size =
                new System.Drawing.Size(166, 19);

            this.lblMarcaSistema.Text =
                "CONTROL DE AUTOBUSES";

            // lblMarcaTitulo
            this.lblMarcaTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    24F,
                    System.Drawing.FontStyle.Bold);

            this.lblMarcaTitulo.ForeColor =
                System.Drawing.Color.White;

            this.lblMarcaTitulo.Location =
                new System.Drawing.Point(38, 242);

            this.lblMarcaTitulo.Name =
                "lblMarcaTitulo";

            this.lblMarcaTitulo.Size =
                new System.Drawing.Size(255, 100);

            this.lblMarcaTitulo.Text =
                "Bienvenido\r\nde nuevo";

            // lblMarcaSubtitulo
            this.lblMarcaSubtitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.lblMarcaSubtitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.lblMarcaSubtitulo.Location =
                new System.Drawing.Point(42, 354);

            this.lblMarcaSubtitulo.Name =
                "lblMarcaSubtitulo";

            this.lblMarcaSubtitulo.Size =
                new System.Drawing.Size(245, 60);

            this.lblMarcaSubtitulo.Text =
                "Accede al sistema para gestionar la operación de transporte.";

            // pnlContenido
            this.pnlContenido.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.pnlContenido.Controls.Add(
                this.pnlTarjeta);

            this.pnlContenido.Controls.Add(
                this.pnlBarraTitulo);

            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlContenido.Location =
                new System.Drawing.Point(340, 0);

            this.pnlContenido.Name =
                "pnlContenido";

            this.pnlContenido.Size =
                new System.Drawing.Size(580, 600);

            this.pnlContenido.TabIndex = 1;

            // pnlTarjeta
            this.pnlTarjeta.BackColor =
                System.Drawing.Color.White;

            this.pnlTarjeta.Controls.Add(
                this.lblTitulo);

            this.pnlTarjeta.Controls.Add(
                this.lblDescripcion);

            this.pnlTarjeta.Controls.Add(
                this.lblNombreUsuario);

            this.pnlTarjeta.Controls.Add(
                this.txtNombreUsuario);

            this.pnlTarjeta.Controls.Add(
                this.lblContrasena);

            this.pnlTarjeta.Controls.Add(
                this.txtContrasena);

            this.pnlTarjeta.Controls.Add(
                this.btnMostrarContrasena);

            this.pnlTarjeta.Controls.Add(
                this.lblError);

            this.pnlTarjeta.Controls.Add(
                this.btnIniciarSesion);

            this.pnlTarjeta.Controls.Add(
                this.lblPie);

            this.pnlTarjeta.Location =
                new System.Drawing.Point(60, 76);

            this.pnlTarjeta.Name =
                "pnlTarjeta";

            this.pnlTarjeta.Size =
                new System.Drawing.Size(460, 496);

            this.pnlTarjeta.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = true;

            this.lblTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    18F,
                    System.Drawing.FontStyle.Bold);

            this.lblTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblTitulo.Location =
                new System.Drawing.Point(40, 36);

            this.lblTitulo.Name = "lblTitulo";

            this.lblTitulo.Size =
                new System.Drawing.Size(174, 32);

            this.lblTitulo.Text =
                "Iniciar sesión";

            // lblDescripcion
            this.lblDescripcion.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.lblDescripcion.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblDescripcion.Location =
                new System.Drawing.Point(40, 78);

            this.lblDescripcion.Name =
                "lblDescripcion";

            this.lblDescripcion.Size =
                new System.Drawing.Size(380, 42);

            this.lblDescripcion.Text =
                "Ingresa tus credenciales para continuar.";

            // lblNombreUsuario
            this.lblNombreUsuario.AutoSize = true;

            this.lblNombreUsuario.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblNombreUsuario.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblNombreUsuario.Location =
                new System.Drawing.Point(40, 142);

            this.lblNombreUsuario.Name =
                "lblNombreUsuario";

            this.lblNombreUsuario.Size =
                new System.Drawing.Size(133, 19);

            this.lblNombreUsuario.Text =
                "Nombre de usuario";

            // txtNombreUsuario
            this.txtNombreUsuario.Location =
                new System.Drawing.Point(40, 170);

            this.txtNombreUsuario.Name =
                "txtNombreUsuario";

            this.txtNombreUsuario.Size =
                new System.Drawing.Size(380, 39);

            this.txtNombreUsuario.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.txtNombreUsuario.StateCommon.Border.Rounding =
                8F;

            this.txtNombreUsuario.StateCommon.Border.Width =
                1;

            this.txtNombreUsuario.StateCommon.Content.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNombreUsuario.TabIndex = 0;

            // lblContrasena
            this.lblContrasena.AutoSize = true;

            this.lblContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblContrasena.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblContrasena.Location =
                new System.Drawing.Point(40, 230);

            this.lblContrasena.Name =
                "lblContrasena";

            this.lblContrasena.Size =
                new System.Drawing.Size(84, 19);

            this.lblContrasena.Text =
                "Contraseña";

            // txtContrasena
            this.txtContrasena.Location =
                new System.Drawing.Point(40, 258);

            this.txtContrasena.Name =
                "txtContrasena";

            this.txtContrasena.Size =
                new System.Drawing.Size(380, 39);

            this.txtContrasena.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.txtContrasena.StateCommon.Border.Rounding =
                8F;

            this.txtContrasena.StateCommon.Border.Width =
                1;

            this.txtContrasena.StateCommon.Content.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtContrasena.TabIndex = 1;

            this.txtContrasena.UseSystemPasswordChar =
                true;

            this.txtContrasena.TextChanged +=
                new System.EventHandler(
                    this.txtContrasena_TextChanged);

            // btnMostrarContrasena
            this.btnMostrarContrasena.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnMostrarContrasena.Location =
                new System.Drawing.Point(382, 259);

            this.btnMostrarContrasena.Name =
                "btnMostrarContrasena";

            this.btnMostrarContrasena.Size =
                new System.Drawing.Size(37, 37);

            this.btnMostrarContrasena.TabIndex = 2;

            this.btnMostrarContrasena.Values.Text =
                "";

            this.btnMostrarContrasena.Visible =
                false;

            this.btnMostrarContrasena.MouseDown +=
                new System.Windows.Forms.MouseEventHandler(
                    this.btnMostrarContrasena_MouseDown);

            this.btnMostrarContrasena.MouseUp +=
                new System.Windows.Forms.MouseEventHandler(
                    this.btnMostrarContrasena_MouseUp);

            this.btnMostrarContrasena.MouseLeave +=
                new System.EventHandler(
                    this.btnMostrarContrasena_MouseLeave);

            // lblError
            this.lblError.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F);

            this.lblError.ForeColor =
                System.Drawing.Color.FromArgb(
                    198,
                    40,
                    40);

            this.lblError.Location =
                new System.Drawing.Point(40, 315);

            this.lblError.Name = "lblError";

            this.lblError.Padding =
                new System.Windows.Forms.Padding(
                    12,
                    8,
                    12,
                    8);

            this.lblError.Size =
                new System.Drawing.Size(380, 44);

            this.lblError.Text = "Error";

            this.lblError.Visible = false;

            // btnIniciarSesion
            this.btnIniciarSesion.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnIniciarSesion.Location =
                new System.Drawing.Point(40, 371);

            this.btnIniciarSesion.Name =
                "btnIniciarSesion";

            this.btnIniciarSesion.Size =
                new System.Drawing.Size(380, 44);

            this.btnIniciarSesion.TabIndex = 3;

            this.btnIniciarSesion.Values.Text =
                "Iniciar sesión";

            this.btnIniciarSesion.Click +=
                new System.EventHandler(
                    this.btnIniciarSesion_Click);

            // lblPie
            this.lblPie.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblPie.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblPie.Location =
                new System.Drawing.Point(40, 442);

            this.lblPie.Name = "lblPie";

            this.lblPie.Size =
                new System.Drawing.Size(380, 24);

            this.lblPie.Text =
                "Sistema de Control de Autobuses";

            this.lblPie.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // frmLogin
            this.AcceptButton =
                this.btnIniciarSesion;

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.ClientSize =
                new System.Drawing.Size(920, 600);

            this.Controls.Add(
                this.pnlContenido);

            this.Controls.Add(
                this.pnlMarca);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;

            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Name = "frmLogin";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "Iniciar sesión - Control de Autobuses";

            this.pnlBarraTitulo.ResumeLayout(false);
            this.pnlBarraTitulo.PerformLayout();

            this.pnlMarca.ResumeLayout(false);
            this.pnlMarca.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();

            this.pnlContenido.ResumeLayout(false);

            this.pnlTarjeta.ResumeLayout(false);
            this.pnlTarjeta.PerformLayout();

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBarraTitulo;
        private System.Windows.Forms.Label lblNombreAplicacion;
        private Krypton.Toolkit.KryptonButton btnCerrarVentana;

        private System.Windows.Forms.Panel pnlMarca;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblMarcaSistema;
        private System.Windows.Forms.Label lblMarcaTitulo;
        private System.Windows.Forms.Label lblMarcaSubtitulo;

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlTarjeta;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;

        private System.Windows.Forms.Label lblNombreUsuario;
        private Krypton.Toolkit.KryptonTextBox txtNombreUsuario;

        private System.Windows.Forms.Label lblContrasena;
        private Krypton.Toolkit.KryptonTextBox txtContrasena;

        private Krypton.Toolkit.KryptonButton btnMostrarContrasena;

        private System.Windows.Forms.Label lblError;

        private Krypton.Toolkit.KryptonButton btnIniciarSesion;

        private System.Windows.Forms.Label lblPie;
    }
}