namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgCancelarAsignacion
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
            this.pnlEncabezado =
                new System.Windows.Forms.Panel();

            this.lblTitulo =
                new System.Windows.Forms.Label();

            this.lblDescripcion =
                new System.Windows.Forms.Label();

            this.pnlContenido =
                new System.Windows.Forms.Panel();

            this.pnlResumen =
                new System.Windows.Forms.Panel();

            this.lblChofer =
                new System.Windows.Forms.Label();

            this.lblValorChofer =
                new System.Windows.Forms.Label();

            this.lblAutobus =
                new System.Windows.Forms.Label();

            this.lblValorAutobus =
                new System.Windows.Forms.Label();

            this.lblRuta =
                new System.Windows.Forms.Label();

            this.lblValorRuta =
                new System.Windows.Forms.Label();

            this.lblTrayecto =
                new System.Windows.Forms.Label();

            this.lblValorTrayecto =
                new System.Windows.Forms.Label();

            this.lblInicio =
                new System.Windows.Forms.Label();

            this.lblValorInicio =
                new System.Windows.Forms.Label();

            this.lblEstado =
                new System.Windows.Forms.Label();

            this.lblValorEstado =
                new System.Windows.Forms.Label();

            this.lblMotivo =
                new System.Windows.Forms.Label();

            this.lblMotivoAyuda =
                new System.Windows.Forms.Label();

            this.txtMotivo =
                new System.Windows.Forms.TextBox();

            this.lblMensaje =
                new System.Windows.Forms.Label();

            this.pnlAcciones =
                new System.Windows.Forms.Panel();

            this.btnVolver =
                new Krypton.Toolkit.KryptonButton();

            this.btnCancelarAsignacion =
                new Krypton.Toolkit.KryptonButton();

            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlAcciones.SuspendLayout();

            this.SuspendLayout();

            // pnlEncabezado
            this.pnlEncabezado.BackColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.pnlEncabezado.Controls.Add(
                this.lblDescripcion);

            this.pnlEncabezado.Controls.Add(
                this.lblTitulo);

            this.pnlEncabezado.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlEncabezado.Location =
                new System.Drawing.Point(
                    0,
                    0);

            this.pnlEncabezado.Name =
                "pnlEncabezado";

            this.pnlEncabezado.Size =
                new System.Drawing.Size(
                    660,
                    92);

            this.pnlEncabezado.TabIndex =
                0;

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
                    28,
                    18);

            this.lblTitulo.Name =
                "lblTitulo";

            this.lblTitulo.Size =
                new System.Drawing.Size(
                    267,
                    37);

            this.lblTitulo.TabIndex =
                0;

            this.lblTitulo.Text =
                "Cancelar asignación";

            // lblDescripcion
            this.lblDescripcion.AutoSize =
                true;

            this.lblDescripcion.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F);

            this.lblDescripcion.ForeColor =
                System.Drawing.Color.FromArgb(
                    197,
                    208,
                    217);

            this.lblDescripcion.Location =
                new System.Drawing.Point(
                    31,
                    58);

            this.lblDescripcion.Name =
                "lblDescripcion";

            this.lblDescripcion.Size =
                new System.Drawing.Size(
                    489,
                    20);

            this.lblDescripcion.TabIndex =
                1;

            this.lblDescripcion.Text =
                "Revisa la operación e indica el motivo antes de cancelarla.";

            // pnlContenido
            this.pnlContenido.AutoScroll =
                true;

            this.pnlContenido.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.pnlContenido.Controls.Add(
                this.lblMensaje);

            this.pnlContenido.Controls.Add(
                this.txtMotivo);

            this.pnlContenido.Controls.Add(
                this.lblMotivoAyuda);

            this.pnlContenido.Controls.Add(
                this.lblMotivo);

            this.pnlContenido.Controls.Add(
                this.pnlResumen);

            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlContenido.Location =
                new System.Drawing.Point(
                    0,
                    92);

            this.pnlContenido.Name =
                "pnlContenido";

            this.pnlContenido.Size =
                new System.Drawing.Size(
                    660,
                    474);

            this.pnlContenido.TabIndex =
                1;

            // pnlResumen
            this.pnlResumen.BackColor =
                System.Drawing.Color.White;

            this.pnlResumen.Controls.Add(
                this.lblValorEstado);

            this.pnlResumen.Controls.Add(
                this.lblEstado);

            this.pnlResumen.Controls.Add(
                this.lblValorInicio);

            this.pnlResumen.Controls.Add(
                this.lblInicio);

            this.pnlResumen.Controls.Add(
                this.lblValorTrayecto);

            this.pnlResumen.Controls.Add(
                this.lblTrayecto);

            this.pnlResumen.Controls.Add(
                this.lblValorRuta);

            this.pnlResumen.Controls.Add(
                this.lblRuta);

            this.pnlResumen.Controls.Add(
                this.lblValorAutobus);

            this.pnlResumen.Controls.Add(
                this.lblAutobus);

            this.pnlResumen.Controls.Add(
                this.lblValorChofer);

            this.pnlResumen.Controls.Add(
                this.lblChofer);

            this.pnlResumen.Location =
                new System.Drawing.Point(
                    28,
                    28);

            this.pnlResumen.Name =
                "pnlResumen";

            this.pnlResumen.Size =
                new System.Drawing.Size(
                    604,
                    260);

            this.pnlResumen.TabIndex =
                0;

            // lblChofer
            this.lblChofer.AutoSize = true;

            this.lblChofer.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblChofer.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblChofer.Location =
                new System.Drawing.Point(
                    18,
                    18);

            this.lblChofer.Name =
                "lblChofer";

            this.lblChofer.Text =
                "Chofer";

            // lblValorChofer
            this.lblValorChofer.AutoSize = true;

            this.lblValorChofer.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblValorChofer.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblValorChofer.Location =
                new System.Drawing.Point(
                    18,
                    39);

            this.lblValorChofer.Name =
                "lblValorChofer";

            this.lblValorChofer.Text =
                "—";

            // lblAutobus
            this.lblAutobus.AutoSize = true;

            this.lblAutobus.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblAutobus.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblAutobus.Location =
                new System.Drawing.Point(
                    18,
                    75);

            this.lblAutobus.Name =
                "lblAutobus";

            this.lblAutobus.Text =
                "Autobús";

            // lblValorAutobus
            this.lblValorAutobus.AutoSize = true;

            this.lblValorAutobus.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblValorAutobus.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblValorAutobus.Location =
                new System.Drawing.Point(
                    18,
                    96);

            this.lblValorAutobus.Name =
                "lblValorAutobus";

            this.lblValorAutobus.Text =
                "—";

            // lblRuta
            this.lblRuta.AutoSize = true;

            this.lblRuta.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblRuta.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblRuta.Location =
                new System.Drawing.Point(
                    18,
                    132);

            this.lblRuta.Name =
                "lblRuta";

            this.lblRuta.Text =
                "Ruta";

            // lblValorRuta
            this.lblValorRuta.AutoSize = true;

            this.lblValorRuta.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblValorRuta.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblValorRuta.Location =
                new System.Drawing.Point(
                    18,
                    153);

            this.lblValorRuta.Name =
                "lblValorRuta";

            this.lblValorRuta.Text =
                "—";

            // lblTrayecto
            this.lblTrayecto.AutoSize = true;

            this.lblTrayecto.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblTrayecto.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblTrayecto.Location =
                new System.Drawing.Point(
                    320,
                    18);

            this.lblTrayecto.Name =
                "lblTrayecto";

            this.lblTrayecto.Text =
                "Trayecto";

            // lblValorTrayecto
            this.lblValorTrayecto.AutoSize = true;

            this.lblValorTrayecto.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblValorTrayecto.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblValorTrayecto.Location =
                new System.Drawing.Point(
                    320,
                    39);

            this.lblValorTrayecto.Name =
                "lblValorTrayecto";

            this.lblValorTrayecto.Text =
                "—";

            // lblInicio
            this.lblInicio.AutoSize = true;

            this.lblInicio.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblInicio.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblInicio.Location =
                new System.Drawing.Point(
                    320,
                    75);

            this.lblInicio.Name =
                "lblInicio";

            this.lblInicio.Text =
                "Inicio";

            // lblValorInicio
            this.lblValorInicio.AutoSize = true;

            this.lblValorInicio.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblValorInicio.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblValorInicio.Location =
                new System.Drawing.Point(
                    320,
                    96);

            this.lblValorInicio.Name =
                "lblValorInicio";

            this.lblValorInicio.Text =
                "—";

            // lblEstado
            this.lblEstado.AutoSize = true;

            this.lblEstado.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblEstado.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblEstado.Location =
                new System.Drawing.Point(
                    320,
                    132);

            this.lblEstado.Name =
                "lblEstado";

            this.lblEstado.Text =
                "Estado";

            // lblValorEstado
            this.lblValorEstado.AutoSize = true;

            this.lblValorEstado.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblValorEstado.ForeColor =
                System.Drawing.Color.FromArgb(
                    46,
                    125,
                    50);

            this.lblValorEstado.Location =
                new System.Drawing.Point(
                    320,
                    153);

            this.lblValorEstado.Name =
                "lblValorEstado";

            this.lblValorEstado.Text =
                "—";

            // lblMotivo
            this.lblMotivo.AutoSize = true;

            this.lblMotivo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblMotivo.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblMotivo.Location =
                new System.Drawing.Point(
                    28,
                    308);

            this.lblMotivo.Name =
                "lblMotivo";

            this.lblMotivo.Text =
                "Motivo de cancelación";

            // lblMotivoAyuda
            this.lblMotivoAyuda.AutoSize = true;

            this.lblMotivoAyuda.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblMotivoAyuda.ForeColor =
                System.Drawing.Color.FromArgb(
                    198,
                    40,
                    40);

            this.lblMotivoAyuda.Location =
                new System.Drawing.Point(
                    194,
                    309);

            this.lblMotivoAyuda.Name =
                "lblMotivoAyuda";

            this.lblMotivoAyuda.Text =
                "Obligatorio";

            // txtMotivo
            this.txtMotivo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.txtMotivo.Location =
                new System.Drawing.Point(
                    32,
                    338);

            this.txtMotivo.MaxLength =
                500;

            this.txtMotivo.Multiline =
                true;

            this.txtMotivo.Name =
                "txtMotivo";

            this.txtMotivo.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;

            this.txtMotivo.Size =
                new System.Drawing.Size(
                    596,
                    72);

            this.txtMotivo.TabIndex =
                1;

            this.txtMotivo.TextChanged +=
                new System.EventHandler(
                    this.txtMotivo_TextChanged);

            // lblMensaje
            this.lblMensaje.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F);

            this.lblMensaje.Location =
                new System.Drawing.Point(
                    32,
                    424);

            this.lblMensaje.Name =
                "lblMensaje";

            this.lblMensaje.Padding =
                new System.Windows.Forms.Padding(
                    10,
                    8,
                    10,
                    8);

            this.lblMensaje.Size =
                new System.Drawing.Size(
                    596,
                    42);

            this.lblMensaje.TabIndex =
                2;

            this.lblMensaje.Text =
                "Mensaje";

            this.lblMensaje.Visible =
                false;

            // pnlAcciones
            this.pnlAcciones.BackColor =
                System.Drawing.Color.White;

            this.pnlAcciones.Controls.Add(
                this.btnVolver);

            this.pnlAcciones.Controls.Add(
                this.btnCancelarAsignacion);

            this.pnlAcciones.Dock =
                System.Windows.Forms.DockStyle.Bottom;

            this.pnlAcciones.Location =
                new System.Drawing.Point(
                    0,
                    566);

            this.pnlAcciones.Name =
                "pnlAcciones";

            this.pnlAcciones.Size =
                new System.Drawing.Size(
                    660,
                    74);

            this.pnlAcciones.TabIndex =
                2;

            // btnVolver
            this.btnVolver.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnVolver.Location =
                new System.Drawing.Point(
                    336,
                    17);

            this.btnVolver.Name =
                "btnVolver";

            this.btnVolver.Size =
                new System.Drawing.Size(
                    126,
                    40);

            this.btnVolver.TabIndex =
                0;

            this.btnVolver.Values.Text =
                "Volver";

            this.btnVolver.Click +=
                new System.EventHandler(
                    this.btnVolver_Click);

            // btnCancelarAsignacion
            this.btnCancelarAsignacion.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCancelarAsignacion.Enabled =
                false;

            this.btnCancelarAsignacion.Location =
                new System.Drawing.Point(
                    474,
                    17);

            this.btnCancelarAsignacion.Name =
                "btnCancelarAsignacion";

            this.btnCancelarAsignacion.Size =
                new System.Drawing.Size(
                    154,
                    40);

            this.btnCancelarAsignacion.TabIndex =
                1;

            this.btnCancelarAsignacion.Values.Text =
                "Cancelar asignación";

            this.btnCancelarAsignacion.Click +=
                new System.EventHandler(
                    this.btnCancelarAsignacion_Click);

            // dlgCancelarAsignacion
            this.AcceptButton =
                this.btnCancelarAsignacion;

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.CancelButton =
                this.btnVolver;

            this.ClientSize =
                new System.Drawing.Size(
                    660,
                    640);

            this.Controls.Add(
                this.pnlContenido);

            this.Controls.Add(
                this.pnlAcciones);

            this.Controls.Add(
                this.pnlEncabezado);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedDialog;

            this.MaximizeBox =
                false;

            this.MinimizeBox =
                false;

            this.Name =
                "dlgCancelarAsignacion";

            this.ShowInTaskbar =
                false;

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "Cancelar asignación";

            this.Load +=
                new System.EventHandler(
                    this.dlgCancelarAsignacion_Load);

            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();

            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();

            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();

            this.pnlAcciones.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlResumen;

        private System.Windows.Forms.Label lblChofer;
        private System.Windows.Forms.Label lblValorChofer;

        private System.Windows.Forms.Label lblAutobus;
        private System.Windows.Forms.Label lblValorAutobus;

        private System.Windows.Forms.Label lblRuta;
        private System.Windows.Forms.Label lblValorRuta;

        private System.Windows.Forms.Label lblTrayecto;
        private System.Windows.Forms.Label lblValorTrayecto;

        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.Label lblValorInicio;

        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblValorEstado;

        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.Label lblMotivoAyuda;
        private System.Windows.Forms.TextBox txtMotivo;

        private System.Windows.Forms.Label lblMensaje;

        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnVolver;
        private Krypton.Toolkit.KryptonButton btnCancelarAsignacion;
    }
}