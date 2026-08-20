namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgCambiarContrasena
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

            this.lblError =
                new System.Windows.Forms.Label();

            this.txtConfirmarContrasena =
                new System.Windows.Forms.TextBox();

            this.lblConfirmarContrasena =
                new System.Windows.Forms.Label();

            this.txtNuevaContrasena =
                new System.Windows.Forms.TextBox();

            this.lblNuevaContrasena =
                new System.Windows.Forms.Label();

            this.txtContrasenaActual =
                new System.Windows.Forms.TextBox();

            this.lblContrasenaActual =
                new System.Windows.Forms.Label();

            this.lblNotaSeguridad =
                new System.Windows.Forms.Label();

            this.pnlAcciones =
                new System.Windows.Forms.Panel();

            this.btnCancelar =
                new Krypton.Toolkit.KryptonButton();

            this.btnCambiarContrasena =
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
                "Actualiza de forma segura la contraseña de tu cuenta.";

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
                "Cambiar contraseña";

            // pnlContenido
            this.pnlContenido.BackColor =
                System.Drawing.Color.White;

            this.pnlContenido.Controls.Add(
                this.lblError);

            this.pnlContenido.Controls.Add(
                this.txtConfirmarContrasena);

            this.pnlContenido.Controls.Add(
                this.lblConfirmarContrasena);

            this.pnlContenido.Controls.Add(
                this.txtNuevaContrasena);

            this.pnlContenido.Controls.Add(
                this.lblNuevaContrasena);

            this.pnlContenido.Controls.Add(
                this.txtContrasenaActual);

            this.pnlContenido.Controls.Add(
                this.lblContrasenaActual);

            this.pnlContenido.Controls.Add(
                this.lblNotaSeguridad);

            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;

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
                    366);

            this.pnlContenido.TabIndex =
                2;

            // lblError
            this.lblError.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblError.ForeColor =
                System.Drawing.Color.FromArgb(
                    198,
                    40,
                    40);

            this.lblError.Location =
                new System.Drawing.Point(
                    32,
                    302);

            this.lblError.Name =
                "lblError";

            this.lblError.Size =
                new System.Drawing.Size(
                    536,
                    44);

            this.lblError.TabIndex =
                7;

            this.lblError.Text =
                "Mensaje de error";

            this.lblError.Visible =
                false;

            // txtConfirmarContrasena
            this.txtConfirmarContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtConfirmarContrasena.Location =
                new System.Drawing.Point(
                    32,
                    250);

            this.txtConfirmarContrasena.MaxLength =
                128;

            this.txtConfirmarContrasena.Name =
                "txtConfirmarContrasena";

            this.txtConfirmarContrasena.Size =
                new System.Drawing.Size(
                    536,
                    30);

            this.txtConfirmarContrasena.TabIndex =
                6;

            this.txtConfirmarContrasena.UseSystemPasswordChar =
                true;

            // lblConfirmarContrasena
            this.lblConfirmarContrasena.AutoSize =
                true;

            this.lblConfirmarContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblConfirmarContrasena.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblConfirmarContrasena.Location =
                new System.Drawing.Point(
                    32,
                    224);

            this.lblConfirmarContrasena.Name =
                "lblConfirmarContrasena";

            this.lblConfirmarContrasena.Text =
                "Confirmar nueva contraseña";

            // txtNuevaContrasena
            this.txtNuevaContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNuevaContrasena.Location =
                new System.Drawing.Point(
                    32,
                    176);

            this.txtNuevaContrasena.MaxLength =
                128;

            this.txtNuevaContrasena.Name =
                "txtNuevaContrasena";

            this.txtNuevaContrasena.Size =
                new System.Drawing.Size(
                    536,
                    30);

            this.txtNuevaContrasena.TabIndex =
                4;

            this.txtNuevaContrasena.UseSystemPasswordChar =
                true;

            // lblNuevaContrasena
            this.lblNuevaContrasena.AutoSize =
                true;

            this.lblNuevaContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblNuevaContrasena.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblNuevaContrasena.Location =
                new System.Drawing.Point(
                    32,
                    150);

            this.lblNuevaContrasena.Name =
                "lblNuevaContrasena";

            this.lblNuevaContrasena.Text =
                "Nueva contraseña";

            // txtContrasenaActual
            this.txtContrasenaActual.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtContrasenaActual.Location =
                new System.Drawing.Point(
                    32,
                    102);

            this.txtContrasenaActual.MaxLength =
                128;

            this.txtContrasenaActual.Name =
                "txtContrasenaActual";

            this.txtContrasenaActual.Size =
                new System.Drawing.Size(
                    536,
                    30);

            this.txtContrasenaActual.TabIndex =
                2;

            this.txtContrasenaActual.UseSystemPasswordChar =
                true;

            // lblContrasenaActual
            this.lblContrasenaActual.AutoSize =
                true;

            this.lblContrasenaActual.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblContrasenaActual.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblContrasenaActual.Location =
                new System.Drawing.Point(
                    32,
                    76);

            this.lblContrasenaActual.Name =
                "lblContrasenaActual";

            this.lblContrasenaActual.Text =
                "Contraseña actual";

            // lblNotaSeguridad
            this.lblNotaSeguridad.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F);

            this.lblNotaSeguridad.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblNotaSeguridad.Location =
                new System.Drawing.Point(
                    32,
                    20);

            this.lblNotaSeguridad.Name =
                "lblNotaSeguridad";

            this.lblNotaSeguridad.Size =
                new System.Drawing.Size(
                    536,
                    40);

            this.lblNotaSeguridad.Text =
                "Por seguridad, debes confirmar tu contraseña actual antes de establecer una nueva.";

            // pnlAcciones
            this.pnlAcciones.BackColor =
                System.Drawing.Color.White;

            this.pnlAcciones.Controls.Add(
                this.btnCancelar);

            this.pnlAcciones.Controls.Add(
                this.btnCambiarContrasena);

            this.pnlAcciones.Dock =
                System.Windows.Forms.DockStyle.Bottom;

            this.pnlAcciones.Location =
                new System.Drawing.Point(
                    2,
                    504);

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
                3;

            // btnCancelar
            this.btnCancelar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCancelar.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;

            this.btnCancelar.Location =
                new System.Drawing.Point(
                    286,
                    16);

            this.btnCancelar.Name =
                "btnCancelar";

            this.btnCancelar.Size =
                new System.Drawing.Size(
                    120,
                    40);

            this.btnCancelar.TabIndex =
                0;

            this.btnCancelar.Values.Text =
                "Cancelar";

            this.btnCancelar.Click +=
                new System.EventHandler(
                    this.btnCancelar_Click);

            // btnCambiarContrasena
            this.btnCambiarContrasena.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCambiarContrasena.Location =
                new System.Drawing.Point(
                    418,
                    16);

            this.btnCambiarContrasena.Name =
                "btnCambiarContrasena";

            this.btnCambiarContrasena.Size =
                new System.Drawing.Size(
                    150,
                    40);

            this.btnCambiarContrasena.TabIndex =
                1;

            this.btnCambiarContrasena.Values.Text =
                "Cambiar";

            this.btnCambiarContrasena.Click +=
                new System.EventHandler(
                    this.btnCambiarContrasena_Click);

            // dlgCambiarContrasena
            this.AcceptButton =
                this.btnCambiarContrasena;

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
                    578);

            this.Controls.Add(
                this.pnlContenido);

            this.Controls.Add(
                this.pnlAcciones);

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
                "dlgCambiarContrasena";

            this.Padding =
                new System.Windows.Forms.Padding(
                    2);

            this.ShowInTaskbar =
                false;

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "Cambiar contraseña";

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
        private System.Windows.Forms.Label lblNotaSeguridad;
        private System.Windows.Forms.Label lblContrasenaActual;
        private System.Windows.Forms.TextBox txtContrasenaActual;
        private System.Windows.Forms.Label lblNuevaContrasena;
        private System.Windows.Forms.TextBox txtNuevaContrasena;
        private System.Windows.Forms.Label lblConfirmarContrasena;
        private System.Windows.Forms.TextBox txtConfirmarContrasena;
        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Krypton.Toolkit.KryptonButton btnCambiarContrasena;
    }
}