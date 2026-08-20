namespace ControlAutobuses.Presentacion.Vistas
{
    partial class ucDashboard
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
            this.pnlHerramientas =
                new System.Windows.Forms.Panel();

            this.btnActualizar =
                new Krypton.Toolkit.KryptonButton();

            this.lblError =
                new System.Windows.Forms.Label();

            this.tlpIndicadores =
                new System.Windows.Forms.TableLayoutPanel();

            this.pnlCardChoferes =
                new System.Windows.Forms.Panel();

            this.picIconoChoferes =
                new System.Windows.Forms.PictureBox();

            this.lblTituloChoferes =
                new System.Windows.Forms.Label();

            this.lblValorChoferes =
                new System.Windows.Forms.Label();

            this.lblDetalleChoferes =
                new System.Windows.Forms.Label();

            this.pnlCardAutobuses =
                new System.Windows.Forms.Panel();

            this.picIconoAutobuses =
                new System.Windows.Forms.PictureBox();

            this.lblTituloAutobuses =
                new System.Windows.Forms.Label();

            this.lblValorAutobuses =
                new System.Windows.Forms.Label();

            this.lblDetalleAutobuses =
                new System.Windows.Forms.Label();

            this.pnlCardRutas =
                new System.Windows.Forms.Panel();

            this.picIconoRutas =
                new System.Windows.Forms.PictureBox();

            this.lblTituloRutas =
                new System.Windows.Forms.Label();

            this.lblValorRutas =
                new System.Windows.Forms.Label();

            this.lblDetalleRutas =
                new System.Windows.Forms.Label();

            this.pnlCardAsignaciones =
                new System.Windows.Forms.Panel();

            this.picIconoAsignaciones =
                new System.Windows.Forms.PictureBox();

            this.lblTituloAsignacionesActivas =
                new System.Windows.Forms.Label();

            this.lblValorAsignaciones =
                new System.Windows.Forms.Label();

            this.lblDetalleAsignaciones =
                new System.Windows.Forms.Label();

            this.tlpSecciones =
                new System.Windows.Forms.TableLayoutPanel();

            this.pnlAsignaciones =
                new System.Windows.Forms.Panel();

            this.lblTituloAsignaciones =
                new System.Windows.Forms.Label();

            this.dgvAsignaciones =
                new System.Windows.Forms.DataGridView();

            this.lblAsignacionesVacio =
                new System.Windows.Forms.Label();

            this.pnlAutobuses =
                new System.Windows.Forms.Panel();

            this.lblTituloAutobusesNoDisponibles =
                new System.Windows.Forms.Label();

            this.dgvAutobuses =
                new System.Windows.Forms.DataGridView();

            this.lblAutobusesVacio =
                new System.Windows.Forms.Label();

            this.pnlHerramientas.SuspendLayout();

            this.tlpIndicadores.SuspendLayout();

            this.pnlCardChoferes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoChoferes)).BeginInit();

            this.pnlCardAutobuses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoAutobuses)).BeginInit();

            this.pnlCardRutas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoRutas)).BeginInit();

            this.pnlCardAsignaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoAsignaciones)).BeginInit();

            this.tlpSecciones.SuspendLayout();

            this.pnlAsignaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAsignaciones)).BeginInit();

            this.pnlAutobuses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAutobuses)).BeginInit();

            this.SuspendLayout();

            // pnlHerramientas
            this.pnlHerramientas.Controls.Add(
                this.btnActualizar);

            this.pnlHerramientas.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlHerramientas.Location =
                new System.Drawing.Point(24, 24);

            this.pnlHerramientas.Name =
                "pnlHerramientas";

            this.pnlHerramientas.Size =
                new System.Drawing.Size(952, 56);

            this.pnlHerramientas.TabIndex = 0;

            // btnActualizar
            this.btnActualizar.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnActualizar.Location =
                new System.Drawing.Point(842, 2);

            this.btnActualizar.Name =
                "btnActualizar";

            this.btnActualizar.Size =
                new System.Drawing.Size(110, 40);

            this.btnActualizar.TabIndex = 0;

            this.btnActualizar.Values.Text =
                "Actualizar";

            this.btnActualizar.Click +=
                new System.EventHandler(
                    this.btnActualizar_Click);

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
                new System.Drawing.Point(24, 68);

            this.lblError.Name =
                "lblError";

            this.lblError.Padding =
                new System.Windows.Forms.Padding(8, 6, 8, 6);

            this.lblError.Size =
                new System.Drawing.Size(952, 36);

            this.lblError.Text =
                "Error";

            this.lblError.Visible = false;

            // tlpIndicadores
            this.tlpIndicadores.ColumnCount = 4;

            this.tlpIndicadores.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    25F));

            this.tlpIndicadores.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    25F));

            this.tlpIndicadores.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    25F));

            this.tlpIndicadores.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    25F));

            this.tlpIndicadores.Controls.Add(
                this.pnlCardChoferes,
                0,
                0);

            this.tlpIndicadores.Controls.Add(
                this.pnlCardAutobuses,
                1,
                0);

            this.tlpIndicadores.Controls.Add(
                this.pnlCardRutas,
                2,
                0);

            this.tlpIndicadores.Controls.Add(
                this.pnlCardAsignaciones,
                3,
                0);

            this.tlpIndicadores.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.tlpIndicadores.Location =
                new System.Drawing.Point(24, 104);

            this.tlpIndicadores.Name =
                "tlpIndicadores";

            this.tlpIndicadores.RowCount = 1;

            this.tlpIndicadores.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent,
                    100F));

            this.tlpIndicadores.Size =
                new System.Drawing.Size(952, 142);

            this.tlpIndicadores.TabIndex = 2;

            // pnlCardChoferes
            this.pnlCardChoferes.Controls.Add(
                this.picIconoChoferes);

            this.pnlCardChoferes.Controls.Add(
                this.lblTituloChoferes);

            this.pnlCardChoferes.Controls.Add(
                this.lblValorChoferes);

            this.pnlCardChoferes.Controls.Add(
                this.lblDetalleChoferes);

            this.pnlCardChoferes.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlCardChoferes.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    0,
                    9,
                    0);

            this.pnlCardChoferes.Name =
                "pnlCardChoferes";

            this.pnlCardChoferes.Size =
                new System.Drawing.Size(
                    229,
                    142);

            this.pnlCardChoferes.TabIndex = 0;

            // picIconoChoferes
            this.picIconoChoferes.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.picIconoChoferes.Location =
                new System.Drawing.Point(
                    183,
                    18);

            this.picIconoChoferes.Name =
                "picIconoChoferes";

            this.picIconoChoferes.Size =
                new System.Drawing.Size(
                    28,
                    28);

            this.picIconoChoferes.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picIconoChoferes.TabIndex =
                3;

            this.picIconoChoferes.TabStop =
                false;

            // lblTituloChoferes
            this.lblTituloChoferes.AutoSize = true;

            this.lblTituloChoferes.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloChoferes.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblTituloChoferes.Location =
                new System.Drawing.Point(18, 18);

            this.lblTituloChoferes.Name =
                "lblTituloChoferes";

            this.lblTituloChoferes.Text =
                "Choferes";

            // lblValorChoferes
            this.lblValorChoferes.AutoSize = true;

            this.lblValorChoferes.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    22F,
                    System.Drawing.FontStyle.Bold);

            this.lblValorChoferes.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblValorChoferes.Location =
                new System.Drawing.Point(16, 44);

            this.lblValorChoferes.Name =
                "lblValorChoferes";

            this.lblValorChoferes.Text =
                "0 de 0";

            // lblDetalleChoferes
            this.lblDetalleChoferes.AutoSize = true;

            this.lblDetalleChoferes.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblDetalleChoferes.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblDetalleChoferes.Location =
                new System.Drawing.Point(19, 98);

            this.lblDetalleChoferes.Name =
                "lblDetalleChoferes";

            this.lblDetalleChoferes.Text =
                "Sin registros";

            // pnlCardAutobuses
            this.pnlCardAutobuses.Controls.Add(
                this.picIconoAutobuses);

            this.pnlCardAutobuses.Controls.Add(
                this.lblTituloAutobuses);

            this.pnlCardAutobuses.Controls.Add(
                this.lblValorAutobuses);

            this.pnlCardAutobuses.Controls.Add(
                this.lblDetalleAutobuses);

            this.pnlCardAutobuses.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlCardAutobuses.Margin =
                new System.Windows.Forms.Padding(
                    3,
                    0,
                    6,
                    0);

            this.pnlCardAutobuses.Name =
                "pnlCardAutobuses";

            this.pnlCardAutobuses.Size =
                new System.Drawing.Size(
                    229,
                    142);

            this.pnlCardAutobuses.TabIndex = 1;

            // picIconoAutobuses
            this.picIconoAutobuses.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.picIconoAutobuses.Location =
                new System.Drawing.Point(
                    183,
                    18);

            this.picIconoAutobuses.Name =
                "picIconoAutobuses";

            this.picIconoAutobuses.Size =
                new System.Drawing.Size(
                    28,
                    28);

            this.picIconoAutobuses.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picIconoAutobuses.TabIndex =
                3;

            this.picIconoAutobuses.TabStop =
                false;

            // lblTituloAutobuses
            this.lblTituloAutobuses.AutoSize = true;

            this.lblTituloAutobuses.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloAutobuses.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblTituloAutobuses.Location =
                new System.Drawing.Point(18, 18);

            this.lblTituloAutobuses.Name =
                "lblTituloAutobuses";

            this.lblTituloAutobuses.Text =
                "Autobuses";

            // lblValorAutobuses
            this.lblValorAutobuses.AutoSize = true;

            this.lblValorAutobuses.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    22F,
                    System.Drawing.FontStyle.Bold);

            this.lblValorAutobuses.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblValorAutobuses.Location =
                new System.Drawing.Point(16, 44);

            this.lblValorAutobuses.Name =
                "lblValorAutobuses";

            this.lblValorAutobuses.Text =
                "0 de 0";

            // lblDetalleAutobuses
            this.lblDetalleAutobuses.AutoSize = true;

            this.lblDetalleAutobuses.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblDetalleAutobuses.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblDetalleAutobuses.Location =
                new System.Drawing.Point(19, 98);

            this.lblDetalleAutobuses.Name =
                "lblDetalleAutobuses";

            this.lblDetalleAutobuses.Text =
                "Sin registros";

            // pnlCardRutas
            this.pnlCardRutas.Controls.Add(
                this.picIconoRutas);

            this.pnlCardRutas.Controls.Add(
                this.lblTituloRutas);

            this.pnlCardRutas.Controls.Add(
                this.lblValorRutas);

            this.pnlCardRutas.Controls.Add(
                this.lblDetalleRutas);

            this.pnlCardRutas.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlCardRutas.Margin =
                new System.Windows.Forms.Padding(
                    6,
                    0,
                    3,
                    0);

            this.pnlCardRutas.Name =
                "pnlCardRutas";

            this.pnlCardRutas.Size =
                new System.Drawing.Size(
                    229,
                    142);

            this.pnlCardRutas.TabIndex = 2;

            // picIconoRutas
            this.picIconoRutas.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.picIconoRutas.Location =
                new System.Drawing.Point(
                    183,
                    18);

            this.picIconoRutas.Name =
                "picIconoRutas";

            this.picIconoRutas.Size =
                new System.Drawing.Size(
                    28,
                    28);

            this.picIconoRutas.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picIconoRutas.TabIndex =
                3;

            this.picIconoRutas.TabStop =
                false;

            // lblTituloRutas
            this.lblTituloRutas.AutoSize = true;

            this.lblTituloRutas.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloRutas.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblTituloRutas.Location =
                new System.Drawing.Point(18, 18);

            this.lblTituloRutas.Name =
                "lblTituloRutas";

            this.lblTituloRutas.Text =
                "Rutas";

            // lblValorRutas
            this.lblValorRutas.AutoSize = true;

            this.lblValorRutas.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    22F,
                    System.Drawing.FontStyle.Bold);

            this.lblValorRutas.ForeColor =
                System.Drawing.Color.FromArgb(
                    20,
                    33,
                    61);

            this.lblValorRutas.Location =
                new System.Drawing.Point(16, 44);

            this.lblValorRutas.Name =
                "lblValorRutas";

            this.lblValorRutas.Text =
                "0 de 0";

            // lblDetalleRutas
            this.lblDetalleRutas.AutoSize = true;

            this.lblDetalleRutas.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblDetalleRutas.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblDetalleRutas.Location =
                new System.Drawing.Point(19, 98);

            this.lblDetalleRutas.Name =
                "lblDetalleRutas";

            this.lblDetalleRutas.Text =
                "Sin registros";

            // pnlCardAsignaciones
            this.pnlCardAsignaciones.Controls.Add(
                this.picIconoAsignaciones);

            this.pnlCardAsignaciones.Controls.Add(
                this.lblTituloAsignacionesActivas);

            this.pnlCardAsignaciones.Controls.Add(
                this.lblValorAsignaciones);

            this.pnlCardAsignaciones.Controls.Add(
                this.lblDetalleAsignaciones);

            this.pnlCardAsignaciones.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlCardAsignaciones.Margin =
                new System.Windows.Forms.Padding(
                    9,
                    0,
                    0,
                    0);

            this.pnlCardAsignaciones.Name =
                "pnlCardAsignaciones";

            this.pnlCardAsignaciones.Size =
                new System.Drawing.Size(
                    229,
                    142);

            this.pnlCardAsignaciones.TabIndex = 3;

            // picIconoAsignaciones
            this.picIconoAsignaciones.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.picIconoAsignaciones.Location =
                new System.Drawing.Point(
                    183,
                    18);

            this.picIconoAsignaciones.Name =
                "picIconoAsignaciones";

            this.picIconoAsignaciones.Size =
                new System.Drawing.Size(
                    28,
                    28);

            this.picIconoAsignaciones.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picIconoAsignaciones.TabIndex =
                3;

            this.picIconoAsignaciones.TabStop =
                false;

            // lblTituloAsignacionesActivas
            this.lblTituloAsignacionesActivas.AutoSize = true;

            this.lblTituloAsignacionesActivas.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloAsignacionesActivas.ForeColor =
                System.Drawing.Color.FromArgb(
                    64,
                    91,
                    115);

            this.lblTituloAsignacionesActivas.Location =
                new System.Drawing.Point(18, 18);

            this.lblTituloAsignacionesActivas.Name =
                "lblTituloAsignacionesActivas";

            this.lblTituloAsignacionesActivas.Text =
                "Asignaciones activas";

            // lblValorAsignaciones
            this.lblValorAsignaciones.AutoSize = true;

            this.lblValorAsignaciones.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    22F,
                    System.Drawing.FontStyle.Bold);

            this.lblValorAsignaciones.ForeColor =
                System.Drawing.Color.FromArgb(
                    252,
                    163,
                    17);

            this.lblValorAsignaciones.Location =
                new System.Drawing.Point(16, 44);

            this.lblValorAsignaciones.Name =
                "lblValorAsignaciones";

            this.lblValorAsignaciones.Text =
                "0";

            // lblDetalleAsignaciones
            this.lblDetalleAsignaciones.AutoSize = true;

            this.lblDetalleAsignaciones.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F);

            this.lblDetalleAsignaciones.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblDetalleAsignaciones.Location =
                new System.Drawing.Point(19, 98);

            this.lblDetalleAsignaciones.Name =
                "lblDetalleAsignaciones";

            this.lblDetalleAsignaciones.Text =
                "Asignaciones activas";

            // tlpSecciones
            this.tlpSecciones.ColumnCount = 2;

            this.tlpSecciones.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    60F));

            this.tlpSecciones.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent,
                    40F));

            this.tlpSecciones.Controls.Add(
                this.pnlAsignaciones,
                0,
                0);

            this.tlpSecciones.Controls.Add(
                this.pnlAutobuses,
                1,
                0);

            this.tlpSecciones.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.tlpSecciones.Location =
                new System.Drawing.Point(24, 246);

            this.tlpSecciones.Name =
                "tlpSecciones";

            this.tlpSecciones.Padding =
                new System.Windows.Forms.Padding(
                    0,
                    18,
                    0,
                    0);

            this.tlpSecciones.RowCount = 1;

            this.tlpSecciones.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent,
                    100F));

            this.tlpSecciones.Size =
                new System.Drawing.Size(952, 330);

            this.tlpSecciones.TabIndex = 3;

            // pnlAsignaciones
            this.pnlAsignaciones.Controls.Add(
                this.dgvAsignaciones);

            this.pnlAsignaciones.Controls.Add(
                this.lblAsignacionesVacio);

            this.pnlAsignaciones.Controls.Add(
                this.lblTituloAsignaciones);

            this.pnlAsignaciones.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlAsignaciones.Margin =
                new System.Windows.Forms.Padding(
                    0,
                    0,
                    9,
                    0);

            this.pnlAsignaciones.Name =
                "pnlAsignaciones";

            this.pnlAsignaciones.Padding =
                new System.Windows.Forms.Padding(
                    18);

            this.pnlAsignaciones.TabIndex = 0;

            // lblTituloAsignaciones
            this.lblTituloAsignaciones.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.lblTituloAsignaciones.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    11F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloAsignaciones.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblTituloAsignaciones.Name =
                "lblTituloAsignaciones";

            this.lblTituloAsignaciones.Size =
                new System.Drawing.Size(535, 34);

            this.lblTituloAsignaciones.Text =
                "Asignaciones recientes";

            // dgvAsignaciones
            this.dgvAsignaciones.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.dgvAsignaciones.Location =
                new System.Drawing.Point(18, 52);

            this.dgvAsignaciones.Name =
                "dgvAsignaciones";

            this.dgvAsignaciones.Size =
                new System.Drawing.Size(535, 242);

            this.dgvAsignaciones.TabIndex = 1;

            // lblAsignacionesVacio
            this.lblAsignacionesVacio.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblAsignacionesVacio.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblAsignacionesVacio.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblAsignacionesVacio.Name =
                "lblAsignacionesVacio";

            this.lblAsignacionesVacio.Size =
                new System.Drawing.Size(535, 242);

            this.lblAsignacionesVacio.Text =
                "No hay asignaciones recientes.";

            this.lblAsignacionesVacio.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblAsignacionesVacio.Visible = false;

            // pnlAutobuses
            this.pnlAutobuses.Controls.Add(
                this.dgvAutobuses);

            this.pnlAutobuses.Controls.Add(
                this.lblAutobusesVacio);

            this.pnlAutobuses.Controls.Add(
                this.lblTituloAutobusesNoDisponibles);

            this.pnlAutobuses.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlAutobuses.Margin =
                new System.Windows.Forms.Padding(
                    9,
                    0,
                    0,
                    0);

            this.pnlAutobuses.Name =
                "pnlAutobuses";

            this.pnlAutobuses.Padding =
                new System.Windows.Forms.Padding(
                    18);

            this.pnlAutobuses.TabIndex = 1;

            // lblTituloAutobusesNoDisponibles
            this.lblTituloAutobusesNoDisponibles.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.lblTituloAutobusesNoDisponibles.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    11F,
                    System.Drawing.FontStyle.Bold);

            this.lblTituloAutobusesNoDisponibles.ForeColor =
                System.Drawing.Color.FromArgb(
                    13,
                    13,
                    13);

            this.lblTituloAutobusesNoDisponibles.Name =
                "lblTituloAutobusesNoDisponibles";

            this.lblTituloAutobusesNoDisponibles.Size =
                new System.Drawing.Size(344, 34);

            this.lblTituloAutobusesNoDisponibles.Text =
                "Autobuses no disponibles";

            // dgvAutobuses
            this.dgvAutobuses.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.dgvAutobuses.Location =
                new System.Drawing.Point(18, 52);

            this.dgvAutobuses.Name =
                "dgvAutobuses";

            this.dgvAutobuses.Size =
                new System.Drawing.Size(344, 242);

            this.dgvAutobuses.TabIndex = 1;

            // lblAutobusesVacio
            this.lblAutobusesVacio.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblAutobusesVacio.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F);

            this.lblAutobusesVacio.ForeColor =
                System.Drawing.Color.FromArgb(
                    123,
                    146,
                    166);

            this.lblAutobusesVacio.Name =
                "lblAutobusesVacio";

            this.lblAutobusesVacio.Size =
                new System.Drawing.Size(344, 242);

            this.lblAutobusesVacio.Text =
                "Todos los autobuses están disponibles.";

            this.lblAutobusesVacio.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblAutobusesVacio.Visible = false;

            // ucDashboard
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Dpi;

            this.AutoScroll = true;

            this.BackColor =
                System.Drawing.Color.FromArgb(
                    242,
                    242,
                    242);

            this.Controls.Add(
                this.tlpSecciones);

            this.Controls.Add(
                this.tlpIndicadores);

            this.Controls.Add(
                this.lblError);

            this.Controls.Add(
                this.pnlHerramientas);

            this.Name =
                "ucDashboard";

            this.Padding =
                new System.Windows.Forms.Padding(
                    24);

            this.Size =
                new System.Drawing.Size(1000, 600);

            this.SizeChanged +=
                new System.EventHandler(
                    this.ucDashboard_SizeChanged);

            this.pnlHerramientas.ResumeLayout(false);

            this.tlpIndicadores.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoChoferes)).EndInit();

            this.pnlCardChoferes.ResumeLayout(false);
            this.pnlCardChoferes.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoAutobuses)).EndInit();

            this.pnlCardAutobuses.ResumeLayout(false);
            this.pnlCardAutobuses.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoRutas)).EndInit();

            this.pnlCardRutas.ResumeLayout(false);
            this.pnlCardRutas.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.picIconoAsignaciones)).EndInit();

            this.pnlCardAsignaciones.ResumeLayout(false);
            this.pnlCardAsignaciones.PerformLayout();

            this.tlpSecciones.ResumeLayout(false);

            this.pnlAsignaciones.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAsignaciones)).EndInit();

            this.pnlAutobuses.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvAutobuses)).EndInit();

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHerramientas;
        private Krypton.Toolkit.KryptonButton btnActualizar;

        private System.Windows.Forms.Label lblError;

        private System.Windows.Forms.TableLayoutPanel tlpIndicadores;

        private System.Windows.Forms.Panel pnlCardChoferes;
        private System.Windows.Forms.PictureBox picIconoChoferes;
        private System.Windows.Forms.Label lblTituloChoferes;
        private System.Windows.Forms.Label lblValorChoferes;
        private System.Windows.Forms.Label lblDetalleChoferes;

        private System.Windows.Forms.Panel pnlCardAutobuses;
        private System.Windows.Forms.PictureBox picIconoAutobuses;
        private System.Windows.Forms.Label lblTituloAutobuses;
        private System.Windows.Forms.Label lblValorAutobuses;
        private System.Windows.Forms.Label lblDetalleAutobuses;

        private System.Windows.Forms.Panel pnlCardRutas;
        private System.Windows.Forms.PictureBox picIconoRutas;
        private System.Windows.Forms.Label lblTituloRutas;
        private System.Windows.Forms.Label lblValorRutas;
        private System.Windows.Forms.Label lblDetalleRutas;

        private System.Windows.Forms.Panel pnlCardAsignaciones;
        private System.Windows.Forms.PictureBox picIconoAsignaciones;
        private System.Windows.Forms.Label lblTituloAsignacionesActivas;
        private System.Windows.Forms.Label lblValorAsignaciones;
        private System.Windows.Forms.Label lblDetalleAsignaciones;

        private System.Windows.Forms.TableLayoutPanel tlpSecciones;

        private System.Windows.Forms.Panel pnlAsignaciones;
        private System.Windows.Forms.Label lblTituloAsignaciones;
        private System.Windows.Forms.DataGridView dgvAsignaciones;
        private System.Windows.Forms.Label lblAsignacionesVacio;

        private System.Windows.Forms.Panel pnlAutobuses;
        private System.Windows.Forms.Label lblTituloAutobusesNoDisponibles;
        private System.Windows.Forms.DataGridView dgvAutobuses;
        private System.Windows.Forms.Label lblAutobusesVacio;
    }
}