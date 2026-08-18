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
    public partial class ucChoferes : UserControl
    {
        private readonly ChoferControlador _choferControlador;
        private readonly AutorizacionUsuario _autorizacion;

        private List<Chofer> _choferes;
        private bool _cargandoTabla;

        public ucChoferes()
        {
            InitializeComponent();

            _choferes = new List<Chofer>();

            ConfigurarFiltros();
            ConfigurarEstilos();
            ConfigurarTabla();
            ConfigurarEventos();
            AjustarDistribucion();
            MostrarDetalle(null);
        }

        public ucChoferes(
            ChoferControlador choferControlador,
            AutorizacionUsuario autorizacion)
            : this()
        {
            _choferControlador =
                choferControlador
                ?? throw new ArgumentNullException(
                    nameof(choferControlador));

            _autorizacion =
                autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));

            ConfigurarPermisos();
        }

        public int? IdChoferSeleccionado
        {
            get
            {
                Chofer chofer =
                    ObtenerChoferSeleccionado();

                return chofer?.IdChofer;
            }
        }

        public void Recargar()
        {
            if (_choferControlador != null)
            {
                CargarChoferes();
            }
        }

        private void ConfigurarEventos()
        {
            btnNuevoChofer.Click +=
                btnNuevoChofer_Click;

            btnEditar.Click +=
                btnEditar_Click;
        }

        private void ucChoferes_SizeChanged(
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

        private void cmbEstado_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            CargarChoferes();
        }

        private void btnNuevoChofer_Click(
            object sender,
            EventArgs e)
        {
            AbrirNuevoChofer();
        }

        private void btnEditar_Click(
            object sender,
            EventArgs e)
        {
            AbrirEditarChofer();
        }

        private void dgvChoferes_SelectionChanged(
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

        private void AbrirNuevoChofer()
        {
            using (dlgChofer dialogo =
                new dlgChofer(
                    _choferControlador))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarChoferes();
                }
            }
        }

        private void AbrirEditarChofer()
        {
            Chofer chofer =
                ObtenerChoferSeleccionado();

            if (chofer == null)
            {
                MostrarError(
                    "Debes seleccionar un chofer.");

                return;
            }

            using (dlgChofer dialogo =
                new dlgChofer(
                    _choferControlador,
                    chofer.IdChofer))
            {
                if (dialogo.ShowDialog(
                        FindForm()) ==
                    DialogResult.OK)
                {
                    CargarChoferes();
                }
            }
        }

        private void CargarChoferes()
        {
            OcultarError();

            try
            {
                btnActualizar.Enabled = false;
                Cursor = Cursors.WaitCursor;

                _choferes =
                    _choferControlador.Listar()
                    ?? new List<Chofer>();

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
                    "No se pudieron cargar los choferes.");
            }
            finally
            {
                btnActualizar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void ConfigurarFiltros()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.Add("Activos");
            cmbEstado.Items.Add("Inactivos");
            cmbEstado.SelectedIndex = 0;
        }

        private void AplicarFiltros()
        {
            if (_choferes == null)
            {
                return;
            }

            string busqueda =
                txtBuscar.Text.Trim();

            string estado =
                Convert.ToString(
                    cmbEstado.SelectedItem);

            IEnumerable<Chofer> consulta =
                _choferes;

            if (!string.IsNullOrWhiteSpace(
                    busqueda))
            {
                consulta =
                    consulta.Where(
                        x =>
                            Contiene(
                                x.Nombres,
                                busqueda)
                            ||
                            Contiene(
                                x.Apellidos,
                                busqueda)
                            ||
                            Contiene(
                                x.Nombres + " " + x.Apellidos,
                                busqueda)
                            ||
                            Contiene(
                                x.Cedula,
                                busqueda)
                            ||
                            Contiene(
                                x.NumeroLicencia,
                                busqueda)
                            ||
                            Contiene(
                                x.Telefono,
                                busqueda));
            }

            if (string.Equals(
                    estado,
                    "Activos",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x => x.EstaActivo);
            }
            else if (string.Equals(
                    estado,
                    "Inactivos",
                    StringComparison.OrdinalIgnoreCase))
            {
                consulta =
                    consulta.Where(
                        x => !x.EstaActivo);
            }

            MostrarChoferes(
                consulta.ToList());
        }

        private void MostrarChoferes(
            List<Chofer> choferes)
        {
            _cargandoTabla = true;

            try
            {
                dgvChoferes.Rows.Clear();

                foreach (Chofer chofer in choferes)
                {
                    int indice =
                        dgvChoferes.Rows.Add(
                            FormatearNombre(
                                chofer),
                            chofer.Cedula,
                            chofer.NumeroLicencia,
                            chofer.FechaVencimientoLicencia
                                .ToString(
                                    "dd/MM/yyyy"),
                            string.IsNullOrWhiteSpace(
                                chofer.Telefono)
                                    ? "—"
                                    : chofer.Telefono,
                            chofer.EstaActivo
                                ? "Activo"
                                : "Inactivo");

                    dgvChoferes
                        .Rows[indice]
                        .Tag =
                        chofer;
                }

                bool hayResultados =
                    choferes.Count > 0;

                dgvChoferes.Visible =
                    hayResultados;

                pnlEstadoVacio.Visible =
                    !hayResultados;

                if (!hayResultados)
                {
                    bool hayChoferesRegistrados =
                        _choferes != null
                        &&
                        _choferes.Count > 0;

                    lblEstadoVacio.Text =
                        hayChoferesRegistrados
                            ? "No hay choferes que coincidan con los filtros actuales."
                            : "Aún no hay choferes registrados.";
                }

                if (hayResultados)
                {
                    dgvChoferes.ClearSelection();
                    dgvChoferes.CurrentCell = null;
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
            Chofer seleccionado =
                ObtenerChoferSeleccionado();

            if (seleccionado == null)
            {
                MostrarDetalle(null);
                return;
            }

            try
            {
                Chofer detalle =
                    _choferControlador.ObtenerPorId(
                        seleccionado.IdChofer);

                MostrarDetalle(
                    detalle);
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
                    "No se pudo cargar el detalle del chofer.");

                MostrarDetalle(null);
            }
        }

        private Chofer ObtenerChoferSeleccionado()
        {
            if (dgvChoferes.CurrentRow == null)
            {
                return null;
            }

            return dgvChoferes
                .CurrentRow
                .Tag as Chofer;
        }

        private void MostrarDetalle(
            Chofer chofer)
        {
            bool hayDetalle =
                chofer != null;

            lblValorNombres.Text =
                hayDetalle
                    ? chofer.Nombres
                    : "—";

            lblValorApellidos.Text =
                hayDetalle
                    ? chofer.Apellidos
                    : "—";

            lblValorCedula.Text =
                hayDetalle
                    ? chofer.Cedula
                    : "—";

            lblValorNacimiento.Text =
                hayDetalle
                    ? chofer.FechaNacimiento
                        .ToString(
                            "dd/MM/yyyy")
                    : "—";

            lblValorLicencia.Text =
                hayDetalle
                    ? chofer.NumeroLicencia
                    : "—";

            lblValorVencimiento.Text =
                hayDetalle
                    ? chofer.FechaVencimientoLicencia
                        .ToString(
                            "dd/MM/yyyy")
                    : "—";

            lblValorTelefono.Text =
                hayDetalle &&
                !string.IsNullOrWhiteSpace(
                    chofer.Telefono)
                    ? chofer.Telefono
                    : "—";

            lblValorDireccion.Text =
                hayDetalle &&
                !string.IsNullOrWhiteSpace(
                    chofer.Direccion)
                    ? chofer.Direccion
                    : "—";

            lblValorEstado.Text =
                hayDetalle
                    ? chofer.EstaActivo
                        ? "Activo"
                        : "Inactivo"
                    : "—";

            ActualizarAparienciaDetalle(
                chofer);

            ActualizarAcciones(
                chofer);
        }

        private void ActualizarAparienciaDetalle(
            Chofer chofer)
        {
            Color textoNormal =
                PaletaColores.TextoPrincipal;

            lblValorVencimiento.ForeColor =
                textoNormal;

            lblValorEstado.ForeColor =
                textoNormal;

            if (chofer == null)
            {
                return;
            }

            if (chofer.FechaVencimientoLicencia.Date <
                DateTime.Today)
            {
                lblValorVencimiento.ForeColor =
                    PaletaColores.Error;
            }

            lblValorEstado.ForeColor =
                chofer.EstaActivo
                    ? PaletaColores.Exito
                    : PaletaColores.Error;
        }

        private void ActualizarAcciones(
            Chofer chofer)
        {
            bool puedeGestionar =
                _autorizacion != null
                &&
                _autorizacion.TienePermiso(
                    Permiso.GestionarChoferes);

            bool hayDetalle =
                chofer != null;

            btnNuevoChofer.Enabled =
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

                ConfigurarBotonSecundario(
                    btnCambiarEstado);

                btnCambiarEstado.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Secundario);

                return;
            }

            if (chofer.EstaActivo)
            {
                btnCambiarEstado.Values.Text =
                    "Desactivar";

                ConfigurarBotonPeligro(
                    btnCambiarEstado);

                btnCambiarEstado.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Peligro);
            }
            else
            {
                btnCambiarEstado.Values.Text =
                    "Activar";

                ConfigurarBotonPrincipal(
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
                    Permiso.GestionarChoferes);

            btnNuevoChofer.Visible =
                puedeGestionar;

            btnEditar.Visible =
                puedeGestionar;

            btnCambiarEstado.Visible =
                puedeGestionar;

            ActualizarAcciones(null);
        }

        private void CambiarEstadoSeleccionado()
        {
            Chofer chofer =
                ObtenerChoferSeleccionado();

            if (chofer == null)
            {
                MostrarError(
                    "Debes seleccionar un chofer.");

                return;
            }

            bool nuevoEstado =
                !chofer.EstaActivo;

            string accion =
                nuevoEstado
                    ? "activar"
                    : "desactivar";

            DialogResult confirmacion =
                MessageBox.Show(
                    FindForm(),
                    string.Format(
                        "¿Deseas {0} al chofer {1}?",
                        accion,
                        FormatearNombre(chofer)),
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

                _choferControlador.CambiarEstado(
                    chofer.IdChofer,
                    nuevoEstado);

                CargarChoferes();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(chofer);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(chofer);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar el estado del chofer.");

                ActualizarAcciones(chofer);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnNuevoChofer);

            btnNuevoChofer.Values.Image =
                Iconos.Acciones.Nuevo(
                    Iconos.RolVisual.Principal);

            ConfigurarBotonSecundario(
                btnActualizar);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            ConfigurarBotonSecundario(
                btnEditar);

            btnEditar.Values.Image =
                Iconos.Acciones.Editar(
                    Iconos.RolVisual.Secundario);

            ConfigurarEstadoDeshabilitado(
                btnEditar);

            ConfigurarBotonSecundario(
                btnCambiarEstado);

            btnCambiarEstado.Values.Image =
                Iconos.Acciones.CambiarEstado(
                    Iconos.RolVisual.Secundario);

            ConfigurarEstadoDeshabilitado(
                btnCambiarEstado);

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
                lblNombres,
                lblApellidos,
                lblCedula,
                lblNacimiento,
                lblLicencia,
                lblVencimiento,
                lblTelefono,
                lblDireccion,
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
                lblValorNombres,
                lblValorApellidos,
                lblValorCedula,
                lblValorNacimiento,
                lblValorLicencia,
                lblValorVencimiento,
                lblValorTelefono,
                lblValorDireccion,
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
            dgvChoferes.AllowUserToAddRows = false;
            dgvChoferes.AllowUserToDeleteRows = false;
            dgvChoferes.AllowUserToResizeRows = false;
            dgvChoferes.AutoGenerateColumns = false;

            dgvChoferes.BackgroundColor =
                PaletaColores.Superficie;

            dgvChoferes.BorderStyle =
                BorderStyle.None;

            dgvChoferes.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvChoferes.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvChoferes.ColumnHeadersHeight =
                44;

            dgvChoferes.EnableHeadersVisualStyles =
                false;

            dgvChoferes.GridColor =
                PaletaColores.FondoHover;

            dgvChoferes.MultiSelect = false;
            dgvChoferes.ReadOnly = true;
            dgvChoferes.RowHeadersVisible = false;
            dgvChoferes.RowTemplate.Height = 46;

            dgvChoferes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvChoferes.ScrollBars =
                ScrollBars.Vertical;

            dgvChoferes.DefaultCellStyle.BackColor =
                PaletaColores.Superficie;

            dgvChoferes.DefaultCellStyle.ForeColor =
                PaletaColores.TextoPrincipal;

            dgvChoferes.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvChoferes.DefaultCellStyle.SelectionBackColor =
                PaletaColores.Seleccion;

            dgvChoferes.DefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoPrincipal;

            dgvChoferes.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvChoferes.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.FondoAplicacion;

            dgvChoferes.ColumnHeadersDefaultCellStyle.ForeColor =
                PaletaColores.TextoSecundario;

            dgvChoferes.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PaletaColores.FondoAplicacion;

            dgvChoferes.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoSecundario;

            dgvChoferes.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            dgvChoferes.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvChoferes.Columns.Clear();

            dgvChoferes.Columns.Add(
                CrearColumna(
                    "Nombre",
                    "Nombre",
                    24F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvChoferes.Columns.Add(
                CrearColumna(
                    "Cedula",
                    "Cédula",
                    16F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvChoferes.Columns.Add(
                CrearColumna(
                    "Licencia",
                    "Licencia",
                    18F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvChoferes.Columns.Add(
                CrearColumna(
                    "Vencimiento",
                    "Vencimiento",
                    16F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvChoferes.Columns.Add(
                CrearColumna(
                    "Telefono",
                    "Teléfono",
                    15F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvChoferes.Columns.Add(
                CrearColumna(
                    "Estado",
                    "Estado",
                    11F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvChoferes.CellFormatting +=
                dgvChoferes_CellFormatting;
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

        private void dgvChoferes_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0
                ||
                dgvChoferes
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

        private static string FormatearNombre(
            Chofer chofer)
        {
            return string.Format(
                "{0} {1}",
                chofer.Nombres,
                chofer.Apellidos).Trim();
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