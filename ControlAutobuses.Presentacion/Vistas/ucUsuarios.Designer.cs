namespace ControlAutobuses.Presentacion.Vistas
{
    partial class ucUsuarios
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
            this.btnNuevoUsuario = new Krypton.Toolkit.KryptonButton();
            this.btnActualizar = new Krypton.Toolkit.KryptonButton();
            this.lblUltimaActualizacion = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblEstadoFiltro = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.lblRolFiltro = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTabla = new System.Windows.Forms.Panel();
            this.pnlEstadoVacio = new System.Windows.Forms.Panel();
            this.lblEstadoVacioDescripcion = new System.Windows.Forms.Label();
            this.lblEstadoVacioTitulo = new System.Windows.Forms.Label();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.lblTituloTabla = new System.Windows.Forms.Label();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.pnlAccionesDetalle = new System.Windows.Forms.Panel();
            this.btnCambiarEstado = new Krypton.Toolkit.KryptonButton();
            this.btnRestablecerContrasena = new Krypton.Toolkit.KryptonButton();
            this.btnEditar = new Krypton.Toolkit.KryptonButton();
            this.lblCuentaActual = new System.Windows.Forms.Label();
            this.lblValorUltimoAcceso = new System.Windows.Forms.Label();
            this.lblUltimoAcceso = new System.Windows.Forms.Label();
            this.lblValorFechaCreacion = new System.Windows.Forms.Label();
            this.lblFechaCreacion = new System.Windows.Forms.Label();
            this.lblValorEstado = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblValorRol = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.lblValorNombreUsuario = new System.Windows.Forms.Label();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.lblValorNombreCompleto = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.lblTituloDetalle = new System.Windows.Forms.Label();
            this.pnlBarraSuperior.SuspendLayout();
            this.tlpPrincipal.SuspendLayout();
            this.pnlTabla.SuspendLayout();
            this.pnlEstadoVacio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.pnlDetalle.SuspendLayout();
            this.pnlAccionesDetalle.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBarraSuperior
            // 
            this.pnlBarraSuperior.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
            this.pnlBarraSuperior.Controls.Add(this.btnNuevoUsuario);
            this.pnlBarraSuperior.Controls.Add(this.btnActualizar);
            this.pnlBarraSuperior.Controls.Add(this.lblUltimaActualizacion);
            this.pnlBarraSuperior.Controls.Add(this.cmbEstado);
            this.pnlBarraSuperior.Controls.Add(this.lblEstadoFiltro);
            this.pnlBarraSuperior.Controls.Add(this.cmbRol);
            this.pnlBarraSuperior.Controls.Add(this.lblRolFiltro);
            this.pnlBarraSuperior.Controls.Add(this.txtBuscar);
            this.pnlBarraSuperior.Controls.Add(this.lblBuscar);
            this.pnlBarraSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarraSuperior.Location = new System.Drawing.Point(0, 0);
            this.pnlBarraSuperior.Name = "pnlBarraSuperior";
            this.pnlBarraSuperior.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlBarraSuperior.Size = new System.Drawing.Size(1180, 84);
            this.pnlBarraSuperior.TabIndex = 0;
            // 
            // btnNuevoUsuario
            // 
            this.btnNuevoUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevoUsuario.Enabled = false;
            this.btnNuevoUsuario.Location = new System.Drawing.Point(1036, 28);
            this.btnNuevoUsuario.Name = "btnNuevoUsuario";
            this.btnNuevoUsuario.Size = new System.Drawing.Size(144, 40);
            this.btnNuevoUsuario.TabIndex = 8;
            this.btnNuevoUsuario.Values.Text = "Nuevo usuario";
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.Location = new System.Drawing.Point(920, 28);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(104, 40);
            this.btnActualizar.TabIndex = 7;
            this.btnActualizar.Values.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblUltimaActualizacion
            // 
            this.lblUltimaActualizacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUltimaActualizacion.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUltimaActualizacion.ForeColor = System.Drawing.Color.FromArgb(123, 146, 166);
            this.lblUltimaActualizacion.Location = new System.Drawing.Point(775, 50);
            this.lblUltimaActualizacion.Name = "lblUltimaActualizacion";
            this.lblUltimaActualizacion.Size = new System.Drawing.Size(135, 18);
            this.lblUltimaActualizacion.TabIndex = 6;
            this.lblUltimaActualizacion.Text = "Sin actualizar";
            this.lblUltimaActualizacion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(585, 34);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(158, 29);
            this.cmbEstado.TabIndex = 5;
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.cmbEstado_SelectedIndexChanged);
            // 
            // lblEstadoFiltro
            // 
            this.lblEstadoFiltro.AutoSize = true;
            this.lblEstadoFiltro.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoFiltro.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblEstadoFiltro.Location = new System.Drawing.Point(581, 10);
            this.lblEstadoFiltro.Name = "lblEstadoFiltro";
            this.lblEstadoFiltro.Size = new System.Drawing.Size(50, 20);
            this.lblEstadoFiltro.TabIndex = 4;
            this.lblEstadoFiltro.Text = "Estado";
            // 
            // cmbRol
            // 
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRol.FormattingEnabled = true;
            this.cmbRol.Location = new System.Drawing.Point(394, 34);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(173, 29);
            this.cmbRol.TabIndex = 3;
            this.cmbRol.SelectedIndexChanged += new System.EventHandler(this.cmbRol_SelectedIndexChanged);
            // 
            // lblRolFiltro
            // 
            this.lblRolFiltro.AutoSize = true;
            this.lblRolFiltro.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRolFiltro.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblRolFiltro.Location = new System.Drawing.Point(390, 10);
            this.lblRolFiltro.Name = "lblRolFiltro";
            this.lblRolFiltro.Size = new System.Drawing.Size(29, 20);
            this.lblRolFiltro.TabIndex = 2;
            this.lblRolFiltro.Text = "Rol";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscar.Location = new System.Drawing.Point(0, 34);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(376, 30);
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
            this.lblError.Size = new System.Drawing.Size(1180, 42);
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
            this.tlpPrincipal.Size = new System.Drawing.Size(1180, 594);
            this.tlpPrincipal.TabIndex = 2;
            // 
            // pnlTabla
            // 
            this.pnlTabla.BackColor = System.Drawing.Color.White;
            this.pnlTabla.Controls.Add(this.pnlEstadoVacio);
            this.pnlTabla.Controls.Add(this.dgvUsuarios);
            this.pnlTabla.Controls.Add(this.lblTituloTabla);
            this.pnlTabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTabla.Location = new System.Drawing.Point(0, 11);
            this.pnlTabla.Margin = new System.Windows.Forms.Padding(0, 3, 9, 0);
            this.pnlTabla.Name = "pnlTabla";
            this.pnlTabla.Padding = new System.Windows.Forms.Padding(18);
            this.pnlTabla.Size = new System.Drawing.Size(793, 583);
            this.pnlTabla.TabIndex = 0;
            // 
            // pnlEstadoVacio
            // 
            this.pnlEstadoVacio.Controls.Add(this.lblEstadoVacioDescripcion);
            this.pnlEstadoVacio.Controls.Add(this.lblEstadoVacioTitulo);
            this.pnlEstadoVacio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEstadoVacio.Location = new System.Drawing.Point(18, 60);
            this.pnlEstadoVacio.Name = "pnlEstadoVacio";
            this.pnlEstadoVacio.Size = new System.Drawing.Size(757, 505);
            this.pnlEstadoVacio.TabIndex = 2;
            this.pnlEstadoVacio.Visible = false;
            // 
            // lblEstadoVacioDescripcion
            // 
            this.lblEstadoVacioDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstadoVacioDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstadoVacioDescripcion.ForeColor = System.Drawing.Color.FromArgb(123, 146, 166);
            this.lblEstadoVacioDescripcion.Location = new System.Drawing.Point(0, 258);
            this.lblEstadoVacioDescripcion.Name = "lblEstadoVacioDescripcion";
            this.lblEstadoVacioDescripcion.Size = new System.Drawing.Size(757, 247);
            this.lblEstadoVacioDescripcion.TabIndex = 1;
            this.lblEstadoVacioDescripcion.Text = "Prueba con otros términos de búsqueda o cambia los filtros seleccionados.";
            this.lblEstadoVacioDescripcion.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblEstadoVacioTitulo
            // 
            this.lblEstadoVacioTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEstadoVacioTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblEstadoVacioTitulo.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblEstadoVacioTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblEstadoVacioTitulo.Name = "lblEstadoVacioTitulo";
            this.lblEstadoVacioTitulo.Padding = new System.Windows.Forms.Padding(0, 220, 0, 0);
            this.lblEstadoVacioTitulo.Size = new System.Drawing.Size(757, 258);
            this.lblEstadoVacioTitulo.TabIndex = 0;
            this.lblEstadoVacioTitulo.Text = "No hay usuarios para mostrar";
            this.lblEstadoVacioTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsuarios.Location = new System.Drawing.Point(18, 60);
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.RowHeadersWidth = 51;
            this.dgvUsuarios.RowTemplate.Height = 24;
            this.dgvUsuarios.Size = new System.Drawing.Size(757, 505);
            this.dgvUsuarios.TabIndex = 1;
            this.dgvUsuarios.SelectionChanged += new System.EventHandler(this.dgvUsuarios_SelectionChanged);
            // 
            // lblTituloTabla
            // 
            this.lblTituloTabla.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloTabla.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloTabla.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblTituloTabla.Location = new System.Drawing.Point(18, 18);
            this.lblTituloTabla.Name = "lblTituloTabla";
            this.lblTituloTabla.Size = new System.Drawing.Size(757, 42);
            this.lblTituloTabla.TabIndex = 0;
            this.lblTituloTabla.Text = "Usuarios registrados";
            this.lblTituloTabla.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDetalle
            // 
            this.pnlDetalle.AutoScroll = true;
            this.pnlDetalle.BackColor = System.Drawing.Color.White;
            this.pnlDetalle.Controls.Add(this.pnlAccionesDetalle);
            this.pnlDetalle.Controls.Add(this.lblCuentaActual);
            this.pnlDetalle.Controls.Add(this.lblValorUltimoAcceso);
            this.pnlDetalle.Controls.Add(this.lblUltimoAcceso);
            this.pnlDetalle.Controls.Add(this.lblValorFechaCreacion);
            this.pnlDetalle.Controls.Add(this.lblFechaCreacion);
            this.pnlDetalle.Controls.Add(this.lblValorEstado);
            this.pnlDetalle.Controls.Add(this.lblEstado);
            this.pnlDetalle.Controls.Add(this.lblValorRol);
            this.pnlDetalle.Controls.Add(this.lblRol);
            this.pnlDetalle.Controls.Add(this.lblValorNombreUsuario);
            this.pnlDetalle.Controls.Add(this.lblNombreUsuario);
            this.pnlDetalle.Controls.Add(this.lblValorNombreCompleto);
            this.pnlDetalle.Controls.Add(this.lblNombreCompleto);
            this.pnlDetalle.Controls.Add(this.lblTituloDetalle);
            this.pnlDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetalle.Location = new System.Drawing.Point(811, 11);
            this.pnlDetalle.Margin = new System.Windows.Forms.Padding(9, 3, 0, 0);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Padding = new System.Windows.Forms.Padding(20);
            this.pnlDetalle.Size = new System.Drawing.Size(369, 583);
            this.pnlDetalle.TabIndex = 1;
            // 
            // pnlAccionesDetalle
            // 
            this.pnlAccionesDetalle.Controls.Add(this.btnCambiarEstado);
            this.pnlAccionesDetalle.Controls.Add(this.btnRestablecerContrasena);
            this.pnlAccionesDetalle.Controls.Add(this.btnEditar);
            this.pnlAccionesDetalle.Location = new System.Drawing.Point(20, 456);
            this.pnlAccionesDetalle.Name = "pnlAccionesDetalle";
            this.pnlAccionesDetalle.Size = new System.Drawing.Size(326, 132);
            this.pnlAccionesDetalle.TabIndex = 14;
            // 
            // btnCambiarEstado
            // 
            this.btnCambiarEstado.Location = new System.Drawing.Point(0, 78);
            this.btnCambiarEstado.Name = "btnCambiarEstado";
            this.btnCambiarEstado.Size = new System.Drawing.Size(326, 40);
            this.btnCambiarEstado.TabIndex = 2;
            this.btnCambiarEstado.Values.Text = "Cambiar estado";
            this.btnCambiarEstado.Click += new System.EventHandler(this.btnCambiarEstado_Click);
            // 
            // btnRestablecerContrasena
            // 
            this.btnRestablecerContrasena.Enabled = false;
            this.btnRestablecerContrasena.Location = new System.Drawing.Point(118, 18);
            this.btnRestablecerContrasena.Name = "btnRestablecerContrasena";
            this.btnRestablecerContrasena.Size = new System.Drawing.Size(208, 40);
            this.btnRestablecerContrasena.TabIndex = 1;
            this.btnRestablecerContrasena.Values.Text = "Restablecer contraseña";
            // 
            // btnEditar
            // 
            this.btnEditar.Enabled = false;
            this.btnEditar.Location = new System.Drawing.Point(0, 18);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(106, 40);
            this.btnEditar.TabIndex = 0;
            this.btnEditar.Values.Text = "Editar";
            // 
            // lblCuentaActual
            // 
            this.lblCuentaActual.BackColor = System.Drawing.Color.FromArgb(255, 243, 214);
            this.lblCuentaActual.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCuentaActual.ForeColor = System.Drawing.Color.FromArgb(183, 110, 0);
            this.lblCuentaActual.Location = new System.Drawing.Point(20, 410);
            this.lblCuentaActual.Name = "lblCuentaActual";
            this.lblCuentaActual.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.lblCuentaActual.Size = new System.Drawing.Size(326, 34);
            this.lblCuentaActual.TabIndex = 13;
            this.lblCuentaActual.Text = "Esta es tu cuenta";
            this.lblCuentaActual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCuentaActual.Visible = false;
            // 
            // lblValorUltimoAcceso
            // 
            this.lblValorUltimoAcceso.Location = new System.Drawing.Point(20, 372);
            this.lblValorUltimoAcceso.Name = "lblValorUltimoAcceso";
            this.lblValorUltimoAcceso.Size = new System.Drawing.Size(326, 23);
            this.lblValorUltimoAcceso.TabIndex = 12;
            this.lblValorUltimoAcceso.Text = "—";
            // 
            // lblUltimoAcceso
            // 
            this.lblUltimoAcceso.AutoSize = true;
            this.lblUltimoAcceso.Location = new System.Drawing.Point(20, 350);
            this.lblUltimoAcceso.Name = "lblUltimoAcceso";
            this.lblUltimoAcceso.Size = new System.Drawing.Size(85, 16);
            this.lblUltimoAcceso.TabIndex = 11;
            this.lblUltimoAcceso.Text = "Último acceso";
            // 
            // lblValorFechaCreacion
            // 
            this.lblValorFechaCreacion.Location = new System.Drawing.Point(20, 316);
            this.lblValorFechaCreacion.Name = "lblValorFechaCreacion";
            this.lblValorFechaCreacion.Size = new System.Drawing.Size(326, 23);
            this.lblValorFechaCreacion.TabIndex = 10;
            this.lblValorFechaCreacion.Text = "—";
            // 
            // lblFechaCreacion
            // 
            this.lblFechaCreacion.AutoSize = true;
            this.lblFechaCreacion.Location = new System.Drawing.Point(20, 294);
            this.lblFechaCreacion.Name = "lblFechaCreacion";
            this.lblFechaCreacion.Size = new System.Drawing.Size(93, 16);
            this.lblFechaCreacion.TabIndex = 9;
            this.lblFechaCreacion.Text = "Fecha de creación";
            // 
            // lblValorEstado
            // 
            this.lblValorEstado.Location = new System.Drawing.Point(20, 260);
            this.lblValorEstado.Name = "lblValorEstado";
            this.lblValorEstado.Size = new System.Drawing.Size(326, 23);
            this.lblValorEstado.TabIndex = 8;
            this.lblValorEstado.Text = "—";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(20, 238);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(44, 16);
            this.lblEstado.TabIndex = 7;
            this.lblEstado.Text = "Estado";
            // 
            // lblValorRol
            // 
            this.lblValorRol.Location = new System.Drawing.Point(20, 204);
            this.lblValorRol.Name = "lblValorRol";
            this.lblValorRol.Size = new System.Drawing.Size(326, 23);
            this.lblValorRol.TabIndex = 6;
            this.lblValorRol.Text = "—";
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.Location = new System.Drawing.Point(20, 182);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(24, 16);
            this.lblRol.TabIndex = 5;
            this.lblRol.Text = "Rol";
            // 
            // lblValorNombreUsuario
            // 
            this.lblValorNombreUsuario.Location = new System.Drawing.Point(20, 148);
            this.lblValorNombreUsuario.Name = "lblValorNombreUsuario";
            this.lblValorNombreUsuario.Size = new System.Drawing.Size(326, 23);
            this.lblValorNombreUsuario.TabIndex = 4;
            this.lblValorNombreUsuario.Text = "—";
            // 
            // lblNombreUsuario
            // 
            this.lblNombreUsuario.AutoSize = true;
            this.lblNombreUsuario.Location = new System.Drawing.Point(20, 126);
            this.lblNombreUsuario.Name = "lblNombreUsuario";
            this.lblNombreUsuario.Size = new System.Drawing.Size(117, 16);
            this.lblNombreUsuario.TabIndex = 3;
            this.lblNombreUsuario.Text = "Nombre de usuario";
            // 
            // lblValorNombreCompleto
            // 
            this.lblValorNombreCompleto.Location = new System.Drawing.Point(20, 92);
            this.lblValorNombreCompleto.Name = "lblValorNombreCompleto";
            this.lblValorNombreCompleto.Size = new System.Drawing.Size(326, 23);
            this.lblValorNombreCompleto.TabIndex = 2;
            this.lblValorNombreCompleto.Text = "—";
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.Location = new System.Drawing.Point(20, 70);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(107, 16);
            this.lblNombreCompleto.TabIndex = 1;
            this.lblNombreCompleto.Text = "Nombre completo";
            // 
            // lblTituloDetalle
            // 
            this.lblTituloDetalle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDetalle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloDetalle.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.lblTituloDetalle.Location = new System.Drawing.Point(20, 20);
            this.lblTituloDetalle.Name = "lblTituloDetalle";
            this.lblTituloDetalle.Size = new System.Drawing.Size(329, 42);
            this.lblTituloDetalle.TabIndex = 0;
            this.lblTituloDetalle.Text = "Detalle del usuario";
            // 
            // ucUsuarios
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
            this.Controls.Add(this.tlpPrincipal);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.pnlBarraSuperior);
            this.Name = "ucUsuarios";
            this.Size = new System.Drawing.Size(1180, 720);
            this.Load += new System.EventHandler(this.ucUsuarios_Load);
            this.SizeChanged += new System.EventHandler(this.ucUsuarios_SizeChanged);
            this.pnlBarraSuperior.ResumeLayout(false);
            this.pnlBarraSuperior.PerformLayout();
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlTabla.ResumeLayout(false);
            this.pnlEstadoVacio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.pnlDetalle.ResumeLayout(false);
            this.pnlDetalle.PerformLayout();
            this.pnlAccionesDetalle.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBarraSuperior;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblRolFiltro;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Label lblEstadoFiltro;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblUltimaActualizacion;
        private Krypton.Toolkit.KryptonButton btnActualizar;
        private Krypton.Toolkit.KryptonButton btnNuevoUsuario;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlTabla;
        private System.Windows.Forms.Label lblTituloTabla;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.Panel pnlEstadoVacio;
        private System.Windows.Forms.Label lblEstadoVacioTitulo;
        private System.Windows.Forms.Label lblEstadoVacioDescripcion;
        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.Label lblTituloDetalle;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblValorNombreCompleto;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.Label lblValorNombreUsuario;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.Label lblValorRol;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblValorEstado;
        private System.Windows.Forms.Label lblFechaCreacion;
        private System.Windows.Forms.Label lblValorFechaCreacion;
        private System.Windows.Forms.Label lblUltimoAcceso;
        private System.Windows.Forms.Label lblValorUltimoAcceso;
        private System.Windows.Forms.Label lblCuentaActual;
        private System.Windows.Forms.Panel pnlAccionesDetalle;
        private Krypton.Toolkit.KryptonButton btnEditar;
        private Krypton.Toolkit.KryptonButton btnRestablecerContrasena;
        private Krypton.Toolkit.KryptonButton btnCambiarEstado;
    }
}