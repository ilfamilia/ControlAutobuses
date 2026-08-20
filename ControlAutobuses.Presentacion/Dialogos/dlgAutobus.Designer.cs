namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgAutobus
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

            this.lblTitulo =
                new System.Windows.Forms.Label();

            this.lblDescripcion =
                new System.Windows.Forms.Label();

            this.pnlContenido =
                new System.Windows.Forms.Panel();

            this.pnlFormulario =
                new System.Windows.Forms.Panel();

            this.lblCamposObligatorios =
                new System.Windows.Forms.Label();

            this.lblMarca =
                new System.Windows.Forms.Label();

            this.txtMarca =
                new System.Windows.Forms.TextBox();

            this.lblModelo =
                new System.Windows.Forms.Label();

            this.txtModelo =
                new System.Windows.Forms.TextBox();

            this.lblPlaca =
                new System.Windows.Forms.Label();

            this.txtPlaca =
                new System.Windows.Forms.TextBox();

            this.lblColor =
                new System.Windows.Forms.Label();

            this.txtColor =
                new System.Windows.Forms.TextBox();

            this.lblAnio =
                new System.Windows.Forms.Label();

            this.nudAnio =
                new System.Windows.Forms.NumericUpDown();

            this.lblNumeroChasis =
                new System.Windows.Forms.Label();

            this.txtNumeroChasis =
                new System.Windows.Forms.TextBox();

            this.lblCapacidad =
                new System.Windows.Forms.Label();

            this.nudCapacidad =
                new System.Windows.Forms.NumericUpDown();

            this.lblFechaAdquisicion =
                new System.Windows.Forms.Label();

            this.dtpFechaAdquisicion =
                new System.Windows.Forms.DateTimePicker();

            this.lblKilometraje =
                new System.Windows.Forms.Label();

            this.nudKilometraje =
                new System.Windows.Forms.NumericUpDown();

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
            this.pnlFormulario.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.nudAnio)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.nudCapacidad)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.nudKilometraje)).BeginInit();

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
                    760,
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
                    694,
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
                new System.Drawing.Size(
                    760,
                    88);

            this.pnlEncabezado.TabIndex =
                1;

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
                    176,
                    37);

            this.lblTitulo.TabIndex =
                0;

            this.lblTitulo.Text =
                "Nuevo autobús";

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
                    401,
                    20);

            this.lblDescripcion.TabIndex =
                1;

            this.lblDescripcion.Text =
                "Registra la información general del nuevo autobús.";

            // pnlContenido
            this.pnlContenido.AutoScroll =
                true;

            this.pnlContenido.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.pnlContenido.Controls.Add(
                this.lblError);

            this.pnlContenido.Controls.Add(
                this.pnlFormulario);

            this.pnlContenido.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlContenido.Location =
                new System.Drawing.Point(
                    2,
                    138);

            this.pnlContenido.Name =
                "pnlContenido";

            this.pnlContenido.Size =
                new System.Drawing.Size(
                    760,
                    480);

            this.pnlContenido.TabIndex =
                2;

            // pnlFormulario
            this.pnlFormulario.BackColor =
                System.Drawing.Color.White;

            this.pnlFormulario.Controls.Add(
                this.lblCamposObligatorios);

            this.pnlFormulario.Controls.Add(
                this.lblMarca);

            this.pnlFormulario.Controls.Add(
                this.txtMarca);

            this.pnlFormulario.Controls.Add(
                this.lblModelo);

            this.pnlFormulario.Controls.Add(
                this.txtModelo);

            this.pnlFormulario.Controls.Add(
                this.lblPlaca);

            this.pnlFormulario.Controls.Add(
                this.txtPlaca);

            this.pnlFormulario.Controls.Add(
                this.lblColor);

            this.pnlFormulario.Controls.Add(
                this.txtColor);

            this.pnlFormulario.Controls.Add(
                this.lblAnio);

            this.pnlFormulario.Controls.Add(
                this.nudAnio);

            this.pnlFormulario.Controls.Add(
                this.lblNumeroChasis);

            this.pnlFormulario.Controls.Add(
                this.txtNumeroChasis);

            this.pnlFormulario.Controls.Add(
                this.lblCapacidad);

            this.pnlFormulario.Controls.Add(
                this.nudCapacidad);

            this.pnlFormulario.Controls.Add(
                this.lblFechaAdquisicion);

            this.pnlFormulario.Controls.Add(
                this.dtpFechaAdquisicion);

            this.pnlFormulario.Controls.Add(
                this.lblKilometraje);

            this.pnlFormulario.Controls.Add(
                this.nudKilometraje);

            this.pnlFormulario.Location =
                new System.Drawing.Point(
                    32,
                    20);

            this.pnlFormulario.Name =
                "pnlFormulario";

            this.pnlFormulario.Size =
                new System.Drawing.Size(
                    696,
                    382);

            this.pnlFormulario.TabIndex =
                0;

            // lblCamposObligatorios
            this.lblCamposObligatorios.AutoSize =
                true;

            this.lblCamposObligatorios.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8F);

            this.lblCamposObligatorios.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblCamposObligatorios.Location =
                new System.Drawing.Point(
                    20,
                    14);

            this.lblCamposObligatorios.Name =
                "lblCamposObligatorios";

            this.lblCamposObligatorios.Size =
                new System.Drawing.Size(
                    169,
                    19);

            this.lblCamposObligatorios.TabIndex =
                0;

            this.lblCamposObligatorios.Text =
                "* Campos obligatorios";

            // lblMarca
            this.lblMarca.AutoSize =
                true;

            this.lblMarca.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblMarca.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblMarca.Location =
                new System.Drawing.Point(
                    20,
                    44);

            this.lblMarca.Name =
                "lblMarca";

            this.lblMarca.Text =
                "Marca *";

            // txtMarca
            this.txtMarca.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtMarca.Location =
                new System.Drawing.Point(
                    20,
                    68);

            this.txtMarca.MaxLength =
                50;

            this.txtMarca.Name =
                "txtMarca";

            this.txtMarca.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.txtMarca.TabIndex =
                0;

            // lblModelo
            this.lblModelo.AutoSize =
                true;

            this.lblModelo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblModelo.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblModelo.Location =
                new System.Drawing.Point(
                    362,
                    44);

            this.lblModelo.Name =
                "lblModelo";

            this.lblModelo.Text =
                "Modelo *";

            // txtModelo
            this.txtModelo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtModelo.Location =
                new System.Drawing.Point(
                    362,
                    68);

            this.txtModelo.MaxLength =
                50;

            this.txtModelo.Name =
                "txtModelo";

            this.txtModelo.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.txtModelo.TabIndex =
                1;

            // lblPlaca
            this.lblPlaca.AutoSize =
                true;

            this.lblPlaca.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblPlaca.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblPlaca.Location =
                new System.Drawing.Point(
                    20,
                    110);

            this.lblPlaca.Name =
                "lblPlaca";

            this.lblPlaca.Text =
                "Placa *";

            // txtPlaca
            this.txtPlaca.CharacterCasing =
                System.Windows.Forms.CharacterCasing.Upper;

            this.txtPlaca.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtPlaca.Location =
                new System.Drawing.Point(
                    20,
                    134);

            this.txtPlaca.MaxLength =
                15;

            this.txtPlaca.Name =
                "txtPlaca";

            this.txtPlaca.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.txtPlaca.TabIndex =
                2;

            // lblColor
            this.lblColor.AutoSize =
                true;

            this.lblColor.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblColor.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblColor.Location =
                new System.Drawing.Point(
                    362,
                    110);

            this.lblColor.Name =
                "lblColor";

            this.lblColor.Text =
                "Color *";

            // txtColor
            this.txtColor.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtColor.Location =
                new System.Drawing.Point(
                    362,
                    134);

            this.txtColor.MaxLength =
                30;

            this.txtColor.Name =
                "txtColor";

            this.txtColor.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.txtColor.TabIndex =
                3;

            // lblAnio
            this.lblAnio.AutoSize =
                true;

            this.lblAnio.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblAnio.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblAnio.Location =
                new System.Drawing.Point(
                    20,
                    176);

            this.lblAnio.Name =
                "lblAnio";

            this.lblAnio.Text =
                "Año *";

            // nudAnio
            this.nudAnio.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.nudAnio.Location =
                new System.Drawing.Point(
                    20,
                    200);

            this.nudAnio.Name =
                "nudAnio";

            this.nudAnio.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.nudAnio.TabIndex =
                4;

            // lblNumeroChasis
            this.lblNumeroChasis.AutoSize =
                true;

            this.lblNumeroChasis.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblNumeroChasis.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblNumeroChasis.Location =
                new System.Drawing.Point(
                    362,
                    176);

            this.lblNumeroChasis.Name =
                "lblNumeroChasis";

            this.lblNumeroChasis.Text =
                "Número de chasis *";

            // txtNumeroChasis
            this.txtNumeroChasis.CharacterCasing =
                System.Windows.Forms.CharacterCasing.Upper;

            this.txtNumeroChasis.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNumeroChasis.Location =
                new System.Drawing.Point(
                    362,
                    200);

            this.txtNumeroChasis.MaxLength =
                50;

            this.txtNumeroChasis.Name =
                "txtNumeroChasis";

            this.txtNumeroChasis.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.txtNumeroChasis.TabIndex =
                5;

            // lblCapacidad
            this.lblCapacidad.AutoSize =
                true;

            this.lblCapacidad.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblCapacidad.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblCapacidad.Location =
                new System.Drawing.Point(
                    20,
                    242);

            this.lblCapacidad.Name =
                "lblCapacidad";

            this.lblCapacidad.Text =
                "Capacidad de pasajeros *";

            // nudCapacidad
            this.nudCapacidad.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.nudCapacidad.Location =
                new System.Drawing.Point(
                    20,
                    266);

            this.nudCapacidad.Name =
                "nudCapacidad";

            this.nudCapacidad.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.nudCapacidad.TabIndex =
                6;

            // lblFechaAdquisicion
            this.lblFechaAdquisicion.AutoSize =
                true;

            this.lblFechaAdquisicion.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblFechaAdquisicion.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblFechaAdquisicion.Location =
                new System.Drawing.Point(
                    362,
                    242);

            this.lblFechaAdquisicion.Name =
                "lblFechaAdquisicion";

            this.lblFechaAdquisicion.Text =
                "Fecha de adquisición";

            // dtpFechaAdquisicion
            this.dtpFechaAdquisicion.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.dtpFechaAdquisicion.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;

            this.dtpFechaAdquisicion.Location =
                new System.Drawing.Point(
                    362,
                    266);

            this.dtpFechaAdquisicion.Name =
                "dtpFechaAdquisicion";

            this.dtpFechaAdquisicion.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.dtpFechaAdquisicion.TabIndex =
                7;

            // lblKilometraje
            this.lblKilometraje.AutoSize =
                true;

            this.lblKilometraje.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblKilometraje.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblKilometraje.Location =
                new System.Drawing.Point(
                    20,
                    308);

            this.lblKilometraje.Name =
                "lblKilometraje";

            this.lblKilometraje.Text =
                "Kilometraje *";

            // nudKilometraje
            this.nudKilometraje.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.nudKilometraje.Location =
                new System.Drawing.Point(
                    20,
                    332);

            this.nudKilometraje.Name =
                "nudKilometraje";

            this.nudKilometraje.Size =
                new System.Drawing.Size(
                    314,
                    30);

            this.nudKilometraje.TabIndex =
                8;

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
                new System.Drawing.Point(
                    32,
                    416);

            this.lblError.Name =
                "lblError";

            this.lblError.Padding =
                new System.Windows.Forms.Padding(
                    12,
                    8,
                    12,
                    8);

            this.lblError.Size =
                new System.Drawing.Size(
                    696,
                    44);

            this.lblError.TabIndex =
                1;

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
                    618);

            this.pnlAcciones.Name =
                "pnlAcciones";

            this.pnlAcciones.Size =
                new System.Drawing.Size(
                    760,
                    72);

            this.pnlAcciones.TabIndex =
                3;

            // btnCancelar
            this.btnCancelar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCancelar.Location =
                new System.Drawing.Point(
                    446,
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

            // btnGuardar
            this.btnGuardar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnGuardar.Location =
                new System.Drawing.Point(
                    578,
                    16);

            this.btnGuardar.Name =
                "btnGuardar";

            this.btnGuardar.Size =
                new System.Drawing.Size(
                    150,
                    40);

            this.btnGuardar.TabIndex =
                1;

            this.btnGuardar.Values.Text =
                "Registrar autobús";

            this.btnGuardar.Click +=
                new System.EventHandler(
                    this.btnGuardar_Click);

            // dlgAutobus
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
                    764,
                    692);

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
                "dlgAutobus";

            this.Padding =
                new System.Windows.Forms.Padding(
                    2);

            this.ShowInTaskbar =
                false;

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "Nuevo autobús";

            this.Load +=
                new System.EventHandler(
                    this.dlgAutobus_Load);

            this.pnlBarraTitulo.ResumeLayout(
                false);

            this.pnlBarraTitulo.PerformLayout();

            this.pnlEncabezado.ResumeLayout(
                false);

            this.pnlEncabezado.PerformLayout();

            this.pnlContenido.ResumeLayout(
                false);

            this.pnlFormulario.ResumeLayout(
                false);

            this.pnlFormulario.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.nudAnio)).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.nudCapacidad)).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.nudKilometraje)).EndInit();

            this.pnlAcciones.ResumeLayout(
                false);

            this.ResumeLayout(
                false);
        }

        private System.Windows.Forms.Panel pnlBarraTitulo;
        private System.Windows.Forms.Label lblNombreAplicacion;
        private Krypton.Toolkit.KryptonButton btnCerrarVentana;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblCamposObligatorios;
        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;

        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;

        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;

        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.TextBox txtColor;

        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.NumericUpDown nudAnio;

        private System.Windows.Forms.Label lblNumeroChasis;
        private System.Windows.Forms.TextBox txtNumeroChasis;

        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.NumericUpDown nudCapacidad;

        private System.Windows.Forms.Label lblFechaAdquisicion;
        private System.Windows.Forms.DateTimePicker dtpFechaAdquisicion;

        private System.Windows.Forms.Label lblKilometraje;
        private System.Windows.Forms.NumericUpDown nudKilometraje;

        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Krypton.Toolkit.KryptonButton btnGuardar;
    }
}