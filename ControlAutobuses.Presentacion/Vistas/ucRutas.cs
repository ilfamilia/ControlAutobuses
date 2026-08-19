using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Entidades.Entidades;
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
    public partial class ucRutas : UserControl
    {
        private readonly RutaControlador _rutaControlador;
        private readonly AutorizacionUsuario _autorizacion;

        private List<Ruta> _rutas;
        private bool _cargandoTabla;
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

        public ucRutas()
        {
            InitializeComponent();

            _rutas = new List<Ruta>();

            _ultimaActualizacion =
                "Sin actualizar";

            ConfigurarEventos();
            ConfigurarFiltros();
            ConfigurarEstilos();
            ConfigurarTabla();
            AjustarDistribucion();
            MostrarDetalle(null);
        }

        public ucRutas(
            RutaControlador rutaControlador,
            AutorizacionUsuario autorizacion)
            : this()
        {
            _rutaControlador =
                rutaControlador
                ?? throw new ArgumentNullException(
                    nameof(rutaControlador));

            _autorizacion =
                autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));

            ConfigurarPermisos();
        }

        public int? IdRutaSeleccionada
        {
            get
            {
                Ruta ruta =
                    ObtenerRutaSeleccionada();

                return ruta?.IdRuta;
            }
        }

        public void Recargar()
        {
            if (_rutaControlador != null)
            {
                CargarRutas();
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
                dgvRutas.ClearSelection();
                dgvRutas.CurrentCell = null;

                if (dgvRutas.Rows.Count > 0)
                {
                    dgvRutas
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

        private void ucRutas_SizeChanged(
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
            if (_reiniciandoVista)
            {
                return;
            }

            AplicarFiltros();
        }

        private void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            CargarRutas();
        }

        private void btnNuevaRuta_Click(
            object sender,
            EventArgs e)
        {
            AbrirNuevaRuta();
        }

        private void btnEditar_Click(
            object sender,
            EventArgs e)
        {
            AbrirEditarRuta();
        }

        private void dgvRutas_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoTabla)
            {
                return;
            }

            CargarDetalleSeleccionado();
        }

        private void btnCambiarEstado_Click(
            object sender,
            EventArgs e)
        {
            CambiarEstadoSeleccionado();
        }

        private void ConfigurarEventos()
        {
            btnNuevaRuta.Click +=
                btnNuevaRuta_Click;

            btnEditar.Click +=
                btnEditar_Click;

            pnlDetalle.SizeChanged +=
                pnlDetalle_SizeChanged;
        }

        private void ConfigurarFiltros()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Todas");
            cmbEstado.Items.Add("Activas");
            cmbEstado.Items.Add("Inactivas");
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarRutas()
        {
            OcultarError();

            try
            {
                btnActualizar.Enabled = false;
                Cursor = Cursors.WaitCursor;

                _rutas =
                    _rutaControlador.Listar()
                    ?? new List<Ruta>();

                AplicarFiltros();

                ActualizarUltimaActualizacion();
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
                    "No se pudieron cargar las rutas.");
            }
            finally
            {
                btnActualizar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void AplicarFiltros()
        {
            if (_rutas == null)
            {
                return;
            }

            string busqueda =
                txtBuscar.Text.Trim();

            string estado =
                Convert.ToString(
                    cmbEstado.SelectedItem);

            IEnumerable<Ruta> consulta =
                _rutas;

            if (!string.IsNullOrWhiteSpace(
                    busqueda))
            {
                consulta =
                    consulta.Where(
                        x =>
                            Contiene(
                                x.Codigo,
                                busqueda)
                            ||
                            Contiene(
                                x.Nombre,
                                busqueda)
                            ||
                            Contiene(
                                x.Origen,
                                busqueda)
                            ||
                            Contiene(
                                x.Destino,
                                busqueda)
                            ||
                            Contiene(
                                x.Descripcion,
                                busqueda)
                            ||
                            Contiene(
                                x.Origen + " - " + x.Destino,
                                busqueda));
            }

            if (string.Equals(
                    estado,
                    "Activas",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x => x.EstaActiva);
            }
            else if (string.Equals(
                    estado,
                    "Inactivas",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x => !x.EstaActiva);
            }

            MostrarRutas(
                consulta.ToList());
        }

        private void MostrarRutas(
            List<Ruta> rutas)
        {
            _cargandoTabla = true;

            try
            {
                dgvRutas.Rows.Clear();

                foreach (Ruta ruta in rutas)
                {
                    int indice =
                        dgvRutas.Rows.Add(
                            ruta.Codigo,
                            ruta.Nombre,
                            ruta.Origen,
                            ruta.Destino,
                            FormatearDistancia(
                                ruta.DistanciaKm),
                            FormatearDuracionCorta(
                                ruta.DuracionEstimadaMinutos),
                            ruta.EstaActiva
                                ? "Activa"
                                : "Inactiva");

                    dgvRutas
                        .Rows[indice]
                        .Tag =
                        ruta;
                }

                bool hayResultados =
                    rutas.Count > 0;

                dgvRutas.Visible =
                    hayResultados;

                pnlEstadoVacio.Visible =
                    !hayResultados;

                if (!hayResultados)
                {
                    bool hayRutasRegistradas =
                        _rutas != null
                        &&
                        _rutas.Count > 0;

                    if (hayRutasRegistradas)
                    {
                        lblEstadoVacioTitulo.Text =
                            "No hay rutas que coincidan con los filtros actuales.";

                        lblEstadoVacioDescripcion.Text =
                            "Prueba con otros términos de búsqueda o cambia el filtro seleccionado.";
                    }
                    else
                    {
                        lblEstadoVacioTitulo.Text =
                            "Aún no hay rutas registradas.";

                        lblEstadoVacioDescripcion.Text =
                            "Cuando se registren rutas, aparecerán en este listado.";
                    }
                }

                if (hayResultados)
                {
                    dgvRutas.ClearSelection();
                    dgvRutas.CurrentCell = null;
                }
            }
            finally
            {
                _cargandoTabla = false;
            }

            MostrarDetalle(null);
        }

        private void CargarDetalleSeleccionado()
        {
            Ruta seleccionada =
                ObtenerRutaSeleccionada();

            if (seleccionada == null)
            {
                MostrarDetalle(null);
                return;
            }

            try
            {
                Ruta detalle =
                    _rutaControlador.ObtenerPorId(
                        seleccionada.IdRuta);

                MostrarDetalle(detalle);
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                MostrarDetalle(null);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                MostrarDetalle(null);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No se pudo cargar el detalle de la ruta.");

                MostrarDetalle(null);
            }
        }

        private Ruta ObtenerRutaSeleccionada()
        {
            if (dgvRutas.CurrentRow == null)
            {
                return null;
            }

            return dgvRutas
                .CurrentRow
                .Tag as Ruta;
        }

        private void MostrarDetalle(
            Ruta ruta)
        {
            bool hayDetalle =
                ruta != null;

            lblValorCodigo.Text =
                hayDetalle
                    ? ruta.Codigo
                    : "—";

            lblValorNombre.Text =
                hayDetalle
                    ? ruta.Nombre
                    : "—";

            lblValorOrigen.Text =
                hayDetalle
                    ? ruta.Origen
                    : "—";

            lblValorDestino.Text =
                hayDetalle
                    ? ruta.Destino
                    : "—";

            lblValorDistancia.Text =
                hayDetalle
                    ? FormatearDistancia(
                        ruta.DistanciaKm)
                    : "—";

            lblValorDuracion.Text =
                hayDetalle
                    ? FormatearDuracionDetalle(
                        ruta.DuracionEstimadaMinutos)
                    : "—";

            lblValorDescripcion.Text =
                hayDetalle
                    ? string.IsNullOrWhiteSpace(
                        ruta.Descripcion)
                        ? "Sin descripción"
                        : ruta.Descripcion
                    : "—";

            lblValorEstado.Text =
                hayDetalle
                    ? ruta.EstaActiva
                        ? "Activa"
                        : "Inactiva"
                    : "—";

            ActualizarAparienciaDetalle(
                ruta);

            ActualizarAcciones(
                ruta);
        }

        private void ActualizarAparienciaDetalle(
            Ruta ruta)
        {
            Color textoNormal =
                PaletaColores.TextoPrincipal;

            lblValorEstado.ForeColor =
                textoNormal;

            if (ruta == null)
            {
                return;
            }

            lblValorEstado.ForeColor =
                ruta.EstaActiva
                    ? PaletaColores.Exito
                    : PaletaColores.Error;
        }

        private void ActualizarAcciones(
            Ruta ruta)
        {
            bool hayDetalle =
                ruta != null;

            bool puedeGestionar =
                _autorizacion != null
                &&
                _autorizacion.TienePermiso(
                    Permiso.GestionarRutas);

            btnNuevaRuta.Enabled =
                puedeGestionar;

            btnEditar.Enabled =
                puedeGestionar &&
                hayDetalle;

            btnCambiarEstado.Enabled =
                puedeGestionar &&
                hayDetalle;

            if (!hayDetalle)
            {
                btnCambiarEstado.Values.Text =
                    "Cambiar estado";

                EstilosBotones.AplicarSecundario(
                    btnCambiarEstado);

                btnCambiarEstado.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Secundario);

                return;
            }

            if (ruta.EstaActiva)
            {
                btnCambiarEstado.Values.Text =
                    "Desactivar";

                EstilosBotones.AplicarPeligro(
                    btnCambiarEstado);

                btnCambiarEstado.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Peligro);
            }
            else
            {
                btnCambiarEstado.Values.Text =
                    "Activar";

                EstilosBotones.AplicarPrincipal(
                    btnCambiarEstado);

                btnCambiarEstado.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Principal);
            }
        }

        private void ConfigurarPermisos()
        {
            bool puedeGestionar =
                _autorizacion.TienePermiso(
                    Permiso.GestionarRutas);

            btnNuevaRuta.Visible =
                puedeGestionar;

            btnEditar.Visible =
                puedeGestionar;

            btnCambiarEstado.Visible =
                puedeGestionar;

            ActualizarAcciones(null);
            AjustarDetalle();
        }

        private void AbrirNuevaRuta()
        {
            using (dlgRuta dialogo =
                new dlgRuta(
                    _rutaControlador))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarRutas();
                }
            }
        }

        private void AbrirEditarRuta()
        {
            Ruta ruta =
                ObtenerRutaSeleccionada();

            if (ruta == null)
            {
                MostrarError(
                    "Debes seleccionar una ruta.");

                return;
            }

            using (dlgRuta dialogo =
                new dlgRuta(
                    _rutaControlador,
                    ruta.IdRuta))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarRutas();
                }
            }
        }

        private void CambiarEstadoSeleccionado()
        {
            Ruta ruta =
                ObtenerRutaSeleccionada();

            if (ruta == null)
            {
                MostrarError(
                    "Debes seleccionar una ruta.");

                return;
            }

            bool nuevoEstado =
                !ruta.EstaActiva;

            string accion =
                nuevoEstado
                    ? "activar"
                    : "desactivar";

            DialogResult confirmacion =
                MessageBox.Show(
                    FindForm(),
                    string.Format(
                        "¿Deseas {0} la ruta {1} - {2}?",
                        accion,
                        ruta.Codigo,
                        ruta.Nombre),
                    "Confirmar cambio de estado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

            if (confirmacion !=
                DialogResult.Yes)
            {
                return;
            }

            OcultarError();

            try
            {
                Cursor = Cursors.WaitCursor;
                btnCambiarEstado.Enabled = false;

                _rutaControlador.CambiarEstado(
                    ruta.IdRuta,
                    nuevoEstado);

                CargarRutas();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(ruta);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(ruta);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar el estado de la ruta.");

                ActualizarAcciones(ruta);
            }
            finally
            {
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

        private void ConfigurarEstilos()
        {
            EstilosBotones.AplicarPrincipal(
                btnNuevaRuta);

            EstilosBotones.AplicarSecundario(
                btnActualizar);

            EstilosBotones.AplicarSecundario(
                btnEditar);

            EstilosBotones.AplicarSecundario(
                btnCambiarEstado);

            btnNuevaRuta.Values.Image =
                Iconos.Acciones.Nuevo(
                    Iconos.RolVisual.Principal);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            btnEditar.Values.Image =
                Iconos.Acciones.Editar(
                    Iconos.RolVisual.Secundario);

            btnCambiarEstado.Values.Image =
                Iconos.Acciones.CambiarEstado(
                    Iconos.RolVisual.Secundario);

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
                lblCodigo,
                lblNombre,
                lblOrigen,
                lblDestino,
                lblDistancia,
                lblDuracion,
                lblDescripcion,
                lblEstado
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
                lblValorCodigo,
                lblValorNombre,
                lblValorOrigen,
                lblValorDestino,
                lblValorDistancia,
                lblValorDuracion,
                lblValorDescripcion,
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
        }

        private void ConfigurarTabla()
        {
            dgvRutas.AllowUserToAddRows = false;
            dgvRutas.AllowUserToDeleteRows = false;
            dgvRutas.AllowUserToResizeRows = false;
            dgvRutas.AutoGenerateColumns = false;

            dgvRutas.BackgroundColor =
                PaletaColores.Superficie;

            dgvRutas.BorderStyle =
                BorderStyle.None;

            dgvRutas.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvRutas.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvRutas.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvRutas.ColumnHeadersHeight =
                44;
            dgvRutas.EnableHeadersVisualStyles = false;

            dgvRutas.GridColor =
                PaletaColores.FondoHover;

            dgvRutas.MultiSelect = false;
            dgvRutas.ReadOnly = true;
            dgvRutas.RowHeadersVisible = false;
            dgvRutas.RowTemplate.Height = 46;

            dgvRutas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRutas.ScrollBars =
                ScrollBars.Vertical;

            dgvRutas.DefaultCellStyle.BackColor =
                PaletaColores.Superficie;

            dgvRutas.DefaultCellStyle.ForeColor =
                PaletaColores.TextoPrincipal;

            dgvRutas.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvRutas.DefaultCellStyle.SelectionBackColor =
                PaletaColores.Seleccion;

            dgvRutas.DefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoPrincipal;

            dgvRutas.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvRutas.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.FondoAplicacion;

            dgvRutas.ColumnHeadersDefaultCellStyle.ForeColor =
                PaletaColores.TextoSecundario;

            dgvRutas.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PaletaColores.FondoAplicacion;

            dgvRutas.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoSecundario;

            dgvRutas.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            dgvRutas.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvRutas.Columns.Clear();

            dgvRutas.Columns.Add(
                CrearColumna(
                    "Codigo",
                    "Código",
                    12F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvRutas.Columns.Add(
                CrearColumna(
                    "Nombre",
                    "Nombre",
                    20F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvRutas.Columns.Add(
                CrearColumna(
                    "Origen",
                    "Origen",
                    16F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvRutas.Columns.Add(
                CrearColumna(
                    "Destino",
                    "Destino",
                    16F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvRutas.Columns.Add(
                CrearColumna(
                    "Distancia",
                    "Distancia",
                    13F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvRutas.Columns.Add(
                CrearColumna(
                    "Duracion",
                    "Duración",
                    12F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvRutas.Columns.Add(
                CrearColumna(
                    "Estado",
                    "Estado",
                    11F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvRutas.CellFormatting +=
                dgvRutas_CellFormatting;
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

        private void dgvRutas_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0)
            {
                return;
            }

            string nombreColumna =
                dgvRutas
                    .Columns[e.ColumnIndex]
                    .Name;

            if (nombreColumna !=
                "Estado")
            {
                return;
            }

            string valor =
                Convert.ToString(
                    e.Value);

            if (string.Equals(
                    valor,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor =
                    PaletaColores.FondoExito;

                e.CellStyle.ForeColor =
                    PaletaColores.Exito;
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
                pnlAccionesDetalle == null)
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

            Control[] controlesAnchoCompleto =
            {
                lblValorCodigo,
                lblValorNombre,
                lblValorOrigen,
                lblValorDestino,
                lblValorDescripcion,
                lblValorEstado
            };

            foreach (Control control in
                controlesAnchoCompleto)
            {
                control.Left =
                    izquierda;

                control.Width =
                    anchoDisponible;
            }

            const int espacioColumnas = 15;

            int anchoColumnaIzquierda =
                Math.Max(
                    1,
                    (anchoDisponible
                        - espacioColumnas)
                    / 2);

            int anchoColumnaDerecha =
                Math.Max(
                    1,
                    anchoDisponible
                    - anchoColumnaIzquierda
                    - espacioColumnas);

            lblDistancia.Left =
                izquierda;

            lblValorDistancia.Left =
                izquierda;

            lblValorDistancia.Width =
                anchoColumnaIzquierda;

            lblDuracion.Left =
                izquierda
                + anchoColumnaIzquierda
                + espacioColumnas;

            lblValorDuracion.Left =
                lblDuracion.Left;

            lblValorDuracion.Width =
                anchoColumnaDerecha;

            pnlAccionesDetalle.Left =
                izquierda;

            pnlAccionesDetalle.Width =
                anchoDisponible;

            const int anchoEditarPreferido = 130;
            const int anchoCambiarEstadoPreferido = 158;
            const int espacioBotones = 12;
            const int altoBoton = 40;

            int anchoMinimoFilaDoble =
                anchoEditarPreferido
                + espacioBotones
                + anchoCambiarEstadoPreferido;

            if (anchoDisponible >=
                anchoMinimoFilaDoble)
            {
                btnEditar.Location =
                    new Point(
                        0,
                        9);

                btnEditar.Size =
                    new Size(
                        anchoEditarPreferido,
                        altoBoton);

                btnCambiarEstado.Location =
                    new Point(
                        anchoEditarPreferido
                        + espacioBotones,
                        9);

                btnCambiarEstado.Size =
                    new Size(
                        anchoDisponible
                        - anchoEditarPreferido
                        - espacioBotones,
                        altoBoton);

                pnlAccionesDetalle.Height =
                    58;
            }
            else
            {
                btnEditar.Location =
                    new Point(
                        0,
                        0);

                btnEditar.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                btnCambiarEstado.Location =
                    new Point(
                        0,
                        altoBoton
                        + espacioBotones);

                btnCambiarEstado.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                pnlAccionesDetalle.Height =
                    altoBoton * 2
                    + espacioBotones;
            }

            pnlDetalle.PerformLayout();
        }

        private void AjustarDistribucion()
        {
            if (tlpPrincipal == null)
            {
                return;
            }

            tlpPrincipal.SuspendLayout();

            tlpPrincipal.Controls.Clear();
            tlpPrincipal.ColumnStyles.Clear();
            tlpPrincipal.RowStyles.Clear();

            if (Width >= 900)
            {
                tlpPrincipal.ColumnCount = 2;
                tlpPrincipal.RowCount = 1;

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
                tlpPrincipal.ColumnCount = 1;
                tlpPrincipal.RowCount = 2;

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

        private static string FormatearDistancia(
            decimal? distanciaKm)
        {
            return distanciaKm.HasValue
                ? distanciaKm.Value.ToString("N2") +
                  " km"
                : "No registrada";
        }

        private static string FormatearDuracionCorta(
            short? minutos)
        {
            return minutos.HasValue
                ? minutos.Value + " min"
                : "No registrada";
        }

        private static string FormatearDuracionDetalle(
            short? minutos)
        {
            if (!minutos.HasValue)
            {
                return "No registrada";
            }

            int total =
                minutos.Value;

            if (total < 60)
            {
                return total +
                    (total == 1
                        ? " minuto"
                        : " minutos");
            }

            int horas =
                total / 60;

            int restantes =
                total % 60;

            if (restantes == 0)
            {
                return horas +
                    (horas == 1
                        ? " hora"
                        : " horas");
            }

            return string.Format(
                "{0} h {1} min",
                horas,
                restantes);
        }

        private static bool Contiene(
            string texto,
            string busqueda)
        {
            return !string.IsNullOrWhiteSpace(texto)
                &&
                texto.IndexOf(
                    busqueda,
                    StringComparison.CurrentCultureIgnoreCase)
                >= 0;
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