namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgHistorialAsignaciones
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

            this.btnMinimizarVentana =
                new Krypton.Toolkit.KryptonButton();

            this.btnMaximizarVentana =
                new Krypton.Toolkit.KryptonButton();

            this.btnCerrarVentana =
                new Krypton.Toolkit.KryptonButton();

            this.pnlEncabezado =
                new System.Windows.Forms.Panel();

            this.lblTitulo =
                new System.Windows.Forms.Label();

            this.lblDescripcion =
                new System.Windows.Forms.Label();

            this.pnlHerramientas =
                new System.Windows.Forms.Panel();

            this.btnAsignacionSeleccionada =
                new Krypton.Toolkit.KryptonButton();

            this.btnRecientes =
                new Krypton.Toolkit.KryptonButton();

            this.btnActualizar =
                new Krypton.Toolkit.KryptonButton();

            this.lblModo =
                new System.Windows.Forms.Label();

            this.lblDescripcionModo =
                new System.Windows.Forms.Label();

            this.lblCantidad =
                new System.Windows.Forms.Label();

            this.lblError =
                new System.Windows.Forms.Label();

            this.pnlTabla =
                new System.Windows.Forms.Panel();

            this.dgvHistorial =
                new System.Windows.Forms.DataGridView();

            this.pnlEstadoVacio =
                new System.Windows.Forms.Panel();

            this.lblEstadoVacioTitulo =
                new System.Windows.Forms.Label();

            this.lblEstadoVacioDescripcion =
                new System.Windows.Forms.Label();

            this.pnlAcciones =
                new System.Windows.Forms.Panel();

            this.btnCerrar =
                new Krypton.Toolkit.KryptonButton();

            this.pnlBarraTitulo.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlHerramientas.SuspendLayout();
            this.pnlTabla.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvHistorial))
                .BeginInit();

            this.pnlEstadoVacio.SuspendLayout();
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
                this.btnMinimizarVentana);

            this.pnlBarraTitulo.Controls.Add(
                this.btnMaximizarVentana);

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
                    1080,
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

            // btnMinimizarVentana
            this.btnMinimizarVentana.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnMinimizarVentana.Location =
                new System.Drawing.Point(
                    882,
                    0);

            this.btnMinimizarVentana.Name =
                "btnMinimizarVentana";

            this.btnMinimizarVentana.Size =
                new System.Drawing.Size(
                    66,
                    48);

            this.btnMinimizarVentana.TabIndex =
                1;

            this.btnMinimizarVentana.TabStop =
                false;

            this.btnMinimizarVentana.Values.Text =
                "";

            this.btnMinimizarVentana.Click +=
                new System.EventHandler(
                    this.btnMinimizarVentana_Click);

            // btnMaximizarVentana
            this.btnMaximizarVentana.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnMaximizarVentana.Location =
                new System.Drawing.Point(
                    948,
                    0);

            this.btnMaximizarVentana.Name =
                "btnMaximizarVentana";

            this.btnMaximizarVentana.Size =
                new System.Drawing.Size(
                    66,
                    48);

            this.btnMaximizarVentana.TabIndex =
                2;

            this.btnMaximizarVentana.TabStop =
                false;

            this.btnMaximizarVentana.Values.Text =
                "";

            this.btnMaximizarVentana.Click +=
                new System.EventHandler(
                    this.btnMaximizarVentana_Click);

            // btnCerrarVentana
            this.btnCerrarVentana.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCerrarVentana.Location =
                new System.Drawing.Point(
                    1014,
                    0);

            this.btnCerrarVentana.Name =
                "btnCerrarVentana";

            this.btnCerrarVentana.Size =
                new System.Drawing.Size(
                    66,
                    48);

            this.btnCerrarVentana.TabIndex =
                3;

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
                new System.Drawing.Size(
                    1080,
                    88);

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
                    32,
                    16);

            this.lblTitulo.Name =
                "lblTitulo";

            this.lblTitulo.Size =
                new System.Drawing.Size(
                    325,
                    37);

            this.lblTitulo.TabIndex =
                0;

            this.lblTitulo.Text =
                "Historial de asignaciones";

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
                    32,
                    54);

            this.lblDescripcion.Name =
                "lblDescripcion";

            this.lblDescripcion.Size =
                new System.Drawing.Size(
                    508,
                    20);

            this.lblDescripcion.TabIndex =
                1;

            this.lblDescripcion.Text =
                "Consulta la trazabilidad y los movimientos registrados en el sistema.";

            // pnlHerramientas
            this.pnlHerramientas.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.pnlHerramientas.Controls.Add(
                this.lblError);

            this.pnlHerramientas.Controls.Add(
                this.lblCantidad);

            this.pnlHerramientas.Controls.Add(
                this.lblDescripcionModo);

            this.pnlHerramientas.Controls.Add(
                this.lblModo);

            this.pnlHerramientas.Controls.Add(
                this.btnActualizar);

            this.pnlHerramientas.Controls.Add(
                this.btnRecientes);

            this.pnlHerramientas.Controls.Add(
                this.btnAsignacionSeleccionada);

            this.pnlHerramientas.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlHerramientas.Location =
                new System.Drawing.Point(
                    2,
                    138);

            this.pnlHerramientas.Name =
                "pnlHerramientas";

            this.pnlHerramientas.Size =
                new System.Drawing.Size(
                    1080,
                    130);

            this.pnlHerramientas.TabIndex =
                1;

            // btnAsignacionSeleccionada
            this.btnAsignacionSeleccionada.Location =
                new System.Drawing.Point(
                    32,
                    16);

            this.btnAsignacionSeleccionada.Name =
                "btnAsignacionSeleccionada";

            this.btnAsignacionSeleccionada.Size =
                new System.Drawing.Size(
                    190,
                    40);

            this.btnAsignacionSeleccionada.TabIndex =
                0;

            this.btnAsignacionSeleccionada.Values.Text =
                "Asignación seleccionada";

            this.btnAsignacionSeleccionada.Click +=
                new System.EventHandler(
                    this.btnAsignacionSeleccionada_Click);

            // btnRecientes
            this.btnRecientes.Location =
                new System.Drawing.Point(
                    232,
                    16);

            this.btnRecientes.Name =
                "btnRecientes";

            this.btnRecientes.Size =
                new System.Drawing.Size(
                    174,
                    40);

            this.btnRecientes.TabIndex =
                1;

            this.btnRecientes.Values.Text =
                "Movimientos recientes";

            this.btnRecientes.Click +=
                new System.EventHandler(
                    this.btnRecientes_Click);

            // btnActualizar
            this.btnActualizar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnActualizar.Location =
                new System.Drawing.Point(
                    1008,
                    16);

            this.btnActualizar.Name =
                "btnActualizar";

            this.btnActualizar.Size =
                new System.Drawing.Size(
                    40,
                    40);

            this.btnActualizar.TabIndex =
                2;

            this.btnActualizar.Values.Text =
                "";

            this.btnActualizar.Click +=
                new System.EventHandler(
                    this.btnActualizar_Click);

            // lblModo
            this.lblModo.AutoSize =
                true;

            this.lblModo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    11F,
                    System.Drawing.FontStyle.Bold);

            this.lblModo.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblModo.Location =
                new System.Drawing.Point(
                    32,
                    68);

            this.lblModo.Name =
                "lblModo";

            this.lblModo.Size =
                new System.Drawing.Size(
                    200,
                    25);

            this.lblModo.TabIndex =
                3;

            this.lblModo.Text =
                "Movimientos recientes";

            // lblDescripcionModo
            this.lblDescripcionModo.AutoSize =
                true;

            this.lblDescripcionModo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblDescripcionModo.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblDescripcionModo.Location =
                new System.Drawing.Point(
                    32,
                    96);

            this.lblDescripcionModo.Name =
                "lblDescripcionModo";

            this.lblDescripcionModo.Size =
                new System.Drawing.Size(
                    403,
                    20);

            this.lblDescripcionModo.TabIndex =
                4;

            this.lblDescripcionModo.Text =
                "Últimos cambios registrados en las asignaciones del sistema.";

            // lblCantidad
            this.lblCantidad.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.lblCantidad.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblCantidad.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblCantidad.Location =
                new System.Drawing.Point(
                    848,
                    70);

            this.lblCantidad.Name =
                "lblCantidad";

            this.lblCantidad.Size =
                new System.Drawing.Size(
                    200,
                    22);

            this.lblCantidad.TabIndex =
                5;

            this.lblCantidad.Text =
                "0 movimientos";

            this.lblCantidad.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            // lblError
            this.lblError.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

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
                    540,
                    96);

            this.lblError.Name =
                "lblError";

            this.lblError.Size =
                new System.Drawing.Size(
                    508,
                    24);

            this.lblError.TabIndex =
                6;

            this.lblError.Text =
                "Error";

            this.lblError.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            this.lblError.Visible =
                false;

            // pnlTabla
            this.pnlTabla.BackColor =
                System.Drawing.Color.White;

            this.pnlTabla.Controls.Add(
                this.pnlEstadoVacio);

            this.pnlTabla.Controls.Add(
                this.dgvHistorial);

            this.pnlTabla.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlTabla.Location =
                new System.Drawing.Point(
                    2,
                    268);

            this.pnlTabla.Name =
                "pnlTabla";

            this.pnlTabla.Padding =
                new System.Windows.Forms.Padding(
                    32,
                    12,
                    32,
                    16);

            this.pnlTabla.Size =
                new System.Drawing.Size(
                    1080,
                    338);

            this.pnlTabla.TabIndex =
                2;

            // dgvHistorial
            this.dgvHistorial.ColumnHeadersHeightSizeMode =
                System.Windows.Forms
                    .DataGridViewColumnHeadersHeightSizeMode
                    .DisableResizing;

            this.dgvHistorial.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.dgvHistorial.Location =
                new System.Drawing.Point(
                    32,
                    12);

            this.dgvHistorial.Name =
                "dgvHistorial";

            this.dgvHistorial.Size =
                new System.Drawing.Size(
                    1016,
                    310);

            this.dgvHistorial.TabIndex =
                0;

            // pnlEstadoVacio
            this.pnlEstadoVacio.Controls.Add(
                this.lblEstadoVacioDescripcion);

            this.pnlEstadoVacio.Controls.Add(
                this.lblEstadoVacioTitulo);

            this.pnlEstadoVacio.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlEstadoVacio.Location =
                new System.Drawing.Point(
                    32,
                    12);

            this.pnlEstadoVacio.Name =
                "pnlEstadoVacio";

            this.pnlEstadoVacio.Size =
                new System.Drawing.Size(
                    1016,
                    310);

            this.pnlEstadoVacio.TabIndex =
                1;

            this.pnlEstadoVacio.Visible =
                false;

            // lblEstadoVacioTitulo
            this.lblEstadoVacioTitulo.Anchor =
                System.Windows.Forms.AnchorStyles.None;

            this.lblEstadoVacioTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    12F,
                    System.Drawing.FontStyle.Bold);

            this.lblEstadoVacioTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblEstadoVacioTitulo.Location =
                new System.Drawing.Point(
                    308,
                    112);

            this.lblEstadoVacioTitulo.Name =
                "lblEstadoVacioTitulo";

            this.lblEstadoVacioTitulo.Size =
                new System.Drawing.Size(
                    400,
                    32);

            this.lblEstadoVacioTitulo.TabIndex =
                0;

            this.lblEstadoVacioTitulo.Text =
                "No hay movimientos registrados";

            this.lblEstadoVacioTitulo.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // lblEstadoVacioDescripcion
            this.lblEstadoVacioDescripcion.Anchor =
                System.Windows.Forms.AnchorStyles.None;

            this.lblEstadoVacioDescripcion.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F);

            this.lblEstadoVacioDescripcion.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblEstadoVacioDescripcion.Location =
                new System.Drawing.Point(
                    258,
                    150);

            this.lblEstadoVacioDescripcion.Name =
                "lblEstadoVacioDescripcion";

            this.lblEstadoVacioDescripcion.Size =
                new System.Drawing.Size(
                    500,
                    44);

            this.lblEstadoVacioDescripcion.TabIndex =
                1;

            this.lblEstadoVacioDescripcion.Text =
                "Los cambios realizados sobre las asignaciones aparecerán aquí.";

            this.lblEstadoVacioDescripcion.TextAlign =
                System.Drawing.ContentAlignment.TopCenter;

            // pnlAcciones
            this.pnlAcciones.BackColor =
                System.Drawing.Color.White;

            this.pnlAcciones.Controls.Add(
                this.btnCerrar);

            this.pnlAcciones.Dock =
                System.Windows.Forms.DockStyle.Bottom;

            this.pnlAcciones.Location =
                new System.Drawing.Point(
                    2,
                    606);

            this.pnlAcciones.Name =
                "pnlAcciones";

            this.pnlAcciones.Size =
                new System.Drawing.Size(
                    1080,
                    72);

            this.pnlAcciones.TabIndex =
                3;

            // btnCerrar
            this.btnCerrar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCerrar.Location =
                new System.Drawing.Point(
                    928,
                    16);

            this.btnCerrar.Name =
                "btnCerrar";

            this.btnCerrar.Size =
                new System.Drawing.Size(
                    120,
                    40);

            this.btnCerrar.TabIndex =
                0;

            this.btnCerrar.Values.Text =
                "Cerrar";

            this.btnCerrar.Click +=
                new System.EventHandler(
                    this.btnCerrar_Click);

            // dlgHistorialAsignaciones
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.BackColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.CancelButton =
                this.btnCerrar;

            this.ClientSize =
                new System.Drawing.Size(
                    1084,
                    680);

            this.Controls.Add(
                this.pnlTabla);

            this.Controls.Add(
                this.pnlAcciones);

            this.Controls.Add(
                this.pnlHerramientas);

            this.Controls.Add(
                this.pnlEncabezado);

            this.Controls.Add(
                this.pnlBarraTitulo);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;

            this.MinimumSize =
                new System.Drawing.Size(
                    880,
                    600);

            this.Name =
                "dlgHistorialAsignaciones";

            this.Padding =
                new System.Windows.Forms.Padding(
                    2);

            this.ShowInTaskbar =
                false;

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "Historial de asignaciones";

            this.Load +=
                new System.EventHandler(
                    this.dlgHistorialAsignaciones_Load);

            this.pnlBarraTitulo.ResumeLayout(false);
            this.pnlBarraTitulo.PerformLayout();

            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();

            this.pnlHerramientas.ResumeLayout(false);
            this.pnlHerramientas.PerformLayout();

            this.pnlTabla.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvHistorial))
                .EndInit();

            this.pnlEstadoVacio.ResumeLayout(false);
            this.pnlAcciones.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBarraTitulo;
        private System.Windows.Forms.Label lblNombreAplicacion;

        private Krypton.Toolkit.KryptonButton
            btnMinimizarVentana;

        private Krypton.Toolkit.KryptonButton
            btnMaximizarVentana;

        private Krypton.Toolkit.KryptonButton
            btnCerrarVentana;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;

        private System.Windows.Forms.Panel pnlHerramientas;

        private Krypton.Toolkit.KryptonButton
            btnAsignacionSeleccionada;

        private Krypton.Toolkit.KryptonButton
            btnRecientes;

        private Krypton.Toolkit.KryptonButton
            btnActualizar;

        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblDescripcionModo;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.Panel pnlTabla;
        private System.Windows.Forms.DataGridView dgvHistorial;

        private System.Windows.Forms.Panel pnlEstadoVacio;

        private System.Windows.Forms.Label
            lblEstadoVacioTitulo;

        private System.Windows.Forms.Label
            lblEstadoVacioDescripcion;

        private System.Windows.Forms.Panel pnlAcciones;

        private Krypton.Toolkit.KryptonButton
            btnCerrar;
    }
}