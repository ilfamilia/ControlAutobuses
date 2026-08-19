using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Seguridad;
using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.Entidades.DTOs;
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
    public partial class ucUsuarios : UserControl
    {
        private readonly UsuarioControlador _usuarioControlador;
        private readonly RolControlador _rolControlador;
        private readonly SesionUsuario _sesionUsuario;
        private readonly AutorizacionUsuario _autorizacion;

        private List<UsuarioListadoDto> _usuarios;
        private List<Rol> _roles;
        private bool _cargandoTabla;
        private bool _cargandoFiltros;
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

        public ucUsuarios()
        {
            InitializeComponent();

            _usuarios = new List<UsuarioListadoDto>();
            _roles = new List<Rol>();

            _ultimaActualizacion =
                "Sin actualizar";

            ConfigurarFiltros();
            ConfigurarEstilos();
            ConfigurarTabla();
            ConfigurarEventos();
            AjustarDistribucion();
            MostrarDetalle(null);
        }

        public ucUsuarios(
            UsuarioControlador usuarioControlador,
            RolControlador rolControlador,
            SesionUsuario sesionUsuario,
            AutorizacionUsuario autorizacion)
            : this()
        {
            _usuarioControlador =
                usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));

            _rolControlador =
                rolControlador
                ?? throw new ArgumentNullException(
                    nameof(rolControlador));

            _sesionUsuario =
                sesionUsuario
                ?? throw new ArgumentNullException(
                    nameof(sesionUsuario));

            _autorizacion =
                autorizacion
                ?? throw new ArgumentNullException(
                    nameof(autorizacion));

            ConfigurarPermisos();
        }

        public int? IdUsuarioSeleccionado
        {
            get
            {
                UsuarioListadoDto usuario =
                    ObtenerUsuarioSeleccionado();

                return usuario?.IdUsuario;
            }
        }

        public void Recargar()
        {
            if (_usuarioControlador != null &&
                _rolControlador != null)
            {
                CargarDatos();
            }
        }

        public void ReiniciarVista()
        {
            _reiniciandoVista =
                true;

            try
            {
                txtBuscar.Clear();

                if (cmbRol.Items.Count > 0)
                {
                    cmbRol.SelectedIndex =
                        0;
                }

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
                dgvUsuarios.ClearSelection();
                dgvUsuarios.CurrentCell = null;

                if (dgvUsuarios.Rows.Count > 0)
                {
                    dgvUsuarios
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

        private void ucUsuarios_SizeChanged(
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

        private void cmbRol_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoFiltros ||
                _reiniciandoVista)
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
            CargarDatos();
        }

        private void dgvUsuarios_SelectionChanged(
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

        private void btnNuevoUsuario_Click(
            object sender,
            EventArgs e)
        {
            CrearUsuario();
        }

        private void btnEditar_Click(
            object sender,
            EventArgs e)
        {
            EditarUsuarioSeleccionado();
        }

        private void btnRestablecerContrasena_Click(
            object sender,
            EventArgs e)
        {
            RestablecerContrasenaSeleccionado();
        }

        private void ConfigurarEventos()
        {
            btnNuevoUsuario.Click +=
                btnNuevoUsuario_Click;

            btnEditar.Click +=
                btnEditar_Click;

            btnRestablecerContrasena.Click +=
                btnRestablecerContrasena_Click;

            pnlDetalle.SizeChanged +=
                pnlDetalle_SizeChanged;
        }

        private void ConfigurarFiltros()
        {
            _cargandoFiltros = true;

            try
            {
                cmbEstado.Items.Clear();
                cmbEstado.Items.Add("Todos");
                cmbEstado.Items.Add("Activos");
                cmbEstado.Items.Add("Inactivos");
                cmbEstado.SelectedIndex = 0;

                cmbRol.Items.Clear();
                cmbRol.Items.Add(
                    new RolFiltroItem(
                        null,
                        "Todos los roles"));

                cmbRol.SelectedIndex = 0;
            }
            finally
            {
                _cargandoFiltros = false;
            }
        }

        private void CargarDatos()
        {
            OcultarError();

            try
            {
                btnActualizar.Enabled = false;
                Cursor = Cursors.WaitCursor;

                _autorizacion.ExigirPermiso(
                    Permiso.AdministrarUsuarios);

                _usuarios =
                    _usuarioControlador.Listar()
                    ?? new List<UsuarioListadoDto>();

                _roles =
                    _rolControlador.Listar()
                    ?? new List<Rol>();

                CargarFiltroRoles();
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
                    "No se pudieron cargar los usuarios.");
            }
            finally
            {
                btnActualizar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void CargarFiltroRoles()
        {
            int? rolSeleccionado = null;

            RolFiltroItem filtroActual =
                cmbRol.SelectedItem as RolFiltroItem;

            if (filtroActual != null)
            {
                rolSeleccionado =
                    filtroActual.IdRol;
            }

            _cargandoFiltros = true;

            try
            {
                cmbRol.Items.Clear();

                cmbRol.Items.Add(
                    new RolFiltroItem(
                        null,
                        "Todos los roles"));

                foreach (Rol rol in
                    _roles.OrderBy(
                        x => x.Nombre))
                {
                    cmbRol.Items.Add(
                        new RolFiltroItem(
                            rol.IdRol,
                            rol.Nombre));
                }

                cmbRol.SelectedIndex = 0;

                if (rolSeleccionado.HasValue)
                {
                    for (int i = 0;
                        i < cmbRol.Items.Count;
                        i++)
                    {
                        RolFiltroItem item =
                            cmbRol.Items[i]
                            as RolFiltroItem;

                        if (item != null &&
                            item.IdRol ==
                            rolSeleccionado)
                        {
                            cmbRol.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            finally
            {
                _cargandoFiltros = false;
            }
        }

        private void AplicarFiltros()
        {
            if (_usuarios == null)
            {
                return;
            }

            string busqueda =
                txtBuscar.Text.Trim();

            string estado =
                Convert.ToString(
                    cmbEstado.SelectedItem);

            RolFiltroItem filtroRol =
                cmbRol.SelectedItem
                as RolFiltroItem;

            IEnumerable<UsuarioListadoDto> consulta =
                _usuarios;

            if (!string.IsNullOrWhiteSpace(
                    busqueda))
            {
                consulta =
                    consulta.Where(
                        x =>
                            Contiene(
                                x.NombreCompleto,
                                busqueda)
                            ||
                            Contiene(
                                x.NombreUsuario,
                                busqueda)
                            ||
                            Contiene(
                                x.NombreRol,
                                busqueda));
            }

            if (filtroRol != null &&
                filtroRol.IdRol.HasValue)
            {
                int idRol =
                    filtroRol.IdRol.Value;

                consulta =
                    consulta.Where(
                        x => x.IdRol == idRol);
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

            MostrarUsuarios(
                consulta.ToList());
        }

        private void MostrarUsuarios(
            List<UsuarioListadoDto> usuarios)
        {
            _cargandoTabla = true;

            try
            {
                dgvUsuarios.Rows.Clear();

                foreach (UsuarioListadoDto usuario
                    in usuarios)
                {
                    int indice =
                        dgvUsuarios.Rows.Add(
                            usuario.NombreCompleto,
                            usuario.NombreUsuario,
                            usuario.NombreRol,
                            usuario.EstaActivo
                                ? "Activo"
                                : "Inactivo",
                            FormatearUltimoAcceso(
                                usuario.FechaUltimoAcceso));

                    dgvUsuarios
                        .Rows[indice]
                        .Tag =
                        usuario;
                }

                bool hayResultados =
                    usuarios.Count > 0;

                dgvUsuarios.Visible =
                    hayResultados;

                pnlEstadoVacio.Visible =
                    !hayResultados;

                if (!hayResultados)
                {
                    bool hayUsuariosRegistrados =
                        _usuarios != null
                        &&
                        _usuarios.Count > 0;

                    if (hayUsuariosRegistrados)
                    {
                        lblEstadoVacioTitulo.Text =
                            "No hay usuarios que coincidan con los filtros actuales.";

                        lblEstadoVacioDescripcion.Text =
                            "Prueba con otros términos de búsqueda o cambia los filtros seleccionados.";
                    }
                    else
                    {
                        lblEstadoVacioTitulo.Text =
                            "Aún no hay usuarios registrados.";

                        lblEstadoVacioDescripcion.Text =
                            "Cuando se registren usuarios, aparecerán en este listado.";
                    }
                }

                if (hayResultados)
                {
                    dgvUsuarios.ClearSelection();
                    dgvUsuarios.CurrentCell = null;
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
            UsuarioListadoDto seleccionado =
                ObtenerUsuarioSeleccionado();

            if (seleccionado == null)
            {
                MostrarDetalle(null);
                return;
            }

            try
            {
                UsuarioListadoDto detalle =
                    _usuarioControlador.ObtenerPorId(
                        seleccionado.IdUsuario);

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
                    "No se pudo cargar el detalle del usuario.");

                MostrarDetalle(null);
            }
        }

        private UsuarioListadoDto
            ObtenerUsuarioSeleccionado()
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                return null;
            }

            return dgvUsuarios
                .CurrentRow
                .Tag as UsuarioListadoDto;
        }

        private void MostrarDetalle(
            UsuarioListadoDto usuario)
        {
            bool hayDetalle =
                usuario != null;

            lblValorNombreCompleto.Text =
                hayDetalle
                    ? usuario.NombreCompleto
                    : "—";

            lblValorNombreUsuario.Text =
                hayDetalle
                    ? usuario.NombreUsuario
                    : "—";

            lblValorRol.Text =
                hayDetalle
                    ? usuario.NombreRol
                    : "—";

            lblValorEstado.Text =
                hayDetalle
                    ? usuario.EstaActivo
                        ? "Activo"
                        : "Inactivo"
                    : "—";

            lblValorFechaCreacion.Text =
                hayDetalle
                    ? usuario.FechaCreacion
                        .ToString(
                            "dd/MM/yyyy HH:mm")
                    : "—";

            lblValorUltimoAcceso.Text =
                hayDetalle
                    ? FormatearUltimoAccesoDetalle(
                        usuario.FechaUltimoAcceso)
                    : "—";

            lblCuentaActual.Visible =
                hayDetalle &&
                EsUsuarioActual(usuario);

            ActualizarAparienciaDetalle(
                usuario);

            ActualizarAcciones(
                usuario);

            AjustarDetalle();
        }

        private void ActualizarAparienciaDetalle(
            UsuarioListadoDto usuario)
        {
            Color textoNormal =
                PaletaColores.TextoPrincipal;

            lblValorEstado.ForeColor =
                textoNormal;

            if (usuario == null)
            {
                return;
            }

            lblValorEstado.ForeColor =
                usuario.EstaActivo
                    ? PaletaColores.Exito
                    : PaletaColores.Error;
        }

        private void ActualizarAcciones(
            UsuarioListadoDto usuario)
        {
            bool hayDetalle =
                usuario != null;

            bool puedeAdministrar =
                _autorizacion != null
                &&
                _autorizacion.TienePermiso(
                    Permiso.AdministrarUsuarios);

            bool esUsuarioActual =
                hayDetalle &&
                EsUsuarioActual(usuario);

            btnNuevoUsuario.Enabled =
                puedeAdministrar;

            btnEditar.Enabled =
                puedeAdministrar &&
                hayDetalle;

            btnRestablecerContrasena.Enabled =
                puedeAdministrar &&
                hayDetalle &&
                !esUsuarioActual;

            btnCambiarEstado.Enabled =
                puedeAdministrar &&
                hayDetalle &&
                !esUsuarioActual;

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

            if (esUsuarioActual)
            {
                btnCambiarEstado.Values.Text =
                    "Tu cuenta";

                EstilosBotones.AplicarSecundario(
                    btnCambiarEstado);

                btnCambiarEstado.Values.Image =
                    Iconos.Acciones.CambiarEstado(
                        Iconos.RolVisual.Secundario);

                return;
            }

            if (usuario.EstaActivo)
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
            bool puedeAdministrar =
                _autorizacion.TienePermiso(
                    Permiso.AdministrarUsuarios);

            btnNuevoUsuario.Visible =
                puedeAdministrar;

            btnEditar.Visible =
                puedeAdministrar;

            btnRestablecerContrasena.Visible =
                puedeAdministrar;

            btnCambiarEstado.Visible =
                puedeAdministrar;

            ActualizarAcciones(null);
        }

        private void CrearUsuario()
        {
            OcultarError();

            try
            {
                _autorizacion.ExigirPermiso(
                    Permiso.AdministrarUsuarios);

                using (dlgUsuario dialogo =
                    new dlgUsuario(
                        _usuarioControlador,
                        _rolControlador,
                        _sesionUsuario))
                {
                    if (dialogo.ShowDialog(
                            FindForm()) !=
                        DialogResult.OK)
                    {
                        return;
                    }

                    CredencialTemporalDto credencial =
                        dialogo.CredencialTemporalGenerada;

                    string nombreUsuario =
                        dialogo.NombreUsuarioGuardado;

                    if (credencial == null ||
                        string.IsNullOrWhiteSpace(
                            nombreUsuario))
                    {
                        MostrarError(
                            "El usuario fue registrado, pero no fue posible mostrar su credencial temporal.");

                        CargarDatos();
                        return;
                    }

                    using (dlgCredencialTemporal
                        dialogoCredencial =
                            new dlgCredencialTemporal(
                                nombreUsuario,
                                credencial))
                    {
                        dialogoCredencial.ShowDialog(
                            FindForm());
                    }

                    CargarDatos();
                }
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
                    "No fue posible completar el registro del usuario.");
            }
        }

        private void EditarUsuarioSeleccionado()
        {
            UsuarioListadoDto usuario =
                ObtenerUsuarioSeleccionado();

            if (usuario == null)
            {
                MostrarError(
                    "Debes seleccionar un usuario.");

                return;
            }

            OcultarError();

            try
            {
                _autorizacion.ExigirPermiso(
                    Permiso.AdministrarUsuarios);

                int idUsuario =
                    usuario.IdUsuario;

                using (dlgUsuario dialogo =
                    new dlgUsuario(
                        _usuarioControlador,
                        _rolControlador,
                        _sesionUsuario,
                        idUsuario))
                {
                    if (dialogo.ShowDialog(
                            FindForm()) !=
                        DialogResult.OK)
                    {
                        return;
                    }
                }

                CargarDatos();
                SeleccionarUsuario(
                    idUsuario);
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
                    "No fue posible actualizar el usuario.");
            }
        }

        private void RestablecerContrasenaSeleccionado()
        {
            UsuarioListadoDto usuario =
                ObtenerUsuarioSeleccionado();

            if (usuario == null)
            {
                MostrarError(
                    "Debes seleccionar un usuario.");

                return;
            }

            if (EsUsuarioActual(usuario))
            {
                MostrarError(
                    "No puedes restablecer la contraseña de tu propia cuenta.");

                return;
            }

            DialogResult confirmacion =
                MessageBox.Show(
                    FindForm(),
                    string.Format(
                        "Se generará una nueva contraseña temporal para {0} ({1}). El usuario deberá cambiarla en su próximo inicio de sesión. ¿Deseas continuar?",
                        usuario.NombreCompleto,
                        usuario.NombreUsuario),
                    "Restablecer contraseña",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

            if (confirmacion !=
                DialogResult.Yes)
            {
                return;
            }

            OcultarError();

            try
            {
                _autorizacion.ExigirPermiso(
                    Permiso.AdministrarUsuarios);

                Cursor =
                    Cursors.WaitCursor;

                btnRestablecerContrasena.Enabled =
                    false;

                CredencialTemporalDto credencial =
                    _usuarioControlador
                        .RestablecerContrasena(
                            usuario.IdUsuario);

                if (credencial == null)
                {
                    MostrarError(
                        "La contraseña fue restablecida, pero no fue posible mostrar la nueva credencial temporal.");

                    CargarDatos();
                    return;
                }

                using (dlgCredencialTemporal
                    dialogoCredencial =
                        new dlgCredencialTemporal(
                            usuario.NombreUsuario,
                            credencial))
                {
                    dialogoCredencial.ShowDialog(
                        FindForm());
                }

                CargarDatos();
                SeleccionarUsuario(
                    usuario.IdUsuario);
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(usuario);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(usuario);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible restablecer la contraseña del usuario.");

                ActualizarAcciones(usuario);
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
        }

        private void SeleccionarUsuario(
            int idUsuario)
        {
            foreach (DataGridViewRow fila
                in dgvUsuarios.Rows)
            {
                UsuarioListadoDto usuario =
                    fila.Tag as UsuarioListadoDto;

                if (usuario == null ||
                    usuario.IdUsuario !=
                    idUsuario)
                {
                    continue;
                }

                fila.Selected =
                    true;

                dgvUsuarios.CurrentCell =
                    fila.Cells[0];

                CargarDetalleSeleccionado();
                return;
            }
        }

        private void CambiarEstadoSeleccionado()
        {
            UsuarioListadoDto usuario =
                ObtenerUsuarioSeleccionado();

            if (usuario == null)
            {
                MostrarError(
                    "Debes seleccionar un usuario.");

                return;
            }

            if (EsUsuarioActual(usuario))
            {
                MostrarError(
                    "No puedes cambiar el estado de tu propia cuenta.");

                return;
            }

            bool nuevoEstado =
                !usuario.EstaActivo;

            string accion =
                nuevoEstado
                    ? "activar"
                    : "desactivar";

            DialogResult confirmacion =
                MessageBox.Show(
                    FindForm(),
                    string.Format(
                        "¿Deseas {0} al usuario {1} ({2})?",
                        accion,
                        usuario.NombreCompleto,
                        usuario.NombreUsuario),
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
                Cursor =
                    Cursors.WaitCursor;

                btnCambiarEstado.Enabled =
                    false;

                _usuarioControlador.CambiarEstado(
                    usuario.IdUsuario,
                    nuevoEstado);

                CargarDatos();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(usuario);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                ActualizarAcciones(usuario);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar el estado del usuario.");

                ActualizarAcciones(usuario);
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
        }

        private bool EsUsuarioActual(
            UsuarioListadoDto usuario)
        {
            return usuario != null
                &&
                _sesionUsuario != null
                &&
                _sesionUsuario.HaySesionActiva
                &&
                _sesionUsuario.UsuarioActual != null
                &&
                usuario.IdUsuario ==
                _sesionUsuario.UsuarioActual.IdUsuario;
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
                btnNuevoUsuario);

            EstilosBotones.AplicarSecundario(
                btnActualizar);

            EstilosBotones.AplicarSecundario(
                btnEditar);

            EstilosBotones.AplicarSecundario(
                btnRestablecerContrasena);

            EstilosBotones.AplicarSecundario(
                btnCambiarEstado);

            btnNuevoUsuario.Values.Image =
                Iconos.Acciones.Nuevo(
                    Iconos.RolVisual.Principal);

            btnActualizar.Values.Image =
                Iconos.Acciones.Actualizar(
                    Iconos.RolVisual.Secundario);

            btnEditar.Values.Image =
                Iconos.Acciones.Editar(
                    Iconos.RolVisual.Secundario);

            btnRestablecerContrasena.Values.Image =
                Iconos.Acciones.RestablecerContrasena(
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
                lblNombreCompleto,
                lblNombreUsuario,
                lblRol,
                lblEstado,
                lblFechaCreacion,
                lblUltimoAcceso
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
                lblValorNombreCompleto,
                lblValorNombreUsuario,
                lblValorRol,
                lblValorEstado,
                lblValorFechaCreacion,
                lblValorUltimoAcceso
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
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AllowUserToResizeRows = false;
            dgvUsuarios.AutoGenerateColumns = false;

            dgvUsuarios.BackgroundColor =
                PaletaColores.Superficie;

            dgvUsuarios.BorderStyle =
                BorderStyle.None;

            dgvUsuarios.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvUsuarios.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvUsuarios.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvUsuarios.ColumnHeadersHeight =
                44;
            dgvUsuarios.EnableHeadersVisualStyles = false;

            dgvUsuarios.GridColor =
                PaletaColores.FondoHover;

            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.RowTemplate.Height = 46;

            dgvUsuarios.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvUsuarios.ScrollBars =
                ScrollBars.Vertical;

            dgvUsuarios.DefaultCellStyle.BackColor =
                PaletaColores.Superficie;

            dgvUsuarios.DefaultCellStyle.ForeColor =
                PaletaColores.TextoPrincipal;

            dgvUsuarios.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9F);

            dgvUsuarios.DefaultCellStyle.SelectionBackColor =
                PaletaColores.Seleccion;

            dgvUsuarios.DefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoPrincipal;

            dgvUsuarios.DefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.FondoAplicacion;

            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor =
                PaletaColores.TextoSecundario;

            dgvUsuarios.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PaletaColores.FondoAplicacion;

            dgvUsuarios.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                PaletaColores.TextoSecundario;

            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            dgvUsuarios.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    6,
                    0,
                    6,
                    0);

            dgvUsuarios.Columns.Clear();

            dgvUsuarios.Columns.Add(
                CrearColumna(
                    "NombreCompleto",
                    "Nombre completo",
                    27F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvUsuarios.Columns.Add(
                CrearColumna(
                    "NombreUsuario",
                    "Usuario",
                    18F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvUsuarios.Columns.Add(
                CrearColumna(
                    "Rol",
                    "Rol",
                    18F,
                    DataGridViewContentAlignment.MiddleLeft));

            dgvUsuarios.Columns.Add(
                CrearColumna(
                    "Estado",
                    "Estado",
                    13F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvUsuarios.Columns.Add(
                CrearColumna(
                    "UltimoAcceso",
                    "Último acceso",
                    24F,
                    DataGridViewContentAlignment.MiddleCenter));

            dgvUsuarios.CellFormatting +=
                dgvUsuarios_CellFormatting;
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

        private void dgvUsuarios_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0)
            {
                return;
            }

            string nombreColumna =
                dgvUsuarios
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
            if (tlpPrincipal == null)
            {
                return;
            }

            tlpPrincipal.SuspendLayout();

            tlpPrincipal.Controls.Clear();
            tlpPrincipal.ColumnStyles.Clear();
            tlpPrincipal.RowStyles.Clear();

            if (Width >= 920)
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
                lblValorNombreCompleto,
                lblValorNombreUsuario,
                lblValorRol,
                lblValorEstado,
                lblValorFechaCreacion,
                lblValorUltimoAcceso
            };

            foreach (Control control in
                controlesAnchoCompleto)
            {
                control.Left =
                    izquierda;

                control.Width =
                    anchoDisponible;
            }

            if (lblCuentaActual.Parent !=
                pnlAccionesDetalle)
            {
                pnlAccionesDetalle.Controls.Add(
                    lblCuentaActual);
            }

            pnlAccionesDetalle.Left =
                izquierda;

            pnlAccionesDetalle.Width =
                anchoDisponible;

            lblCuentaActual.Left = 0;
            lblCuentaActual.Top = 0;
            lblCuentaActual.Width =
                anchoDisponible;

            const int espacioAntesAviso = 15;
            const int espacioMensajeAcciones = 12;
            const int espacioBotones = 12;

            bool mostrarAvisoCuenta =
                lblCuentaActual.Visible;

            int desplazamientoBotones =
                mostrarAvisoCuenta
                    ? lblCuentaActual.Height
                        + espacioMensajeAcciones
                    : 0;

            int topBotones =
                lblValorUltimoAcceso.Bottom
                + espacioAntesAviso
                + lblCuentaActual.Height
                + espacioMensajeAcciones;

            pnlAccionesDetalle.Top =
                mostrarAvisoCuenta
                    ? lblValorUltimoAcceso.Bottom
                        + espacioAntesAviso
                    : topBotones;

            int anchoEditarPreferido =
                Math.Max(
                    106,
                    btnEditar
                        .GetPreferredSize(
                            Size.Empty)
                        .Width);

            int anchoRestablecerPreferido =
                Math.Max(
                    208,
                    btnRestablecerContrasena
                        .GetPreferredSize(
                            Size.Empty)
                        .Width);

            int anchoMinimoFilaDoble =
                anchoEditarPreferido
                + espacioBotones
                + anchoRestablecerPreferido;

            int altoBoton =
                Math.Max(
                    40,
                    btnEditar.Height);

            if (anchoDisponible >=
                anchoMinimoFilaDoble)
            {
                btnEditar.Location =
                    new Point(
                        0,
                        desplazamientoBotones);

                btnEditar.Size =
                    new Size(
                        anchoEditarPreferido,
                        altoBoton);

                btnRestablecerContrasena.Location =
                    new Point(
                        anchoEditarPreferido
                        + espacioBotones,
                        desplazamientoBotones);

                btnRestablecerContrasena.Size =
                    new Size(
                        anchoDisponible
                        - anchoEditarPreferido
                        - espacioBotones,
                        altoBoton);

                btnCambiarEstado.Location =
                    new Point(
                        0,
                        desplazamientoBotones
                        + altoBoton
                        + espacioBotones);

                btnCambiarEstado.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                pnlAccionesDetalle.Height =
                    desplazamientoBotones
                    + altoBoton * 2
                    + espacioBotones;
            }
            else
            {
                btnEditar.Location =
                    new Point(
                        0,
                        desplazamientoBotones);

                btnEditar.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                btnRestablecerContrasena.Location =
                    new Point(
                        0,
                        desplazamientoBotones
                        + altoBoton
                        + espacioBotones);

                btnRestablecerContrasena.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                btnCambiarEstado.Location =
                    new Point(
                        0,
                        desplazamientoBotones
                        + (altoBoton
                            + espacioBotones) * 2);

                btnCambiarEstado.Size =
                    new Size(
                        anchoDisponible,
                        altoBoton);

                pnlAccionesDetalle.Height =
                    desplazamientoBotones
                    + altoBoton * 3
                    + espacioBotones * 2;
            }

            pnlDetalle.PerformLayout();
        }

        private static string FormatearUltimoAcceso(
            DateTime? fecha)
        {
            return fecha.HasValue
                ? fecha.Value.ToString(
                    "dd/MM/yyyy HH:mm")
                : "Nunca";
        }

        private static string
            FormatearUltimoAccesoDetalle(
                DateTime? fecha)
        {
            return fecha.HasValue
                ? fecha.Value.ToString(
                    "dd/MM/yyyy HH:mm")
                : "Nunca ha iniciado sesión";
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

        private sealed class RolFiltroItem
        {
            public RolFiltroItem(
                int? idRol,
                string nombre)
            {
                IdRol = idRol;
                Nombre = nombre;
            }

            public int? IdRol { get; }

            public string Nombre { get; }

            public override string ToString()
            {
                return Nombre;
            }
        }
    }
}