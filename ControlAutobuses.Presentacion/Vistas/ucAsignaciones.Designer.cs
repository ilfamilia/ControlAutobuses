namespace ControlAutobuses.Presentacion.Vistas
{
    partial class ucAsignaciones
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
            this.tlpHerramientas = new System.Windows.Forms.TableLayoutPanel();
            this.tlpFiltros = new System.Windows.Forms.TableLayoutPanel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblEstadoFiltro = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.flpAccionesSuperiores = new System.Windows.Forms.FlowLayoutPanel();
            this.btnHistorial = new Krypton.Toolkit.KryptonButton();
            this.btnNuevaAsignacion = new Krypton.Toolkit.KryptonButton();
            this.btnActualizar = new Krypton.Toolkit.KryptonButton();
            this.lblError = new System.Windows.Forms.Label();
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTabla = new System.Windows.Forms.Panel();
            this.dgvAsignaciones = new System.Windows.Forms.DataGridView();
            this.pnlEstadoVacio = new System.Windows.Forms.Panel();
            this.lblEstadoVacio = new System.Windows.Forms.Label();
            this.lblTituloListado = new System.Windows.Forms.Label();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.flpAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFinalizar = new Krypton.Toolkit.KryptonButton();
            this.btnCancelar = new Krypton.Toolkit.KryptonButton();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.lblValorEstado = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblValorFin = new System.Windows.Forms.Label();
            this.lblFin = new System.Windows.Forms.Label();
            this.lblValorInicio = new System.Windows.Forms.Label();
            this.lblInicio = new System.Windows.Forms.Label();
            this.lblValorUsuario = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblValorTrayecto = new System.Windows.Forms.Label();
            this.lblTrayecto = new System.Windows.Forms.Label();
            this.lblValorRuta = new System.Windows.Forms.Label();
            this.lblRuta = new System.Windows.Forms.Label();
            this.lblValorPlaca = new System.Windows.Forms.Label();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.lblValorAutobus = new System.Windows.Forms.Label();
            this.lblAutobus = new System.Windows.Forms.Label();
            this.lblValorLicencia = new System.Windows.Forms.Label();
            this.lblLicencia = new System.Windows.Forms.Label();
            this.lblValorCedula = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblValorChofer = new System.Windows.Forms.Label();
            this.lblChofer = new System.Windows.Forms.Label();
            this.lblTituloDetalle = new System.Windows.Forms.Label();

            this.tlpHerramientas.SuspendLayout();
            this.tlpFiltros.SuspendLayout();
            this.flpAccionesSuperiores.SuspendLayout();
            this.tlpPrincipal.SuspendLayout();
            this.pnlTabla.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAsignaciones)).BeginInit();

            this.pnlEstadoVacio.SuspendLayout();
            this.pnlDetalle.SuspendLayout();
            this.flpAcciones.SuspendLayout();

            this.SuspendLayout();

            // tlpHerramientas
            this.tlpHerramientas.ColumnCount =
                2;

            this.tlpHerramientas.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    100F));

            this.tlpHerramientas.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.AutoSize));

            this.tlpHerramientas.Controls.Add(
                this.lblBuscar,
                0,
                0);

            this.tlpHerramientas.Controls.Add(
                this.txtBuscar,
                0,
                1);

            this.tlpHerramientas.Controls.Add(
                this.flpAccionesSuperiores,
                1,
                1);

            this.tlpHerramientas.Controls.Add(
                this.tlpFiltros,
                0,
                2);

            this.tlpHerramientas.SetColumnSpan(
                this.tlpFiltros,
                2);

            this.tlpHerramientas.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.tlpHerramientas.Location =
                new System.Drawing.Point(
                    24,
                    24);

            this.tlpHerramientas.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.tlpHerramientas.Name =
                "tlpHerramientas";

            this.tlpHerramientas.RowCount =
                3;

            this.tlpHerramientas.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    20F));

            this.tlpHerramientas.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    44F));

            this.tlpHerramientas.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    60F));

            this.tlpHerramientas.Size =
                new System.Drawing.Size(
                    1052,
                    124);

            this.tlpHerramientas.TabIndex =
                0;

            // lblBuscar
            this.lblBuscar.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblBuscar.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblBuscar.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblBuscar.Location =
                new System.Drawing.Point(
                    0,
                    0);

            this.lblBuscar.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    0,
                    16,
                    0);

            this.lblBuscar.Name =
                "lblBuscar";

            this.lblBuscar.Size =
                new System.Drawing.Size(
                    642,
                    20);

            this.lblBuscar.TabIndex =
                0;

            this.lblBuscar.Text =
                "Buscar";

            this.lblBuscar.TextAlign =
                System.Drawing.ContentAlignment.BottomLeft;

            // txtBuscar
            this.txtBuscar.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.txtBuscar.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.txtBuscar.Location =
                new System.Drawing.Point(
                    0,
                    27);

            this.txtBuscar.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    7,
                    16,
                    7);

            this.txtBuscar.Name =
                "txtBuscar";

            this.txtBuscar.Size =
                new System.Drawing.Size(
                    642,
                    30);

            this.txtBuscar.TabIndex =
                2;

            this.txtBuscar.TextChanged +=
                new System.EventHandler(
                    this.txtBuscar_TextChanged);

            // flpAccionesSuperiores
            this.flpAccionesSuperiores.AutoSize =
                true;

            this.flpAccionesSuperiores.AutoSizeMode =
                System.Windows.Forms.AutoSizeMode.GrowAndShrink;

            this.flpAccionesSuperiores.Controls.Add(
                this.btnActualizar);

            this.flpAccionesSuperiores.Controls.Add(
                this.btnNuevaAsignacion);

            this.flpAccionesSuperiores.Controls.Add(
                this.btnHistorial);

            this.flpAccionesSuperiores.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.flpAccionesSuperiores.FlowDirection =
                System.Windows.Forms.FlowDirection.LeftToRight;

            this.flpAccionesSuperiores.Location =
                new System.Drawing.Point(
                    658,
                    20);

            this.flpAccionesSuperiores.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.flpAccionesSuperiores.Name =
                "flpAccionesSuperiores";

            this.flpAccionesSuperiores.Size =
                new System.Drawing.Size(
                    394,
                    44);

            this.flpAccionesSuperiores.TabIndex =
                3;

            this.flpAccionesSuperiores.WrapContents =
                false;

            // btnActualizar
            this.btnActualizar.Location =
                new System.Drawing.Point(
                    0,
                    2);

            this.btnActualizar.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    2,
                    12,
                    2);

            this.btnActualizar.Name =
                "btnActualizar";

            this.btnActualizar.Size =
                new System.Drawing.Size(
                    110,
                    40);

            this.btnActualizar.TabIndex =
                0;

            this.btnActualizar.Values.Text =
                "Actualizar";

            this.btnActualizar.Click +=
                new System.EventHandler(
                    this.btnActualizar_Click);

            // btnNuevaAsignacion
            this.btnNuevaAsignacion.Location =
                new System.Drawing.Point(
                    122,
                    2);

            this.btnNuevaAsignacion.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    2,
                    12,
                    2);

            this.btnNuevaAsignacion.Name =
                "btnNuevaAsignacion";

            this.btnNuevaAsignacion.Size =
                new System.Drawing.Size(
                    150,
                    40);

            this.btnNuevaAsignacion.TabIndex =
                1;

            this.btnNuevaAsignacion.Values.Text =
                "Nueva asignación";

            // btnHistorial
            this.btnHistorial.Location =
                new System.Drawing.Point(
                    284,
                    2);

            this.btnHistorial.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    2,
                    0,
                    2);

            this.btnHistorial.Name =
                "btnHistorial";

            this.btnHistorial.Size =
                new System.Drawing.Size(
                    110,
                    40);

            this.btnHistorial.TabIndex =
                2;

            this.btnHistorial.Values.Text =
                "Historial";

            // tlpFiltros
            this.tlpFiltros.ColumnCount =
                1;

            this.tlpFiltros.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    180F));

            this.tlpFiltros.Controls.Add(
                this.lblEstadoFiltro,
                0,
                0);

            this.tlpFiltros.Controls.Add(
                this.cmbEstado,
                0,
                1);

            this.tlpFiltros.Location =
                new System.Drawing.Point(
                    0,
                    72);

            this.tlpFiltros.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    8,
                    0,
                    0);

            this.tlpFiltros.Name =
                "tlpFiltros";

            this.tlpFiltros.RowCount =
                2;

            this.tlpFiltros.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    20F));

            this.tlpFiltros.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    32F));

            this.tlpFiltros.Size =
                new System.Drawing.Size(
                    180,
                    52);

            this.tlpFiltros.TabIndex =
                4;

            // lblEstadoFiltro
            this.lblEstadoFiltro.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblEstadoFiltro.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblEstadoFiltro.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblEstadoFiltro.Location =
                new System.Drawing.Point(
                    0,
                    0);

            this.lblEstadoFiltro.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.lblEstadoFiltro.Name =
                "lblEstadoFiltro";

            this.lblEstadoFiltro.Size =
                new System.Drawing.Size(
                    180,
                    20);

            this.lblEstadoFiltro.TabIndex =
                0;

            this.lblEstadoFiltro.Text =
                "Estado";

            this.lblEstadoFiltro.TextAlign =
                System.Drawing.ContentAlignment.BottomLeft;

            // cmbEstado
            this.cmbEstado.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.cmbEstado.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbEstado.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.cmbEstado.FormattingEnabled =
                true;

            this.cmbEstado.Location =
                new System.Drawing.Point(
                    0,
                    20);

            this.cmbEstado.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.cmbEstado.Name =
                "cmbEstado";

            this.cmbEstado.Size =
                new System.Drawing.Size(
                    180,
                    31);

            this.cmbEstado.TabIndex =
                1;

            this.cmbEstado.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cmbEstado_SelectedIndexChanged);

            // lblError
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
                    24,
                    148);

            this.lblError.Name =
                "lblError";

            this.lblError.Padding =
                new System.Windows.Forms.Padding(
                    8,
                    6,
                    8,
                    6);

            this.lblError.Size =
                new System.Drawing.Size(
                    1052,
                    36);

            this.lblError.Text =
                "Error";

            this.lblError.Visible =
                false;

            // tlpPrincipal
            this.tlpPrincipal.ColumnCount =
                2;

            this.tlpPrincipal.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    68F));

            this.tlpPrincipal.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    32F));

            this.tlpPrincipal.Controls.Add(
                this.pnlTabla,
                0,
                0);

            this.tlpPrincipal.Controls.Add(
                this.pnlDetalle,
                1,
                0);

            this.tlpPrincipal.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.tlpPrincipal.Location =
                new System.Drawing.Point(
                    24,
                    184);

            this.tlpPrincipal.Name =
                "tlpPrincipal";

            this.tlpPrincipal.RowCount =
                1;

            this.tlpPrincipal.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent,
                    100F));

            this.tlpPrincipal.Size =
                new System.Drawing.Size(
                    1052,
                    492);

            this.tlpPrincipal.TabIndex =
                2;

            // pnlTabla
            this.pnlTabla.BackColor =
                System.Drawing.Color.White;

            this.pnlTabla.Controls.Add(
                this.dgvAsignaciones);

            this.pnlTabla.Controls.Add(
                this.pnlEstadoVacio);

            this.pnlTabla.Controls.Add(
                this.lblTituloListado);

            this.pnlTabla.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlTabla.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    0,
                    9,
                    0);

            this.pnlTabla.Name =
                "pnlTabla";

            this.pnlTabla.Padding =
                new System.Windows.Forms.Padding(
                    18);

            this.pnlTabla.TabIndex =
                0;

            // dgvAsignaciones
            this.dgvAsignaciones.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.dgvAsignaciones.Location =
                new System.Drawing.Point(
                    18,
                    54);

            this.dgvAsignaciones.Name =
                "dgvAsignaciones";

            this.dgvAsignaciones.Size =
                new System.Drawing.Size(
                    680,
                    488);

            this.dgvAsignaciones.TabIndex =
                1;

            this.dgvAsignaciones.SelectionChanged +=
                new System.EventHandler(
                    this.dgvAsignaciones_SelectionChanged);

            // pnlEstadoVacio
            this.pnlEstadoVacio.Controls.Add(
                this.lblEstadoVacio);

            this.pnlEstadoVacio.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlEstadoVacio.Location =
                new System.Drawing.Point(
                    18,
                    54);

            this.pnlEstadoVacio.Name =
                "pnlEstadoVacio";

            this.pnlEstadoVacio.Size =
                new System.Drawing.Size(
                    680,
                    488);

            this.pnlEstadoVacio.TabIndex =
                2;

            this.pnlEstadoVacio.Visible =
                false;

            // lblEstadoVacio
            this.lblEstadoVacio.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblEstadoVacio.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.lblEstadoVacio.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblEstadoVacio.Location =
                new System.Drawing.Point(
                    0,
                    0);

            this.lblEstadoVacio.Name =
                "lblEstadoVacio";

            this.lblEstadoVacio.Size =
                new System.Drawing.Size(
                    680,
                    488);

            this.lblEstadoVacio.Text =
                "No se encontraron asignaciones.";

            this.lblEstadoVacio.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // lblTituloListado
            this.lblTituloListado.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.lblTituloListado.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    11F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloListado.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblTituloListado.Location =
                new System.Drawing.Point(
                    18,
                    18);

            this.lblTituloListado.Name =
                "lblTituloListado";

            this.lblTituloListado.Size =
                new System.Drawing.Size(
                    680,
                    36);

            this.lblTituloListado.Text =
                "Asignaciones";

            // pnlDetalle
            this.pnlDetalle.AutoScroll =
                true;

            this.pnlDetalle.BackColor =
                System.Drawing.Color.White;

            this.pnlDetalle.Controls.Add(
                this.flpAcciones);

            this.pnlDetalle.Controls.Add(
                this.txtObservaciones);

            this.pnlDetalle.Controls.Add(
                this.lblObservaciones);

            this.pnlDetalle.Controls.Add(
                this.lblValorEstado);

            this.pnlDetalle.Controls.Add(
                this.lblEstado);

            this.pnlDetalle.Controls.Add(
                this.lblValorFin);

            this.pnlDetalle.Controls.Add(
                this.lblFin);

            this.pnlDetalle.Controls.Add(
                this.lblValorInicio);

            this.pnlDetalle.Controls.Add(
                this.lblInicio);

            this.pnlDetalle.Controls.Add(
                this.lblValorUsuario);

            this.pnlDetalle.Controls.Add(
                this.lblUsuario);

            this.pnlDetalle.Controls.Add(
                this.lblValorTrayecto);

            this.pnlDetalle.Controls.Add(
                this.lblTrayecto);

            this.pnlDetalle.Controls.Add(
                this.lblValorRuta);

            this.pnlDetalle.Controls.Add(
                this.lblRuta);

            this.pnlDetalle.Controls.Add(
                this.lblValorPlaca);

            this.pnlDetalle.Controls.Add(
                this.lblPlaca);

            this.pnlDetalle.Controls.Add(
                this.lblValorAutobus);

            this.pnlDetalle.Controls.Add(
                this.lblAutobus);

            this.pnlDetalle.Controls.Add(
                this.lblValorLicencia);

            this.pnlDetalle.Controls.Add(
                this.lblLicencia);

            this.pnlDetalle.Controls.Add(
                this.lblValorCedula);

            this.pnlDetalle.Controls.Add(
                this.lblCedula);

            this.pnlDetalle.Controls.Add(
                this.lblValorChofer);

            this.pnlDetalle.Controls.Add(
                this.lblChofer);

            this.pnlDetalle.Controls.Add(
                this.lblTituloDetalle);

            this.pnlDetalle.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlDetalle.Margin =
                new System.Windows.Forms.Padding(
                    9,
                    0,
                    0,
                    0);

            this.pnlDetalle.Name =
                "pnlDetalle";

            this.pnlDetalle.Padding =
                new System.Windows.Forms.Padding(
                    20);

            this.pnlDetalle.TabIndex =
                1;

            // lblTituloDetalle
            this.lblTituloDetalle.AutoSize =
                true;

            this.lblTituloDetalle.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    12F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloDetalle.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblTituloDetalle.Location =
                new System.Drawing.Point(
                    20,
                    20);

            this.lblTituloDetalle.Name =
                "lblTituloDetalle";

            this.lblTituloDetalle.Text =
                "Detalle de asignación";

            // lblChofer
            this.lblChofer.AutoSize = true;
            this.lblChofer.Location = new System.Drawing.Point(21, 62);
            this.lblChofer.Name = "lblChofer";
            this.lblChofer.Text = "Chofer";

            // lblValorChofer
            this.lblValorChofer.AutoSize = true;
            this.lblValorChofer.Location = new System.Drawing.Point(21, 82);
            this.lblValorChofer.Name = "lblValorChofer";
            this.lblValorChofer.Text = "—";

            // lblCedula
            this.lblCedula.AutoSize = true;
            this.lblCedula.Location = new System.Drawing.Point(21, 112);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Text = "Cédula";

            // lblValorCedula
            this.lblValorCedula.AutoSize = true;
            this.lblValorCedula.Location = new System.Drawing.Point(21, 132);
            this.lblValorCedula.Name = "lblValorCedula";
            this.lblValorCedula.Text = "—";

            // lblLicencia
            this.lblLicencia.AutoSize = true;
            this.lblLicencia.Location = new System.Drawing.Point(21, 162);
            this.lblLicencia.Name = "lblLicencia";
            this.lblLicencia.Text = "Licencia";

            // lblValorLicencia
            this.lblValorLicencia.AutoSize = true;
            this.lblValorLicencia.Location = new System.Drawing.Point(21, 182);
            this.lblValorLicencia.Name = "lblValorLicencia";
            this.lblValorLicencia.Text = "—";

            // lblAutobus
            this.lblAutobus.AutoSize = true;
            this.lblAutobus.Location = new System.Drawing.Point(21, 212);
            this.lblAutobus.Name = "lblAutobus";
            this.lblAutobus.Text = "Autobús";

            // lblValorAutobus
            this.lblValorAutobus.AutoSize = true;
            this.lblValorAutobus.Location = new System.Drawing.Point(21, 232);
            this.lblValorAutobus.Name = "lblValorAutobus";
            this.lblValorAutobus.Text = "—";

            // lblPlaca
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location = new System.Drawing.Point(21, 262);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Text = "Placa";

            // lblValorPlaca
            this.lblValorPlaca.AutoSize = true;
            this.lblValorPlaca.Location = new System.Drawing.Point(21, 282);
            this.lblValorPlaca.Name = "lblValorPlaca";
            this.lblValorPlaca.Text = "—";

            // lblRuta
            this.lblRuta.AutoSize = true;
            this.lblRuta.Location = new System.Drawing.Point(21, 312);
            this.lblRuta.Name = "lblRuta";
            this.lblRuta.Text = "Ruta";

            // lblValorRuta
            this.lblValorRuta.AutoSize = true;
            this.lblValorRuta.Location = new System.Drawing.Point(21, 332);
            this.lblValorRuta.Name = "lblValorRuta";
            this.lblValorRuta.Text = "—";

            // lblTrayecto
            this.lblTrayecto.AutoSize = true;
            this.lblTrayecto.Location = new System.Drawing.Point(21, 362);
            this.lblTrayecto.Name = "lblTrayecto";
            this.lblTrayecto.Text = "Trayecto";

            // lblValorTrayecto
            this.lblValorTrayecto.AutoSize = true;
            this.lblValorTrayecto.Location = new System.Drawing.Point(21, 382);
            this.lblValorTrayecto.Name = "lblValorTrayecto";
            this.lblValorTrayecto.Text = "—";

            // lblUsuario
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(21, 412);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Text = "Registrada por";

            // lblValorUsuario
            this.lblValorUsuario.AutoSize = true;
            this.lblValorUsuario.Location = new System.Drawing.Point(21, 432);
            this.lblValorUsuario.Name = "lblValorUsuario";
            this.lblValorUsuario.Text = "—";

            // lblInicio
            this.lblInicio.AutoSize = true;
            this.lblInicio.Location = new System.Drawing.Point(21, 462);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Text = "Inicio";

            // lblValorInicio
            this.lblValorInicio.AutoSize = true;
            this.lblValorInicio.Location = new System.Drawing.Point(21, 482);
            this.lblValorInicio.Name = "lblValorInicio";
            this.lblValorInicio.Text = "—";

            // lblFin
            this.lblFin.AutoSize = true;
            this.lblFin.Location = new System.Drawing.Point(21, 512);
            this.lblFin.Name = "lblFin";
            this.lblFin.Text = "Fin";

            // lblValorFin
            this.lblValorFin.AutoSize = true;
            this.lblValorFin.Location = new System.Drawing.Point(21, 532);
            this.lblValorFin.Name = "lblValorFin";
            this.lblValorFin.Text = "—";

            // lblEstado
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(21, 562);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Text = "Estado";

            // lblValorEstado
            this.lblValorEstado.AutoSize = true;
            this.lblValorEstado.Location = new System.Drawing.Point(21, 582);
            this.lblValorEstado.Name = "lblValorEstado";
            this.lblValorEstado.Text = "—";

            // lblObservaciones
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(21, 612);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Text = "Observaciones";

            // txtObservaciones
            this.txtObservaciones.BackColor =
                System.Drawing.Color.White;

            this.txtObservaciones.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.txtObservaciones.Location =
                new System.Drawing.Point(
                    24,
                    636);

            this.txtObservaciones.Multiline =
                true;

            this.txtObservaciones.Name =
                "txtObservaciones";

            this.txtObservaciones.ReadOnly =
                true;

            this.txtObservaciones.Size =
                new System.Drawing.Size(
                    290,
                    60);

            this.txtObservaciones.TabStop =
                false;

            // flpAcciones
            this.flpAcciones.Controls.Add(
                this.btnFinalizar);

            this.flpAcciones.Controls.Add(
                this.btnCancelar);

            this.flpAcciones.Location =
                new System.Drawing.Point(
                    20,
                    712);

            this.flpAcciones.Name =
                "flpAcciones";

            this.flpAcciones.Size =
                new System.Drawing.Size(
                    300,
                    48);

            this.flpAcciones.TabIndex =
                25;

            // btnFinalizar
            this.btnFinalizar.Location =
                new System.Drawing.Point(
                    0,
                    0);

            this.btnFinalizar.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    0,
                    8,
                    0);

            this.btnFinalizar.Name =
                "btnFinalizar";

            this.btnFinalizar.Size =
                new System.Drawing.Size(
                    120,
                    40);

            this.btnFinalizar.TabIndex =
                0;

            this.btnFinalizar.Values.Text =
                "Finalizar";

            // btnCancelar
            this.btnCancelar.Location =
                new System.Drawing.Point(
                    128,
                    0);

            this.btnCancelar.Margin =
                new System.Windows.Forms.Padding(
                    0);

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

            // ucAsignaciones
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.Controls.Add(
                this.tlpPrincipal);

            this.Controls.Add(
                this.lblError);

            this.Controls.Add(
                this.tlpHerramientas);

            this.Name =
                "ucAsignaciones";

            this.Padding =
                new System.Windows.Forms.Padding(
                    24);

            this.Size =
                new System.Drawing.Size(
                    1100,
                    700);

            this.SizeChanged +=
                new System.EventHandler(
                    this.ucAsignaciones_SizeChanged);

            this.tlpHerramientas.ResumeLayout(false);
            this.tlpFiltros.ResumeLayout(false);
            this.tlpFiltros.PerformLayout();
            this.flpAccionesSuperiores.ResumeLayout(false);

            this.tlpPrincipal.ResumeLayout(false);

            this.pnlTabla.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAsignaciones)).EndInit();

            this.pnlEstadoVacio.ResumeLayout(false);

            this.pnlDetalle.ResumeLayout(false);
            this.pnlDetalle.PerformLayout();

            this.flpAcciones.ResumeLayout(false);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel tlpHerramientas;
        private System.Windows.Forms.TableLayoutPanel tlpFiltros;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblEstadoFiltro;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.FlowLayoutPanel flpAccionesSuperiores;
        private Krypton.Toolkit.KryptonButton btnActualizar;
        private Krypton.Toolkit.KryptonButton btnNuevaAsignacion;
        private Krypton.Toolkit.KryptonButton btnHistorial;

        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;

        private System.Windows.Forms.Panel pnlTabla;
        private System.Windows.Forms.Label lblTituloListado;
        private System.Windows.Forms.DataGridView dgvAsignaciones;
        private System.Windows.Forms.Panel pnlEstadoVacio;
        private System.Windows.Forms.Label lblEstadoVacio;

        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.Label lblTituloDetalle;

        private System.Windows.Forms.Label lblChofer;
        private System.Windows.Forms.Label lblValorChofer;

        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblValorCedula;

        private System.Windows.Forms.Label lblLicencia;
        private System.Windows.Forms.Label lblValorLicencia;

        private System.Windows.Forms.Label lblAutobus;
        private System.Windows.Forms.Label lblValorAutobus;

        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.Label lblValorPlaca;

        private System.Windows.Forms.Label lblRuta;
        private System.Windows.Forms.Label lblValorRuta;

        private System.Windows.Forms.Label lblTrayecto;
        private System.Windows.Forms.Label lblValorTrayecto;

        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblValorUsuario;

        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.Label lblValorInicio;

        private System.Windows.Forms.Label lblFin;
        private System.Windows.Forms.Label lblValorFin;

        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblValorEstado;

        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;

        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private Krypton.Toolkit.KryptonButton btnFinalizar;
        private Krypton.Toolkit.KryptonButton btnCancelar;
    }
}