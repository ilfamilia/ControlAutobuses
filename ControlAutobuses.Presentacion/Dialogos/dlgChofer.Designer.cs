namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgChofer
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

            this.lblError =
                new System.Windows.Forms.Label();

            this.pnlFormulario =
                new System.Windows.Forms.Panel();

            this.lblCamposObligatorios =
                new System.Windows.Forms.Label();

            this.lblNombres =
                new System.Windows.Forms.Label();

            this.txtNombres =
                new System.Windows.Forms.TextBox();

            this.lblApellidos =
                new System.Windows.Forms.Label();

            this.txtApellidos =
                new System.Windows.Forms.TextBox();

            this.lblCedula =
                new System.Windows.Forms.Label();

            this.txtCedula =
                new System.Windows.Forms.TextBox();

            this.lblFechaNacimiento =
                new System.Windows.Forms.Label();

            this.dtpFechaNacimiento =
                new System.Windows.Forms.DateTimePicker();

            this.lblNumeroLicencia =
                new System.Windows.Forms.Label();

            this.txtNumeroLicencia =
                new System.Windows.Forms.TextBox();

            this.lblVencimientoLicencia =
                new System.Windows.Forms.Label();

            this.dtpVencimientoLicencia =
                new System.Windows.Forms.DateTimePicker();

            this.lblTelefono =
                new System.Windows.Forms.Label();

            this.txtTelefono =
                new System.Windows.Forms.TextBox();

            this.lblDireccion =
                new System.Windows.Forms.Label();

            this.txtDireccion =
                new System.Windows.Forms.TextBox();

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
                    720,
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
                    654,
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
                    720,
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
                    167,
                    37);

            this.lblTitulo.TabIndex =
                0;

            this.lblTitulo.Text =
                "Nuevo chofer";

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
                    460,
                    20);

            this.lblDescripcion.TabIndex =
                1;

            this.lblDescripcion.Text =
                "Registra la información personal y de licencia del chofer.";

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
                    720,
                    480);

            this.pnlContenido.TabIndex =
                1;

            // pnlFormulario
            this.pnlFormulario.BackColor =
                System.Drawing.Color.White;

            this.pnlFormulario.Controls.Add(
                this.lblCamposObligatorios);

            this.pnlFormulario.Controls.Add(
                this.lblNombres);

            this.pnlFormulario.Controls.Add(
                this.txtNombres);

            this.pnlFormulario.Controls.Add(
                this.lblApellidos);

            this.pnlFormulario.Controls.Add(
                this.txtApellidos);

            this.pnlFormulario.Controls.Add(
                this.lblCedula);

            this.pnlFormulario.Controls.Add(
                this.txtCedula);

            this.pnlFormulario.Controls.Add(
                this.lblFechaNacimiento);

            this.pnlFormulario.Controls.Add(
                this.dtpFechaNacimiento);

            this.pnlFormulario.Controls.Add(
                this.lblNumeroLicencia);

            this.pnlFormulario.Controls.Add(
                this.txtNumeroLicencia);

            this.pnlFormulario.Controls.Add(
                this.lblVencimientoLicencia);

            this.pnlFormulario.Controls.Add(
                this.dtpVencimientoLicencia);

            this.pnlFormulario.Controls.Add(
                this.lblTelefono);

            this.pnlFormulario.Controls.Add(
                this.txtTelefono);

            this.pnlFormulario.Controls.Add(
                this.lblDireccion);

            this.pnlFormulario.Controls.Add(
                this.txtDireccion);

            this.pnlFormulario.Location =
                new System.Drawing.Point(
                    32,
                    20);

            this.pnlFormulario.Name =
                "pnlFormulario";

            this.pnlFormulario.Size =
                new System.Drawing.Size(
                    656,
                    366);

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

            // lblNombres
            this.lblNombres.AutoSize =
                true;

            this.lblNombres.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblNombres.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblNombres.Location =
                new System.Drawing.Point(
                    20,
                    44);

            this.lblNombres.Name =
                "lblNombres";

            this.lblNombres.Size =
                new System.Drawing.Size(
                    81,
                    20);

            this.lblNombres.TabIndex =
                1;

            this.lblNombres.Text =
                "Nombres *";

            // txtNombres
            this.txtNombres.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNombres.Location =
                new System.Drawing.Point(
                    20,
                    68);

            this.txtNombres.MaxLength =
                80;

            this.txtNombres.Name =
                "txtNombres";

            this.txtNombres.Size =
                new System.Drawing.Size(
                    294,
                    30);

            this.txtNombres.TabIndex =
                0;

            // lblApellidos
            this.lblApellidos.AutoSize =
                true;

            this.lblApellidos.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblApellidos.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblApellidos.Location =
                new System.Drawing.Point(
                    342,
                    44);

            this.lblApellidos.Name =
                "lblApellidos";

            this.lblApellidos.Size =
                new System.Drawing.Size(
                    82,
                    20);

            this.lblApellidos.TabIndex =
                3;

            this.lblApellidos.Text =
                "Apellidos *";

            // txtApellidos
            this.txtApellidos.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtApellidos.Location =
                new System.Drawing.Point(
                    342,
                    68);

            this.txtApellidos.MaxLength =
                80;

            this.txtApellidos.Name =
                "txtApellidos";

            this.txtApellidos.Size =
                new System.Drawing.Size(
                    294,
                    30);

            this.txtApellidos.TabIndex =
                1;

            // lblCedula
            this.lblCedula.AutoSize =
                true;

            this.lblCedula.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblCedula.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblCedula.Location =
                new System.Drawing.Point(
                    20,
                    110);

            this.lblCedula.Name =
                "lblCedula";

            this.lblCedula.Size =
                new System.Drawing.Size(
                    72,
                    20);

            this.lblCedula.TabIndex =
                5;

            this.lblCedula.Text =
                "Cédula *";

            // txtCedula
            this.txtCedula.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtCedula.Location =
                new System.Drawing.Point(
                    20,
                    134);

            this.txtCedula.MaxLength =
                11;

            this.txtCedula.Name =
                "txtCedula";

            this.txtCedula.Size =
                new System.Drawing.Size(
                    294,
                    30);

            this.txtCedula.TabIndex =
                2;

            this.txtCedula.KeyPress +=
                new System.Windows.Forms.KeyPressEventHandler(
                    this.txtCedula_KeyPress);

            // lblFechaNacimiento
            this.lblFechaNacimiento.AutoSize =
                true;

            this.lblFechaNacimiento.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblFechaNacimiento.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblFechaNacimiento.Location =
                new System.Drawing.Point(
                    342,
                    110);

            this.lblFechaNacimiento.Name =
                "lblFechaNacimiento";

            this.lblFechaNacimiento.Size =
                new System.Drawing.Size(
                    166,
                    20);

            this.lblFechaNacimiento.TabIndex =
                7;

            this.lblFechaNacimiento.Text =
                "Fecha de nacimiento *";

            // dtpFechaNacimiento
            this.dtpFechaNacimiento.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.dtpFechaNacimiento.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;

            this.dtpFechaNacimiento.Location =
                new System.Drawing.Point(
                    342,
                    134);

            this.dtpFechaNacimiento.Name =
                "dtpFechaNacimiento";

            this.dtpFechaNacimiento.Size =
                new System.Drawing.Size(
                    294,
                    30);

            this.dtpFechaNacimiento.TabIndex =
                3;

            // lblNumeroLicencia
            this.lblNumeroLicencia.AutoSize =
                true;

            this.lblNumeroLicencia.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblNumeroLicencia.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblNumeroLicencia.Location =
                new System.Drawing.Point(
                    20,
                    176);

            this.lblNumeroLicencia.Name =
                "lblNumeroLicencia";

            this.lblNumeroLicencia.Size =
                new System.Drawing.Size(
                    150,
                    20);

            this.lblNumeroLicencia.TabIndex =
                9;

            this.lblNumeroLicencia.Text =
                "Número de licencia *";

            // txtNumeroLicencia
            this.txtNumeroLicencia.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtNumeroLicencia.Location =
                new System.Drawing.Point(
                    20,
                    200);

            this.txtNumeroLicencia.MaxLength =
                30;

            this.txtNumeroLicencia.Name =
                "txtNumeroLicencia";

            this.txtNumeroLicencia.Size =
                new System.Drawing.Size(
                    294,
                    30);

            this.txtNumeroLicencia.TabIndex =
                4;

            // lblVencimientoLicencia
            this.lblVencimientoLicencia.AutoSize =
                true;

            this.lblVencimientoLicencia.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblVencimientoLicencia.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblVencimientoLicencia.Location =
                new System.Drawing.Point(
                    342,
                    176);

            this.lblVencimientoLicencia.Name =
                "lblVencimientoLicencia";

            this.lblVencimientoLicencia.Size =
                new System.Drawing.Size(
                    189,
                    20);

            this.lblVencimientoLicencia.TabIndex =
                11;

            this.lblVencimientoLicencia.Text =
                "Vencimiento de licencia *";

            // dtpVencimientoLicencia
            this.dtpVencimientoLicencia.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.dtpVencimientoLicencia.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;

            this.dtpVencimientoLicencia.Location =
                new System.Drawing.Point(
                    342,
                    200);

            this.dtpVencimientoLicencia.Name =
                "dtpVencimientoLicencia";

            this.dtpVencimientoLicencia.Size =
                new System.Drawing.Size(
                    294,
                    30);

            this.dtpVencimientoLicencia.TabIndex =
                5;

            // lblTelefono
            this.lblTelefono.AutoSize =
                true;

            this.lblTelefono.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblTelefono.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblTelefono.Location =
                new System.Drawing.Point(
                    20,
                    242);

            this.lblTelefono.Name =
                "lblTelefono";

            this.lblTelefono.Size =
                new System.Drawing.Size(
                    68,
                    20);

            this.lblTelefono.TabIndex =
                13;

            this.lblTelefono.Text =
                "Teléfono";

            // txtTelefono
            this.txtTelefono.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtTelefono.Location =
                new System.Drawing.Point(
                    20,
                    266);

            this.txtTelefono.MaxLength =
                20;

            this.txtTelefono.Name =
                "txtTelefono";

            this.txtTelefono.Size =
                new System.Drawing.Size(
                    294,
                    30);

            this.txtTelefono.TabIndex =
                6;

            // lblDireccion
            this.lblDireccion.AutoSize =
                true;

            this.lblDireccion.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblDireccion.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblDireccion.Location =
                new System.Drawing.Point(
                    342,
                    242);

            this.lblDireccion.Name =
                "lblDireccion";

            this.lblDireccion.Size =
                new System.Drawing.Size(
                    75,
                    20);

            this.lblDireccion.TabIndex =
                15;

            this.lblDireccion.Text =
                "Dirección";

            // txtDireccion
            this.txtDireccion.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtDireccion.Location =
                new System.Drawing.Point(
                    342,
                    266);

            this.txtDireccion.MaxLength =
                200;

            this.txtDireccion.Multiline =
                true;

            this.txtDireccion.Name =
                "txtDireccion";

            this.txtDireccion.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;

            this.txtDireccion.Size =
                new System.Drawing.Size(
                    294,
                    80);

            this.txtDireccion.TabIndex =
                7;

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
                    400);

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
                    656,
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
                    720,
                    72);

            this.pnlAcciones.TabIndex =
                2;

            // btnCancelar
            this.btnCancelar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnCancelar.Location =
                new System.Drawing.Point(
                    406,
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
                    538,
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
                "Registrar chofer";

            this.btnGuardar.Click +=
                new System.EventHandler(
                    this.btnGuardar_Click);

            // dlgChofer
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
                    724,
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
                "dlgChofer";

            this.Padding =
                new System.Windows.Forms.Padding(
                    2);

            this.ShowInTaskbar =
                false;

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "Nuevo chofer";

            this.Load +=
                new System.EventHandler(
                    this.dlgChofer_Load);

            this.pnlBarraTitulo.ResumeLayout(false);
            this.pnlBarraTitulo.PerformLayout();

            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();

            this.pnlContenido.ResumeLayout(false);

            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();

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
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblCamposObligatorios;
        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.TextBox txtNombres;

        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtApellidos;

        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.TextBox txtCedula;

        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;

        private System.Windows.Forms.Label lblNumeroLicencia;
        private System.Windows.Forms.TextBox txtNumeroLicencia;

        private System.Windows.Forms.Label lblVencimientoLicencia;
        private System.Windows.Forms.DateTimePicker dtpVencimientoLicencia;

        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;

        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;

        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Krypton.Toolkit.KryptonButton btnGuardar;
    }
}