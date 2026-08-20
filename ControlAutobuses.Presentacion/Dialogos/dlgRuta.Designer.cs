namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgRuta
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
            this.pnlBarraTitulo = new System.Windows.Forms.Panel();
            this.lblNombreAplicacion = new System.Windows.Forms.Label();
            this.btnCerrarVentana = new Krypton.Toolkit.KryptonButton();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblDescripcionTitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.lblDuracionAyuda = new System.Windows.Forms.Label();
            this.nudDuracion = new System.Windows.Forms.NumericUpDown();
            this.chkDuracion = new System.Windows.Forms.CheckBox();
            this.lblDistanciaAyuda = new System.Windows.Forms.Label();
            this.nudDistancia = new System.Windows.Forms.NumericUpDown();
            this.chkDistancia = new System.Windows.Forms.CheckBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDestino = new System.Windows.Forms.Label();
            this.txtDestino = new System.Windows.Forms.TextBox();
            this.lblOrigen = new System.Windows.Forms.Label();
            this.txtOrigen = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.pnlAcciones = new System.Windows.Forms.Panel();
            this.btnCancelar = new Krypton.Toolkit.KryptonButton();
            this.btnGuardar = new Krypton.Toolkit.KryptonButton();
            this.pnlBarraTitulo.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuracion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).BeginInit();
            this.pnlAcciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBarraTitulo
            // 
            this.pnlBarraTitulo.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlBarraTitulo.Controls.Add(this.lblNombreAplicacion);
            this.pnlBarraTitulo.Controls.Add(this.btnCerrarVentana);
            this.pnlBarraTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarraTitulo.Location = new System.Drawing.Point(2, 2);
            this.pnlBarraTitulo.Name = "pnlBarraTitulo";
            this.pnlBarraTitulo.Size = new System.Drawing.Size(650, 48);
            this.pnlBarraTitulo.TabIndex = 0;
            // 
            // lblNombreAplicacion
            // 
            this.lblNombreAplicacion.AutoSize = true;
            this.lblNombreAplicacion.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                10F,
                System.Drawing.FontStyle.Bold);
            this.lblNombreAplicacion.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblNombreAplicacion.Location = new System.Drawing.Point(18, 14);
            this.lblNombreAplicacion.Name = "lblNombreAplicacion";
            this.lblNombreAplicacion.Size = new System.Drawing.Size(148, 23);
            this.lblNombreAplicacion.TabIndex = 0;
            this.lblNombreAplicacion.Text = "Control de Autobuses";
            // 
            // btnCerrarVentana
            // 
            this.btnCerrarVentana.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnCerrarVentana.Location = new System.Drawing.Point(584, 0);
            this.btnCerrarVentana.Name = "btnCerrarVentana";
            this.btnCerrarVentana.Size = new System.Drawing.Size(66, 48);
            this.btnCerrarVentana.TabIndex = 1;
            this.btnCerrarVentana.TabStop = false;
            this.btnCerrarVentana.Values.Text = "";
            this.btnCerrarVentana.Click +=
                new System.EventHandler(
                    this.btnCerrarVentana_Click);
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.pnlEncabezado.Controls.Add(this.lblDescripcionTitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(1, 50);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Padding = new System.Windows.Forms.Padding(32, 16, 32, 14);
            this.pnlEncabezado.Size = new System.Drawing.Size(650, 88);
            this.pnlEncabezado.TabIndex = 1;
            // 
            // lblDescripcionTitulo
            // 
            this.lblDescripcionTitulo.AutoSize = true;
            this.lblDescripcionTitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescripcionTitulo.ForeColor = System.Drawing.Color.FromArgb(197, 208, 217);
            this.lblDescripcionTitulo.Location = new System.Drawing.Point(32, 54);
            this.lblDescripcionTitulo.Name = "lblDescripcionTitulo";
            this.lblDescripcionTitulo.Size = new System.Drawing.Size(336, 20);
            this.lblDescripcionTitulo.TabIndex = 1;
            this.lblDescripcionTitulo.Text = "Registra una nueva ruta para la operación del sistema.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                16F,
                System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(32, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(137, 35);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Nueva ruta";
            // 
            // pnlContenido
            // 
            this.pnlContenido.AutoScroll = true;
            this.pnlContenido.BackColor = System.Drawing.Color.White;
            this.pnlContenido.Controls.Add(this.lblDuracionAyuda);
            this.pnlContenido.Controls.Add(this.nudDuracion);
            this.pnlContenido.Controls.Add(this.chkDuracion);
            this.pnlContenido.Controls.Add(this.lblDistanciaAyuda);
            this.pnlContenido.Controls.Add(this.nudDistancia);
            this.pnlContenido.Controls.Add(this.chkDistancia);
            this.pnlContenido.Controls.Add(this.lblDescripcion);
            this.pnlContenido.Controls.Add(this.txtDescripcion);
            this.pnlContenido.Controls.Add(this.lblDestino);
            this.pnlContenido.Controls.Add(this.txtDestino);
            this.pnlContenido.Controls.Add(this.lblOrigen);
            this.pnlContenido.Controls.Add(this.txtOrigen);
            this.pnlContenido.Controls.Add(this.lblNombre);
            this.pnlContenido.Controls.Add(this.txtNombre);
            this.pnlContenido.Controls.Add(this.lblCodigo);
            this.pnlContenido.Controls.Add(this.txtCodigo);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlContenido.Location = new System.Drawing.Point(2, 138);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(28, 16, 28, 16);
            this.pnlContenido.Size = new System.Drawing.Size(650, 436);
            this.pnlContenido.TabIndex = 2;
            // 
            // lblDuracionAyuda
            // 
            this.lblDuracionAyuda.AutoSize = true;
            this.lblDuracionAyuda.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDuracionAyuda.ForeColor = System.Drawing.Color.FromArgb(123, 146, 166);
            this.lblDuracionAyuda.Location = new System.Drawing.Point(340, 390);
            this.lblDuracionAyuda.Name = "lblDuracionAyuda";
            this.lblDuracionAyuda.Size = new System.Drawing.Size(62, 19);
            this.lblDuracionAyuda.TabIndex = 15;
            this.lblDuracionAyuda.Text = "minutos";
            // 
            // nudDuracion
            // 
            this.nudDuracion.Enabled = false;
            this.nudDuracion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudDuracion.Location = new System.Drawing.Point(340, 354);
            this.nudDuracion.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudDuracion.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDuracion.Name = "nudDuracion";
            this.nudDuracion.Size = new System.Drawing.Size(280, 30);
            this.nudDuracion.TabIndex = 14;
            this.nudDuracion.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // chkDuracion
            // 
            this.chkDuracion.AutoSize = true;
            this.chkDuracion.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                9F,
                System.Drawing.FontStyle.Bold);
            this.chkDuracion.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.chkDuracion.Location = new System.Drawing.Point(340, 326);
            this.chkDuracion.Name = "chkDuracion";
            this.chkDuracion.Size = new System.Drawing.Size(234, 24);
            this.chkDuracion.TabIndex = 13;
            this.chkDuracion.Text = "Registrar duración estimada";
            this.chkDuracion.UseVisualStyleBackColor = true;
            this.chkDuracion.CheckedChanged +=
                new System.EventHandler(
                    this.chkDuracion_CheckedChanged);
            // 
            // lblDistanciaAyuda
            // 
            this.lblDistanciaAyuda.AutoSize = true;
            this.lblDistanciaAyuda.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDistanciaAyuda.ForeColor = System.Drawing.Color.FromArgb(123, 146, 166);
            this.lblDistanciaAyuda.Location = new System.Drawing.Point(28, 390);
            this.lblDistanciaAyuda.Name = "lblDistanciaAyuda";
            this.lblDistanciaAyuda.Size = new System.Drawing.Size(75, 19);
            this.lblDistanciaAyuda.TabIndex = 12;
            this.lblDistanciaAyuda.Text = "kilómetros";
            // 
            // nudDistancia
            // 
            this.nudDistancia.DecimalPlaces = 2;
            this.nudDistancia.Enabled = false;
            this.nudDistancia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudDistancia.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudDistancia.Location = new System.Drawing.Point(28, 354);
            this.nudDistancia.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            131072});
            this.nudDistancia.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudDistancia.Name = "nudDistancia";
            this.nudDistancia.Size = new System.Drawing.Size(280, 30);
            this.nudDistancia.TabIndex = 11;
            this.nudDistancia.ThousandsSeparator = true;
            this.nudDistancia.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // chkDistancia
            // 
            this.chkDistancia.AutoSize = true;
            this.chkDistancia.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                9F,
                System.Drawing.FontStyle.Bold);
            this.chkDistancia.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.chkDistancia.Location = new System.Drawing.Point(28, 326);
            this.chkDistancia.Name = "chkDistancia";
            this.chkDistancia.Size = new System.Drawing.Size(159, 24);
            this.chkDistancia.TabIndex = 10;
            this.chkDistancia.Text = "Registrar distancia";
            this.chkDistancia.UseVisualStyleBackColor = true;
            this.chkDistancia.CheckedChanged +=
                new System.EventHandler(
                    this.chkDistancia_CheckedChanged);
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                8.5F,
                System.Drawing.FontStyle.Bold);
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblDescripcion.Location = new System.Drawing.Point(28, 226);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(167, 20);
            this.lblDescripcion.TabIndex = 9;
            this.lblDescripcion.Text = "Descripción (opcional)";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescripcion.Location = new System.Drawing.Point(28, 250);
            this.txtDescripcion.MaxLength = 250;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescripcion.Size = new System.Drawing.Size(592, 58);
            this.txtDescripcion.TabIndex = 8;
            // 
            // lblDestino
            // 
            this.lblDestino.AutoSize = true;
            this.lblDestino.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                8.5F,
                System.Drawing.FontStyle.Bold);
            this.lblDestino.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblDestino.Location = new System.Drawing.Point(340, 156);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(57, 20);
            this.lblDestino.TabIndex = 7;
            this.lblDestino.Text = "Destino";
            // 
            // txtDestino
            // 
            this.txtDestino.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDestino.Location = new System.Drawing.Point(340, 180);
            this.txtDestino.MaxLength = 100;
            this.txtDestino.Name = "txtDestino";
            this.txtDestino.Size = new System.Drawing.Size(280, 30);
            this.txtDestino.TabIndex = 6;
            // 
            // lblOrigen
            // 
            this.lblOrigen.AutoSize = true;
            this.lblOrigen.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                8.5F,
                System.Drawing.FontStyle.Bold);
            this.lblOrigen.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblOrigen.Location = new System.Drawing.Point(28, 156);
            this.lblOrigen.Name = "lblOrigen";
            this.lblOrigen.Size = new System.Drawing.Size(52, 20);
            this.lblOrigen.TabIndex = 5;
            this.lblOrigen.Text = "Origen";
            // 
            // txtOrigen
            // 
            this.txtOrigen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtOrigen.Location = new System.Drawing.Point(28, 180);
            this.txtOrigen.MaxLength = 100;
            this.txtOrigen.Name = "txtOrigen";
            this.txtOrigen.Size = new System.Drawing.Size(280, 30);
            this.txtOrigen.TabIndex = 4;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                8.5F,
                System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblNombre.Location = new System.Drawing.Point(28, 86);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(63, 20);
            this.lblNombre.TabIndex = 3;
            this.lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(28, 110);
            this.txtNombre.MaxLength = 100;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(592, 30);
            this.txtNombre.TabIndex = 2;
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font(
                "Segoe UI Semibold",
                8.5F,
                System.Drawing.FontStyle.Bold);
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblCodigo.Location = new System.Drawing.Point(28, 16);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(56, 20);
            this.lblCodigo.TabIndex = 1;
            this.lblCodigo.Text = "Código";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCodigo.Location = new System.Drawing.Point(28, 40);
            this.txtCodigo.MaxLength = 20;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(592, 30);
            this.txtCodigo.TabIndex = 0;
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
            this.lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblError.Location = new System.Drawing.Point(2, 574);
            this.lblError.Name = "lblError";
            this.lblError.Padding = new System.Windows.Forms.Padding(32, 8, 32, 8);
            this.lblError.Size = new System.Drawing.Size(650, 44);
            this.lblError.TabIndex = 3;
            this.lblError.Text = "";
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.BackColor = System.Drawing.Color.White;
            this.pnlAcciones.Controls.Add(this.btnCancelar);
            this.pnlAcciones.Controls.Add(this.btnGuardar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcciones.Location = new System.Drawing.Point(2, 618);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(650, 72);
            this.pnlAcciones.TabIndex = 4;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(338, 16);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 40);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Values.Text = "Cancelar";
            this.btnCancelar.Click +=
                new System.EventHandler(
                    this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(470, 16);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(150, 40);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Values.Text = "Registrar ruta";
            this.btnGuardar.Click +=
                new System.EventHandler(
                    this.btnGuardar_Click);
            // 
            // dlgRuta
            // 
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(123, 146, 166);
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(654, 692);
            this.Controls.Add(this.pnlAcciones);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.pnlBarraTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "dlgRuta";
            this.Padding = new System.Windows.Forms.Padding(2);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nueva ruta";
            this.Load +=
                new System.EventHandler(
                    this.dlgRuta_Load);
            this.pnlBarraTitulo.ResumeLayout(false);
            this.pnlBarraTitulo.PerformLayout();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuracion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).EndInit();
            this.pnlAcciones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBarraTitulo;
        private System.Windows.Forms.Label lblNombreAplicacion;
        private Krypton.Toolkit.KryptonButton btnCerrarVentana;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcionTitulo;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtOrigen;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.TextBox txtDestino;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.CheckBox chkDistancia;
        private System.Windows.Forms.NumericUpDown nudDistancia;
        private System.Windows.Forms.Label lblDistanciaAyuda;
        private System.Windows.Forms.CheckBox chkDuracion;
        private System.Windows.Forms.NumericUpDown nudDuracion;
        private System.Windows.Forms.Label lblDuracionAyuda;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnGuardar;
        private Krypton.Toolkit.KryptonButton btnCancelar;
    }
}