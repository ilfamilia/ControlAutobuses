namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgUsuario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(
            bool disposing)
        {
            if (disposing &&
                components != null)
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

            this.pnlEncabezado =
                new System.Windows.Forms.Panel();

            this.lblDescripcionTitulo =
                new System.Windows.Forms.Label();

            this.lblTitulo =
                new System.Windows.Forms.Label();

            this.pnlContenido =
                new System.Windows.Forms.Panel();

            this.lblAvisoCuentaActual =
                new System.Windows.Forms.Label();

            this.cmbRol =
                new System.Windows.Forms.ComboBox();

            this.lblRol =
                new System.Windows.Forms.Label();

            this.txtNombreUsuario =
                new System.Windows.Forms.TextBox();

            this.lblNombreUsuario =
                new System.Windows.Forms.Label();

            this.txtNombreCompleto =
                new System.Windows.Forms.TextBox();

            this.lblNombreCompleto =
                new System.Windows.Forms.Label();

            this.lblNotaContrasena =
                new System.Windows.Forms.Label();

            this.lblError =
                new System.Windows.Forms.Label();

            this.pnlAcciones =
                new System.Windows.Forms.Panel();

            this.btnCancelar =
                new Krypton.Toolkit.KryptonButton();

            this.btnGuardar =
                new Krypton.Toolkit.KryptonButton();

            this.pnlBarraTitulo.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlAcciones.SuspendLayout();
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
                    2,
                    2);

            this.pnlBarraTitulo.Name =
                "pnlBarraTitulo";

            this.pnlBarraTitulo.Size =
                new System.Drawing.Size(
                    600,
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
                    534,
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

            // pnlEncabezado
            this.pnlEncabezado.BackColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.pnlEncabezado.Controls.Add(
                this.lblDescripcionTitulo);

            this.pnlEncabezado.Controls.Add(
                this.lblTitulo);

            this.pnlEncabezado.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlEncabezado.Location =
                new System.Drawing.Point(
                    2,
                    50);

            this.pnlEncabezado.Name =
                "pnlEncabezado";

            this.pnlEncabezado.Padding =
                new System.Windows.Forms.Padding(
                    32,
                    16,
                    32,
                    14);

            this.pnlEncabezado.Size =
                new System.Drawing.Size(
                    600,
                    88);

            this.pnlEncabezado.TabIndex =
                1;

            // lblDescripcionTitulo
            this.lblDescripcionTitulo.AutoSize =
                true;

            this.lblDescripcionTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F);

            this.lblDescripcionTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.lblDescripcionTitulo.Location =
                new System.Drawing.Point(
                    32,
                    54);

            this.lblDescripcionTitulo.Name =
                "lblDescripcionTitulo";

            this.lblDescripcionTitulo.Text =
                "Registra una cuenta y genera una contraseña temporal segura.";

            // lblTitulo
            this.lblTitulo.AutoSize =
                true;

            this.lblTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    16F,
                    System.Drawing.FontStyle.Bold);

            this.lblTitulo.ForeColor =
                System.Drawing.Color.White;

            this.lblTitulo.Location =
                new System.Drawing.Point(
                    32,
                    16);

            this.lblTitulo.Name =
                "lblTitulo";

            this.lblTitulo.Text =
                "Nuevo usuario";

            // pnlContenido
            this.pnlContenido.BackColor =
                System.Drawing.Color.White;

            this.pnlContenido.Controls.Add(
                this.lblAvisoCuentaActual);

            this.pnlContenido.Controls.Add(
                this.cmbRol);

            this.pnlContenido.Controls.Add(
                this.lblRol);

            this.pnlContenido.Controls.Add(
                this.txtNombreUsuario);

            this.pnlContenido.Controls.Add(
                this.lblNombreUsuario);

            this.pnlContenido.Controls.Add(
                this.txtNombreCompleto);

            this.pnlContenido.Controls.Add(
                this.lblNombreCompleto);

            this.pnlContenido.Controls.Add(
                this.lblNotaContrasena);

            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlContenido.Location =
                new System.Drawing.Point(
                    2,
                    138);

            this.pnlContenido.Name =
                "pnlContenido";

            this.pnlContenido.Padding =
                new System.Windows.Forms.Padding(
                    32,
                    20,
                    32,
                    16);

            this.pnlContenido.Size =
                new System.Drawing.Size(
                    600,
                    314);

            this.pnlContenido.TabIndex =
                2;

            // lblAvisoCuentaActual
            this.lblAvisoCuentaActual.BackColor =
                System.Drawing.Color.FromArgb(
                    255,
                    243,
                    214);

            this.lblAvisoCuentaActual.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblAvisoCuentaActual.ForeColor =
                System.Drawing.Color.FromArgb(
                    183,
                    110,
                    0);

            this.lblAvisoCuentaActual.Location =
                new System.Drawing.Point(
                    32,
                    237);

            this.lblAvisoCuentaActual.Name =
                "lblAvisoCuentaActual";

            this.lblAvisoCuentaActual.Padding =
                new System.Windows.Forms.Padding(
                    12,
                    8,
                    12,
                    8);

            this.lblAvisoCuentaActual.Size =
                new System.Drawing.Size(
                    536,
                    52);

            this.lblAvisoCuentaActual.TabIndex =
                7;

            this.lblAvisoCuentaActual.Text =
                "Esta es tu cuenta. Puedes actualizar tus datos, pero no cambiar tu propio rol.";

            this.lblAvisoCuentaActual.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.lblAvisoCuentaActual.Visible =
                false;

            // cmbRol
            this.cmbRol.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbRol.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.cmbRol.FormattingEnabled =
                true;

            this.cmbRol.Location =
                new System.Drawing.Point(
                    32,
                    186);

            this.cmbRol.Name =
                "cmbRol";

            this.cmbRol.Size =
                new System.Drawing.Size(
                    536,
                    31);

            this.cmbRol.TabIndex =
                6;

            // lblRol
            this.lblRol.AutoSize =
                true;

            this.lblRol.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblRol.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblRol.Location =
                new System.Drawing.Point(
                    32,
                    162);

            this.lblRol.Name =
                "lblRol";

            this.lblRol.Text =
                "Rol";

            // txtNombreUsuario
            this.txtNombreUsuario.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNombreUsuario.Location =
                new System.Drawing.Point(
                    32,
                    115);

            this.txtNombreUsuario.MaxLength =
                50;

            this.txtNombreUsuario.Name =
                "txtNombreUsuario";

            this.txtNombreUsuario.Size =
                new System.Drawing.Size(
                    536,
                    30);

            this.txtNombreUsuario.TabIndex =
                4;

            // lblNombreUsuario
            this.lblNombreUsuario.AutoSize =
                true;

            this.lblNombreUsuario.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblNombreUsuario.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblNombreUsuario.Location =
                new System.Drawing.Point(
                    32,
                    91);

            this.lblNombreUsuario.Name =
                "lblNombreUsuario";

            this.lblNombreUsuario.Text =
                "Nombre de usuario";

            // txtNombreCompleto
            this.txtNombreCompleto.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNombreCompleto.Location =
                new System.Drawing.Point(
                    32,
                    44);

            this.txtNombreCompleto.MaxLength =
                120;

            this.txtNombreCompleto.Name =
                "txtNombreCompleto";

            this.txtNombreCompleto.Size =
                new System.Drawing.Size(
                    536,
                    30);

            this.txtNombreCompleto.TabIndex =
                2;

            // lblNombreCompleto
            this.lblNombreCompleto.AutoSize =
                true;

            this.lblNombreCompleto.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblNombreCompleto.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblNombreCompleto.Location =
                new System.Drawing.Point(
                    32,
                    20);

            this.lblNombreCompleto.Name =
                "lblNombreCompleto";

            this.lblNombreCompleto.Text =
                "Nombre completo";

            // lblNotaContrasena
            this.lblNotaContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblNotaContrasena.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblNotaContrasena.Location =
                new System.Drawing.Point(
                    32,
                    237);

            this.lblNotaContrasena.Name =
                "lblNotaContrasena";

            this.lblNotaContrasena.Size =
                new System.Drawing.Size(
                    536,
                    52);

            this.lblNotaContrasena.TabIndex =
                0;

            this.lblNotaContrasena.Text =
                "La contraseña no se define aquí. "
                + "Al registrar un usuario, el sistema generará una contraseña temporal "
                + "que deberá cambiar en su primer acceso.";

            // lblError
            this.lblError.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.lblError.Dock =
                System.Windows.Forms.DockStyle.Top;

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
                new System.Drawing.Point(
                    2,
                    452);

            this.lblError.Name =
                "lblError";

            this.lblError.Padding =
                new System.Windows.Forms.Padding(
                    32,
                    8,
                    32,
                    8);

            this.lblError.Size =
                new System.Drawing.Size(
                    600,
                    44);

            this.lblError.TabIndex =
                3;

            this.lblError.Text =
                "";

            // pnlAcciones
            this.pnlAcciones.BackColor =
                System.Drawing.Color.White;

            this.pnlAcciones.Controls.Add(
                this.btnCancelar);

            this.pnlAcciones.Controls.Add(
                this.btnGuardar);

            this.pnlAcciones.Dock =
                System.Windows.Forms.DockStyle.Bottom;

            this.pnlAcciones.Location =
                new System.Drawing.Point(
                    2,
                    496);

            this.pnlAcciones.Name =
                "pnlAcciones";

            this.pnlAcciones.Padding =
                new System.Windows.Forms.Padding(
                    32,
                    16,
                    32,
                    16);

            this.pnlAcciones.Size =
                new System.Drawing.Size(
                    600,
                    72);

            this.pnlAcciones.TabIndex =
                4;

            // btnCancelar
            this.btnCancelar.Location =
                new System.Drawing.Point(
                    266,
                    16);

            this.btnCancelar.Name =
                "btnCancelar";

            this.btnCancelar.Size =
                new System.Drawing.Size(
                    120,
                    40);

            this.btnCancelar.TabIndex =
                1;

            this.btnCancelar.Values.Text =
                "Cancelar";

            this.btnCancelar.Click +=
                new System.EventHandler(
                    this.btnCancelar_Click);

            // btnGuardar
            this.btnGuardar.Location =
                new System.Drawing.Point(
                    398,
                    16);

            this.btnGuardar.Name =
                "btnGuardar";

            this.btnGuardar.Size =
                new System.Drawing.Size(
                    150,
                    40);

            this.btnGuardar.TabIndex =
                0;

            this.btnGuardar.Values.Text =
                "Registrar";

            this.btnGuardar.Click +=
                new System.EventHandler(
                    this.btnGuardar_Click);

            // dlgUsuario
            this.AcceptButton =
                this.btnGuardar;

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.BackColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.CancelButton =
                this.btnCancelar;

            this.ClientSize =
                new System.Drawing.Size(
                    604,
                    570);

            this.Controls.Add(
                this.pnlAcciones);

            this.Controls.Add(
                this.lblError);

            this.Controls.Add(
                this.pnlContenido);

            this.Controls.Add(
                this.pnlEncabezado);

            this.Controls.Add(
                this.pnlBarraTitulo);

            this.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;

            this.MaximizeBox =
                false;

            this.MinimizeBox =
                false;

            this.Name =
                "dlgUsuario";

            this.Padding =
                new System.Windows.Forms.Padding(
                    2);

            this.ShowInTaskbar =
                false;

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "Nuevo usuario";

            this.Load +=
                new System.EventHandler(
                    this.dlgUsuario_Load);

            this.pnlBarraTitulo.ResumeLayout(
                false);

            this.pnlBarraTitulo.PerformLayout();

            this.pnlEncabezado.ResumeLayout(
                false);

            this.pnlEncabezado.PerformLayout();

            this.pnlContenido.ResumeLayout(
                false);

            this.pnlContenido.PerformLayout();

            this.pnlAcciones.ResumeLayout(
                false);

            this.ResumeLayout(
                false);
        }

        private System.Windows.Forms.Panel pnlBarraTitulo;
        private System.Windows.Forms.Label lblNombreAplicacion;
        private Krypton.Toolkit.KryptonButton btnCerrarVentana;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblDescripcionTitulo;
        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblNotaContrasena;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.TextBox txtNombreCompleto;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.TextBox txtNombreUsuario;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Label lblAvisoCuentaActual;

        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Krypton.Toolkit.KryptonButton btnGuardar;
    }
}