using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Dialogos;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Vistas
{
    public partial class ucAsignaciones : UserControl
    {
        private readonly AsignacionControlador
            _asignacionControlador;

        private readonly HistorialAsignacionControlador
            _historialAsignacionControlador;

        private readonly AutorizacionUsuario
            _autorizacion;

        private readonly ChoferControlador
            _choferControlador;

        private readonly AutobusControlador
            _autobusControlador;

        private readonly RutaControlador
            _rutaControlador;

        private List<AsignacionListadoDto>
            _asignaciones;

        private bool _cargandoTabla;
        private bool _actualizandoFiltroEstado;
        private bool _reiniciandoVista;
        private string _ultimaActualizacion;

        public event EventHandler UltimaActualizacionCambiada;

        public string UltimaActualizacion
        {
            get
            {
                return _ultimaActualizacion;
            }
        }

        public ucAsignaciones()
        {
            InitializeComponent();

            _asignaciones =
                new List<AsignacionListadoDto>();

            _ultimaActualizacion =
                "Sin actualizar";

            ConfigurarEstilos();
            ConfigurarTabla();
            ConfigurarEventos();
            AjustarDistribucion();
            MostrarDetalle(null);
        }

        public ucAsignaciones(
            AsignacionControlador asignacionControlador,
            HistorialAsignacionControlador historialAsignacionControlador,
            AutorizacionUsuario autorizacion,
            ChoferControlador choferControlador,
            AutobusControlador autobusControlador,
            RutaControlador rutaControlador)
            : this()
        {
            _asignacionControlador =
                asignacionControlador
                ?? throw new ArgumentNullException(
                    nameof(asignacionControlador));

            _historialAsignacionControlador =
                historialAsignacionControlador
                ?? throw new ArgumentNullException(
                    nameof(historialAsignacionControlador));

            _autorizacion =
                autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));

            _choferControlador =
                choferControlador
                ?? throw new ArgumentNullException(
                    nameof(choferControlador));

            _autobusControlador =
                autobusControlador
                ?? throw new ArgumentNullException(
                    nameof(autobusControlador));

            _rutaControlador =
                rutaControlador
                ?? throw new ArgumentNullException(
                    nameof(rutaControlador));

            ConfigurarPermisos();
        }

        public int? IdAsignacionSeleccionada
        {
            get
            {
                AsignacionListadoDto asignacion =
                    ObtenerAsignacionSeleccionada();

                return asignacion?.IdAsignacion;
            }
        }

        private void ConfigurarEventos()
        {
            btnNuevaAsignacion.Click +=
                btnNuevaAsignacion_Click;

            btnHistorial.Click +=
                btnHistorial_Click;

            btnFinalizar.Click +=
                btnFinalizar_Click;

            btnCancelar.Click +=
                btnCancelar_Click;

            pnlDetalle.SizeChanged +=
                pnlDetalle_SizeChanged;
        }

        private void ucAsignaciones_SizeChanged(
            object sender,
            EventArgs e)
        {
            AjustarDistribucion();
        }

        private void pnlDetalle_SizeChanged(
            object sender,
            EventArgs e)
        {
            AjustarDetalle();
        }

        private void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            CargarAsignaciones();
        }

        private void btnNuevaAsignacion_Click(
            object sender,
            EventArgs e)
        {
            AbrirNuevaAsignacion();
        }

        private void btnHistorial_Click(
            object sender,
            EventArgs e)
        {
            AbrirHistorial();
        }

        private void btnFinalizar_Click(
            object sender,
            EventArgs e)
        {
            AbrirFinalizarAsignacion();
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            AbrirCancelarAsignacion();
        }

        private void txtBuscar_TextChanged(
            object sender,
            EventArgs e)
        {
            if (_reiniciandoVista)
            {
                return;
            }

            AplicarFiltros();
        }

        private void cmbEstado_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_actualizandoFiltroEstado ||
                _reiniciandoVista)
            {
                return;
            }

            AplicarFiltros();
        }

        private void dgvAsignaciones_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoTabla)
            {
                return;
            }

            CargarDetalleSeleccionado();
        }

        public void Recargar()
        {
            if (_asignacionControlador != null)
            {
                CargarAsignaciones();
            }
        }

        public void ReiniciarVista()
        {
            _reiniciandoVista =
                true;

            try
            {
                txtBuscar.Clear();

                if (cmbEstado.Items.Count > 0)
                {
                    cmbEstado.SelectedIndex =
                        0;
                }
            }
            finally
            {
                _reiniciandoVista =
                    false;
            }

            Recargar();
            RestablecerEstadoVisual();
        }

        private void RestablecerEstadoVisual()
        {
            _cargandoTabla =
                true;

            try
            {
                dgvAsignaciones.ClearSelection();
                dgvAsignaciones.CurrentCell = null;

                if (dgvAsignaciones.Rows.Count > 0)
                {
                    dgvAsignaciones
                        .FirstDisplayedScrollingRowIndex =
                        0;
                }
            }
            finally
            {
                _cargandoTabla =
                    false;
            }

            MostrarDetalle(
                null);

            pnlDetalle.AutoScrollPosition =
                Point.Empty;

            AutoScrollPosition =
                Point.Empty;
        }

        private void AbrirNuevaAsignacion()
        {
            using (dlgNuevaAsignacion dialogo =
                new dlgNuevaAsignacion(
                    _asignacionControlador,
                    _choferControlador,
                    _autobusControlador,
                    _rutaControlador))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarAsignaciones();
                }
            }
        }

        private void AbrirHistorial()
        {
            AsignacionListadoDto asignacion =
                ObtenerAsignacionSeleccionada();

            int? idAsignacion =
                asignacion?.IdAsignacion;

            using (dlgHistorialAsignaciones dialogo =
                new dlgHistorialAsignaciones(
                    _historialAsignacionControlador,
                    idAsignacion))
            {
                dialogo.ShowDialog(
                    FindForm());
            }
        }

        private void AbrirFinalizarAsignacion()
        {
            AsignacionListadoDto asignacion =
                ObtenerAsignacionSeleccionada();

            if (asignacion == null)
            {
                MostrarError(
                    "Debes seleccionar una asignación.");

                return;
            }

            if (!string.Equals(
                    asignacion.Estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                MostrarError(
                    "Solo las asignaciones activas pueden finalizarse.");

                return;
            }

            using (dlgFinalizarAsignacion dialogo =
                new dlgFinalizarAsignacion(
                    _asignacionControlador,
                    asignacion.IdAsignacion))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarAsignaciones();
                }
            }
        }

        private void AbrirCancelarAsignacion()
        {
            AsignacionListadoDto asignacion =
                ObtenerAsignacionSeleccionada();

            if (asignacion == null)
            {
                MostrarError(
                    "Debes seleccionar una asignación.");

                return;
            }

            if (!string.Equals(
                    asignacion.Estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                MostrarError(
                    "Solo las asignaciones activas pueden cancelarse.");

                return;
            }

            using (dlgCancelarAsignacion dialogo =
                new dlgCancelarAsignacion(
                    _asignacionControlador,
                    asignacion.IdAsignacion))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarAsignaciones();
                }
            }
        }

        private void CargarAsignaciones()
        {
            OcultarError();

            try
            {
                btnActualizar.Enabled =
                    false;

                Cursor =
                    Cursors.WaitCursor;

                _asignaciones =
                    _asignacionControlador.Listar()
                    ?? new List<AsignacionListadoDto>();

                ConfigurarEstadosDisponibles();
                AplicarFiltros();

                ActualizarUltimaActualizacion();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(
                    ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(
                    ex.Message);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No se pudieron cargar las asignaciones.");
            }
            finally
            {
                btnActualizar.Enabled =
                    true;

                Cursor =
                    Cursors.Default;
            }
        }

        private void ConfigurarEstadosDisponibles()
        {
            string estadoSeleccionado =
                Convert.ToString(
                    cmbEstado.SelectedItem);

            List<string> estados =
                _asignaciones
                    .Where(
                        x =>
                            !string.IsNullOrWhiteSpace(
                                x.Estado))
                    .Select(
                        x =>
                            x.Estado.Trim())
                    .Distinct(
                        StringComparer.OrdinalIgnoreCase)
                    .OrderBy(
                        x => x)
                    .ToList();

            _actualizandoFiltroEstado =
                true;

            cmbEstado.BeginUpdate();

            try
            {
                cmbEstado.Items.Clear();

                cmbEstado.Items.Add(
                    "Todos");

                foreach (string estado in estados)
                {
                    cmbEstado.Items.Add(
                        estado);
                }

                if (!string.IsNullOrWhiteSpace(
                        estadoSeleccionado))
                {
                    int indice =
                        BuscarIndiceEstado(
                            estadoSeleccionado);

                    cmbEstado.SelectedIndex =
                        indice >= 0
                            ? indice
                            : 0;
                }
                else
                {
                    cmbEstado.SelectedIndex =
                        0;
                }
            }
            finally
            {
                cmbEstado.EndUpdate();

                _actualizandoFiltroEstado =
                    false;
            }
        }

        private int BuscarIndiceEstado(
            string estado)
        {
            for (int i = 0;
                i < cmbEstado.Items.Count;
                i++)
            {
                if (string.Equals(
                        Convert.ToString(
                            cmbEstado.Items[i]),
                        estado,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        private void AplicarFiltros()
        {
            if (_asignaciones == null)
            {
                return;
            }

            string busqueda =
                txtBuscar.Text.Trim();

            string estado =
                Convert.ToString(
                    cmbEstado.SelectedItem);

            IEnumerable<AsignacionListadoDto> consulta =
                _asignaciones;

            if (!string.IsNullOrWhiteSpace(
                    busqueda))
            {
                consulta =
                    consulta.Where(
                        x =>
                            Contiene(
                                x.NombreChofer,
                                busqueda)
                            ||
                            Contiene(
                                x.Autobus,
                                busqueda)
                            ||
                            Contiene(
                                x.PlacaAutobus,
                                busqueda)
                            ||
                            Contiene(
                                x.CodigoRuta,
                                busqueda)
                            ||
                            Contiene(
                                x.NombreRuta,
                                busqueda)
                            ||
                            Contiene(
                                x.NombreUsuario,
                                busqueda));
            }

            if (!string.IsNullOrWhiteSpace(
                    estado)
                &&
                !string.Equals(
                    estado,
                    "Todos",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x =>
                            string.Equals(
                                x.Estado,
                                estado,
                                StringComparison.OrdinalIgnoreCase));
            }

            MostrarAsignaciones(
                consulta.ToList());
        }

        private void MostrarAsignaciones(
            List<AsignacionListadoDto> asignaciones)
        {
            _cargandoTabla =
                true;

            try
            {
                dgvAsignaciones.Rows.Clear();

                foreach (
                    AsignacionListadoDto asignacion
                    in asignaciones)
                {
                    int indice =
                        dgvAsignaciones.Rows.Add(
                            asignacion.NombreChofer,
                            FormatearAutobus(
                                asignacion),
                            FormatearRuta(
                                asignacion),
                            asignacion.FechaHoraInicio
                                .ToString(
                                    "dd/MM/yyyy HH:mm"),
                            asignacion.FechaHoraFin.HasValue
                                ? asignacion.FechaHoraFin.Value
                                    .ToString(
                                        "dd/MM/yyyy HH:mm")
                                : "—",
                            asignacion.Estado);

                    dgvAsignaciones
                        .Rows[indice]
                        .Tag =
                        asignacion;
                }

                bool hayResultados =
                    asignaciones.Count > 0;

                dgvAsignaciones.Visible =
                    hayResultados;

                pnlEstadoVacio.Visible =
                    !hayResultados;

                if (!hayResultados)
                {
                    bool hayAsignacionesRegistradas =
                        _asignaciones != null
                        &&
                        _asignaciones.Count > 0;

                    lblEstadoVacio.Text =
                        hayAsignacionesRegistradas
                            ? "No hay asignaciones que coincidan con los filtros actuales."
                            : "Aún no hay asignaciones registradas.";
                }

                if (hayResultados)
                {
                    dgvAsignaciones.ClearSelection();
                    dgvAsignaciones.CurrentCell = null;
                }
            }
            finally
            {
                _cargandoTabla =
                    false;
            }

            MostrarDetalle(
                null);
        }

        private void CargarDetalleSeleccionado()
        {
            AsignacionListadoDto seleccionada =
                ObtenerAsignacionSeleccionada();

            if (seleccionada == null)
            {
                MostrarDetalle(
                    null);

                return;
            }

            try
            {
                AsignacionDetalleDto detalle =
                    _asignacionControlador
                        .ObtenerPorId(
                            seleccionada.IdAsignacion);

                MostrarDetalle(
                    detalle);
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(
                    ex.Message);

                MostrarDetalle(
                    null);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(
                    ex.Message);

                MostrarDetalle(
                    null);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No se pudo cargar el detalle de la asignación.");

                MostrarDetalle(
                    null);
            }
        }

        private AsignacionListadoDto
            ObtenerAsignacionSeleccionada()
        {
            if (dgvAsignaciones.CurrentRow == null)
            {
                return null;
            }

            return dgvAsignaciones
                .CurrentRow
                .Tag
                as AsignacionListadoDto;
        }

        private void MostrarDetalle(
            AsignacionDetalleDto detalle)
        {
            bool hayDetalle =
                detalle != null;

            lblValorChofer.Text =
                hayDetalle
                    ? detalle.NombreChofer
                    : "—";

            lblValorCedula.Text =
                hayDetalle
                    ? detalle.CedulaChofer
                    : "—";

            lblValorLicencia.Text =
                hayDetalle
                    ? detalle.NumeroLicencia
                    : "—";

            lblValorAutobus.Text =
                hayDetalle
                    ? string.Format(
                        "{0} {1}",
                        detalle.MarcaAutobus,
                        detalle.ModeloAutobus)
                    : "—";

            lblValorPlaca.Text =
                hayDetalle
                    ? detalle.PlacaAutobus
                    : "—";

            lblValorRuta.Text =
                hayDetalle
                    ? string.Format(
                        "{0} · {1}",
                        detalle.CodigoRuta,
                        detalle.NombreRuta)
                    : "—";

            lblValorTrayecto.Text =
                hayDetalle
                    ? string.Format(
                        "{0} → {1}",
                        detalle.Origen,
                        detalle.Destino)
                    : "—";

            lblValorUsuario.Text =
                hayDetalle
                    ? detalle.NombreUsuarioCompleto
                    : "—";

            lblValorInicio.Text =
                hayDetalle
                    ? detalle.FechaHoraInicio
                        .ToString(
                            "dd/MM/yyyy HH:mm")
                    : "—";

            lblValorFin.Text =
                hayDetalle
                    ? detalle.FechaHoraFin.HasValue
                        ? detalle.FechaHoraFin.Value
                            .ToString(
                                "dd/MM/yyyy HH:mm")
                        : "—"
                    : "—";

            lblValorEstado.Text =
                hayDetalle
                    ? detalle.Estado
                    : "—";

            txtObservaciones.Text =
                hayDetalle &&
                !string.IsNullOrWhiteSpace(
                    detalle.Observaciones)
                    ? detalle.Observaciones
                    : "Sin observaciones.";

            ActualizarAcciones(
                detalle);
        }

        private void ActualizarAcciones(
            AsignacionDetalleDto detalle)
        {
            bool seleccionActiva =
                detalle != null
                &&
                string.Equals(
                    detalle.Estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase);

            btnFinalizar.Enabled =
                seleccionActiva
                &&
                _autorizacion != null
                &&
                _autorizacion.TienePermiso(
                    Permiso.FinalizarAsignacion);

            btnCancelar.Enabled =
                seleccionActiva
                &&
                _autorizacion != null
                &&
                _autorizacion.TienePermiso(
                    Permiso.CancelarAsignacion);
        }

        private void ConfigurarPermisos()
        {
            btnNuevaAsignacion.Visible =
                _autorizacion.TienePermiso(
                    Permiso.CrearAsignacion);

            btnHistorial.Visible =
                _autorizacion.TienePermiso(
                    Permiso.VerHistorialAsignacion);

            btnFinalizar.Visible =
                _autorizacion.TienePermiso(
                    Permiso.FinalizarAsignacion);

            btnCancelar.Visible =
                _autorizacion.TienePermiso(
                    Permiso.CancelarAsignacion);

            ActualizarAcciones(
                null);

            AjustarDetalle();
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

        private void ConfigurarEstilos()
        {
            EstilosBotones.AplicarPrincipal(
                btnNuevaAsignacion);

            btnNuevaAsignacion.Values.Image =
                Iconos.Acciones.Nuevo(
                    Iconos.RolVisual.Principal);

            EstilosBotones.AplicarSecundario(
                btnActualizar);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            EstilosBotones.AplicarSecundario(
                btnHistorial);

            btnHistorial.Values.Image =
                Iconos.Acciones.Historial(
                    Iconos.RolVisual.Secundario);

            EstilosBotones.AplicarSecundario(
                btnFinalizar);

            btnFinalizar.Values.Image =
                Iconos.Acciones.Finalizar(
                    Iconos.RolVisual.Secundario);

            EstilosBotones.AplicarPeligro(
                btnCancelar);

            btnCancelar.Values.Image =
                Iconos.Acciones.Cancelar(
                    Iconos.RolVisual.Peligro);

            ConfigurarEtiquetasDetalle();

            pnlTabla.BackColor =
                PaletaColores.Superficie;

            pnlDetalle.BackColor =
                PaletaColores.Superficie;

            pnlEstadoVacio.BackColor =
                PaletaColores.Superficie;

            lblError.Visible =
                false;
        }

        private void ConfigurarEtiquetasDetalle()
        {
            Label[] etiquetas =
            {
                lblChofer,
                lblCedula,
                lblLicencia,
                lblAutobus,
                lblPlaca,
                lblRuta,
                lblTrayecto,
                lblUsuario,
                lblInicio,
                lblFin,
                lblEstado,
                lblObservaciones
            };

            foreach (Label etiqueta in etiquetas)
            {
                etiqueta.Font =
                    new Font(
                        "Segoe UI Semibold",
                        8.5F,
                        FontStyle.Bold);

                etiqueta.ForeColor =
                    PaletaColores.TextoSecundario;
            }

            Label[] valores =
            {
                lblValorChofer,
                lblValorCedula,
                lblValorLicencia,
                lblValorAutobus,
                lblValorPlaca,
                lblValorRuta,
                lblValorTrayecto,
                lblValorUsuario,
                lblValorInicio,
                lblValorFin,
                lblValorEstado
            };

            foreach (Label valor in valores)
            {
                valor.Font =
                    new Font(
                        "Segoe UI",
                        9.5F);

                valor.ForeColor =
                    PaletaColores.TextoPrincipal;
            }

            txtObservaciones.Font =
                new Font(
                    "Segoe UI",
                    9F);

            txtObservaciones.ForeColor =
                PaletaColores.TextoSecundario;
        }

        private void ConfigurarTabla()
        {
            dgvAsignaciones.AllowUserToAddRows =
                false;

            dgvAsignaciones.AllowUserToDeleteRows =
                false;

            dgvAsignaciones.AllowUserToResizeRows =
                false;

            dgvAsignaciones.AutoGenerateColumns =
                false;

            dgvAsignaciones.BackgroundColor =
                PaletaColores.Superficie;

            dgvAsignaciones.BorderStyle =
                BorderStyle.None;

            dgvAsignaciones.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvAsignaciones.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvAsignaciones.ColumnHeadersHeight =
                44;

            dgvAsignaciones.EnableHeadersVisualStyles =
                false;

            dgvAsignaciones.GridColor =
                PaletaColores.FondoHover;

            dgvAsignaciones.MultiSelect =
                false;

            dgvAsignaciones.ReadOnly =
                true;

            dgvAsignaciones.RowHeadersVisible =
                false;

            dgvAsignaciones.RowTemplate.Height =
                46;

            dgvAsignaciones.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvAsignaciones.ScrollBars =
                ScrollBars.Vertical;

            dgvAsignaciones.DefaultCellStyle.BackColor =
                PaletaColores.Superficie;

            dgvAsignaciones.DefaultCellStyle.ForeColor =
                PaletaColores.TextoPrincipal;

            dgvAsignaciones.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvAsignaciones.DefaultCellStyle.SelectionBackColor =
                PaletaColores.Seleccion;

            dgvAsignaciones.DefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoPrincipal;

            dgvAsignaciones.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.FondoAplicacion;

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.ForeColor =
                PaletaColores.TextoSecundario;

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PaletaColores.FondoAplicacion;

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoSecundario;

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvAsignaciones.Columns.Clear();

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Chofer",
                    "Chofer",
                    17F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Autobus",
                    "Autobús",
                    17F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Ruta",
                    "Ruta",
                    21F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Inicio",
                    "Inicio",
                    17F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Fin",
                    "Fin",
                    17F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Estado",
                    "Estado",
                    11F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAsignaciones.CellFormatting +=
                dgvAsignaciones_CellFormatting;
        }

        private static DataGridViewTextBoxColumn
            CrearColumna(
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
            if (e.ColumnIndex < 0
                ||
                dgvAsignaciones
                    .Columns[e.ColumnIndex]
                    .Name != "Estado")
            {
                return;
            }

            string estado =
                Convert.ToString(
                    e.Value);

            if (string.Equals(
                    estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor =
                    PaletaColores.FondoExito;

                e.CellStyle.ForeColor =
                    PaletaColores.Exito;
            }
            else if (string.Equals(
                    estado,
                    "Finalizada",
                    StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor =
                    PaletaColores.FondoInformativo;

                e.CellStyle.ForeColor =
                    PaletaColores.TextoSecundario;
            }
            else
            {
                e.CellStyle.BackColor =
                    PaletaColores.FondoError;

                e.CellStyle.ForeColor =
                    PaletaColores.Error;
            }

            e.CellStyle.SelectionBackColor =
                e.CellStyle.BackColor;

            e.CellStyle.SelectionForeColor =
                e.CellStyle.ForeColor;
        }

        private void AjustarDetalle()
        {
            if (pnlDetalle == null ||
                flpAcciones == null)
            {
                return;
            }

            int anchoDisponible =
                pnlDetalle.ClientSize.Width
                - pnlDetalle.Padding.Left
                - pnlDetalle.Padding.Right;

            if (anchoDisponible <= 0)
            {
                return;
            }

            int izquierda =
                pnlDetalle.Padding.Left;

            Label[] valores =
            {
                lblValorChofer,
                lblValorCedula,
                lblValorLicencia,
                lblValorAutobus,
                lblValorPlaca,
                lblValorRuta,
                lblValorTrayecto,
                lblValorUsuario,
                lblValorInicio,
                lblValorFin,
                lblValorEstado
            };

            foreach (Label valor in valores)
            {
                valor.AutoSize =
                    false;

                valor.AutoEllipsis =
                    true;

                valor.Left =
                    izquierda + 1;

                valor.Width =
                    Math.Max(
                        1,
                        anchoDisponible - 1);

                valor.Height =
                    Math.Max(
                        23,
                        valor.Height);
            }

            txtObservaciones.Left =
                izquierda + 4;

            txtObservaciones.Width =
                Math.Max(
                    1,
                    anchoDisponible - 8);

            flpAcciones.Left =
                izquierda;

            flpAcciones.Width =
                anchoDisponible;

            const int espacioBotones = 8;
            const int altoBoton = 40;
            const int anchoMinimoBoton = 110;

            bool mostrarFinalizar =
                btnFinalizar.Visible;

            bool mostrarCancelar =
                btnCancelar.Visible;

            if (mostrarFinalizar &&
                mostrarCancelar)
            {
                int anchoMinimoFila =
                    anchoMinimoBoton * 2
                    + espacioBotones;

                if (anchoDisponible >=
                    anchoMinimoFila)
                {
                    int anchoFinalizar =
                        (anchoDisponible
                            - espacioBotones)
                        / 2;

                    int anchoCancelar =
                        anchoDisponible
                        - anchoFinalizar
                        - espacioBotones;

                    flpAcciones.WrapContents =
                        false;

                    flpAcciones.SetFlowBreak(
                        btnFinalizar,
                        false);

                    btnFinalizar.Margin =
                        new Padding(
                            0,
                            0,
                            espacioBotones,
                            0);

                    btnFinalizar.Size =
                        new Size(
                            anchoFinalizar,
                            altoBoton);

                    btnCancelar.Margin =
                        Padding.Empty;

                    btnCancelar.Size =
                        new Size(
                            anchoCancelar,
                            altoBoton);

                    flpAcciones.Height =
                        altoBoton;

                    return;
                }

                flpAcciones.WrapContents =
                    true;

                flpAcciones.SetFlowBreak(
                    btnFinalizar,
                    true);

                btnFinalizar.Margin =
                    new Padding(
                        0,
                        0,
                        0,
                        espacioBotones);

                btnFinalizar.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                btnCancelar.Margin =
                    Padding.Empty;

                btnCancelar.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                flpAcciones.Height =
                    altoBoton * 2
                    + espacioBotones;

                return;
            }

            flpAcciones.WrapContents =
                false;

            KryptonButton botonVisible =
                mostrarFinalizar
                    ? btnFinalizar
                    : mostrarCancelar
                        ? btnCancelar
                        : null;

            if (botonVisible == null)
            {
                flpAcciones.Height =
                    0;

                return;
            }

            botonVisible.Margin =
                Padding.Empty;

            botonVisible.Size =
                new Size(
                    anchoDisponible,
                    altoBoton);

            flpAcciones.Height =
                altoBoton;
        }

        private void AjustarDistribucion()
        {
            tlpPrincipal.SuspendLayout();

            tlpPrincipal.Controls.Clear();
            tlpPrincipal.ColumnStyles.Clear();
            tlpPrincipal.RowStyles.Clear();

            if (Width >= 900)
            {
                tlpPrincipal.ColumnCount =
                    2;

                tlpPrincipal.RowCount =
                    1;

                tlpPrincipal.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        68F));

                tlpPrincipal.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        32F));

                tlpPrincipal.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent,
                        100F));

                pnlTabla.Margin =
                    new Padding(
                        0,
                        0,
                        9,
                        0);

                pnlDetalle.Margin =
                    new Padding(
                        9,
                        0,
                        0,
                        0);

                tlpPrincipal.Controls.Add(
                    pnlTabla,
                    0,
                    0);

                tlpPrincipal.Controls.Add(
                    pnlDetalle,
                    1,
                    0);
            }
            else
            {
                tlpPrincipal.ColumnCount =
                    1;

                tlpPrincipal.RowCount =
                    2;

                tlpPrincipal.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        100F));

                tlpPrincipal.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent,
                        58F));

                tlpPrincipal.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent,
                        42F));

                pnlTabla.Margin =
                    new Padding(
                        0,
                        0,
                        0,
                        9);

                pnlDetalle.Margin =
                    new Padding(
                        0,
                        9,
                        0,
                        0);

                tlpPrincipal.Controls.Add(
                    pnlTabla,
                    0,
                    0);

                tlpPrincipal.Controls.Add(
                    pnlDetalle,
                    0,
                    1);
            }

            tlpPrincipal.ResumeLayout();

            AjustarDetalle();
        }

        private static bool Contiene(
            string texto,
            string busqueda)
        {
            return !string.IsNullOrWhiteSpace(
                       texto)
                   &&
                   texto.IndexOf(
                       busqueda,
                       StringComparison.CurrentCultureIgnoreCase)
                   >= 0;
        }

        private static string FormatearAutobus(
            AsignacionListadoDto asignacion)
        {
            if (string.IsNullOrWhiteSpace(
                    asignacion.PlacaAutobus))
            {
                return asignacion.Autobus;
            }

            return string.Format(
                "{0} · {1}",
                asignacion.Autobus,
                asignacion.PlacaAutobus);
        }

        private static string FormatearRuta(
            AsignacionListadoDto asignacion)
        {
            return string.Format(
                "{0} · {1}",
                asignacion.CodigoRuta,
                asignacion.NombreRuta);
        }

        private void MostrarError(
            string mensaje)
        {
            lblError.Text =
                mensaje;

            lblError.Visible =
                true;
        }

        private void OcultarError()
        {
            lblError.Visible =
                false;
        }
    }
}