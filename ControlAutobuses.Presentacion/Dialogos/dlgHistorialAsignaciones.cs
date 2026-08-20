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

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgHistorialAsignaciones : KryptonForm
    {
        private readonly HistorialAsignacionControlador
            _historialAsignacionControlador;

        private readonly int? _idAsignacion;

        private bool _mostrandoAsignacion;

        private ComportamientoVentanaDialogo
            .VentanaRedimensionable
            _comportamientoVentana;

        public dlgHistorialAsignaciones()
        {
            InitializeComponent();

            Height =
                680;

            ConfigurarEstilos();
            ConfigurarBarraTitulo();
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
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void btnMinimizarVentana_Click(
            object sender,
            EventArgs e)
        {
            _comportamientoVentana
                ?.Minimizar();
        }

        private void btnMaximizarVentana_Click(
            object sender,
            EventArgs e)
        {
            _comportamientoVentana
                ?.AlternarMaximizado();

            ActualizarBotonMaximizar();
        }

        private void btnCerrarVentana_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void ConfigurarBarraTitulo()
        {
            _comportamientoVentana =
                ComportamientoVentanaDialogo
                    .AplicarRedimensionable(
                        this,
                        pnlBarraTitulo,
                        lblNombreAplicacion);

            _comportamientoVentana
                .EstadoMaximizadoCambiado +=
                comportamientoVentana_EstadoMaximizadoCambiado;

            EstilosBotones.AplicarControlVentana(
                btnMinimizarVentana);

            EstilosBotones.AplicarControlVentana(
                btnMaximizarVentana);

            EstilosBotones.AplicarCerrarVentana(
                btnCerrarVentana);

            btnMinimizarVentana.Values.Text =
                string.Empty;

            btnMaximizarVentana.Values.Text =
                string.Empty;

            btnCerrarVentana.Values.Text =
                string.Empty;

            btnMinimizarVentana.Values.Image =
                Iconos.Ventana.Minimizar;

            btnCerrarVentana.Values.Image =
                Iconos.Ventana.Cerrar;

            btnMinimizarVentana.StateCommon
                .Content.Image.ImageH =
                PaletteRelativeAlign.Center;

            btnMaximizarVentana.StateCommon
                .Content.Image.ImageH =
                PaletteRelativeAlign.Center;

            btnCerrarVentana.StateCommon
                .Content.Image.ImageH =
                PaletteRelativeAlign.Center;

            ActualizarBotonMaximizar();
        }

        private void comportamientoVentana_EstadoMaximizadoCambiado(
            object sender,
            EventArgs e)
        {
            ActualizarBotonMaximizar();
        }

        private void ActualizarBotonMaximizar()
        {
            if (btnMaximizarVentana == null ||
                btnMaximizarVentana.IsDisposed)
            {
                return;
            }

            btnMaximizarVentana.Values.Image =
                _comportamientoVentana != null &&
                _comportamientoVentana.EstaMaximizado
                    ? Iconos.Ventana.Restaurar
                    : Iconos.Ventana.Maximizar;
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
                    17F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Cambio",
                    "Cambio de estado",
                    27F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Usuario",
                    "Usuario",
                    22F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Observacion",
                    "Observación",
                    34F));
        }

        private void ConfigurarColumnasRecientes()
        {
            dgvHistorial.Columns.Clear();

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Fecha",
                    "Fecha",
                    13F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Asignacion",
                    "Asignación",
                    8F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Chofer",
                    "Chofer",
                    14F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Autobus",
                    "Autobús",
                    15F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Ruta",
                    "Ruta",
                    15F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Cambio",
                    "Cambio",
                    15F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Usuario",
                    "Usuario",
                    13F));

            dgvHistorial.Columns.Add(
                CrearColumna(
                    "Observacion",
                    "Observación",
                    20F));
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

            if (_mostrandoAsignacion)
            {
                lblEstadoVacioTitulo.Text =
                    "Esta asignación no tiene movimientos registrados";

                lblEstadoVacioDescripcion.Text =
                    "Los cambios realizados sobre esta asignación aparecerán aquí.";
            }
            else
            {
                lblEstadoVacioTitulo.Text =
                    "No hay movimientos recientes registrados";

                lblEstadoVacioDescripcion.Text =
                    "Los últimos cambios realizados sobre las asignaciones aparecerán aquí.";
            }

            LimpiarSeleccionTabla();
        }

        private void LimpiarSeleccionTabla()
        {
            dgvHistorial.ClearSelection();
            dgvHistorial.CurrentCell = null;
        }

        private void ConfigurarTabla()
        {
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;

            dgvHistorial.AutoGenerateColumns = false;

            dgvHistorial.BackgroundColor =
                PaletaColores.Superficie;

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
                PaletaColores.FondoHover;

            dgvHistorial.MultiSelect = false;
            dgvHistorial.ReadOnly = true;

            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.RowTemplate.Height = 46;

            dgvHistorial.ScrollBars =
                ScrollBars.Vertical;

            dgvHistorial.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistorial.DefaultCellStyle.BackColor =
                PaletaColores.Superficie;

            dgvHistorial.DefaultCellStyle.ForeColor =
                PaletaColores.TextoPrincipal;

            dgvHistorial.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvHistorial.DefaultCellStyle.SelectionBackColor =
                PaletaColores.Seleccion;

            dgvHistorial.DefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoPrincipal;

            dgvHistorial.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.FondoAplicacion;

            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor =
                PaletaColores.TextoSecundario;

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

            dgvHistorial.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PaletaColores.FondoAplicacion;

            dgvHistorial.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoSecundario;
        }

        private static DataGridViewTextBoxColumn CrearColumna(
            string nombre,
            string encabezado,
            float peso)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = nombre,
                HeaderText = encabezado,
                AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = peso,
                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            };
        }

        private void ConfigurarEstilos()
        {
            Icon =
                Properties.Resources.IconoAplicacion;

            BackColor =
                PaletaColores.TextoDeshabilitado;

            pnlBarraTitulo.BackColor =
                PaletaColores.BarraSuperior;

            lblNombreAplicacion.ForeColor =
                PaletaColores.Navy;

            pnlEncabezado.BackColor =
                PaletaColores.Navy;

            pnlHerramientas.BackColor =
                PaletaColores.FondoAplicacion;

            pnlTabla.BackColor =
                PaletaColores.Superficie;

            pnlEstadoVacio.BackColor =
                PaletaColores.Superficie;

            pnlAcciones.BackColor =
                PaletaColores.Superficie;

            lblTitulo.ForeColor =
                PaletaColores.TextoSobreOscuro;

            lblDescripcion.ForeColor =
                PaletaColores.Borde;

            lblModo.ForeColor =
                PaletaColores.Navy;

            lblDescripcionModo.ForeColor =
                PaletaColores.TextoDeshabilitado;

            lblCantidad.ForeColor =
                PaletaColores.TextoSecundario;

            lblError.BackColor =
                PaletaColores.FondoError;

            lblError.ForeColor =
                PaletaColores.Error;

            lblEstadoVacioTitulo.ForeColor =
                PaletaColores.Navy;

            lblEstadoVacioDescripcion.ForeColor =
                PaletaColores.TextoDeshabilitado;

            EstilosBotones.AplicarSecundario(
                btnAsignacionSeleccionada);

            EstilosBotones.AplicarSecundario(
                btnRecientes);

            EstilosBotones.AplicarSoloIcono(
                btnActualizar,
                PaletaColores.FondoAplicacion);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            btnActualizar.AccessibleName =
                "Actualizar historial";

            EstilosBotones.AplicarSecundario(
                btnCerrar);

            lblError.Visible = false;
        }

        private void SeleccionarModo(
            KryptonButton botonSeleccionado)
        {
            EstilosBotones.AplicarSecundario(
                btnAsignacionSeleccionada);

            EstilosBotones.AplicarSecundario(
                btnRecientes);

            EstilosBotones.AplicarPrincipal(
                botonSeleccionado);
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

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            if (_comportamientoVentana != null)
            {
                _comportamientoVentana
                    .EstadoMaximizadoCambiado -=
                    comportamientoVentana_EstadoMaximizadoCambiado;

                _comportamientoVentana.Dispose();

                _comportamientoVentana =
                    null;
            }

            base.OnFormClosed(
                e);
        }

    }
}