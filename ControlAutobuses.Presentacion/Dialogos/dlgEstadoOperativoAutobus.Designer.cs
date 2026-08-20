namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgEstadoOperativoAutobus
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
            this.lblDescripcion =
                new System.Windows.Forms.Label();
            this.lblTitulo =
                new System.Windows.Forms.Label();

            this.pnlContenido =
                new System.Windows.Forms.Panel();
            this.pnlTarjeta =
                new System.Windows.Forms.Panel();

            this.lblAutobus =
                new System.Windows.Forms.Label();
            this.lblValorAutobus =
                new System.Windows.Forms.Label();

            this.lblPlaca =
                new System.Windows.Forms.Label();
            this.lblValorPlaca =
                new System.Windows.Forms.Label();

            this.lblEstadoActual =
                new System.Windows.Forms.Label();
            this.lblValorEstadoActual =
                new System.Windows.Forms.Label();

            this.lblNuevoEstado =
                new System.Windows.Forms.Label();
            this.cmbEstado =
                new System.Windows.Forms.ComboBox();

            this.lblAyudaEstado =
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
            this.pnlTarjeta.SuspendLayout();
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
                    2,
                    50);
            this.pnlEncabezado.Name =
                "pnlEncabezado";
            this.pnlEncabezado.Size =
                new System.Drawing.Size(620, 88);
            this.pnlEncabezado.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    16F,
                    System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor =
                System.Drawing.Color.White;
            this.lblTitulo.Location =
                new System.Drawing.Point(32, 16);
            this.lblTitulo.Name =
                "lblTitulo";
            this.lblTitulo.Size =
                new System.Drawing.Size(261, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text =
                "Estado operativo";

            // lblDescripcion
            this.lblDescripcion.AutoSize = true;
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
                new System.Drawing.Point(32, 54);
            this.lblDescripcion.Name =
                "lblDescripcion";
            this.lblDescripcion.Size =
                new System.Drawing.Size(392, 20);
            this.lblDescripcion.TabIndex = 1;
            this.lblDescripcion.Text =
                "Actualiza la condición operativa del autobús seleccionado.";

            // pnlContenido
            this.pnlContenido.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);
            this.pnlContenido.Controls.Add(
                this.lblError);
            this.pnlContenido.Controls.Add(
                this.pnlTarjeta);
            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location =
                new System.Drawing.Point(
                    2,
                    138);
            this.pnlContenido.Name =
                "pnlContenido";
            this.pnlContenido.Size =
                new System.Drawing.Size(620, 390);
            this.pnlContenido.TabIndex = 1;

            // pnlTarjeta
            this.pnlTarjeta.BackColor =
                System.Drawing.Color.White;
            this.pnlTarjeta.Controls.Add(
                this.lblAyudaEstado);
            this.pnlTarjeta.Controls.Add(
                this.cmbEstado);
            this.pnlTarjeta.Controls.Add(
                this.lblNuevoEstado);
            this.pnlTarjeta.Controls.Add(
                this.lblValorEstadoActual);
            this.pnlTarjeta.Controls.Add(
                this.lblEstadoActual);
            this.pnlTarjeta.Controls.Add(
                this.lblValorPlaca);
            this.pnlTarjeta.Controls.Add(
                this.lblPlaca);
            this.pnlTarjeta.Controls.Add(
                this.lblValorAutobus);
            this.pnlTarjeta.Controls.Add(
                this.lblAutobus);
            this.pnlTarjeta.Location =
                new System.Drawing.Point(32, 20);
            this.pnlTarjeta.Name =
                "pnlTarjeta";
            this.pnlTarjeta.Size =
                new System.Drawing.Size(556, 246);
            this.pnlTarjeta.TabIndex = 0;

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
                new System.Drawing.Point(20, 18);
            this.lblAutobus.Name =
                "lblAutobus";
            this.lblAutobus.Size =
                new System.Drawing.Size(63, 20);
            this.lblAutobus.TabIndex = 0;
            this.lblAutobus.Text =
                "Autobús";

            // lblValorAutobus
            this.lblValorAutobus.AutoSize = true;
            this.lblValorAutobus.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);
            this.lblValorAutobus.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);
            this.lblValorAutobus.Location =
                new System.Drawing.Point(20, 40);
            this.lblValorAutobus.Name =
                "lblValorAutobus";
            this.lblValorAutobus.Size =
                new System.Drawing.Size(20, 23);
            this.lblValorAutobus.TabIndex = 1;
            this.lblValorAutobus.Text =
                "—";

            // lblPlaca
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);
            this.lblPlaca.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);
            this.lblPlaca.Location =
                new System.Drawing.Point(296, 18);
            this.lblPlaca.Name =
                "lblPlaca";
            this.lblPlaca.Size =
                new System.Drawing.Size(44, 20);
            this.lblPlaca.TabIndex = 2;
            this.lblPlaca.Text =
                "Placa";

            // lblValorPlaca
            this.lblValorPlaca.AutoSize = true;
            this.lblValorPlaca.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);
            this.lblValorPlaca.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);
            this.lblValorPlaca.Location =
                new System.Drawing.Point(296, 40);
            this.lblValorPlaca.Name =
                "lblValorPlaca";
            this.lblValorPlaca.Size =
                new System.Drawing.Size(20, 23);
            this.lblValorPlaca.TabIndex = 3;
            this.lblValorPlaca.Text =
                "—";

            // lblEstadoActual
            this.lblEstadoActual.AutoSize = true;
            this.lblEstadoActual.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);
            this.lblEstadoActual.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);
            this.lblEstadoActual.Location =
                new System.Drawing.Point(20, 78);
            this.lblEstadoActual.Name =
                "lblEstadoActual";
            this.lblEstadoActual.Size =
                new System.Drawing.Size(98, 20);
            this.lblEstadoActual.TabIndex = 4;
            this.lblEstadoActual.Text =
                "Estado actual";

            // lblValorEstadoActual
            this.lblValorEstadoActual.AutoSize = true;
            this.lblValorEstadoActual.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold);
            this.lblValorEstadoActual.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);
            this.lblValorEstadoActual.Location =
                new System.Drawing.Point(20, 101);
            this.lblValorEstadoActual.Name =
                "lblValorEstadoActual";
            this.lblValorEstadoActual.Size =
                new System.Drawing.Size(20, 23);
            this.lblValorEstadoActual.TabIndex = 5;
            this.lblValorEstadoActual.Text =
                "—";

            // lblNuevoEstado
            this.lblNuevoEstado.AutoSize = true;
            this.lblNuevoEstado.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);
            this.lblNuevoEstado.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);
            this.lblNuevoEstado.Location =
                new System.Drawing.Point(20, 142);
            this.lblNuevoEstado.Name =
                "lblNuevoEstado";
            this.lblNuevoEstado.Size =
                new System.Drawing.Size(179, 20);
            this.lblNuevoEstado.TabIndex = 6;
            this.lblNuevoEstado.Text =
                "Nuevo estado operativo";

            // cmbEstado
            this.cmbEstado.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);
            this.cmbEstado.FormattingEnabled =
                true;
            this.cmbEstado.Location =
                new System.Drawing.Point(20, 168);
            this.cmbEstado.Name =
                "cmbEstado";
            this.cmbEstado.Size =
                new System.Drawing.Size(516, 31);
            this.cmbEstado.TabIndex = 0;
            this.cmbEstado.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cmbEstado_SelectedIndexChanged);

            // lblAyudaEstado
            this.lblAyudaEstado.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);
            this.lblAyudaEstado.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);
            this.lblAyudaEstado.Location =
                new System.Drawing.Point(20, 207);
            this.lblAyudaEstado.Name =
                "lblAyudaEstado";
            this.lblAyudaEstado.Size =
                new System.Drawing.Size(516, 34);
            this.lblAyudaEstado.TabIndex = 8;
            this.lblAyudaEstado.Text =
                "Selecciona el nuevo estado operativo.";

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
                new System.Drawing.Point(32, 282);
            this.lblError.Name =
                "lblError";
            this.lblError.Padding =
                new System.Windows.Forms.Padding(
                    12,
                    8,
                    12,
                    8);
            this.lblError.Size =
                new System.Drawing.Size(556, 44);
            this.lblError.TabIndex = 1;
            this.lblError.Text =
                "Error";
            this.lblError.Visible =
                false;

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
                    528);
            this.pnlAcciones.Name =
                "pnlAcciones";
            this.pnlAcciones.Size =
                new System.Drawing.Size(620, 72);
            this.pnlAcciones.TabIndex = 2;

            // btnCancelar
            this.btnCancelar.Location =
                new System.Drawing.Point(306, 16);
            this.btnCancelar.Name =
                "btnCancelar";
            this.btnCancelar.Size =
                new System.Drawing.Size(120, 40);
            this.btnCancelar.TabIndex = 0;
            this.btnCancelar.Values.Text =
                "Cancelar";
            this.btnCancelar.Click +=
                new System.EventHandler(
                    this.btnCancelar_Click);

            // btnGuardar
            this.btnGuardar.Location =
                new System.Drawing.Point(438, 16);
            this.btnGuardar.Name =
                "btnGuardar";
            this.btnGuardar.Size =
                new System.Drawing.Size(150, 40);
            this.btnGuardar.TabIndex = 1;
            this.btnGuardar.Values.Text =
                "Guardar";
            this.btnGuardar.Click +=
                new System.EventHandler(
                    this.btnGuardar_Click);

            // dlgEstadoOperativoAutobus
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
                    624,
                    602);
            this.Controls.Add(
                this.pnlContenido);
            this.Controls.Add(
                this.pnlAcciones);
            this.Controls.Add(
                this.pnlEncabezado);
            this.Controls.Add(
                this.pnlBarraTitulo);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox =
                false;
            this.MinimizeBox =
                false;
            this.Name =
                "dlgEstadoOperativoAutobus";
            this.Padding =
                new System.Windows.Forms.Padding(
                    2);
            this.ShowInTaskbar =
                false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text =
                "Estado operativo";
            this.Load +=
                new System.EventHandler(
                    this.dlgEstadoOperativoAutobus_Load);

            this.pnlBarraTitulo.ResumeLayout(false);
            this.pnlBarraTitulo.PerformLayout();

            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();

            this.pnlContenido.ResumeLayout(false);
            this.pnlTarjeta.ResumeLayout(false);
            this.pnlTarjeta.PerformLayout();

            this.pnlAcciones.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBarraTitulo;
        private System.Windows.Forms.Label lblNombreAplicacion;
        private Krypton.Toolkit.KryptonButton btnCerrarVentana;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlTarjeta;

        private System.Windows.Forms.Label lblAutobus;
        private System.Windows.Forms.Label lblValorAutobus;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.Label lblValorPlaca;
        private System.Windows.Forms.Label lblEstadoActual;
        private System.Windows.Forms.Label lblValorEstadoActual;

        private System.Windows.Forms.Label lblNuevoEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblAyudaEstado;

        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Krypton.Toolkit.KryptonButton btnGuardar;
    }
}