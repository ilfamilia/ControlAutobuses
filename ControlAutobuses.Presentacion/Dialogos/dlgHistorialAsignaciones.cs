using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgHistorialAsignaciones : KryptonForm
    {
        private readonly HistorialAsignacionControlador
            _historialAsignacionControlador;

        private readonly int? _idAsignacion;

        private bool _mostrandoAsignacion;

        public dlgHistorialAsignaciones()
        {
            InitializeComponent();

            Height =
                680;

            ConfigurarEstilos();
            ConfigurarTabla();
        }

        public dlgHistorialAsignaciones(
            HistorialAsignacionControlador historialAsignacionControlador,
            int? idAsignacion = null)
            : this()
        {
            _historialAsignacionControlador =
                historialAsignacionControlador
                ?? throw new ArgumentNullException(
                    nameof(historialAsignacionControlador));

            if (idAsignacion.HasValue &&
                idAsignacion.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idAsignacion));
            }

            _idAsignacion = idAsignacion;
        }

        private void dlgHistorialAsignaciones_Load(
            object sender,
            EventArgs e)
        {
            if (_historialAsignacionControlador == null)
            {
                return;
            }

            btnAsignacionSeleccionada.Visible =
                _idAsignacion.HasValue;

            if (_idAsignacion.HasValue)
            {
                MostrarHistorialAsignacion();
            }
            else
            {
                MostrarMovimientosRecientes();
            }
        }

        private void btnAsignacionSeleccionada_Click(
            object sender,
            EventArgs e)
        {
            MostrarHistorialAsignacion();
        }

        private void btnRecientes_Click(
            object sender,
            EventArgs e)
        {
            MostrarMovimientosRecientes();
        }

        private void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            if (_mostrandoAsignacion &&
                _idAsignacion.HasValue)
            {
                MostrarHistorialAsignacion();
            }
            else
            {
                MostrarMovimientosRecientes();
            }
        }

        private void btnCerrar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void MostrarHistorialAsignacion()
        {
            if (!_idAsignacion.HasValue)
            {
                return;
            }

            OcultarError();

            try
            {
                PrepararCarga();

                List<HistorialAsignacionDto> historial =
                    _historialAsignacionControlador
                        .ListarPorAsignacion(
                            _idAsignacion.Value)
                    ?? new List<HistorialAsignacionDto>();

                _mostrandoAsignacion = true;

                lblModo.Text =
                    string.Format(
                        "Asignación #{0}",
                        _idAsignacion.Value);

                lblDescripcionModo.Text =
                    "Trazabilidad completa de los cambios realizados sobre esta asignación.";

                ConfigurarColumnasAsignacion();
                CargarHistorialAsignacion(historial);

                SeleccionarModo(
                    btnAsignacionSeleccionada);
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cargar el historial de la asignación.");
            }
            finally
            {
                FinalizarCarga();
            }
        }

        private void MostrarMovimientosRecientes()
        {
            OcultarError();

            try
            {
                PrepararCarga();

                List<HistorialAsignacionRecienteDto> historial =
                    _historialAsignacionControlador
                        .ListarRecientes(50)
                    ?? new List<HistorialAsignacionRecienteDto>();

                _mostrandoAsignacion = false;

                lblModo.Text =
                    "Movimientos recientes";

                lblDescripcionModo.Text =
                    "Últimos cambios registrados en las asignaciones del sistema.";

                ConfigurarColumnasRecientes();
                CargarHistorialReciente(historial);

                SeleccionarModo(
                    btnRecientes);
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cargar los movimientos recientes.");
            }
            finally
            {
                FinalizarCarga();
            }
        }

        private void PrepararCarga()
        {
            Cursor = Cursors.WaitCursor;

            btnActualizar.Enabled = false;
            btnRecientes.Enabled = false;
            btnAsignacionSeleccionada.Enabled = false;

            dgvHistorial.Visible = false;
            pnlEstadoVacio.Visible = false;
        }

        private void FinalizarCarga()
        {
            Cursor = Cursors.Default;

            btnActualizar.Enabled = true;
            btnRecientes.Enabled = true;

            btnAsignacionSeleccionada.Enabled =
                _idAsignacion.HasValue;
        }

        private void ConfigurarColumnasAsignacion()
        {
            dgvHistorial.Columns.Clear();

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Fecha",
                    "Fecha",
                    145));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Cambio",
                    "Cambio de estado",
                    210));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Usuario",
                    "Usuario",
                    190));

            DataGridViewTextBoxColumn observacion =
                CrearColumna(
                    "Observacion",
                    "Observación",
                    300);

            observacion.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvHistorial.Columns.Add(
                observacion);
        }

        private void ConfigurarColumnasRecientes()
        {
            dgvHistorial.Columns.Clear();

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Fecha",
                    "Fecha",
                    140));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Asignacion",
                    "Asignación",
                    90));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Chofer",
                    "Chofer",
                    180));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Autobus",
                    "Autobús",
                    170));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Ruta",
                    "Ruta",
                    180));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Cambio",
                    "Cambio",
                    180));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Usuario",
                    "Usuario",
                    180));

            DataGridViewTextBoxColumn observacion =
                CrearColumna(
                    "Observacion",
                    "Observación",
                    240);

            observacion.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvHistorial.Columns.Add(
                observacion);
        }

        private void CargarHistorialAsignacion(
            List<HistorialAsignacionDto> historial)
        {
            dgvHistorial.Rows.Clear();

            foreach (HistorialAsignacionDto movimiento
                in historial)
            {
                dgvHistorial.Rows.Add(
                    movimiento.FechaCambio
                        .ToString(
                            "dd/MM/yyyy HH:mm"),
                    FormatearCambio(
                        movimiento.EstadoAnterior,
                        movimiento.EstadoNuevo),
                    FormatearUsuario(
                        movimiento.NombreCompleto,
                        movimiento.NombreUsuario),
                    FormatearObservacion(
                        movimiento.Observacion));
            }

            ActualizarEstadoVacio(
                historial.Count);
        }

        private void CargarHistorialReciente(
            List<HistorialAsignacionRecienteDto> historial)
        {
            dgvHistorial.Rows.Clear();

            foreach (HistorialAsignacionRecienteDto movimiento
                in historial)
            {
                dgvHistorial.Rows.Add(
                    movimiento.FechaCambio
                        .ToString(
                            "dd/MM/yyyy HH:mm"),
                    "#" + movimiento.IdAsignacion,
                    movimiento.NombreChofer,
                    FormatearAutobus(
                        movimiento),
                    FormatearRuta(
                        movimiento),
                    FormatearCambio(
                        movimiento.EstadoAnterior,
                        movimiento.EstadoNuevo),
                    FormatearUsuario(
                        movimiento.NombreUsuarioCompleto,
                        movimiento.NombreUsuario),
                    FormatearObservacion(
                        movimiento.Observacion));
            }

            ActualizarEstadoVacio(
                historial.Count);
        }

        private void ActualizarEstadoVacio(
            int cantidad)
        {
            bool hayRegistros =
                cantidad > 0;

            dgvHistorial.Visible =
                hayRegistros;

            pnlEstadoVacio.Visible =
                !hayRegistros;

            lblCantidad.Text =
                cantidad == 1
                    ? "1 movimiento"
                    : string.Format(
                        "{0} movimientos",
                        cantidad);
        }

        private void ConfigurarTabla()
        {
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;

            dgvHistorial.AutoGenerateColumns = false;

            dgvHistorial.BackgroundColor =
                Color.White;

            dgvHistorial.BorderStyle =
                BorderStyle.None;

            dgvHistorial.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvHistorial.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvHistorial.ColumnHeadersHeight =
                44;

            dgvHistorial.EnableHeadersVisualStyles =
                false;

            dgvHistorial.GridColor =
                Color.FromArgb(
                    229,
                    229,
                    229);

            dgvHistorial.MultiSelect = false;
            dgvHistorial.ReadOnly = true;

            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.RowTemplate.Height = 46;

            dgvHistorial.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistorial.DefaultCellStyle.BackColor =
                Color.White;

            dgvHistorial.DefaultCellStyle.ForeColor =
                Color.FromArgb(
                    13,
                    13,
                    13);

            dgvHistorial.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvHistorial.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(
                    255,
                    243,
                    214);

            dgvHistorial.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(
                    13,
                    13,
                    13);

            dgvHistorial.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(
                    242,
                    242,
                    242);

            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(
                    64,
                    91,
                    115);

            dgvHistorial.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            dgvHistorial.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);
        }

        private static DataGridViewTextBoxColumn CrearColumna(
            string nombre,
            string encabezado,
            int ancho)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = nombre,
                HeaderText = encabezado,
                Width = ancho,
                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            };
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonModo(
                btnAsignacionSeleccionada);

            ConfigurarBotonModo(
                btnRecientes);

            ConfigurarBotonSecundario(
                btnActualizar);

            ConfigurarBotonSecundario(
                btnCerrar);

            pnlTabla.BackColor =
                Color.White;

            pnlEstadoVacio.BackColor =
                Color.White;

            lblError.Visible = false;
        }

        private static void ConfigurarBotonModo(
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

        private void SeleccionarModo(
            KryptonButton botonSeleccionado)
        {
            RestablecerModo(
                btnAsignacionSeleccionada);

            RestablecerModo(
                btnRecientes);

            botonSeleccionado.StateCommon.Back.Color1 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            botonSeleccionado.StateCommon.Back.Color2 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            botonSeleccionado.StateCommon.Border.Color1 =
                Color.FromArgb(
                    252,
                    163,
                    17);

            botonSeleccionado.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    13,
                    13,
                    13);
        }

        private static void RestablecerModo(
            KryptonButton boton)
        {
            boton.StateCommon.Back.Color1 =
                Color.White;

            boton.StateCommon.Back.Color2 =
                Color.White;

            boton.StateCommon.Border.Color1 =
                Color.FromArgb(
                    197,
                    208,
                    217);

            boton.StateCommon.Content
                .ShortText.Color1 =
                Color.FromArgb(
                    20,
                    33,
                    61);
        }

        private static string FormatearCambio(
            string estadoAnterior,
            string estadoNuevo)
        {
            string anterior =
                string.IsNullOrWhiteSpace(
                    estadoAnterior)
                    ? "Sin estado"
                    : estadoAnterior;

            string nuevo =
                string.IsNullOrWhiteSpace(
                    estadoNuevo)
                    ? "Sin estado"
                    : estadoNuevo;

            return string.Format(
                "{0} → {1}",
                anterior,
                nuevo);
        }

        private static string FormatearUsuario(
            string nombreCompleto,
            string nombreUsuario)
        {
            if (!string.IsNullOrWhiteSpace(
                    nombreCompleto))
            {
                return nombreCompleto;
            }

            if (!string.IsNullOrWhiteSpace(
                    nombreUsuario))
            {
                return nombreUsuario;
            }

            return "—";
        }

        private static string FormatearObservacion(
            string observacion)
        {
            return string.IsNullOrWhiteSpace(
                       observacion)
                ? "Sin observación"
                : observacion;
        }

        private static string FormatearAutobus(
            HistorialAsignacionRecienteDto movimiento)
        {
            if (string.IsNullOrWhiteSpace(
                    movimiento.PlacaAutobus))
            {
                return movimiento.Autobus;
            }

            return string.Format(
                "{0} · {1}",
                movimiento.Autobus,
                movimiento.PlacaAutobus);
        }

        private static string FormatearRuta(
            HistorialAsignacionRecienteDto movimiento)
        {
            return string.Format(
                "{0} · {1}",
                movimiento.CodigoRuta,
                movimiento.NombreRuta);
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