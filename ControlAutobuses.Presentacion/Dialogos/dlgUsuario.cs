using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Controladores.Sesion;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgUsuario : KryptonForm
    {
        private readonly UsuarioControlador _usuarioControlador;
        private readonly RolControlador _rolControlador;
        private readonly SesionUsuario _sesionUsuario;
        private readonly int? _idUsuario;

        private UsuarioListadoDto _usuarioActual;

        public dlgUsuario()
        {
            InitializeComponent();
            ConfigurarEstilos();
        }

        public dlgUsuario(
            UsuarioControlador usuarioControlador,
            RolControlador rolControlador,
            SesionUsuario sesionUsuario,
            int? idUsuario = null)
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

            _idUsuario =
                idUsuario;

            ConfigurarModo();
        }

        public CredencialTemporalDto CredencialTemporalGenerada
        {
            get;
            private set;
        }

        public string NombreUsuarioGuardado
        {
            get;
            private set;
        }

        private bool EsEdicion
        {
            get
            {
                return _idUsuario.HasValue;
            }
        }

        private void dlgUsuario_Load(
            object sender,
            EventArgs e)
        {
            if (_usuarioControlador == null ||
                _rolControlador == null ||
                _sesionUsuario == null)
            {
                return;
            }

            CargarDatosIniciales();
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            Guardar();
        }

        private void ConfigurarModo()
        {
            if (EsEdicion)
            {
                Text =
                    "Editar usuario";

                lblTitulo.Text =
                    "Editar usuario";

                lblDescripcionTitulo.Text =
                    "Actualiza los datos de la cuenta seleccionada.";

                btnGuardar.Values.Text =
                    "Guardar cambios";
            }
            else
            {
                Text =
                    "Nuevo usuario";

                lblTitulo.Text =
                    "Nuevo usuario";

                lblDescripcionTitulo.Text =
                    "Registra una cuenta y genera una contraseña temporal segura.";

                btnGuardar.Values.Text =
                    "Registrar usuario";
            }
        }

        private void CargarDatosIniciales()
        {
            OcultarError();

            try
            {
                Cursor =
                    Cursors.WaitCursor;

                btnGuardar.Enabled =
                    false;

                CargarRoles();

                if (EsEdicion)
                {
                    CargarUsuario();
                }
                else
                {
                    txtNombreCompleto.Focus();
                }

                btnGuardar.Enabled =
                    true;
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
                    "No fue posible cargar los datos necesarios para el usuario.");
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
        }

        private void CargarRoles()
        {
            List<Rol> roles =
                _rolControlador.Listar()
                ?? new List<Rol>();

            cmbRol.DataSource =
                roles
                    .OrderBy(
                        x => x.Nombre)
                    .ToList();

            cmbRol.DisplayMember =
                nameof(Rol.Nombre);

            cmbRol.ValueMember =
                nameof(Rol.IdRol);

            cmbRol.SelectedIndex =
                roles.Count > 0
                    ? 0
                    : -1;

            if (roles.Count == 0)
            {
                throw new ExcepcionNegocio(
                    "No existen roles disponibles para asignar al usuario.");
            }
        }

        private void CargarUsuario()
        {
            _usuarioActual =
                _usuarioControlador.ObtenerPorId(
                    _idUsuario.Value);

            if (_usuarioActual == null)
            {
                throw new ExcepcionNegocio(
                    "No fue posible encontrar el usuario seleccionado.");
            }

            txtNombreCompleto.Text =
                _usuarioActual.NombreCompleto;

            txtNombreUsuario.Text =
                _usuarioActual.NombreUsuario;

            SeleccionarRol(
                _usuarioActual.IdRol);

            bool esCuentaActual =
                EsCuentaActual(
                    _usuarioActual.IdUsuario);

            cmbRol.Enabled =
                !esCuentaActual;

            lblAvisoCuentaActual.Visible =
                esCuentaActual;
        }

        private void SeleccionarRol(
            int idRol)
        {
            for (int i = 0;
                i < cmbRol.Items.Count;
                i++)
            {
                Rol rol =
                    cmbRol.Items[i]
                    as Rol;

                if (rol != null &&
                    rol.IdRol == idRol)
                {
                    cmbRol.SelectedIndex =
                        i;

                    return;
                }
            }

            throw new ExcepcionNegocio(
                "El rol actual del usuario no está disponible.");
        }

        private void Guardar()
        {
            if (_usuarioControlador == null)
            {
                MostrarError(
                    "No se pudo inicializar el controlador de usuarios.");

                return;
            }

            Rol rolSeleccionado =
                cmbRol.SelectedItem
                as Rol;

            if (rolSeleccionado == null)
            {
                MostrarError(
                    "Debes seleccionar un rol.");

                return;
            }

            if (EsEdicion &&
                _usuarioActual != null &&
                EsCuentaActual(
                    _usuarioActual.IdUsuario) &&
                rolSeleccionado.IdRol !=
                _usuarioActual.IdRol)
            {
                MostrarError(
                    "No puedes cambiar el rol de tu propia cuenta.");

                SeleccionarRol(
                    _usuarioActual.IdRol);

                return;
            }

            OcultarError();

            try
            {
                Cursor =
                    Cursors.WaitCursor;

                btnGuardar.Enabled =
                    false;

                Usuario usuario =
                    CrearUsuarioDesdeFormulario(
                        rolSeleccionado.IdRol);

                if (EsEdicion)
                {
                    _usuarioControlador.Actualizar(
                        usuario);
                }
                else
                {
                    CredencialTemporalGenerada =
                        _usuarioControlador.Insertar(
                            usuario);
                }

                NombreUsuarioGuardado =
                    usuario.NombreUsuario;

                DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(
                    ex.Message);

                btnGuardar.Enabled =
                    true;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(
                    ex.Message);

                btnGuardar.Enabled =
                    true;
            }
            catch (SqlException)
            {
                MostrarError(
                    EsEdicion
                        ? "No fue posible actualizar el usuario."
                        : "No fue posible registrar el usuario.");

                btnGuardar.Enabled =
                    true;
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
        }

        private Usuario CrearUsuarioDesdeFormulario(
            int idRol)
        {
            Usuario usuario =
                new Usuario
                {
                    NombreCompleto =
                        txtNombreCompleto.Text,
                    NombreUsuario =
                        txtNombreUsuario.Text,
                    IdRol =
                        idRol
                };

            if (EsEdicion &&
                _usuarioActual != null)
            {
                usuario.IdUsuario =
                    _usuarioActual.IdUsuario;

                usuario.EstaActivo =
                    _usuarioActual.EstaActivo;

                usuario.FechaCreacion =
                    _usuarioActual.FechaCreacion;

                usuario.FechaUltimoAcceso =
                    _usuarioActual.FechaUltimoAcceso;
            }
            else
            {
                usuario.EstaActivo =
                    true;
            }

            return usuario;
        }

        private bool EsCuentaActual(
            int idUsuario)
        {
            return _sesionUsuario != null
                &&
                _sesionUsuario.HaySesionActiva
                &&
                _sesionUsuario.UsuarioActual != null
                &&
                _sesionUsuario.UsuarioActual.IdUsuario ==
                idUsuario;
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnGuardar);

            ConfigurarBotonSecundario(
                btnCancelar);

            lblError.Visible =
                false;

            lblAvisoCuentaActual.Visible =
                false;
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