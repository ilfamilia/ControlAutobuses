namespace ControlAutobuses.Presentacion.Vistas
{
    partial class ucRutas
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
            this.pnlBarraSuperior = new System.Windows.Forms.Panel();
            this.btnNuevaRuta = new Krypton.Toolkit.KryptonButton();
            this.btnActualizar = new Krypton.Toolkit.KryptonButton();
            this.lblUltimaActualizacion = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblEstadoFiltro = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTabla = new System.Windows.Forms.Panel();
            this.pnlEstadoVacio = new System.Windows.Forms.Panel();
            this.lblEstadoVacioDescripcion = new System.Windows.Forms.Label();
            this.lblEstadoVacioTitulo = new System.Windows.Forms.Label();
            this.dgvRutas = new System.Windows.Forms.DataGridView();
            this.lblTituloTabla = new System.Windows.Forms.Label();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.pnlAccionesDetalle = new System.Windows.Forms.Panel();
            this.btnCambiarEstado = new Krypton.Toolkit.KryptonButton();
            this.btnEditar = new Krypton.Toolkit.KryptonButton();
            this.lblValorEstado = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblValorDescripcion = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblValorDuracion = new System.Windows.Forms.Label();
            this.lblDuracion = new System.Windows.Forms.Label();
            this.lblValorDistancia = new System.Windows.Forms.Label();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.lblValorDestino = new System.Windows.Forms.Label();
            this.lblDestino = new System.Windows.Forms.Label();
            this.lblValorOrigen = new System.Windows.Forms.Label();
            this.lblOrigen = new System.Windows.Forms.Label();
            this.lblValorNombre = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblValorCodigo = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblTituloDetalle = new System.Windows.Forms.Label();
            this.pnlBarraSuperior.SuspendLayout();
            this.tlpPrincipal.SuspendLayout();
            this.pnlTabla.SuspendLayout();
            this.pnlEstadoVacio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRutas)).BeginInit();
            this.pnlDetalle.SuspendLayout();
            this.pnlAccionesDetalle.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBarraSuperior
            // 
            this.pnlBarraSuperior.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
            this.pnlBarraSuperior.Controls.Add(this.btnNuevaRuta);
            this.pnlBarraSuperior.Controls.Add(this.btnActualizar);
            this.pnlBarraSuperior.Controls.Add(this.lblUltimaActualizacion);
            this.pnlBarraSuperior.Controls.Add(this.cmbEstado);
            this.pnlBarraSuperior.Controls.Add(this.lblEstadoFiltro);
            this.pnlBarraSuperior.Controls.Add(this.txtBuscar);
            this.pnlBarraSuperior.Controls.Add(this.lblBuscar);
            this.pnlBarraSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarraSuperior.Location = new System.Drawing.Point(0, 0);
            this.pnlBarraSuperior.Name = "pnlBarraSuperior";
            this.pnlBarraSuperior.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlBarraSuperior.Size = new System.Drawing.Size(1100, 84);
            this.pnlBarraSuperior.TabIndex = 0;
            // 
            // btnNuevaRuta
            // 
            this.btnNuevaRuta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevaRuta.Enabled = false;
            this.btnNuevaRuta.Location = new System.Drawing.Point(966, 28);
            this.btnNuevaRuta.Name = "btnNuevaRuta";
            this.btnNuevaRuta.Size = new System.Drawing.Size(134, 40);
            this.btnNuevaRuta.TabIndex = 6;
            this.btnNuevaRuta.Values.Text = "Nueva ruta";
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.Location = new System.Drawing.Point(850, 28);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(104, 40);
            this.btnActualizar.TabIndex = 5;
            this.btnActualizar.Values.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblUltimaActualizacion
            // 
            this.lblUltimaActualizacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUltimaActualizacion.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUltimaActualizacion.ForeColor = System.Drawing.Color.FromArgb(123, 146, 166);
            this.lblUltimaActualizacion.Location = new System.Drawing.Point(705, 50);
            this.lblUltimaActualizacion.Name = "lblUltimaActualizacion";
            this.lblUltimaActualizacion.Size = new System.Drawing.Size(135, 18);
            this.lblUltimaActualizacion.TabIndex = 4;
            this.lblUltimaActualizacion.Text = "Sin actualizar";
            this.lblUltimaActualizacion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(418, 34);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(176, 29);
            this.cmbEstado.TabIndex = 3;
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.cmbEstado_SelectedIndexChanged);
            // 
            // lblEstadoFiltro
            // 
            this.lblEstadoFiltro.AutoSize = true;
            this.lblEstadoFiltro.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoFiltro.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblEstadoFiltro.Location = new System.Drawing.Point(414, 10);
            this.lblEstadoFiltro.Name = "lblEstadoFiltro";
            this.lblEstadoFiltro.Size = new System.Drawing.Size(50, 20);
            this.lblEstadoFiltro.TabIndex = 2;
            this.lblEstadoFiltro.Text = "Estado";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscar.Location = new System.Drawing.Point(0, 34);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(400, 30);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblBuscar.Location = new System.Drawing.Point(0, 10);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(51, 20);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar";
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(255, 235, 238);
            this.lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblError.Location = new System.Drawing.Point(0, 84);
            this.lblError.Name = "lblError";
            this.lblError.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblError.Size = new System.Drawing.Size(1100, 42);
            this.lblError.TabIndex = 1;
            this.lblError.Text = "Error";
            this.lblError.Visible = false;
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpPrincipal.Controls.Add(this.pnlTabla, 0, 0);
            this.tlpPrincipal.Controls.Add(this.pnlDetalle, 1, 0);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 126);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpPrincipal.RowCount = 1;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1100, 574);
            this.tlpPrincipal.TabIndex = 2;
            // 
            // pnlTabla
            // 
            this.pnlTabla.BackColor = System.Drawing.Color.White;
            this.pnlTabla.Controls.Add(this.pnlEstadoVacio);
            this.pnlTabla.Controls.Add(this.dgvRutas);
            this.pnlTabla.Controls.Add(this.lblTituloTabla);
            this.pnlTabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTabla.Location = new System.Drawing.Point(0, 11);
            this.pnlTabla.Margin = new System.Windows.Forms.Padding(0, 3, 9, 0);
            this.pnlTabla.Name = "pnlTabla";
            this.pnlTabla.Padding = new System.Windows.Forms.Padding(18);
            this.pnlTabla.Size = new System.Drawing.Size(739, 563);
            this.pnlTabla.TabIndex = 0;
            // 
            // pnlEstadoVacio
            // 
            this.pnlEstadoVacio.Controls.Add(this.lblEstadoVacioDescripcion);
            this.pnlEstadoVacio.Controls.Add(this.lblEstadoVacioTitulo);
            this.pnlEstadoVacio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEstadoVacio.Location = new System.Drawing.Point(18, 60);
            this.pnlEstadoVacio.Name = "pnlEstadoVacio";
            this.pnlEstadoVacio.Size = new System.Drawing.Size(703, 485);
            this.pnlEstadoVacio.TabIndex = 2;
            this.pnlEstadoVacio.Visible = false;
            // 
            // lblEstadoVacioDescripcion
            // 
            this.lblEstadoVacioDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstadoVacioDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstadoVacioDescripcion.ForeColor = System.Drawing.Color.FromArgb(123, 146, 166);
            this.lblEstadoVacioDescripcion.Location = new System.Drawing.Point(0, 248);
            this.lblEstadoVacioDescripcion.Name = "lblEstadoVacioDescripcion";
            this.lblEstadoVacioDescripcion.Size = new System.Drawing.Size(703, 237);
            this.lblEstadoVacioDescripcion.TabIndex = 1;
            this.lblEstadoVacioDescripcion.Text = "Prueba con otros términos de búsqueda o cambia el filtro seleccionado.";
            this.lblEstadoVacioDescripcion.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblEstadoVacioTitulo
            // 
            this.lblEstadoVacioTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEstadoVacioTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblEstadoVacioTitulo.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblEstadoVacioTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblEstadoVacioTitulo.Name = "lblEstadoVacioTitulo";
            this.lblEstadoVacioTitulo.Padding = new System.Windows.Forms.Padding(0, 210, 0, 0);
            this.lblEstadoVacioTitulo.Size = new System.Drawing.Size(703, 248);
            this.lblEstadoVacioTitulo.TabIndex = 0;
            this.lblEstadoVacioTitulo.Text = "No hay rutas para mostrar";
            this.lblEstadoVacioTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dgvRutas
            // 
            this.dgvRutas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRutas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRutas.Location = new System.Drawing.Point(18, 60);
            this.dgvRutas.Name = "dgvRutas";
            this.dgvRutas.RowHeadersWidth = 51;
            this.dgvRutas.RowTemplate.Height = 24;
            this.dgvRutas.Size = new System.Drawing.Size(703, 485);
            this.dgvRutas.TabIndex = 1;
            this.dgvRutas.SelectionChanged += new System.EventHandler(this.dgvRutas_SelectionChanged);
            // 
            // lblTituloTabla
            // 
            this.lblTituloTabla.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloTabla.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloTabla.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblTituloTabla.Location = new System.Drawing.Point(18, 18);
            this.lblTituloTabla.Name = "lblTituloTabla";
            this.lblTituloTabla.Size = new System.Drawing.Size(703, 42);
            this.lblTituloTabla.TabIndex = 0;
            this.lblTituloTabla.Text = "Rutas registradas";
            this.lblTituloTabla.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDetalle
            // 
            this.pnlDetalle.AutoScroll = true;
            this.pnlDetalle.BackColor = System.Drawing.Color.White;
            this.pnlDetalle.Controls.Add(this.pnlAccionesDetalle);
            this.pnlDetalle.Controls.Add(this.lblValorEstado);
            this.pnlDetalle.Controls.Add(this.lblEstado);
            this.pnlDetalle.Controls.Add(this.lblValorDescripcion);
            this.pnlDetalle.Controls.Add(this.lblDescripcion);
            this.pnlDetalle.Controls.Add(this.lblValorDuracion);
            this.pnlDetalle.Controls.Add(this.lblDuracion);
            this.pnlDetalle.Controls.Add(this.lblValorDistancia);
            this.pnlDetalle.Controls.Add(this.lblDistancia);
            this.pnlDetalle.Controls.Add(this.lblValorDestino);
            this.pnlDetalle.Controls.Add(this.lblDestino);
            this.pnlDetalle.Controls.Add(this.lblValorOrigen);
            this.pnlDetalle.Controls.Add(this.lblOrigen);
            this.pnlDetalle.Controls.Add(this.lblValorNombre);
            this.pnlDetalle.Controls.Add(this.lblNombre);
            this.pnlDetalle.Controls.Add(this.lblValorCodigo);
            this.pnlDetalle.Controls.Add(this.lblCodigo);
            this.pnlDetalle.Controls.Add(this.lblTituloDetalle);
            this.pnlDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetalle.Location = new System.Drawing.Point(757, 11);
            this.pnlDetalle.Margin = new System.Windows.Forms.Padding(9, 3, 0, 0);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Padding = new System.Windows.Forms.Padding(20);
            this.pnlDetalle.Size = new System.Drawing.Size(343, 563);
            this.pnlDetalle.TabIndex = 1;
            // 
            // pnlAccionesDetalle
            // 
            this.pnlAccionesDetalle.Controls.Add(this.btnCambiarEstado);
            this.pnlAccionesDetalle.Controls.Add(this.btnEditar);
            this.pnlAccionesDetalle.Location = new System.Drawing.Point(20, 485);
            this.pnlAccionesDetalle.Name = "pnlAccionesDetalle";
            this.pnlAccionesDetalle.Size = new System.Drawing.Size(300, 58);
            this.pnlAccionesDetalle.TabIndex = 17;
            // 
            // btnCambiarEstado
            // 
            this.btnCambiarEstado.Location = new System.Drawing.Point(142, 9);
            this.btnCambiarEstado.Name = "btnCambiarEstado";
            this.btnCambiarEstado.Size = new System.Drawing.Size(158, 40);
            this.btnCambiarEstado.TabIndex = 1;
            this.btnCambiarEstado.Values.Text = "Cambiar estado";
            this.btnCambiarEstado.Click += new System.EventHandler(this.btnCambiarEstado_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Enabled = false;
            this.btnEditar.Location = new System.Drawing.Point(0, 9);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(130, 40);
            this.btnEditar.TabIndex = 0;
            this.btnEditar.Values.Text = "Editar";
            // 
            // lblValorEstado
            // 
            this.lblValorEstado.Location = new System.Drawing.Point(20, 451);
            this.lblValorEstado.Name = "lblValorEstado";
            this.lblValorEstado.Size = new System.Drawing.Size(300, 23);
            this.lblValorEstado.TabIndex = 16;
            this.lblValorEstado.Text = "—";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(20, 429);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(44, 16);
            this.lblEstado.TabIndex = 15;
            this.lblEstado.Text = "Estado";
            // 
            // lblValorDescripcion
            // 
            this.lblValorDescripcion.AutoEllipsis = true;
            this.lblValorDescripcion.Location = new System.Drawing.Point(20, 342);
            this.lblValorDescripcion.Name = "lblValorDescripcion";
            this.lblValorDescripcion.Size = new System.Drawing.Size(300, 78);
            this.lblValorDescripcion.TabIndex = 14;
            this.lblValorDescripcion.Text = "—";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(20, 320);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(69, 16);
            this.lblDescripcion.TabIndex = 13;
            this.lblDescripcion.Text = "Descripción";
            // 
            // lblValorDuracion
            // 
            this.lblValorDuracion.Location = new System.Drawing.Point(170, 286);
            this.lblValorDuracion.Name = "lblValorDuracion";
            this.lblValorDuracion.Size = new System.Drawing.Size(150, 23);
            this.lblValorDuracion.TabIndex = 12;
            this.lblValorDuracion.Text = "—";
            // 
            // lblDuracion
            // 
            this.lblDuracion.AutoSize = true;
            this.lblDuracion.Location = new System.Drawing.Point(170, 264);
            this.lblDuracion.Name = "lblDuracion";
            this.lblDuracion.Size = new System.Drawing.Size(56, 16);
            this.lblDuracion.TabIndex = 11;
            this.lblDuracion.Text = "Duración";
            // 
            // lblValorDistancia
            // 
            this.lblValorDistancia.Location = new System.Drawing.Point(20, 286);
            this.lblValorDistancia.Name = "lblValorDistancia";
            this.lblValorDistancia.Size = new System.Drawing.Size(135, 23);
            this.lblValorDistancia.TabIndex = 10;
            this.lblValorDistancia.Text = "—";
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.Location = new System.Drawing.Point(20, 264);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Size = new System.Drawing.Size(59, 16);
            this.lblDistancia.TabIndex = 9;
            this.lblDistancia.Text = "Distancia";
            // 
            // lblValorDestino
            // 
            this.lblValorDestino.Location = new System.Drawing.Point(20, 230);
            this.lblValorDestino.Name = "lblValorDestino";
            this.lblValorDestino.Size = new System.Drawing.Size(300, 23);
            this.lblValorDestino.TabIndex = 8;
            this.lblValorDestino.Text = "—";
            // 
            // lblDestino
            // 
            this.lblDestino.AutoSize = true;
            this.lblDestino.Location = new System.Drawing.Point(20, 208);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(49, 16);
            this.lblDestino.TabIndex = 7;
            this.lblDestino.Text = "Destino";
            // 
            // lblValorOrigen
            // 
            this.lblValorOrigen.Location = new System.Drawing.Point(20, 174);
            this.lblValorOrigen.Name = "lblValorOrigen";
            this.lblValorOrigen.Size = new System.Drawing.Size(300, 23);
            this.lblValorOrigen.TabIndex = 6;
            this.lblValorOrigen.Text = "—";
            // 
            // lblOrigen
            // 
            this.lblOrigen.AutoSize = true;
            this.lblOrigen.Location = new System.Drawing.Point(20, 152);
            this.lblOrigen.Name = "lblOrigen";
            this.lblOrigen.Size = new System.Drawing.Size(43, 16);
            this.lblOrigen.TabIndex = 5;
            this.lblOrigen.Text = "Origen";
            // 
            // lblValorNombre
            // 
            this.lblValorNombre.Location = new System.Drawing.Point(20, 118);
            this.lblValorNombre.Name = "lblValorNombre";
            this.lblValorNombre.Size = new System.Drawing.Size(300, 23);
            this.lblValorNombre.TabIndex = 4;
            this.lblValorNombre.Text = "—";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(20, 96);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(51, 16);
            this.lblNombre.TabIndex = 3;
            this.lblNombre.Text = "Nombre";
            // 
            // lblValorCodigo
            // 
            this.lblValorCodigo.Location = new System.Drawing.Point(20, 62);
            this.lblValorCodigo.Name = "lblValorCodigo";
            this.lblValorCodigo.Size = new System.Drawing.Size(300, 23);
            this.lblValorCodigo.TabIndex = 2;
            this.lblValorCodigo.Text = "—";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(20, 40);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(45, 16);
            this.lblCodigo.TabIndex = 1;
            this.lblCodigo.Text = "Código";
            // 
            // lblTituloDetalle
            // 
            this.lblTituloDetalle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDetalle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloDetalle.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblTituloDetalle.Location = new System.Drawing.Point(20, 20);
            this.lblTituloDetalle.Name = "lblTituloDetalle";
            this.lblTituloDetalle.Size = new System.Drawing.Size(303, 20);
            this.lblTituloDetalle.TabIndex = 0;
            this.lblTituloDetalle.Text = "Detalle de la ruta";
            // 
            // ucRutas
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
            this.Controls.Add(this.tlpPrincipal);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.pnlBarraSuperior);
            this.Name = "ucRutas";
            this.Size = new System.Drawing.Size(1100, 700);
            this.Load += new System.EventHandler(this.ucRutas_Load);
            this.SizeChanged += new System.EventHandler(this.ucRutas_SizeChanged);
            this.pnlBarraSuperior.ResumeLayout(false);
            this.pnlBarraSuperior.PerformLayout();
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlTabla.ResumeLayout(false);
            this.pnlEstadoVacio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRutas)).EndInit();
            this.pnlDetalle.ResumeLayout(false);
            this.pnlDetalle.PerformLayout();
            this.pnlAccionesDetalle.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBarraSuperior;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblEstadoFiltro;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblUltimaActualizacion;
        private Krypton.Toolkit.KryptonButton btnActualizar;
        private Krypton.Toolkit.KryptonButton btnNuevaRuta;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlTabla;
        private System.Windows.Forms.Label lblTituloTabla;
        private System.Windows.Forms.DataGridView dgvRutas;
        private System.Windows.Forms.Panel pnlEstadoVacio;
        private System.Windows.Forms.Label lblEstadoVacioTitulo;
        private System.Windows.Forms.Label lblEstadoVacioDescripcion;
        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.Label lblTituloDetalle;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblValorCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblValorNombre;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.Label lblValorOrigen;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.Label lblValorDestino;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.Label lblValorDistancia;
        private System.Windows.Forms.Label lblDuracion;
        private System.Windows.Forms.Label lblValorDuracion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblValorDescripcion;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblValorEstado;
        private System.Windows.Forms.Panel pnlAccionesDetalle;
        private Krypton.Toolkit.KryptonButton btnEditar;
        private Krypton.Toolkit.KryptonButton btnCambiarEstado;
    }
}