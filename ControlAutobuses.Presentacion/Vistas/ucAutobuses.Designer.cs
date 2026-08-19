namespace ControlAutobuses.Presentacion.Vistas
{
    partial class ucAutobuses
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
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.flpAccionesSuperiores = new System.Windows.Forms.FlowLayoutPanel();
            this.btnActualizar = new Krypton.Toolkit.KryptonButton();
            this.btnNuevoAutobus = new Krypton.Toolkit.KryptonButton();
            this.tlpFiltros = new System.Windows.Forms.TableLayoutPanel();
            this.lblEstadoOperativoFiltro = new System.Windows.Forms.Label();
            this.cmbEstadoOperativo = new System.Windows.Forms.ComboBox();
            this.lblEstadoAdministrativoFiltro = new System.Windows.Forms.Label();
            this.cmbEstadoAdministrativo = new System.Windows.Forms.ComboBox();

            this.lblError = new System.Windows.Forms.Label();

            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();

            this.pnlTabla = new System.Windows.Forms.Panel();
            this.dgvAutobuses = new System.Windows.Forms.DataGridView();
            this.pnlEstadoVacio = new System.Windows.Forms.Panel();
            this.lblEstadoVacio = new System.Windows.Forms.Label();
            this.lblTituloListado = new System.Windows.Forms.Label();

            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.lblTituloDetalle = new System.Windows.Forms.Label();

            this.lblMarca = new System.Windows.Forms.Label();
            this.lblValorMarca = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.lblValorModelo = new System.Windows.Forms.Label();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.lblValorPlaca = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.lblValorColor = new System.Windows.Forms.Label();
            this.lblAnio = new System.Windows.Forms.Label();
            this.lblValorAnio = new System.Windows.Forms.Label();
            this.lblChasis = new System.Windows.Forms.Label();
            this.lblValorChasis = new System.Windows.Forms.Label();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblValorCapacidad = new System.Windows.Forms.Label();
            this.lblAdquisicion = new System.Windows.Forms.Label();
            this.lblValorAdquisicion = new System.Windows.Forms.Label();
            this.lblKilometraje = new System.Windows.Forms.Label();
            this.lblValorKilometraje = new System.Windows.Forms.Label();
            this.lblEstadoOperativo = new System.Windows.Forms.Label();
            this.lblValorEstadoOperativo = new System.Windows.Forms.Label();
            this.lblEstadoAdministrativo = new System.Windows.Forms.Label();
            this.lblValorEstadoAdministrativo = new System.Windows.Forms.Label();

            this.flpAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEditar = new Krypton.Toolkit.KryptonButton();
            this.btnEstadoOperativo = new Krypton.Toolkit.KryptonButton();
            this.btnCambiarEstadoActivo = new Krypton.Toolkit.KryptonButton();

            this.tlpHerramientas.SuspendLayout();
            this.flpAccionesSuperiores.SuspendLayout();
            this.tlpFiltros.SuspendLayout();
            this.tlpPrincipal.SuspendLayout();
            this.pnlTabla.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAutobuses)).BeginInit();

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
                    774,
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
                    774,
                    30);

            this.txtBuscar.TabIndex =
                1;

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
                this.btnNuevoAutobus);

            this.flpAccionesSuperiores.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.flpAccionesSuperiores.FlowDirection =
                System.Windows.Forms.FlowDirection.LeftToRight;

            this.flpAccionesSuperiores.Location =
                new System.Drawing.Point(
                    790,
                    20);

            this.flpAccionesSuperiores.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.flpAccionesSuperiores.Name =
                "flpAccionesSuperiores";

            this.flpAccionesSuperiores.Size =
                new System.Drawing.Size(
                    262,
                    44);

            this.flpAccionesSuperiores.TabIndex =
                2;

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

            // btnNuevoAutobus
            this.btnNuevoAutobus.Location =
                new System.Drawing.Point(
                    122,
                    2);

            this.btnNuevoAutobus.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    2,
                    0,
                    2);

            this.btnNuevoAutobus.Name =
                "btnNuevoAutobus";

            this.btnNuevoAutobus.Size =
                new System.Drawing.Size(
                    140,
                    40);

            this.btnNuevoAutobus.TabIndex =
                1;

            this.btnNuevoAutobus.Values.Text =
                "Nuevo autobús";

            // tlpFiltros
            this.tlpFiltros.ColumnCount =
                2;

            this.tlpFiltros.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    196F));

            this.tlpFiltros.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Absolute,
                    180F));

            this.tlpFiltros.Controls.Add(
                this.lblEstadoOperativoFiltro,
                0,
                0);

            this.tlpFiltros.Controls.Add(
                this.lblEstadoAdministrativoFiltro,
                1,
                0);

            this.tlpFiltros.Controls.Add(
                this.cmbEstadoOperativo,
                0,
                1);

            this.tlpFiltros.Controls.Add(
                this.cmbEstadoAdministrativo,
                1,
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
                    376,
                    52);

            this.tlpFiltros.TabIndex =
                3;

            // lblEstadoOperativoFiltro
            this.lblEstadoOperativoFiltro.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblEstadoOperativoFiltro.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblEstadoOperativoFiltro.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblEstadoOperativoFiltro.Location =
                new System.Drawing.Point(
                    0,
                    0);

            this.lblEstadoOperativoFiltro.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    0,
                    16,
                    0);

            this.lblEstadoOperativoFiltro.Name =
                "lblEstadoOperativoFiltro";

            this.lblEstadoOperativoFiltro.Size =
                new System.Drawing.Size(
                    180,
                    20);

            this.lblEstadoOperativoFiltro.TabIndex =
                0;

            this.lblEstadoOperativoFiltro.Text =
                "Estado operativo";

            this.lblEstadoOperativoFiltro.TextAlign =
                System.Drawing.ContentAlignment.BottomLeft;

            // cmbEstadoOperativo
            this.cmbEstadoOperativo.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.cmbEstadoOperativo.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbEstadoOperativo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.cmbEstadoOperativo.FormattingEnabled =
                true;

            this.cmbEstadoOperativo.Location =
                new System.Drawing.Point(
                    0,
                    20);

            this.cmbEstadoOperativo.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    0,
                    16,
                    0);

            this.cmbEstadoOperativo.Name =
                "cmbEstadoOperativo";

            this.cmbEstadoOperativo.Size =
                new System.Drawing.Size(
                    180,
                    31);

            this.cmbEstadoOperativo.TabIndex =
                1;

            this.cmbEstadoOperativo.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cmbEstadoOperativo_SelectedIndexChanged);

            // lblEstadoAdministrativoFiltro
            this.lblEstadoAdministrativoFiltro.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblEstadoAdministrativoFiltro.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblEstadoAdministrativoFiltro.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblEstadoAdministrativoFiltro.Location =
                new System.Drawing.Point(
                    196,
                    0);

            this.lblEstadoAdministrativoFiltro.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.lblEstadoAdministrativoFiltro.Name =
                "lblEstadoAdministrativoFiltro";

            this.lblEstadoAdministrativoFiltro.Size =
                new System.Drawing.Size(
                    180,
                    20);

            this.lblEstadoAdministrativoFiltro.TabIndex =
                2;

            this.lblEstadoAdministrativoFiltro.Text =
                "Estado administrativo";

            this.lblEstadoAdministrativoFiltro.TextAlign =
                System.Drawing.ContentAlignment.BottomLeft;

            // cmbEstadoAdministrativo
            this.cmbEstadoAdministrativo.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.cmbEstadoAdministrativo.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbEstadoAdministrativo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.cmbEstadoAdministrativo.FormattingEnabled =
                true;

            this.cmbEstadoAdministrativo.Location =
                new System.Drawing.Point(
                    196,
                    20);

            this.cmbEstadoAdministrativo.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.cmbEstadoAdministrativo.Name =
                "cmbEstadoAdministrativo";

            this.cmbEstadoAdministrativo.Size =
                new System.Drawing.Size(
                    180,
                    31);

            this.cmbEstadoAdministrativo.TabIndex =
                3;

            this.cmbEstadoAdministrativo.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cmbEstadoAdministrativo_SelectedIndexChanged);

            // lblError
            this.lblError.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblError.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor =
                System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblError.Location =
                new System.Drawing.Point(24, 148);
            this.lblError.Name = "lblError";
            this.lblError.Padding =
                new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblError.Size =
                new System.Drawing.Size(1052, 36);
            this.lblError.Text = "Error";
            this.lblError.Visible = false;

            // tlpPrincipal
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    68F));
            this.tlpPrincipal.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    32F));
            this.tlpPrincipal.Controls.Add(
                this.pnlTabla, 0, 0);
            this.tlpPrincipal.Controls.Add(
                this.pnlDetalle, 1, 0);
            this.tlpPrincipal.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location =
                new System.Drawing.Point(24, 184);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 1;
            this.tlpPrincipal.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent,
                    100F));
            this.tlpPrincipal.Size =
                new System.Drawing.Size(1052, 492);
            this.tlpPrincipal.TabIndex = 2;

            // pnlTabla
            this.pnlTabla.BackColor =
                System.Drawing.Color.White;
            this.pnlTabla.Controls.Add(this.dgvAutobuses);
            this.pnlTabla.Controls.Add(this.pnlEstadoVacio);
            this.pnlTabla.Controls.Add(this.lblTituloListado);
            this.pnlTabla.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlTabla.Margin =
                new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.pnlTabla.Name = "pnlTabla";
            this.pnlTabla.Padding =
                new System.Windows.Forms.Padding(18);
            this.pnlTabla.TabIndex = 0;

            // dgvAutobuses
            this.dgvAutobuses.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.dgvAutobuses.Location =
                new System.Drawing.Point(18, 54);
            this.dgvAutobuses.Name = "dgvAutobuses";
            this.dgvAutobuses.Size =
                new System.Drawing.Size(680, 488);
            this.dgvAutobuses.TabIndex = 1;
            this.dgvAutobuses.SelectionChanged +=
                new System.EventHandler(
                    this.dgvAutobuses_SelectionChanged);

            // pnlEstadoVacio
            this.pnlEstadoVacio.Controls.Add(
                this.lblEstadoVacio);
            this.pnlEstadoVacio.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlEstadoVacio.Location =
                new System.Drawing.Point(18, 54);
            this.pnlEstadoVacio.Name =
                "pnlEstadoVacio";
            this.pnlEstadoVacio.Size =
                new System.Drawing.Size(680, 488);
            this.pnlEstadoVacio.TabIndex = 2;
            this.pnlEstadoVacio.Visible = false;

            // lblEstadoVacio
            this.lblEstadoVacio.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lblEstadoVacio.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblEstadoVacio.ForeColor =
                System.Drawing.Color.FromArgb(123, 146, 166);
            this.lblEstadoVacio.Name =
                "lblEstadoVacio";
            this.lblEstadoVacio.Text =
                "No se encontraron autobuses.";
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
                System.Drawing.Color.FromArgb(13, 13, 13);
            this.lblTituloListado.Location =
                new System.Drawing.Point(18, 18);
            this.lblTituloListado.Name =
                "lblTituloListado";
            this.lblTituloListado.Size =
                new System.Drawing.Size(680, 36);
            this.lblTituloListado.Text =
                "Autobuses";

            // pnlDetalle
            this.pnlDetalle.AutoScroll = true;
            this.pnlDetalle.BackColor =
                System.Drawing.Color.White;

            this.pnlDetalle.Controls.Add(
                this.flpAcciones);

            this.pnlDetalle.Controls.Add(
                this.lblValorEstadoAdministrativo);
            this.pnlDetalle.Controls.Add(
                this.lblEstadoAdministrativo);

            this.pnlDetalle.Controls.Add(
                this.lblValorEstadoOperativo);
            this.pnlDetalle.Controls.Add(
                this.lblEstadoOperativo);

            this.pnlDetalle.Controls.Add(
                this.lblValorKilometraje);
            this.pnlDetalle.Controls.Add(
                this.lblKilometraje);

            this.pnlDetalle.Controls.Add(
                this.lblValorAdquisicion);
            this.pnlDetalle.Controls.Add(
                this.lblAdquisicion);

            this.pnlDetalle.Controls.Add(
                this.lblValorCapacidad);
            this.pnlDetalle.Controls.Add(
                this.lblCapacidad);

            this.pnlDetalle.Controls.Add(
                this.lblValorChasis);
            this.pnlDetalle.Controls.Add(
                this.lblChasis);

            this.pnlDetalle.Controls.Add(
                this.lblValorAnio);
            this.pnlDetalle.Controls.Add(
                this.lblAnio);

            this.pnlDetalle.Controls.Add(
                this.lblValorColor);
            this.pnlDetalle.Controls.Add(
                this.lblColor);

            this.pnlDetalle.Controls.Add(
                this.lblValorPlaca);
            this.pnlDetalle.Controls.Add(
                this.lblPlaca);

            this.pnlDetalle.Controls.Add(
                this.lblValorModelo);
            this.pnlDetalle.Controls.Add(
                this.lblModelo);

            this.pnlDetalle.Controls.Add(
                this.lblValorMarca);
            this.pnlDetalle.Controls.Add(
                this.lblMarca);

            this.pnlDetalle.Controls.Add(
                this.lblTituloDetalle);

            this.pnlDetalle.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlDetalle.Margin =
                new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Padding =
                new System.Windows.Forms.Padding(20);
            this.pnlDetalle.TabIndex = 1;

            // lblTituloDetalle
            this.lblTituloDetalle.AutoSize = true;
            this.lblTituloDetalle.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    12F,
                    System.Drawing.FontStyle.Bold);
            this.lblTituloDetalle.ForeColor =
                System.Drawing.Color.FromArgb(13, 13, 13);
            this.lblTituloDetalle.Location =
                new System.Drawing.Point(20, 20);
            this.lblTituloDetalle.Name =
                "lblTituloDetalle";
            this.lblTituloDetalle.Text =
                "Detalle del autobús";

            // Marca
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location =
                new System.Drawing.Point(21, 62);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Text = "Marca";

            this.lblValorMarca.AutoSize = true;
            this.lblValorMarca.Location =
                new System.Drawing.Point(21, 82);
            this.lblValorMarca.Name =
                "lblValorMarca";
            this.lblValorMarca.Text = "—";

            // Modelo
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location =
                new System.Drawing.Point(21, 112);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Text = "Modelo";

            this.lblValorModelo.AutoSize = true;
            this.lblValorModelo.Location =
                new System.Drawing.Point(21, 132);
            this.lblValorModelo.Name =
                "lblValorModelo";
            this.lblValorModelo.Text = "—";

            // Placa
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location =
                new System.Drawing.Point(21, 162);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Text = "Placa";

            this.lblValorPlaca.AutoSize = true;
            this.lblValorPlaca.Location =
                new System.Drawing.Point(21, 182);
            this.lblValorPlaca.Name =
                "lblValorPlaca";
            this.lblValorPlaca.Text = "—";

            // Color
            this.lblColor.AutoSize = true;
            this.lblColor.Location =
                new System.Drawing.Point(21, 212);
            this.lblColor.Name = "lblColor";
            this.lblColor.Text = "Color";

            this.lblValorColor.AutoSize = true;
            this.lblValorColor.Location =
                new System.Drawing.Point(21, 232);
            this.lblValorColor.Name =
                "lblValorColor";
            this.lblValorColor.Text = "—";

            // Año
            this.lblAnio.AutoSize = true;
            this.lblAnio.Location =
                new System.Drawing.Point(21, 262);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Text = "Año";

            this.lblValorAnio.AutoSize = true;
            this.lblValorAnio.Location =
                new System.Drawing.Point(21, 282);
            this.lblValorAnio.Name =
                "lblValorAnio";
            this.lblValorAnio.Text = "—";

            // Chasis
            this.lblChasis.AutoSize = true;
            this.lblChasis.Location =
                new System.Drawing.Point(21, 312);
            this.lblChasis.Name = "lblChasis";
            this.lblChasis.Text =
                "Número de chasis";

            this.lblValorChasis.AutoSize = true;
            this.lblValorChasis.Location =
                new System.Drawing.Point(21, 332);
            this.lblValorChasis.Name =
                "lblValorChasis";
            this.lblValorChasis.Text = "—";

            // Capacidad
            this.lblCapacidad.AutoSize = true;
            this.lblCapacidad.Location =
                new System.Drawing.Point(21, 362);
            this.lblCapacidad.Name =
                "lblCapacidad";
            this.lblCapacidad.Text =
                "Capacidad";

            this.lblValorCapacidad.AutoSize = true;
            this.lblValorCapacidad.Location =
                new System.Drawing.Point(21, 382);
            this.lblValorCapacidad.Name =
                "lblValorCapacidad";
            this.lblValorCapacidad.Text = "—";

            // Adquisición
            this.lblAdquisicion.AutoSize = true;
            this.lblAdquisicion.Location =
                new System.Drawing.Point(21, 412);
            this.lblAdquisicion.Name =
                "lblAdquisicion";
            this.lblAdquisicion.Text =
                "Fecha de adquisición";

            this.lblValorAdquisicion.AutoSize = true;
            this.lblValorAdquisicion.Location =
                new System.Drawing.Point(21, 432);
            this.lblValorAdquisicion.Name =
                "lblValorAdquisicion";
            this.lblValorAdquisicion.Text = "—";

            // Kilometraje
            this.lblKilometraje.AutoSize = true;
            this.lblKilometraje.Location =
                new System.Drawing.Point(21, 462);
            this.lblKilometraje.Name =
                "lblKilometraje";
            this.lblKilometraje.Text =
                "Kilometraje";

            this.lblValorKilometraje.AutoSize = true;
            this.lblValorKilometraje.Location =
                new System.Drawing.Point(21, 482);
            this.lblValorKilometraje.Name =
                "lblValorKilometraje";
            this.lblValorKilometraje.Text = "—";

            // Estado operativo
            this.lblEstadoOperativo.AutoSize = true;
            this.lblEstadoOperativo.Location =
                new System.Drawing.Point(21, 512);
            this.lblEstadoOperativo.Name =
                "lblEstadoOperativo";
            this.lblEstadoOperativo.Text =
                "Estado operativo";

            this.lblValorEstadoOperativo.AutoSize = true;
            this.lblValorEstadoOperativo.Location =
                new System.Drawing.Point(21, 532);
            this.lblValorEstadoOperativo.Name =
                "lblValorEstadoOperativo";
            this.lblValorEstadoOperativo.Text = "—";

            // Estado administrativo
            this.lblEstadoAdministrativo.AutoSize = true;
            this.lblEstadoAdministrativo.Location =
                new System.Drawing.Point(21, 562);
            this.lblEstadoAdministrativo.Name =
                "lblEstadoAdministrativo";
            this.lblEstadoAdministrativo.Text =
                "Estado administrativo";

            this.lblValorEstadoAdministrativo.AutoSize = true;
            this.lblValorEstadoAdministrativo.Location =
                new System.Drawing.Point(21, 582);
            this.lblValorEstadoAdministrativo.Name =
                "lblValorEstadoAdministrativo";
            this.lblValorEstadoAdministrativo.Text = "—";

            // flpAcciones
            this.flpAcciones.Controls.Add(this.btnEditar);
            this.flpAcciones.Controls.Add(this.btnEstadoOperativo);
            this.flpAcciones.Controls.Add(this.btnCambiarEstadoActivo);
            this.flpAcciones.Location =
                new System.Drawing.Point(20, 626);
            this.flpAcciones.Name =
                "flpAcciones";
            this.flpAcciones.Size =
                new System.Drawing.Size(310, 96);
            this.flpAcciones.TabIndex = 23;
            this.flpAcciones.WrapContents = true;

            // btnEditar
            this.btnEditar.Location =
                new System.Drawing.Point(0, 0);
            this.btnEditar.Margin =
                new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size =
                new System.Drawing.Size(100, 40);
            this.btnEditar.TabIndex = 0;
            this.btnEditar.Values.Text = "Editar";

            // btnEstadoOperativo
            this.btnEstadoOperativo.Location =
                new System.Drawing.Point(108, 0);
            this.btnEstadoOperativo.Margin =
                new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.btnEstadoOperativo.Name =
                "btnEstadoOperativo";
            this.btnEstadoOperativo.Size =
                new System.Drawing.Size(165, 40);
            this.btnEstadoOperativo.TabIndex = 1;
            this.btnEstadoOperativo.Values.Text =
                "Estado operativo";

            // btnCambiarEstadoActivo
            this.btnCambiarEstadoActivo.Location =
                new System.Drawing.Point(0, 48);
            this.btnCambiarEstadoActivo.Margin =
                new System.Windows.Forms.Padding(0);
            this.btnCambiarEstadoActivo.Name =
                "btnCambiarEstadoActivo";
            this.btnCambiarEstadoActivo.Size =
                new System.Drawing.Size(140, 40);
            this.btnCambiarEstadoActivo.TabIndex = 2;
            this.btnCambiarEstadoActivo.Values.Text =
                "Cambiar estado";
            this.btnCambiarEstadoActivo.Click +=
                new System.EventHandler(
                    this.btnCambiarEstadoActivo_Click);

            // ucAutobuses
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor =
                System.Drawing.Color.FromArgb(242, 242, 242);
            this.Controls.Add(this.tlpPrincipal);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.tlpHerramientas);
            this.Name = "ucAutobuses";
            this.Padding =
                new System.Windows.Forms.Padding(24);
            this.Size =
                new System.Drawing.Size(1100, 700);
            this.SizeChanged +=
                new System.EventHandler(
                    this.ucAutobuses_SizeChanged);

            this.tlpHerramientas.ResumeLayout(false);
            this.flpAccionesSuperiores.ResumeLayout(false);
            this.tlpFiltros.ResumeLayout(false);
            this.tlpFiltros.PerformLayout();

            this.tlpPrincipal.ResumeLayout(false);
            this.pnlTabla.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAutobuses)).EndInit();

            this.pnlEstadoVacio.ResumeLayout(false);
            this.pnlDetalle.ResumeLayout(false);
            this.pnlDetalle.PerformLayout();
            this.flpAcciones.ResumeLayout(false);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel tlpHerramientas;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.FlowLayoutPanel flpAccionesSuperiores;
        private Krypton.Toolkit.KryptonButton btnActualizar;
        private Krypton.Toolkit.KryptonButton btnNuevoAutobus;
        private System.Windows.Forms.TableLayoutPanel tlpFiltros;
        private System.Windows.Forms.Label lblEstadoOperativoFiltro;
        private System.Windows.Forms.ComboBox cmbEstadoOperativo;
        private System.Windows.Forms.Label lblEstadoAdministrativoFiltro;
        private System.Windows.Forms.ComboBox cmbEstadoAdministrativo;

        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;

        private System.Windows.Forms.Panel pnlTabla;
        private System.Windows.Forms.Label lblTituloListado;
        private System.Windows.Forms.DataGridView dgvAutobuses;
        private System.Windows.Forms.Panel pnlEstadoVacio;
        private System.Windows.Forms.Label lblEstadoVacio;

        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.Label lblTituloDetalle;

        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblValorMarca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblValorModelo;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.Label lblValorPlaca;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Label lblValorColor;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.Label lblValorAnio;
        private System.Windows.Forms.Label lblChasis;
        private System.Windows.Forms.Label lblValorChasis;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.Label lblValorCapacidad;
        private System.Windows.Forms.Label lblAdquisicion;
        private System.Windows.Forms.Label lblValorAdquisicion;
        private System.Windows.Forms.Label lblKilometraje;
        private System.Windows.Forms.Label lblValorKilometraje;
        private System.Windows.Forms.Label lblEstadoOperativo;
        private System.Windows.Forms.Label lblValorEstadoOperativo;
        private System.Windows.Forms.Label lblEstadoAdministrativo;
        private System.Windows.Forms.Label lblValorEstadoAdministrativo;

        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private Krypton.Toolkit.KryptonButton btnEditar;
        private Krypton.Toolkit.KryptonButton btnEstadoOperativo;
        private Krypton.Toolkit.KryptonButton btnCambiarEstadoActivo;
    }
}