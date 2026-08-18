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

        public ucAsignaciones()
        {
            InitializeComponent();

            _asignaciones =
                new List<AsignacionListadoDto>();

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
        }

        private void ucAsignaciones_SizeChanged(
            object sender,
            EventArgs e)
        {
            AjustarDistribucion();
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
            AplicarFiltros();
        }

        private void cmbEstado_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_actualizandoFiltroEstado)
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

                lblUltimaActualizacion.Text =
                    "Actualizado " +
                    DateTime.Now.ToString(
                        "HH:mm");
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

                if (hayResultados)
                {
                    dgvAsignaciones
                        .Rows[0]
                        .Selected =
                        true;

                    dgvAsignaciones.CurrentCell =
                        dgvAsignaciones
                            .Rows[0]
                            .Cells[0];
                }
            }
            finally
            {
                _cargandoTabla =
                    false;
            }

            if (asignaciones.Count > 0)
            {
                CargarDetalleSeleccionado();
            }
            else
            {
                MostrarDetalle(
                    null);
            }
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
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnNuevaAsignacion);

            btnNuevaAsignacion.Values.Image =
                Iconos.Acciones.Nuevo(
                    Iconos.RolVisual.Principal);

            ConfigurarBotonSecundario(
                btnActualizar);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            ConfigurarBotonSecundario(
                btnHistorial);

            btnHistorial.Values.Image =
                Iconos.Acciones.Historial(
                    Iconos.RolVisual.Secundario);

            ConfigurarBotonSecundario(
                btnFinalizar);

            btnFinalizar.Values.Image =
                Iconos.Acciones.Finalizar(
                    Iconos.RolVisual.Secundario);

            ConfigurarBotonPeligro(
                btnCancelar);

            btnCancelar.Values.Image =
                Iconos.Acciones.Cancelar(
                    Iconos.RolVisual.Peligro);

            ConfigurarEtiquetasDetalle();

            pnlTabla.BackColor =
                Color.White;

            pnlDetalle.BackColor =
                Color.White;

            pnlEstadoVacio.BackColor =
                Color.White;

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
                    Color.FromArgb(
                        64,
                        91,
                        115);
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
                    Color.FromArgb(
                        13,
                        13,
                        13);
            }

            txtObservaciones.Font =
                new Font(
                    "Segoe UI",
                    9F);

            txtObservaciones.ForeColor =
                Color.FromArgb(
                    64,
                    91,
                    115);
        }

        private static void ConfigurarBotonPrincipal(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            boton.StateCommon.Back.Color2 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                0;

            boton.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    13,
                    13,
                    13);

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                Color.FromArgb(
                    232,
                    146,
                    0);

            boton.StateTracking.Back.Color2 =
                Color.FromArgb(
                    232,
                    146,
                    0);
        }

        private static void ConfigurarBotonSecundario(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                Color.White;

            boton.StateCommon.Back.Color2 =
                Color.White;

            boton.StateCommon.Border.Color1 =
                Color.FromArgb(
                    197,
                    208,
                    217);

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    20,
                    33,
                    61);

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                Color.FromArgb(
                    229,
                    229,
                    229);

            boton.StateTracking.Back.Color2 =
                Color.FromArgb(
                    229,
                    229,
                    229);
        }

        private static void ConfigurarBotonPeligro(
            KryptonButton boton)
        {
            boton.Cursor =
                Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                Color.White;

            boton.StateCommon.Back.Color2 =
                Color.White;

            boton.StateCommon.Border.Color1 =
                Color.FromArgb(
                    198,
                    40,
                    40);

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    198,
                    40,
                    40);

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                Color.FromArgb(
                    255,
                    235,
                    238);

            boton.StateTracking.Back.Color2 =
                Color.FromArgb(
                    255,
                    235,
                    238);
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
                Color.White;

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
                Color.FromArgb(
                    229,
                    229,
                    229);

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

            dgvAsignaciones.DefaultCellStyle.BackColor =
                Color.White;

            dgvAsignaciones.DefaultCellStyle.ForeColor =
                Color.FromArgb(
                    13,
                    13,
                    13);

            dgvAsignaciones.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvAsignaciones.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(
                    255,
                    243,
                    214);

            dgvAsignaciones.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(
                    13,
                    13,
                    13);

            dgvAsignaciones.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(
                    242,
                    242,
                    242);

            dgvAsignaciones.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(
                    64,
                    91,
                    115);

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
                    155));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Autobus",
                    "Autobús",
                    155));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Ruta",
                    "Ruta",
                    180));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Inicio",
                    "Inicio",
                    135));

            dgvAsignaciones.Columns.Add(
                CrearColumna(
                    "Fin",
                    "Fin",
                    135));

            DataGridViewTextBoxColumn estado =
                CrearColumna(
                    "Estado",
                    "Estado",
                    100);

            estado.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvAsignaciones.Columns.Add(
                estado);

            dgvAsignaciones.CellFormatting +=
                dgvAsignaciones_CellFormatting;
        }

        private static DataGridViewTextBoxColumn
            CrearColumna(
                string nombre,
                string encabezado,
                int ancho)
        {
            return new DataGridViewTextBoxColumn
            {
                Name =
                    nombre,

                HeaderText =
                    encabezado,

                Width =
                    ancho,

                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            };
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
                    Color.FromArgb(
                        232,
                        245,
                        233);

                e.CellStyle.ForeColor =
                    Color.FromArgb(
                        46,
                        125,
                        50);
            }
            else if (string.Equals(
                    estado,
                    "Finalizada",
                    StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor =
                    Color.FromArgb(
                        232,
                        240,
                        246);

                e.CellStyle.ForeColor =
                    Color.FromArgb(
                        64,
                        91,
                        115);
            }
            else
            {
                e.CellStyle.BackColor =
                    Color.FromArgb(
                        255,
                        235,
                        238);

                e.CellStyle.ForeColor =
                    Color.FromArgb(
                        198,
                        40,
                        40);
            }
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