namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgCambioContrasenaObligatorio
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
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblEncabezado = new System.Windows.Forms.Label();

            this.pnlContenido = new System.Windows.Forms.Panel();

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();

            this.lblNuevaContrasena =
                new System.Windows.Forms.Label();

            this.txtNuevaContrasena =
                new Krypton.Toolkit.KryptonTextBox();

            this.lblConfirmarContrasena =
                new System.Windows.Forms.Label();

            this.txtConfirmarContrasena =
                new Krypton.Toolkit.KryptonTextBox();

            this.btnMostrarContrasenas =
                new Krypton.Toolkit.KryptonButton();

            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();

            this.btnCambiarContrasena =
                new Krypton.Toolkit.KryptonButton();

            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();

            // pnlEncabezado
            this.pnlEncabezado.BackColor =
                System.Drawing.Color.FromArgb(20, 33, 61);

            this.pnlEncabezado.Controls.Add(
                this.lblEncabezado);

            this.pnlEncabezado.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlEncabezado.Location =
                new System.Drawing.Point(0, 0);

            this.pnlEncabezado.Name =
                "pnlEncabezado";

            this.pnlEncabezado.Size =
                new System.Drawing.Size(520, 72);

            this.pnlEncabezado.TabIndex = 0;

            // lblEncabezado
            this.lblEncabezado.AutoSize = true;

            this.lblEncabezado.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblEncabezado.ForeColor =
                System.Drawing.Color.FromArgb(
                    252,
                    163,
                    17);

            this.lblEncabezado.Location =
                new System.Drawing.Point(32, 27);

            this.lblEncabezado.Name =
                "lblEncabezado";

            this.lblEncabezado.Size =
                new System.Drawing.Size(166, 19);

            this.lblEncabezado.Text =
                "CONTROL DE AUTOBUSES";

            // pnlContenido
            this.pnlContenido.BackColor =
                System.Drawing.Color.White;

            this.pnlContenido.Controls.Add(
                this.lblTitulo);

            this.pnlContenido.Controls.Add(
                this.lblDescripcion);

            this.pnlContenido.Controls.Add(
                this.lblNuevaContrasena);

            this.pnlContenido.Controls.Add(
                this.txtNuevaContrasena);

            this.pnlContenido.Controls.Add(
                this.lblConfirmarContrasena);

            this.pnlContenido.Controls.Add(
                this.txtConfirmarContrasena);

            this.pnlContenido.Controls.Add(
                this.btnMostrarContrasenas);

            this.pnlContenido.Controls.Add(
                this.lblAyuda);

            this.pnlContenido.Controls.Add(
                this.lblError);

            this.pnlContenido.Controls.Add(
                this.btnCambiarContrasena);

            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlContenido.Location =
                new System.Drawing.Point(0, 72);

            this.pnlContenido.Name =
                "pnlContenido";

            this.pnlContenido.Size =
                new System.Drawing.Size(520, 448);

            this.pnlContenido.TabIndex = 1;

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
                new System.Drawing.Point(38, 30);

            this.lblTitulo.Name = "lblTitulo";

            this.lblTitulo.Size =
                new System.Drawing.Size(283, 32);

            this.lblTitulo.Text =
                "Cambia tu contraseña";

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
                new System.Drawing.Point(40, 76);

            this.lblDescripcion.Name =
                "lblDescripcion";

            this.lblDescripcion.Size =
                new System.Drawing.Size(440, 46);

            this.lblDescripcion.Text =
                "Por seguridad, debes establecer una nueva contraseña antes de continuar.";

            // lblNuevaContrasena
            this.lblNuevaContrasena.AutoSize = true;

            this.lblNuevaContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblNuevaContrasena.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblNuevaContrasena.Location =
                new System.Drawing.Point(40, 138);

            this.lblNuevaContrasena.Name =
                "lblNuevaContrasena";

            this.lblNuevaContrasena.Size =
                new System.Drawing.Size(127, 19);

            this.lblNuevaContrasena.Text =
                "Nueva contraseña";

            // txtNuevaContrasena
            this.txtNuevaContrasena.Location =
                new System.Drawing.Point(40, 166);

            this.txtNuevaContrasena.Name =
                "txtNuevaContrasena";

            this.txtNuevaContrasena.Size =
                new System.Drawing.Size(440, 39);

            this.txtNuevaContrasena.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.txtNuevaContrasena.StateCommon.Border.Rounding =
                8F;

            this.txtNuevaContrasena.StateCommon.Border.Width =
                1;

            this.txtNuevaContrasena.StateCommon.Content.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNuevaContrasena.TabIndex = 0;

            this.txtNuevaContrasena.UseSystemPasswordChar =
                true;

            // lblConfirmarContrasena
            this.lblConfirmarContrasena.AutoSize = true;

            this.lblConfirmarContrasena.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.lblConfirmarContrasena.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblConfirmarContrasena.Location =
                new System.Drawing.Point(40, 222);

            this.lblConfirmarContrasena.Name =
                "lblConfirmarContrasena";

            this.lblConfirmarContrasena.Size =
                new System.Drawing.Size(159, 19);

            this.lblConfirmarContrasena.Text =
                "Confirmar contraseña";

            // txtConfirmarContrasena
            this.txtConfirmarContrasena.Location =
                new System.Drawing.Point(40, 250);

            this.txtConfirmarContrasena.Name =
                "txtConfirmarContrasena";

            this.txtConfirmarContrasena.Size =
                new System.Drawing.Size(330, 39);

            this.txtConfirmarContrasena.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.txtConfirmarContrasena.StateCommon.Border.Rounding =
                8F;

            this.txtConfirmarContrasena.StateCommon.Border.Width =
                1;

            this.txtConfirmarContrasena.StateCommon.Content.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtConfirmarContrasena.TabIndex = 1;

            this.txtConfirmarContrasena.UseSystemPasswordChar =
                true;

            // btnMostrarContrasenas
            this.btnMostrarContrasenas.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnMostrarContrasenas.Location =
                new System.Drawing.Point(380, 250);

            this.btnMostrarContrasenas.Name =
                "btnMostrarContrasenas";

            this.btnMostrarContrasenas.Size =
                new System.Drawing.Size(100, 39);

            this.btnMostrarContrasenas.StateCommon.Back.Color1 =
                System.Drawing.Color.White;

            this.btnMostrarContrasenas.StateCommon.Back.Color2 =
                System.Drawing.Color.White;

            this.btnMostrarContrasenas.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.btnMostrarContrasenas.StateCommon.Border.Rounding =
                8F;

            this.btnMostrarContrasenas.StateCommon.Content
                .ShortText.Color1 =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.btnMostrarContrasenas.StateCommon.Content
                .ShortText.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.btnMostrarContrasenas.TabIndex = 2;

            this.btnMostrarContrasenas.Values.Text =
                "Mostrar";

            this.btnMostrarContrasenas.Click +=
                new System.EventHandler(
                    this.btnMostrarContrasenas_Click);

            // lblAyuda
            this.lblAyuda.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblAyuda.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblAyuda.Location =
                new System.Drawing.Point(40, 300);

            this.lblAyuda.Name = "lblAyuda";

            this.lblAyuda.Size =
                new System.Drawing.Size(440, 22);

            this.lblAyuda.Text =
                "Utiliza al menos 8 caracteres y evita reutilizar la contraseña temporal.";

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
                new System.Drawing.Point(40, 326);

            this.lblError.Name = "lblError";

            this.lblError.Size =
                new System.Drawing.Size(440, 38);

            this.lblError.Text = "Error";

            this.lblError.Visible = false;

            // btnCambiarContrasena
            this.btnCambiarContrasena.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnCambiarContrasena.Location =
                new System.Drawing.Point(40, 374);

            this.btnCambiarContrasena.Name =
                "btnCambiarContrasena";

            this.btnCambiarContrasena.Size =
                new System.Drawing.Size(440, 44);

            this.btnCambiarContrasena.StateCommon.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    252,
                    163,
                    17);

            this.btnCambiarContrasena.StateCommon.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    252,
                    163,
                    17);

            this.btnCambiarContrasena.StateCommon.Border.Color1 =
                System.Drawing.Color.FromArgb(
                    252,
                    163,
                    17);

            this.btnCambiarContrasena.StateCommon.Border.Rounding =
                8F;

            this.btnCambiarContrasena.StateCommon.Content
                .ShortText.Color1 =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.btnCambiarContrasena.StateCommon.Content
                .ShortText.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.btnCambiarContrasena.StateTracking.Back.Color1 =
                System.Drawing.Color.FromArgb(
                    232,
                    146,
                    0);

            this.btnCambiarContrasena.StateTracking.Back.Color2 =
                System.Drawing.Color.FromArgb(
                    232,
                    146,
                    0);

            this.btnCambiarContrasena.TabIndex = 3;

            this.btnCambiarContrasena.Values.Text =
                "Establecer nueva contraseña";

            this.btnCambiarContrasena.Click +=
                new System.EventHandler(
                    this.btnCambiarContrasena_Click);

            // dlgCambioContrasenaObligatorio
            this.AcceptButton =
                this.btnCambiarContrasena;

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.ClientSize =
                new System.Drawing.Size(520, 520);

            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedDialog;

            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Name =
                "dlgCambioContrasenaObligatorio";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "Cambio obligatorio de contraseña";

            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();

            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblEncabezado;

        private System.Windows.Forms.Panel pnlContenido;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;

        private System.Windows.Forms.Label lblNuevaContrasena;
        private Krypton.Toolkit.KryptonTextBox txtNuevaContrasena;

        private System.Windows.Forms.Label lblConfirmarContrasena;
        private Krypton.Toolkit.KryptonTextBox txtConfirmarContrasena;

        private Krypton.Toolkit.KryptonButton btnMostrarContrasenas;

        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblError;

        private Krypton.Toolkit.KryptonButton btnCambiarContrasena;
    }
}