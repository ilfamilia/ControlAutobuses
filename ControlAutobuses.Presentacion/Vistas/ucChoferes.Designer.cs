namespace ControlAutobuses.Presentacion.Vistas
{
    partial class ucChoferes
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
            this.btnActualizar = new Krypton.Toolkit.KryptonButton();
            this.btnNuevoChofer = new Krypton.Toolkit.KryptonButton();
            this.lblError = new System.Windows.Forms.Label();
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTabla = new System.Windows.Forms.Panel();
            this.dgvChoferes = new System.Windows.Forms.DataGridView();
            this.pnlEstadoVacio = new System.Windows.Forms.Panel();
            this.lblEstadoVacio = new System.Windows.Forms.Label();
            this.lblTituloListado = new System.Windows.Forms.Label();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.flpAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEditar = new Krypton.Toolkit.KryptonButton();
            this.btnCambiarEstado = new Krypton.Toolkit.KryptonButton();
            this.lblTituloDetalle = new System.Windows.Forms.Label();
            this.lblNombres = new System.Windows.Forms.Label();
            this.lblValorNombres = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblValorApellidos = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblValorCedula = new System.Windows.Forms.Label();
            this.lblNacimiento = new System.Windows.Forms.Label();
            this.lblValorNacimiento = new System.Windows.Forms.Label();
            this.lblLicencia = new System.Windows.Forms.Label();
            this.lblValorLicencia = new System.Windows.Forms.Label();
            this.lblVencimiento = new System.Windows.Forms.Label();
            this.lblValorVencimiento = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblValorTelefono = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.lblValorDireccion = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblValorEstado = new System.Windows.Forms.Label();

            this.tlpHerramientas.SuspendLayout();
            this.tlpFiltros.SuspendLayout();
            this.flpAccionesSuperiores.SuspendLayout();
            this.tlpPrincipal.SuspendLayout();
            this.pnlTabla.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvChoferes)).BeginInit();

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
                    779,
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
                    779,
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
                this.btnNuevoChofer);

            this.flpAccionesSuperiores.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.flpAccionesSuperiores.FlowDirection =
                System.Windows.Forms.FlowDirection.LeftToRight;

            this.flpAccionesSuperiores.Location =
                new System.Drawing.Point(
                    795,
                    20);

            this.flpAccionesSuperiores.Margin =
                new System.Windows.Forms.Padding(
                    0);

            this.flpAccionesSuperiores.Name =
                "flpAccionesSuperiores";

            this.flpAccionesSuperiores.Size =
                new System.Drawing.Size(
                    257,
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

            // btnNuevoChofer
            this.btnNuevoChofer.Location =
                new System.Drawing.Point(
                    122,
                    2);

            this.btnNuevoChofer.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    2,
                    0,
                    2);

            this.btnNuevoChofer.Name =
                "btnNuevoChofer";

            this.btnNuevoChofer.Size =
                new System.Drawing.Size(
                    135,
                    40);

            this.btnNuevoChofer.TabIndex =
                1;

            this.btnNuevoChofer.Values.Text =
                "Nuevo chofer";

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
                3;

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
            this.tlpPrincipal.Controls.Add(this.pnlTabla, 0, 0);
            this.tlpPrincipal.Controls.Add(this.pnlDetalle, 1, 0);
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
            this.pnlTabla.Controls.Add(this.dgvChoferes);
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

            // dgvChoferes
            this.dgvChoferes.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.dgvChoferes.Location =
                new System.Drawing.Point(18, 54);
            this.dgvChoferes.Name = "dgvChoferes";
            this.dgvChoferes.Size =
                new System.Drawing.Size(680, 488);
            this.dgvChoferes.TabIndex = 1;
            this.dgvChoferes.SelectionChanged +=
                new System.EventHandler(
                    this.dgvChoferes_SelectionChanged);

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
                "No se encontraron choferes.";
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
                "Choferes";

            // pnlDetalle
            this.pnlDetalle.AutoScroll = true;
            this.pnlDetalle.BackColor =
                System.Drawing.Color.White;
            this.pnlDetalle.Controls.Add(this.flpAcciones);
            this.pnlDetalle.Controls.Add(this.lblValorEstado);
            this.pnlDetalle.Controls.Add(this.lblEstado);
            this.pnlDetalle.Controls.Add(this.lblValorDireccion);
            this.pnlDetalle.Controls.Add(this.lblDireccion);
            this.pnlDetalle.Controls.Add(this.lblValorTelefono);
            this.pnlDetalle.Controls.Add(this.lblTelefono);
            this.pnlDetalle.Controls.Add(this.lblValorVencimiento);
            this.pnlDetalle.Controls.Add(this.lblVencimiento);
            this.pnlDetalle.Controls.Add(this.lblValorLicencia);
            this.pnlDetalle.Controls.Add(this.lblLicencia);
            this.pnlDetalle.Controls.Add(this.lblValorNacimiento);
            this.pnlDetalle.Controls.Add(this.lblNacimiento);
            this.pnlDetalle.Controls.Add(this.lblValorCedula);
            this.pnlDetalle.Controls.Add(this.lblCedula);
            this.pnlDetalle.Controls.Add(this.lblValorApellidos);
            this.pnlDetalle.Controls.Add(this.lblApellidos);
            this.pnlDetalle.Controls.Add(this.lblValorNombres);
            this.pnlDetalle.Controls.Add(this.lblNombres);
            this.pnlDetalle.Controls.Add(this.lblTituloDetalle);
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
                "Detalle del chofer";

            // Nombres
            this.lblNombres.AutoSize = true;
            this.lblNombres.Location =
                new System.Drawing.Point(21, 62);
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.Text = "Nombres";

            this.lblValorNombres.AutoSize = true;
            this.lblValorNombres.Location =
                new System.Drawing.Point(21, 82);
            this.lblValorNombres.Name =
                "lblValorNombres";
            this.lblValorNombres.Text = "—";

            // Apellidos
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Location =
                new System.Drawing.Point(21, 112);
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.Text = "Apellidos";

            this.lblValorApellidos.AutoSize = true;
            this.lblValorApellidos.Location =
                new System.Drawing.Point(21, 132);
            this.lblValorApellidos.Name =
                "lblValorApellidos";
            this.lblValorApellidos.Text = "—";

            // Cédula
            this.lblCedula.AutoSize = true;
            this.lblCedula.Location =
                new System.Drawing.Point(21, 162);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Text = "Cédula";

            this.lblValorCedula.AutoSize = true;
            this.lblValorCedula.Location =
                new System.Drawing.Point(21, 182);
            this.lblValorCedula.Name =
                "lblValorCedula";
            this.lblValorCedula.Text = "—";

            // Nacimiento
            this.lblNacimiento.AutoSize = true;
            this.lblNacimiento.Location =
                new System.Drawing.Point(21, 212);
            this.lblNacimiento.Name =
                "lblNacimiento";
            this.lblNacimiento.Text =
                "Fecha de nacimiento";

            this.lblValorNacimiento.AutoSize = true;
            this.lblValorNacimiento.Location =
                new System.Drawing.Point(21, 232);
            this.lblValorNacimiento.Name =
                "lblValorNacimiento";
            this.lblValorNacimiento.Text = "—";

            // Licencia
            this.lblLicencia.AutoSize = true;
            this.lblLicencia.Location =
                new System.Drawing.Point(21, 262);
            this.lblLicencia.Name = "lblLicencia";
            this.lblLicencia.Text =
                "Número de licencia";

            this.lblValorLicencia.AutoSize = true;
            this.lblValorLicencia.Location =
                new System.Drawing.Point(21, 282);
            this.lblValorLicencia.Name =
                "lblValorLicencia";
            this.lblValorLicencia.Text = "—";

            // Vencimiento
            this.lblVencimiento.AutoSize = true;
            this.lblVencimiento.Location =
                new System.Drawing.Point(21, 312);
            this.lblVencimiento.Name =
                "lblVencimiento";
            this.lblVencimiento.Text =
                "Vencimiento de licencia";

            this.lblValorVencimiento.AutoSize = true;
            this.lblValorVencimiento.Location =
                new System.Drawing.Point(21, 332);
            this.lblValorVencimiento.Name =
                "lblValorVencimiento";
            this.lblValorVencimiento.Text = "—";

            // Teléfono
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location =
                new System.Drawing.Point(21, 362);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Text = "Teléfono";

            this.lblValorTelefono.AutoSize = true;
            this.lblValorTelefono.Location =
                new System.Drawing.Point(21, 382);
            this.lblValorTelefono.Name =
                "lblValorTelefono";
            this.lblValorTelefono.Text = "—";

            // Dirección
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location =
                new System.Drawing.Point(21, 412);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Text = "Dirección";

            this.lblValorDireccion.Location =
                new System.Drawing.Point(21, 432);
            this.lblValorDireccion.Name =
                "lblValorDireccion";
            this.lblValorDireccion.Size =
                new System.Drawing.Size(285, 54);
            this.lblValorDireccion.Text = "—";

            // Estado
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location =
                new System.Drawing.Point(21, 500);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Text = "Estado";

            this.lblValorEstado.AutoSize = true;
            this.lblValorEstado.Location =
                new System.Drawing.Point(21, 520);
            this.lblValorEstado.Name =
                "lblValorEstado";
            this.lblValorEstado.Text = "—";

            // flpAcciones
            this.flpAcciones.Controls.Add(this.btnEditar);
            this.flpAcciones.Controls.Add(this.btnCambiarEstado);
            this.flpAcciones.Location =
                new System.Drawing.Point(20, 566);
            this.flpAcciones.Name =
                "flpAcciones";
            this.flpAcciones.Size =
                new System.Drawing.Size(310, 48);
            this.flpAcciones.TabIndex = 19;

            // btnEditar
            this.btnEditar.Location =
                new System.Drawing.Point(0, 0);
            this.btnEditar.Margin =
                new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size =
                new System.Drawing.Size(105, 40);
            this.btnEditar.TabIndex = 0;
            this.btnEditar.Values.Text = "Editar";

            // btnCambiarEstado
            this.btnCambiarEstado.Location =
                new System.Drawing.Point(113, 0);
            this.btnCambiarEstado.Margin =
                new System.Windows.Forms.Padding(0);
            this.btnCambiarEstado.Name =
                "btnCambiarEstado";
            this.btnCambiarEstado.Size =
                new System.Drawing.Size(135, 40);
            this.btnCambiarEstado.TabIndex = 1;
            this.btnCambiarEstado.Values.Text =
                "Cambiar estado";
            this.btnCambiarEstado.Click +=
                new System.EventHandler(
                    this.btnCambiarEstado_Click);

            // ucChoferes
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor =
                System.Drawing.Color.FromArgb(242, 242, 242);
            this.Controls.Add(this.tlpPrincipal);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.tlpHerramientas);
            this.Name = "ucChoferes";
            this.Padding =
                new System.Windows.Forms.Padding(24);
            this.Size =
                new System.Drawing.Size(1100, 700);
            this.SizeChanged +=
                new System.EventHandler(
                    this.ucChoferes_SizeChanged);

            this.tlpHerramientas.ResumeLayout(false);
            this.tlpFiltros.ResumeLayout(false);
            this.tlpFiltros.PerformLayout();
            this.flpAccionesSuperiores.ResumeLayout(false);
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlTabla.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvChoferes)).EndInit();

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
        private Krypton.Toolkit.KryptonButton btnNuevoChofer;

        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;

        private System.Windows.Forms.Panel pnlTabla;
        private System.Windows.Forms.Label lblTituloListado;
        private System.Windows.Forms.DataGridView dgvChoferes;
        private System.Windows.Forms.Panel pnlEstadoVacio;
        private System.Windows.Forms.Label lblEstadoVacio;

        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.Label lblTituloDetalle;

        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.Label lblValorNombres;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblValorApellidos;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblValorCedula;
        private System.Windows.Forms.Label lblNacimiento;
        private System.Windows.Forms.Label lblValorNacimiento;
        private System.Windows.Forms.Label lblLicencia;
        private System.Windows.Forms.Label lblValorLicencia;
        private System.Windows.Forms.Label lblVencimiento;
        private System.Windows.Forms.Label lblValorVencimiento;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblValorTelefono;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblValorDireccion;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblValorEstado;

        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private Krypton.Toolkit.KryptonButton btnEditar;
        private Krypton.Toolkit.KryptonButton btnCambiarEstado;
    }
}