namespace ControlAutobuses.Presentacion.Formularios
{
    partial class frmConfiguracionInicial
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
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

            this.pnlDatos = new System.Windows.Forms.Panel();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.txtNombreCompleto = new Krypton.Toolkit.KryptonTextBox();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.txtNombreUsuario = new Krypton.Toolkit.KryptonTextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnCrearAdministrador = new Krypton.Toolkit.KryptonButton();

            this.pnlResultado = new System.Windows.Forms.Panel();
            this.lblResultadoTitulo = new System.Windows.Forms.Label();
            this.lblResultadoDescripcion = new System.Windows.Forms.Label();
            this.lblTemporalTitulo = new System.Windows.Forms.Label();
            this.lblContrasenaTemporal = new System.Windows.Forms.Label();
            this.btnCopiar = new Krypton.Toolkit.KryptonButton();
            this.lblAdvertencia = new System.Windows.Forms.Label();
            this.btnFinalizar = new Krypton.Toolkit.KryptonButton();

            this.pnlBarraTitulo.SuspendLayout();
            this.pnlMarca.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContenido.SuspendLayout();
            this.pnlTarjeta.SuspendLayout();
            this.pnlDatos.SuspendLayout();
            this.pnlResultado.SuspendLayout();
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
                    620,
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
                    554,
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
                System.Drawing.Color.FromArgb(20, 33, 61);
            this.pnlMarca.Controls.Add(this.picLogo);
            this.pnlMarca.Controls.Add(this.lblMarcaSubtitulo);
            this.pnlMarca.Controls.Add(this.lblMarcaTitulo);
            this.pnlMarca.Controls.Add(this.lblMarcaSistema);
            this.pnlMarca.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarca.Location = new System.Drawing.Point(0, 0);
            this.pnlMarca.Name = "pnlMarca";
            this.pnlMarca.Size = new System.Drawing.Size(340, 620);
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
            this.lblMarcaSistema.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                10F,
                System.Drawing.FontStyle.Bold);
            this.lblMarcaSistema.ForeColor =
                System.Drawing.Color.FromArgb(252, 163, 17);
            this.lblMarcaSistema.Location =
                new System.Drawing.Point(42, 210);
            this.lblMarcaSistema.Name = "lblMarcaSistema";
            this.lblMarcaSistema.Size =
                new System.Drawing.Size(164, 19);
            this.lblMarcaSistema.Text =
                "CONTROL DE AUTOBUSES";

            // lblMarcaTitulo
            this.lblMarcaTitulo.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                24F,
                System.Drawing.FontStyle.Bold);
            this.lblMarcaTitulo.ForeColor =
                System.Drawing.Color.White;
            this.lblMarcaTitulo.Location =
                new System.Drawing.Point(38, 242);
            this.lblMarcaTitulo.Name = "lblMarcaTitulo";
            this.lblMarcaTitulo.Size =
                new System.Drawing.Size(260, 100);
            this.lblMarcaTitulo.Text =
                "Configuración\r\ninicial";

            // lblMarcaSubtitulo
            this.lblMarcaSubtitulo.Font = new System.Drawing.Font(
                "Segoe UI",
                10F);
            this.lblMarcaSubtitulo.ForeColor =
                System.Drawing.Color.FromArgb(197, 208, 217);
            this.lblMarcaSubtitulo.Location =
                new System.Drawing.Point(42, 354);
            this.lblMarcaSubtitulo.Name = "lblMarcaSubtitulo";
            this.lblMarcaSubtitulo.Size =
                new System.Drawing.Size(245, 55);
            this.lblMarcaSubtitulo.Text =
                "Prepara la cuenta principal para comenzar a utilizar el sistema.";

            // pnlContenido
            this.pnlContenido.BackColor =
                System.Drawing.Color.FromArgb(242, 242, 242);
            this.pnlContenido.Controls.Add(this.pnlTarjeta);
            this.pnlContenido.Controls.Add(this.pnlBarraTitulo);
            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location =
                new System.Drawing.Point(340, 0);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size =
                new System.Drawing.Size(620, 620);
            this.pnlContenido.TabIndex = 1;

            // pnlTarjeta
            this.pnlTarjeta.BackColor =
                System.Drawing.Color.White;
            this.pnlTarjeta.Controls.Add(this.lblTitulo);
            this.pnlTarjeta.Controls.Add(this.lblDescripcion);
            this.pnlTarjeta.Controls.Add(this.pnlDatos);
            this.pnlTarjeta.Controls.Add(this.pnlResultado);
            this.pnlTarjeta.Location =
                new System.Drawing.Point(70, 79);
            this.pnlTarjeta.Name = "pnlTarjeta";
            this.pnlTarjeta.Size =
                new System.Drawing.Size(480, 510);
            this.pnlTarjeta.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                18F,
                System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor =
                System.Drawing.Color.FromArgb(13, 13, 13);
            this.lblTitulo.Location =
                new System.Drawing.Point(40, 34);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size =
                new System.Drawing.Size(268, 32);
            this.lblTitulo.Text =
                "Crear administrador";

            // lblDescripcion
            this.lblDescripcion.Font = new System.Drawing.Font(
                "Segoe UI",
                10F);
            this.lblDescripcion.ForeColor =
                System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblDescripcion.Location =
                new System.Drawing.Point(40, 76);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size =
                new System.Drawing.Size(395, 45);
            this.lblDescripcion.Text =
                "Esta será la primera cuenta con acceso administrativo al sistema.";

            // pnlDatos
            this.pnlDatos.Controls.Add(this.lblNombreCompleto);
            this.pnlDatos.Controls.Add(this.txtNombreCompleto);
            this.pnlDatos.Controls.Add(this.lblNombreUsuario);
            this.pnlDatos.Controls.Add(this.txtNombreUsuario);
            this.pnlDatos.Controls.Add(this.lblError);
            this.pnlDatos.Controls.Add(this.btnCrearAdministrador);
            this.pnlDatos.Location =
                new System.Drawing.Point(40, 135);
            this.pnlDatos.Name = "pnlDatos";
            this.pnlDatos.Size =
                new System.Drawing.Size(400, 335);
            this.pnlDatos.TabIndex = 2;

            // lblNombreCompleto
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                10F,
                System.Drawing.FontStyle.Bold);
            this.lblNombreCompleto.ForeColor =
                System.Drawing.Color.FromArgb(13, 13, 13);
            this.lblNombreCompleto.Location =
                new System.Drawing.Point(0, 0);
            this.lblNombreCompleto.Name =
                "lblNombreCompleto";
            this.lblNombreCompleto.Size =
                new System.Drawing.Size(130, 19);
            this.lblNombreCompleto.Text =
                "Nombre completo *";

            // txtNombreCompleto
            this.txtNombreCompleto.Location =
                new System.Drawing.Point(0, 28);
            this.txtNombreCompleto.Name =
                "txtNombreCompleto";
            this.txtNombreCompleto.Size =
                new System.Drawing.Size(400, 39);
            this.txtNombreCompleto.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(197, 208, 217);
            this.txtNombreCompleto.StateCommon.Border.Rounding = 8F;
            this.txtNombreCompleto.StateCommon.Border.Width = 1;
            this.txtNombreCompleto.StateCommon.Content.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreCompleto.TabIndex = 0;

            // lblNombreUsuario
            this.lblNombreUsuario.AutoSize = true;
            this.lblNombreUsuario.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                10F,
                System.Drawing.FontStyle.Bold);
            this.lblNombreUsuario.ForeColor =
                System.Drawing.Color.FromArgb(13, 13, 13);
            this.lblNombreUsuario.Location =
                new System.Drawing.Point(0, 92);
            this.lblNombreUsuario.Name =
                "lblNombreUsuario";
            this.lblNombreUsuario.Size =
                new System.Drawing.Size(139, 19);
            this.lblNombreUsuario.Text =
                "Nombre de usuario *";

            // txtNombreUsuario
            this.txtNombreUsuario.Location =
                new System.Drawing.Point(0, 120);
            this.txtNombreUsuario.Name =
                "txtNombreUsuario";
            this.txtNombreUsuario.Size =
                new System.Drawing.Size(400, 39);
            this.txtNombreUsuario.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(197, 208, 217);
            this.txtNombreUsuario.StateCommon.Border.Rounding = 8F;
            this.txtNombreUsuario.StateCommon.Border.Width = 1;
            this.txtNombreUsuario.StateCommon.Content.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreUsuario.TabIndex = 1;

            // lblError
            this.lblError.Font = new System.Drawing.Font(
                "Segoe UI",
                9F);
            this.lblError.ForeColor =
                System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblError.Location =
                new System.Drawing.Point(0, 177);
            this.lblError.Name = "lblError";
            this.lblError.Padding =
                new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblError.Size =
                new System.Drawing.Size(400, 44);
            this.lblError.Text = "Error";
            this.lblError.Visible = false;

            // btnCrearAdministrador
            this.btnCrearAdministrador.Cursor =
                System.Windows.Forms.Cursors.Hand;
            this.btnCrearAdministrador.Location =
                new System.Drawing.Point(0, 238);
            this.btnCrearAdministrador.Name =
                "btnCrearAdministrador";
            this.btnCrearAdministrador.Size =
                new System.Drawing.Size(400, 44);
            this.btnCrearAdministrador.TabIndex = 2;
            this.btnCrearAdministrador.Values.Text =
                "Crear administrador";
            this.btnCrearAdministrador.Click +=
                new System.EventHandler(
                    this.btnCrearAdministrador_Click);

            // pnlResultado
            this.pnlResultado.Controls.Add(this.lblResultadoTitulo);
            this.pnlResultado.Controls.Add(this.lblResultadoDescripcion);
            this.pnlResultado.Controls.Add(this.lblTemporalTitulo);
            this.pnlResultado.Controls.Add(this.lblContrasenaTemporal);
            this.pnlResultado.Controls.Add(this.btnCopiar);
            this.pnlResultado.Controls.Add(this.lblAdvertencia);
            this.pnlResultado.Controls.Add(this.btnFinalizar);
            this.pnlResultado.Location =
                new System.Drawing.Point(40, 135);
            this.pnlResultado.Name = "pnlResultado";
            this.pnlResultado.Size =
                new System.Drawing.Size(400, 335);
            this.pnlResultado.TabIndex = 3;
            this.pnlResultado.Visible = false;

            // lblResultadoTitulo
            this.lblResultadoTitulo.AutoSize = true;
            this.lblResultadoTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    13F,
                    System.Drawing.FontStyle.Bold);
            this.lblResultadoTitulo.ForeColor =
                System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblResultadoTitulo.Location =
                new System.Drawing.Point(0, 0);
            this.lblResultadoTitulo.Name =
                "lblResultadoTitulo";
            this.lblResultadoTitulo.Text =
                "Administrador creado correctamente";

            // lblResultadoDescripcion
            this.lblResultadoDescripcion.Font =
                new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResultadoDescripcion.ForeColor =
                System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblResultadoDescripcion.Location =
                new System.Drawing.Point(0, 40);
            this.lblResultadoDescripcion.Name =
                "lblResultadoDescripcion";
            this.lblResultadoDescripcion.Size =
                new System.Drawing.Size(400, 42);
            this.lblResultadoDescripcion.Text =
                "Entrega esta contraseña temporal al administrador.";

            // lblTemporalTitulo
            this.lblTemporalTitulo.AutoSize = true;
            this.lblTemporalTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9.5F,
                    System.Drawing.FontStyle.Bold);
            this.lblTemporalTitulo.ForeColor =
                System.Drawing.Color.FromArgb(13, 13, 13);
            this.lblTemporalTitulo.Location =
                new System.Drawing.Point(0, 94);
            this.lblTemporalTitulo.Name =
                "lblTemporalTitulo";
            this.lblTemporalTitulo.Text =
                "Contraseña temporal";

            // lblContrasenaTemporal
            this.lblContrasenaTemporal.BackColor =
                System.Drawing.Color.FromArgb(255, 243, 214);
            this.lblContrasenaTemporal.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblContrasenaTemporal.Font =
                new System.Drawing.Font(
                    "Consolas",
                    12F,
                    System.Drawing.FontStyle.Bold);
            this.lblContrasenaTemporal.ForeColor =
                System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblContrasenaTemporal.Location =
                new System.Drawing.Point(0, 123);
            this.lblContrasenaTemporal.Name =
                "lblContrasenaTemporal";
            this.lblContrasenaTemporal.Padding =
                new System.Windows.Forms.Padding(10);
            this.lblContrasenaTemporal.Size =
                new System.Drawing.Size(275, 46);
            this.lblContrasenaTemporal.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            // btnCopiar
            this.btnCopiar.Cursor =
                System.Windows.Forms.Cursors.Hand;
            this.btnCopiar.Location =
                new System.Drawing.Point(285, 123);
            this.btnCopiar.Name = "btnCopiar";
            this.btnCopiar.Size =
                new System.Drawing.Size(115, 46);
            this.btnCopiar.Values.Text = "Copiar";
            this.btnCopiar.Click +=
                new System.EventHandler(this.btnCopiar_Click);

            // lblAdvertencia
            this.lblAdvertencia.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdvertencia.ForeColor =
                System.Drawing.Color.FromArgb(183, 110, 0);
            this.lblAdvertencia.Location =
                new System.Drawing.Point(0, 184);
            this.lblAdvertencia.Name =
                "lblAdvertencia";
            this.lblAdvertencia.Padding =
                new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblAdvertencia.Size =
                new System.Drawing.Size(400, 58);
            this.lblAdvertencia.Text =
                "Esta contraseña solo se mostrará una vez. Al iniciar sesión será obligatorio establecer una nueva.";

            // btnFinalizar
            this.btnFinalizar.Cursor =
                System.Windows.Forms.Cursors.Hand;
            this.btnFinalizar.Location =
                new System.Drawing.Point(0, 258);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size =
                new System.Drawing.Size(400, 44);
            this.btnFinalizar.Values.Text =
                "Finalizar configuración";
            this.btnFinalizar.Click +=
                new System.EventHandler(
                    this.btnFinalizar_Click);

            // frmConfiguracionInicial
            this.AcceptButton =
                this.btnCrearAdministrador;
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize =
                new System.Drawing.Size(960, 620);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlMarca);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfiguracionInicial";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text =
                "Configuración inicial - Control de Autobuses";

            this.pnlBarraTitulo.ResumeLayout(false);
            this.pnlBarraTitulo.PerformLayout();

            this.pnlMarca.ResumeLayout(false);
            this.pnlMarca.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContenido.ResumeLayout(false);
            this.pnlTarjeta.ResumeLayout(false);
            this.pnlTarjeta.PerformLayout();
            this.pnlDatos.ResumeLayout(false);
            this.pnlDatos.PerformLayout();
            this.pnlResultado.ResumeLayout(false);
            this.pnlResultado.PerformLayout();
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

        private System.Windows.Forms.Panel pnlDatos;
        private System.Windows.Forms.Label lblNombreCompleto;
        private Krypton.Toolkit.KryptonTextBox txtNombreCompleto;
        private System.Windows.Forms.Label lblNombreUsuario;
        private Krypton.Toolkit.KryptonTextBox txtNombreUsuario;
        private System.Windows.Forms.Label lblError;
        private Krypton.Toolkit.KryptonButton btnCrearAdministrador;

        private System.Windows.Forms.Panel pnlResultado;
        private System.Windows.Forms.Label lblResultadoTitulo;
        private System.Windows.Forms.Label lblResultadoDescripcion;
        private System.Windows.Forms.Label lblTemporalTitulo;
        private System.Windows.Forms.Label lblContrasenaTemporal;
        private Krypton.Toolkit.KryptonButton btnCopiar;
        private System.Windows.Forms.Label lblAdvertencia;
        private Krypton.Toolkit.KryptonButton btnFinalizar;
    }
}