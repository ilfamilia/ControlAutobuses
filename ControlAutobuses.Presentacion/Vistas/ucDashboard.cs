using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Vistas
{
    public partial class ucDashboard : UserControl
    {
        private readonly DashboardControlador _dashboardControlador;
        private string _ultimaActualizacion;

        public event EventHandler UltimaActualizacionCambiada;

        public string UltimaActualizacion
        {
            get
            {
                return _ultimaActualizacion;
            }
        }

        public ucDashboard()
        {
            InitializeComponent();

            _ultimaActualizacion =
                "Sin actualizar";

            ConfigurarEstilos();
            ConfigurarTablas();
            AjustarDistribucion();
        }

        public ucDashboard(
            DashboardControlador dashboardControlador)
            : this()
        {
            _dashboardControlador = dashboardControlador
                ?? throw new ArgumentNullException(
                    nameof(dashboardControlador));
        }

        private void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            CargarDashboard();
        }

        private void ucDashboard_SizeChanged(
            object sender,
            EventArgs e)
        {
            AjustarDistribucion();
        }

        public void Recargar()
        {
            if (_dashboardControlador != null)
            {
                CargarDashboard();
            }
        }

        public void ReiniciarVista()
        {
            Recargar();
            RestablecerEstadoVisual();
        }

        private void RestablecerEstadoVisual()
        {
            dgvAsignaciones.ClearSelection();
            dgvAsignaciones.CurrentCell = null;

            if (dgvAsignaciones.Rows.Count > 0)
            {
                dgvAsignaciones
                    .FirstDisplayedScrollingRowIndex =
                    0;
            }

            dgvAutobuses.ClearSelection();
            dgvAutobuses.CurrentCell = null;

            if (dgvAutobuses.Rows.Count > 0)
            {
                dgvAutobuses
                    .FirstDisplayedScrollingRowIndex =
                    0;
            }

            AutoScrollPosition =
                Point.Empty;
        }

        private void CargarDashboard()
        {
            OcultarError();

            try
            {
                btnActualizar.Enabled = false;
                Cursor = Cursors.WaitCursor;

                DashboardContadoresDto contadores =
                    _dashboardControlador.ObtenerContadores();

                List<DashboardAsignacionRecienteDto> asignaciones =
                    _dashboardControlador
                        .ListarAsignacionesRecientes(5);

                List<DashboardAutobusNoDisponibleDto> autobuses =
                    _dashboardControlador
                        .ListarAutobusesNoDisponibles();

                MostrarContadores(contadores);
                MostrarAsignaciones(asignaciones);
                MostrarAutobusesNoDisponibles(autobuses);

                ActualizarUltimaActualizacion();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No se pudo cargar la información del dashboard.");
            }
            finally
            {
                btnActualizar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void ActualizarUltimaActualizacion()
        {
            _ultimaActualizacion =
                "Actualizado " +
                DateTime.Now.ToString(
                    "HH:mm");

            EventHandler manejador =
                UltimaActualizacionCambiada;

            if (manejador != null)
            {
                manejador(
                    this,
                    EventArgs.Empty);
            }
        }

        private void MostrarContadores(
            DashboardContadoresDto datos)
        {
            if (datos == null)
            {
                return;
            }

            lblValorChoferes.Text =
                FormatearRelacion(
                    datos.ChoferesDisponibles,
                    datos.TotalChoferes);

            lblDetalleChoferes.Text =
                FormatearPorcentaje(
                    datos.ChoferesDisponibles,
                    datos.TotalChoferes);

            lblValorAutobuses.Text =
                FormatearRelacion(
                    datos.AutobusesDisponibles,
                    datos.TotalAutobuses);

            lblDetalleAutobuses.Text =
                FormatearPorcentaje(
                    datos.AutobusesDisponibles,
                    datos.TotalAutobuses);

            lblValorRutas.Text =
                FormatearRelacion(
                    datos.RutasDisponibles,
                    datos.TotalRutas);

            lblDetalleRutas.Text =
                FormatearPorcentaje(
                    datos.RutasDisponibles,
                    datos.TotalRutas);

            lblValorAsignaciones.Text =
                datos.AsignacionesActivas.ToString();

            lblDetalleAsignaciones.Text =
                datos.AsignacionesActivas == 1
                    ? "Asignación activa"
                    : "Asignaciones activas";
        }

        private void MostrarAsignaciones(
            List<DashboardAsignacionRecienteDto> asignaciones)
        {
            dgvAsignaciones.Rows.Clear();

            if (asignaciones == null ||
                asignaciones.Count == 0)
            {
                dgvAsignaciones.Visible = false;
                lblAsignacionesVacio.Visible = true;
                return;
            }

            foreach (DashboardAsignacionRecienteDto asignacion
                in asignaciones)
            {
                string autobus =
                    asignacion.PlacaAutobus;

                string ruta =
                    string.Format(
                        "{0} · {1}",
                        asignacion.CodigoRuta,
                        asignacion.NombreRuta);

                string fechaInicio =
                    asignacion.FechaHoraInicio
                        .ToString("dd/MM/yyyy HH:mm");

                string fechaFin =
                    asignacion.FechaHoraFin.HasValue
                        ? asignacion.FechaHoraFin.Value
                            .ToString("dd/MM/yyyy HH:mm")
                        : "—";

                dgvAsignaciones.Rows.Add(
                    asignacion.NombreChofer,
                    autobus,
                    ruta,
                    asignacion.Estado,
                    fechaInicio,
                    fechaFin);
            }

            lblAsignacionesVacio.Visible = false;
            dgvAsignaciones.Visible = true;

            dgvAsignaciones.ClearSelection();
            dgvAsignaciones.CurrentCell = null;
        }

        private void MostrarAutobusesNoDisponibles(
            List<DashboardAutobusNoDisponibleDto> autobuses)
        {
            dgvAutobuses.Rows.Clear();

            if (autobuses == null ||
                autobuses.Count == 0)
            {
                dgvAutobuses.Visible = false;
                lblAutobusesVacio.Visible = true;
                return;
            }

            foreach (DashboardAutobusNoDisponibleDto autobus
                in autobuses)
            {
                string descripcion =
                    string.Format(
                        "{0} {1}",
                        autobus.Marca,
                        autobus.Modelo);

                dgvAutobuses.Rows.Add(
                    descripcion,
                    autobus.Placa,
                    autobus.Estado,
                    string.IsNullOrWhiteSpace(
                        autobus.MotivoNoDisponibilidad)
                        ? "—"
                        : autobus.MotivoNoDisponibilidad);
            }

            lblAutobusesVacio.Visible = false;
            dgvAutobuses.Visible = true;

            dgvAutobuses.ClearSelection();
            dgvAutobuses.CurrentCell = null;
        }

        private void ConfigurarEstilos()
        {
            EstilosBotones.AplicarSecundario(
                btnActualizar);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            picIconoChoferes.Image =
                Iconos.Dashboard.Choferes;

            picIconoAutobuses.Image =
                Iconos.Dashboard.Autobuses;

            picIconoRutas.Image =
                Iconos.Dashboard.Rutas;

            picIconoAsignaciones.Image =
                Iconos.Dashboard.Asignaciones;

            pnlCardChoferes.BackColor = PaletaColores.Superficie;
            pnlCardAutobuses.BackColor = PaletaColores.Superficie;
            pnlCardRutas.BackColor = PaletaColores.Superficie;
            pnlCardAsignaciones.BackColor = PaletaColores.Superficie;

            pnlAsignaciones.BackColor = PaletaColores.Superficie;
            pnlAutobuses.BackColor = PaletaColores.Superficie;

            lblError.Visible = false;
        }

        private void ConfigurarTablas()
        {
            ConfigurarTablaBase(
                dgvAsignaciones);

            ConfigurarTablaBase(
                dgvAutobuses);

            dgvAsignaciones.Columns.Clear();

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Chofer",
                    "Chofer",
                    17F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Placa",
                    "Placa",
                    12F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Ruta",
                    "Ruta",
                    25F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Estado",
                    "Estado",
                    11F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Inicio",
                    "Inicio",
                    17.5F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Fin",
                    "Fin",
                    17.5F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAutobuses.Columns.Clear();

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Autobus",
                    "Autobús",
                    26F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Placa",
                    "Placa",
                    16F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Estado",
                    "Estado",
                    22F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Motivo",
                    "Motivo",
                    36F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAsignaciones.CellFormatting +=
                dgvAsignaciones_CellFormatting;

            dgvAutobuses.CellFormatting +=
                dgvAutobuses_CellFormatting;
        }

        private static void ConfigurarTablaBase(
            DataGridView tabla)
        {
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.AllowUserToResizeRows = false;

            tabla.AutoGenerateColumns = false;

            tabla.BackgroundColor =
                PaletaColores.Superficie;

            tabla.BorderStyle =
                BorderStyle.None;

            tabla.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            tabla.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            tabla.ColumnHeadersHeightSizeMode =


                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;



            tabla.ColumnHeadersHeight =


                44;

            tabla.EnableHeadersVisualStyles = false;

            tabla.GridColor =
                PaletaColores.FondoHover;

            tabla.MultiSelect = false;
            tabla.ReadOnly = true;
            tabla.RowHeadersVisible = false;
            tabla.RowTemplate.Height = 46;

            tabla.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            tabla.ScrollBars =
                ScrollBars.Vertical;

            tabla.DefaultCellStyle.BackColor =
                PaletaColores.Superficie;

            tabla.DefaultCellStyle.ForeColor =
                PaletaColores.TextoPrincipal;

            tabla.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            tabla.DefaultCellStyle.SelectionBackColor =
                PaletaColores.Superficie;

            tabla.DefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoPrincipal;

            tabla.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            tabla.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.FondoAplicacion;

            tabla.ColumnHeadersDefaultCellStyle.ForeColor =
                PaletaColores.TextoSecundario;

            tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PaletaColores.FondoAplicacion;

            tabla.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoSecundario;

            tabla.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            tabla.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);
        }

        private static DataGridViewTextBoxColumn CrearColumna(
            string nombre,
            string encabezado,
            float peso,
            DataGridViewContentAlignment alineacion)
        {
            DataGridViewTextBoxColumn columna =
                new DataGridViewTextBoxColumn
                {
                    Name =
                        nombre,

                    HeaderText =
                        encabezado,

                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.Fill,

                    FillWeight =
                        peso,

                    SortMode =
                        DataGridViewColumnSortMode.NotSortable
                };

            columna.DefaultCellStyle.Alignment =
                alineacion;

            columna.HeaderCell.Style.Alignment =
                alineacion;

            return columna;
        }

        private void dgvAsignaciones_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvAsignaciones
                    .Columns[e.ColumnIndex]
                    .Name !=
                "Estado")
            {
                return;
            }

            AplicarEstiloEstado(
                e.CellStyle,
                Convert.ToString(
                    e.Value));
        }

        private void dgvAutobuses_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvAutobuses
                    .Columns[e.ColumnIndex]
                    .Name !=
                "Estado")
            {
                return;
            }

            AplicarEstiloEstado(
                e.CellStyle,
                Convert.ToString(
                    e.Value));
        }

        private static void AplicarEstiloEstado(
            DataGridViewCellStyle estilo,
            string estado)
        {
            estilo.BackColor =
                PaletaColores.Superficie;

            if (string.Equals(
                    estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(
                    estado,
                    "Disponible",
                    StringComparison.OrdinalIgnoreCase))
            {
                estilo.ForeColor =
                    PaletaColores.Exito;
            }
            else if (string.Equals(
                    estado,
                    "Finalizada",
                    StringComparison.OrdinalIgnoreCase))
            {
                estilo.ForeColor =
                    PaletaColores.TextoSecundario;
            }
            else if (string.Equals(
                    estado,
                    "Mantenimiento",
                    StringComparison.OrdinalIgnoreCase))
            {
                estilo.ForeColor =
                    PaletaColores.Advertencia;
            }
            else
            {
                estilo.ForeColor =
                    PaletaColores.Error;
            }

            estilo.SelectionBackColor =
                PaletaColores.Superficie;

            estilo.SelectionForeColor =
                estilo.ForeColor;
        }

        private void AjustarDistribucion()
        {
            if (Width >= 900)
            {
                ConfigurarIndicadoresCuatroColumnas();
                ConfigurarSeccionesDosColumnas();
            }
            else
            {
                ConfigurarIndicadoresDosColumnas();
                ConfigurarSeccionesUnaColumna();
            }
        }

        private void ConfigurarIndicadoresCuatroColumnas()
        {
            tlpIndicadores.SuspendLayout();

            tlpIndicadores.Controls.Clear();
            tlpIndicadores.ColumnStyles.Clear();

            tlpIndicadores.ColumnCount = 4;
            tlpIndicadores.RowCount = 1;

            for (int i = 0; i < 4; i++)
            {
                tlpIndicadores.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        25F));
            }

            tlpIndicadores.RowStyles.Clear();

            tlpIndicadores.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100F));

            tlpIndicadores.Controls.Add(
                pnlCardChoferes,
                0,
                0);

            tlpIndicadores.Controls.Add(
                pnlCardAutobuses,
                1,
                0);

            tlpIndicadores.Controls.Add(
                pnlCardRutas,
                2,
                0);

            tlpIndicadores.Controls.Add(
                pnlCardAsignaciones,
                3,
                0);

            tlpIndicadores.ResumeLayout();
        }

        private void ConfigurarIndicadoresDosColumnas()
        {
            tlpIndicadores.SuspendLayout();

            tlpIndicadores.Controls.Clear();
            tlpIndicadores.ColumnStyles.Clear();
            tlpIndicadores.RowStyles.Clear();

            tlpIndicadores.ColumnCount = 2;
            tlpIndicadores.RowCount = 2;

            tlpIndicadores.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    50F));

            tlpIndicadores.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    50F));

            tlpIndicadores.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    50F));

            tlpIndicadores.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    50F));

            tlpIndicadores.Controls.Add(
                pnlCardChoferes,
                0,
                0);

            tlpIndicadores.Controls.Add(
                pnlCardAutobuses,
                1,
                0);

            tlpIndicadores.Controls.Add(
                pnlCardRutas,
                0,
                1);

            tlpIndicadores.Controls.Add(
                pnlCardAsignaciones,
                1,
                1);

            tlpIndicadores.ResumeLayout();
        }

        private void ConfigurarSeccionesDosColumnas()
        {
            tlpSecciones.SuspendLayout();

            tlpSecciones.Controls.Clear();
            tlpSecciones.ColumnStyles.Clear();
            tlpSecciones.RowStyles.Clear();

            tlpSecciones.ColumnCount = 2;
            tlpSecciones.RowCount = 1;

            tlpSecciones.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    62F));

            tlpSecciones.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    38F));

            tlpSecciones.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100F));

            tlpSecciones.Controls.Add(
                pnlAsignaciones,
                0,
                0);

            tlpSecciones.Controls.Add(
                pnlAutobuses,
                1,
                0);

            tlpSecciones.ResumeLayout();
        }

        private void ConfigurarSeccionesUnaColumna()
        {
            tlpSecciones.SuspendLayout();

            tlpSecciones.Controls.Clear();
            tlpSecciones.ColumnStyles.Clear();
            tlpSecciones.RowStyles.Clear();

            tlpSecciones.ColumnCount = 1;
            tlpSecciones.RowCount = 2;

            tlpSecciones.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    100F));

            tlpSecciones.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    50F));

            tlpSecciones.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    50F));

            tlpSecciones.Controls.Add(
                pnlAsignaciones,
                0,
                0);

            tlpSecciones.Controls.Add(
                pnlAutobuses,
                0,
                1);

            tlpSecciones.ResumeLayout();
        }

        private static string FormatearRelacion(
            int disponibles,
            int total)
        {
            return string.Format(
                "{0} de {1}",
                disponibles,
                total);
        }

        private static string FormatearPorcentaje(
            int disponibles,
            int total)
        {
            if (total <= 0)
            {
                return "Sin registros";
            }

            decimal porcentaje =
                ((decimal)disponibles / total) * 100M;

            return string.Format(
                "{0:0}% disponibles",
                porcentaje);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void OcultarError()
        {
            lblError.Visible = false;
        }
    }
}