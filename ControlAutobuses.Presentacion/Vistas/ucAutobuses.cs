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
    public partial class ucAutobuses : UserControl
    {
        private readonly AutobusControlador _autobusControlador;
        private readonly AutorizacionUsuario _autorizacion;

        private List<Autobus> _autobuses;
        private bool _cargandoTabla;

        public ucAutobuses()
        {
            InitializeComponent();

            _autobuses = new List<Autobus>();

            ConfigurarFiltros();
            ConfigurarEstilos();
            ConfigurarTabla();
            ConfigurarEventos();
            AjustarDistribucion();
            MostrarDetalle(null);
        }

        public ucAutobuses(
            AutobusControlador autobusControlador,
            AutorizacionUsuario autorizacion)
            : this()
        {
            _autobusControlador =
                autobusControlador
                ?? throw new ArgumentNullException(
                    nameof(autobusControlador));

            _autorizacion =
                autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));

            ConfigurarPermisos();
        }

        public int? IdAutobusSeleccionado
        {
            get
            {
                Autobus autobus =
                    ObtenerAutobusSeleccionado();

                return autobus?.IdAutobus;
            }
        }

        public void Recargar()
        {
            if (_autobusControlador != null)
            {
                CargarAutobuses();
            }
        }

        private void ConfigurarEventos()
        {
            btnNuevoAutobus.Click +=
                btnNuevoAutobus_Click;

            btnEditar.Click +=
                btnEditar_Click;

            btnEstadoOperativo.Click +=
                btnEstadoOperativo_Click;
        }

        private void ucAutobuses_SizeChanged(
            object sender,
            EventArgs e)
        {
            AjustarDistribucion();
        }

        private void txtBuscar_TextChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void cmbEstadoOperativo_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void cmbEstadoAdministrativo_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            CargarAutobuses();
        }

        private void btnNuevoAutobus_Click(
            object sender,
            EventArgs e)
        {
            AbrirNuevoAutobus();
        }

        private void btnEditar_Click(
            object sender,
            EventArgs e)
        {
            AbrirEditarAutobus();
        }

        private void btnEstadoOperativo_Click(
            object sender,
            EventArgs e)
        {
            AbrirEstadoOperativo();
        }

        private void dgvAutobuses_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoTabla)
            {
                return;
            }

            CargarDetalleSeleccionado();
        }

        private void btnCambiarEstadoActivo_Click(
            object sender,
            EventArgs e)
        {
            CambiarEstadoActivoSeleccionado();
        }

        private void AbrirNuevoAutobus()
        {
            using (dlgAutobus dialogo =
                new dlgAutobus(
                    _autobusControlador))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarAutobuses();
                }
            }
        }

        private void AbrirEditarAutobus()
        {
            Autobus autobus =
                ObtenerAutobusSeleccionado();

            if (autobus == null)
            {
                MostrarError(
                    "Debes seleccionar un autobús.");

                return;
            }

            using (dlgAutobus dialogo =
                new dlgAutobus(
                    _autobusControlador,
                    autobus.IdAutobus))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarAutobuses();
                }
            }
        }

        private void AbrirEstadoOperativo()
        {
            Autobus autobus =
                ObtenerAutobusSeleccionado();

            if (autobus == null)
            {
                MostrarError(
                    "Debes seleccionar un autobús.");

                return;
            }

            using (dlgEstadoOperativoAutobus dialogo =
                new dlgEstadoOperativoAutobus(
                    _autobusControlador,
                    autobus.IdAutobus))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarAutobuses();
                }
            }
        }

        private void ConfigurarFiltros()
        {
            cmbEstadoOperativo.Items.Clear();
            cmbEstadoOperativo.Items.Add("Todos");
            cmbEstadoOperativo.Items.Add("Disponible");
            cmbEstadoOperativo.Items.Add("Mantenimiento");
            cmbEstadoOperativo.Items.Add("Fuera de servicio");
            cmbEstadoOperativo.SelectedIndex = 0;

            cmbEstadoAdministrativo.Items.Clear();
            cmbEstadoAdministrativo.Items.Add("Todos");
            cmbEstadoAdministrativo.Items.Add("Activos");
            cmbEstadoAdministrativo.Items.Add("Inactivos");
            cmbEstadoAdministrativo.SelectedIndex = 0;
        }

        private void CargarAutobuses()
        {
            OcultarError();

            try
            {
                btnActualizar.Enabled = false;
                Cursor = Cursors.WaitCursor;

                _autobuses =
                    _autobusControlador.Listar()
                    ?? new List<Autobus>();

                AplicarFiltros();

                lblUltimaActualizacion.Text =
                    "Actualizado " +
                    DateTime.Now.ToString("HH:mm");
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
                    "No se pudieron cargar los autobuses.");
            }
            finally
            {
                btnActualizar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void AplicarFiltros()
        {
            if (_autobuses == null)
            {
                return;
            }

            string busqueda =
                txtBuscar.Text.Trim();

            string estadoOperativo =
                Convert.ToString(
                    cmbEstadoOperativo.SelectedItem);

            string estadoAdministrativo =
                Convert.ToString(
                    cmbEstadoAdministrativo.SelectedItem);

            IEnumerable<Autobus> consulta =
                _autobuses;

            if (!string.IsNullOrWhiteSpace(
                    busqueda))
            {
                consulta =
                    consulta.Where(
                        x =>
                            Contiene(
                                x.Marca,
                                busqueda)
                            ||
                            Contiene(
                                x.Modelo,
                                busqueda)
                            ||
                            Contiene(
                                x.Marca + " " + x.Modelo,
                                busqueda)
                            ||
                            Contiene(
                                x.Placa,
                                busqueda)
                            ||
                            Contiene(
                                x.NumeroChasis,
                                busqueda)
                            ||
                            Contiene(
                                x.Color,
                                busqueda));
            }

            if (string.Equals(
                    estadoOperativo,
                    "Disponible",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x =>
                            string.Equals(
                                x.Estado,
                                "Disponible",
                                StringComparison.OrdinalIgnoreCase));
            }
            else if (string.Equals(
                    estadoOperativo,
                    "Mantenimiento",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x =>
                            string.Equals(
                                x.Estado,
                                "Mantenimiento",
                                StringComparison.OrdinalIgnoreCase));
            }
            else if (string.Equals(
                    estadoOperativo,
                    "Fuera de servicio",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x =>
                            string.Equals(
                                x.Estado,
                                "FueraDeServicio",
                                StringComparison.OrdinalIgnoreCase));
            }

            if (string.Equals(
                    estadoAdministrativo,
                    "Activos",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x => x.EstaActivo);
            }
            else if (string.Equals(
                    estadoAdministrativo,
                    "Inactivos",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x => !x.EstaActivo);
            }

            MostrarAutobuses(
                consulta.ToList());
        }

        private void MostrarAutobuses(
            List<Autobus> autobuses)
        {
            _cargandoTabla = true;

            try
            {
                dgvAutobuses.Rows.Clear();

                foreach (Autobus autobus in autobuses)
                {
                    int indice =
                        dgvAutobuses.Rows.Add(
                            FormatearAutobus(
                                autobus),
                            autobus.Placa,
                            autobus.Anio,
                            autobus.CapacidadPasajeros,
                            FormatearEstadoOperativo(
                                autobus.Estado),
                            autobus.EstaActivo
                                ? "Activo"
                                : "Inactivo");

                    dgvAutobuses
                        .Rows[indice]
                        .Tag =
                        autobus;
                }

                bool hayResultados =
                    autobuses.Count > 0;

                dgvAutobuses.Visible =
                    hayResultados;

                pnlEstadoVacio.Visible =
                    !hayResultados;

                if (!hayResultados)
                {
                    bool hayAutobusesRegistrados =
                        _autobuses != null
                        &&
                        _autobuses.Count > 0;

                    lblEstadoVacio.Text =
                        hayAutobusesRegistrados
                            ? "No hay autobuses que coincidan con los filtros actuales."
                            : "Aún no hay autobuses registrados.";
                }

                if (hayResultados)
                {
                    dgvAutobuses.ClearSelection();
                    dgvAutobuses.CurrentCell = null;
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
            Autobus seleccionado =
                ObtenerAutobusSeleccionado();

            if (seleccionado == null)
            {
                MostrarDetalle(null);
                return;
            }

            try
            {
                Autobus detalle =
                    _autobusControlador.ObtenerPorId(
                        seleccionado.IdAutobus);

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
                    "No se pudo cargar el detalle del autobús.");

                MostrarDetalle(null);
            }
        }

        private Autobus ObtenerAutobusSeleccionado()
        {
            if (dgvAutobuses.CurrentRow == null)
            {
                return null;
            }

            return dgvAutobuses
                .CurrentRow
                .Tag as Autobus;
        }

        private void MostrarDetalle(
            Autobus autobus)
        {
            bool hayDetalle =
                autobus != null;

            lblValorMarca.Text =
                hayDetalle
                    ? autobus.Marca
                    : "—";

            lblValorModelo.Text =
                hayDetalle
                    ? autobus.Modelo
                    : "—";

            lblValorPlaca.Text =
                hayDetalle
                    ? autobus.Placa
                    : "—";

            lblValorColor.Text =
                hayDetalle
                    ? autobus.Color
                    : "—";

            lblValorAnio.Text =
                hayDetalle
                    ? autobus.Anio.ToString()
                    : "—";

            lblValorChasis.Text =
                hayDetalle
                    ? autobus.NumeroChasis
                    : "—";

            lblValorCapacidad.Text =
                hayDetalle
                    ? autobus.CapacidadPasajeros +
                      " pasajeros"
                    : "—";

            lblValorAdquisicion.Text =
                hayDetalle
                    ? autobus.FechaAdquisicion.HasValue
                        ? autobus.FechaAdquisicion.Value
                            .ToString("dd/MM/yyyy")
                        : "No registrada"
                    : "—";

            lblValorKilometraje.Text =
                hayDetalle
                    ? autobus.Kilometraje
                        .ToString("N1") +
                      " km"
                    : "—";

            lblValorEstadoOperativo.Text =
                hayDetalle
                    ? FormatearEstadoOperativo(
                        autobus.Estado)
                    : "—";

            lblValorEstadoAdministrativo.Text =
                hayDetalle
                    ? autobus.EstaActivo
                        ? "Activo"
                        : "Inactivo"
                    : "—";

            ActualizarAparienciaDetalle(
                autobus);

            ActualizarAcciones(
                autobus);
        }

        private void ActualizarAparienciaDetalle(
            Autobus autobus)
        {
            Color textoNormal =
                PaletaColores.TextoPrincipal;

            lblValorEstadoOperativo.ForeColor =
                textoNormal;

            lblValorEstadoAdministrativo.ForeColor =
                textoNormal;

            if (autobus == null)
            {
                return;
            }

            if (string.Equals(
                    autobus.Estado,
                    "Disponible",
                    StringComparison.OrdinalIgnoreCase))
            {
                lblValorEstadoOperativo.ForeColor =
                    PaletaColores.Exito;
            }
            else if (string.Equals(
                    autobus.Estado,
                    "Mantenimiento",
                    StringComparison.OrdinalIgnoreCase))
            {
                lblValorEstadoOperativo.ForeColor =
                    PaletaColores.Advertencia;
            }
            else
            {
                lblValorEstadoOperativo.ForeColor =
                    PaletaColores.Error;
            }

            lblValorEstadoAdministrativo.ForeColor =
                autobus.EstaActivo
                    ? PaletaColores.Exito
                    : PaletaColores.Error;
        }

        private void ActualizarAcciones(
            Autobus autobus)
        {
            bool hayDetalle =
                autobus != null;

            bool puedeGestionar =
                _autorizacion != null
                &&
                _autorizacion.TienePermiso(
                    Permiso.GestionarAutobuses);

            bool puedeCambiarEstadoOperativo =
                _autorizacion != null
                &&
                _autorizacion.TienePermiso(
                    Permiso.CambiarEstadoOperativoAutobus);

            btnNuevoAutobus.Enabled =
                puedeGestionar;

            btnEditar.Enabled =
                puedeGestionar &&
                hayDetalle;

            btnEstadoOperativo.Enabled =
                puedeCambiarEstadoOperativo &&
                hayDetalle;

            btnCambiarEstadoActivo.Enabled =
                puedeGestionar &&
                hayDetalle;

            if (!hayDetalle)
            {
                btnCambiarEstadoActivo.Values.Text =
                    "Cambiar estado";

                ConfigurarBotonSecundario(
                    btnCambiarEstadoActivo);

                btnCambiarEstadoActivo.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Secundario);

                return;
            }

            if (autobus.EstaActivo)
            {
                btnCambiarEstadoActivo.Values.Text =
                    "Desactivar";

                ConfigurarBotonPeligro(
                    btnCambiarEstadoActivo);

                btnCambiarEstadoActivo.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Peligro);
            }
            else
            {
                btnCambiarEstadoActivo.Values.Text =
                    "Activar";

                ConfigurarBotonPrincipal(
                    btnCambiarEstadoActivo);

                btnCambiarEstadoActivo.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Principal);
            }

            btnEstadoOperativo.Visible =
                puedeCambiarEstadoOperativo;
        }

        private void ConfigurarPermisos()
        {
            bool puedeGestionar =
                _autorizacion.TienePermiso(
                    Permiso.GestionarAutobuses);

            bool puedeCambiarEstadoOperativo =
                _autorizacion.TienePermiso(
                    Permiso.CambiarEstadoOperativoAutobus);

            btnNuevoAutobus.Visible =
                puedeGestionar;

            btnEditar.Visible =
                puedeGestionar;

            btnCambiarEstadoActivo.Visible =
                puedeGestionar;

            btnEstadoOperativo.Visible =
                puedeCambiarEstadoOperativo;

            ActualizarAcciones(null);
        }

        private void CambiarEstadoActivoSeleccionado()
        {
            Autobus autobus =
                ObtenerAutobusSeleccionado();

            if (autobus == null)
            {
                MostrarError(
                    "Debes seleccionar un autobús.");

                return;
            }

            bool nuevoEstado =
                !autobus.EstaActivo;

            string accion =
                nuevoEstado
                    ? "activar"
                    : "desactivar";

            DialogResult confirmacion =
                MessageBox.Show(
                    FindForm(),
                    string.Format(
                        "¿Deseas {0} el autobús {1} ({2})?",
                        accion,
                        FormatearAutobus(autobus),
                        autobus.Placa),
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
                btnCambiarEstadoActivo.Enabled = false;

                _autobusControlador.CambiarEstadoActivo(
                    autobus.IdAutobus,
                    nuevoEstado);

                CargarAutobuses();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(autobus);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(autobus);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar el estado administrativo del autobús.");

                ActualizarAcciones(autobus);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnNuevoAutobus);

            ConfigurarBotonSecundario(
                btnActualizar);

            ConfigurarBotonSecundario(
                btnEditar);

            ConfigurarBotonSecundario(
                btnEstadoOperativo);

            ConfigurarBotonSecundario(
                btnCambiarEstadoActivo);

            btnNuevoAutobus.Values.Image =
                Iconos.Acciones.Nuevo(
                    Iconos.RolVisual.Principal);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            btnEditar.Values.Image =
                Iconos.Acciones.Editar(
                    Iconos.RolVisual.Secundario);

            btnEstadoOperativo.Values.Image =
                Iconos.Acciones.EstadoOperativo(
                    Iconos.RolVisual.Secundario);

            btnCambiarEstadoActivo.Values.Image =
                Iconos.Acciones.CambiarEstado(
                    Iconos.RolVisual.Secundario);

            ConfigurarEstadoDeshabilitado(
                btnEditar);

            ConfigurarEstadoDeshabilitado(
                btnEstadoOperativo);

            ConfigurarEstadoDeshabilitado(
                btnCambiarEstadoActivo);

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
                lblMarca,
                lblModelo,
                lblPlaca,
                lblColor,
                lblAnio,
                lblChasis,
                lblCapacidad,
                lblAdquisicion,
                lblKilometraje,
                lblEstadoOperativo,
                lblEstadoAdministrativo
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
                lblValorMarca,
                lblValorModelo,
                lblValorPlaca,
                lblValorColor,
                lblValorAnio,
                lblValorChasis,
                lblValorCapacidad,
                lblValorAdquisicion,
                lblValorKilometraje,
                lblValorEstadoOperativo,
                lblValorEstadoAdministrativo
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

        private static void ConfigurarEstadoDeshabilitado(
            KryptonButton boton)
        {
            boton.StateDisabled.Back.Color1 =
                PaletaColores.Superficie;

            boton.StateDisabled.Back.Color2 =
                PaletaColores.Superficie;

            boton.StateDisabled.Border.Color1 =
                PaletaColores.Borde;

            boton.StateDisabled.Border.Color2 =
                PaletaColores.Borde;

            boton.StateDisabled.Border.Rounding =
                8F;

            boton.StateDisabled.Border.Width =
                1;

            boton.StateDisabled.Content
                .ShortText.Color1 =
                PaletaColores.TextoDeshabilitado;

            boton.StateDisabled.Content
                .ShortText.Color2 =
                PaletaColores.TextoDeshabilitado;
        }

        private void ConfigurarTabla()
        {
            dgvAutobuses.AllowUserToAddRows = false;
            dgvAutobuses.AllowUserToDeleteRows = false;
            dgvAutobuses.AllowUserToResizeRows = false;
            dgvAutobuses.AutoGenerateColumns = false;

            dgvAutobuses.BackgroundColor =
                PaletaColores.Superficie;

            dgvAutobuses.BorderStyle =
                BorderStyle.None;

            dgvAutobuses.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvAutobuses.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvAutobuses.ColumnHeadersHeight = 44;
            dgvAutobuses.EnableHeadersVisualStyles = false;

            dgvAutobuses.GridColor =
                PaletaColores.FondoHover;

            dgvAutobuses.MultiSelect = false;
            dgvAutobuses.ReadOnly = true;
            dgvAutobuses.RowHeadersVisible = false;
            dgvAutobuses.RowTemplate.Height = 46;

            dgvAutobuses.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvAutobuses.ScrollBars =
                ScrollBars.Vertical;

            dgvAutobuses.DefaultCellStyle.BackColor =
                PaletaColores.Superficie;

            dgvAutobuses.DefaultCellStyle.ForeColor =
                PaletaColores.TextoPrincipal;

            dgvAutobuses.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvAutobuses.DefaultCellStyle.SelectionBackColor =
                PaletaColores.Seleccion;

            dgvAutobuses.DefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoPrincipal;

            dgvAutobuses.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvAutobuses.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.FondoAplicacion;

            dgvAutobuses.ColumnHeadersDefaultCellStyle.ForeColor =
                PaletaColores.TextoSecundario;

            dgvAutobuses.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PaletaColores.FondoAplicacion;

            dgvAutobuses.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoSecundario;

            dgvAutobuses.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            dgvAutobuses.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvAutobuses.Columns.Clear();

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Autobus",
                    "Autobús",
                    25F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Placa",
                    "Placa",
                    14F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Anio",
                    "Año",
                    9F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "Capacidad",
                    "Capacidad",
                    12F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "EstadoOperativo",
                    "Estado operativo",
                    22F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAutobuses.Columns.Add(
                CrearColumna(
                    "EstadoAdministrativo",
                    "Administrativo",
                    18F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvAutobuses.CellFormatting +=
                dgvAutobuses_CellFormatting;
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

        private void dgvAutobuses_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0)
            {
                return;
            }

            string nombreColumna =
                dgvAutobuses
                    .Columns[e.ColumnIndex]
                    .Name;

            string valor =
                Convert.ToString(
                    e.Value);

            if (nombreColumna ==
                "EstadoOperativo")
            {
                if (string.Equals(
                        valor,
                        "Disponible",
                        StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.BackColor =
                        PaletaColores.FondoExito;

                    e.CellStyle.ForeColor =
                        PaletaColores.Exito;
                }
                else if (string.Equals(
                        valor,
                        "Mantenimiento",
                        StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.BackColor =
                        PaletaColores.FondoAdvertencia;

                    e.CellStyle.ForeColor =
                        PaletaColores.Advertencia;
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
            else if (nombreColumna ==
                "EstadoAdministrativo")
            {
                if (string.Equals(
                        valor,
                        "Activo",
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
        }

        private void AjustarDistribucion()
        {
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
        }

        private static string FormatearAutobus(
            Autobus autobus)
        {
            return string.Format(
                "{0} {1}",
                autobus.Marca,
                autobus.Modelo).Trim();
        }

        private static string FormatearEstadoOperativo(
            string estado)
        {
            if (string.Equals(
                    estado,
                    "FueraDeServicio",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Fuera de servicio";
            }

            return string.IsNullOrWhiteSpace(
                estado)
                    ? "—"
                    : estado;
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

        private static void ConfigurarBotonPrincipal(
            KryptonButton boton)
        {
            boton.Cursor = Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                PaletaColores.AccionPrincipal;

            boton.StateCommon.Back.Color2 =
                PaletaColores.AccionPrincipal;

            boton.StateCommon.Border.Rounding = 8F;
            boton.StateCommon.Border.Width = 0;

            boton.StateCommon.Content
                .ShortText.Color1 =
                PaletaColores.TextoPrincipal;

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                PaletaColores.AccionPrincipalHover;

            boton.StateTracking.Back.Color2 =
                PaletaColores.AccionPrincipalHover;
        }

        private static void ConfigurarBotonSecundario(
            KryptonButton boton)
        {
            boton.Cursor = Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                PaletaColores.Superficie;

            boton.StateCommon.Back.Color2 =
                PaletaColores.Superficie;

            boton.StateCommon.Border.Color1 =
                PaletaColores.Borde;

            boton.StateCommon.Border.Rounding = 8F;
            boton.StateCommon.Border.Width = 1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                PaletaColores.Navy;

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                PaletaColores.FondoHover;

            boton.StateTracking.Back.Color2 =
                PaletaColores.FondoHover;
        }

        private static void ConfigurarBotonPeligro(
            KryptonButton boton)
        {
            boton.Cursor = Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                PaletaColores.Superficie;

            boton.StateCommon.Back.Color2 =
                PaletaColores.Superficie;

            boton.StateCommon.Border.Color1 =
                PaletaColores.Error;

            boton.StateCommon.Border.Rounding = 8F;
            boton.StateCommon.Border.Width = 1;

            boton.StateCommon.Content
                .ShortText.Color1 =
                PaletaColores.Error;

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                PaletaColores.FondoError;

            boton.StateTracking.Back.Color2 =
                PaletaColores.FondoError;
        }

        private void MostrarError(
            string mensaje)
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