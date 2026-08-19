using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgChofer : KryptonForm
    {
        private readonly ChoferControlador _choferControlador;
        private readonly int? _idChofer;

        private Chofer _choferOriginal;
        private bool _guardando;

        public dlgChofer()
        {
            InitializeComponent();

            Height =
                680;

            ConfigurarFormulario();
            ConfigurarEstilos();
        }

        public dlgChofer(
            ChoferControlador choferControlador,
            int? idChofer = null)
            : this()
        {
            _choferControlador =
                choferControlador
                ?? throw new ArgumentNullException(
                    nameof(choferControlador));

            if (idChofer.HasValue &&
                idChofer.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idChofer));
            }

            _idChofer = idChofer;

            ConfigurarModo();
        }

        private bool EsEdicion
        {
            get
            {
                return _idChofer.HasValue;
            }
        }

        private void dlgChofer_Load(
            object sender,
            EventArgs e)
        {
            if (_choferControlador == null)
            {
                return;
            }

            if (EsEdicion)
            {
                CargarChofer();
            }
            else
            {
                txtNombres.Focus();
            }
        }

        private void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            Guardar();
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtCedula_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ConfigurarFormulario()
        {
            dtpFechaNacimiento.MaxDate =
                DateTime.Today;

            dtpFechaNacimiento.Value =
                DateTime.Today.AddYears(-30);

            dtpVencimientoLicencia.Value =
                DateTime.Today.AddYears(1);

            lblError.Visible = false;
        }

        private void ConfigurarModo()
        {
            if (EsEdicion)
            {
                Text =
                    "Editar chofer";

                lblTitulo.Text =
                    "Editar chofer";

                lblDescripcion.Text =
                    "Actualiza la información del chofer seleccionado.";

                btnGuardar.Values.Text =
                    "Guardar cambios";
            }
            else
            {
                Text =
                    "Nuevo chofer";

                lblTitulo.Text =
                    "Nuevo chofer";

                lblDescripcion.Text =
                    "Registra la información personal y de licencia del chofer.";

                btnGuardar.Values.Text =
                    "Registrar chofer";
            }
        }

        private void CargarChofer()
        {
            OcultarError();

            try
            {
                EstablecerCargando(true);

                _choferOriginal =
                    _choferControlador.ObtenerPorId(
                        _idChofer.Value);

                if (_choferOriginal == null)
                {
                    MostrarError(
                        "No fue posible encontrar el chofer seleccionado.");

                    btnGuardar.Enabled = false;
                    return;
                }

                MostrarChofer(
                    _choferOriginal);
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                btnGuardar.Enabled = false;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                btnGuardar.Enabled = false;
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cargar la información del chofer.");

                btnGuardar.Enabled = false;
            }
            finally
            {
                EstablecerCargando(false);
            }
        }

        private void MostrarChofer(
            Chofer chofer)
        {
            txtNombres.Text =
                chofer.Nombres;

            txtApellidos.Text =
                chofer.Apellidos;

            txtCedula.Text =
                chofer.Cedula;

            dtpFechaNacimiento.Value =
                AjustarFechaNacimiento(
                    chofer.FechaNacimiento);

            txtNumeroLicencia.Text =
                chofer.NumeroLicencia;

            dtpVencimientoLicencia.Value =
                chofer.FechaVencimientoLicencia;

            txtTelefono.Text =
                chofer.Telefono ?? string.Empty;

            txtDireccion.Text =
                chofer.Direccion ?? string.Empty;
        }

        private void Guardar()
        {
            if (_guardando)
            {
                return;
            }

            OcultarError();

            if (!ValidarFormulario())
            {
                return;
            }

            Chofer chofer =
                ConstruirChofer();

            try
            {
                _guardando = true;

                EstablecerCargando(true);

                if (EsEdicion)
                {
                    _choferControlador.Actualizar(
                        chofer);

                    MessageBox.Show(
                        this,
                        "Los datos del chofer fueron actualizados correctamente.",
                        "Chofer actualizado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    _choferControlador.Insertar(
                        chofer);

                    MessageBox.Show(
                        this,
                        "El chofer fue registrado correctamente.",
                        "Chofer registrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                DialogResult =
                    DialogResult.OK;

                Close();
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
                    EsEdicion
                        ? "No fue posible actualizar el chofer."
                        : "No fue posible registrar el chofer.");
            }
            finally
            {
                _guardando = false;

                if (DialogResult !=
                    DialogResult.OK)
                {
                    EstablecerCargando(false);
                }
            }
        }

        private bool ValidarFormulario()
        {
            string nombres =
                txtNombres.Text.Trim();

            string apellidos =
                txtApellidos.Text.Trim();

            string cedula =
                txtCedula.Text.Trim();

            string licencia =
                txtNumeroLicencia.Text.Trim();

            if (string.IsNullOrWhiteSpace(
                    nombres))
            {
                MostrarError(
                    "Debes indicar los nombres del chofer.");

                txtNombres.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    apellidos))
            {
                MostrarError(
                    "Debes indicar los apellidos del chofer.");

                txtApellidos.Focus();
                return false;
            }

            if (!EsCedulaValida(
                    cedula))
            {
                MostrarError(
                    "La cédula debe contener exactamente 11 dígitos.");

                txtCedula.Focus();
                return false;
            }

            if (dtpFechaNacimiento.Value.Date >
                DateTime.Today)
            {
                MostrarError(
                    "La fecha de nacimiento no puede ser futura.");

                dtpFechaNacimiento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    licencia))
            {
                MostrarError(
                    "Debes indicar el número de licencia.");

                txtNumeroLicencia.Focus();
                return false;
            }

            return true;
        }

        private Chofer ConstruirChofer()
        {
            Chofer chofer =
                new Chofer();

            if (_choferOriginal != null)
            {
                chofer.IdChofer =
                    _choferOriginal.IdChofer;

                chofer.EstaActivo =
                    _choferOriginal.EstaActivo;

                chofer.FechaCreacion =
                    _choferOriginal.FechaCreacion;

                chofer.FechaModificacion =
                    _choferOriginal.FechaModificacion;
            }
            else
            {
                chofer.EstaActivo = true;
            }

            chofer.Nombres =
                txtNombres.Text.Trim();

            chofer.Apellidos =
                txtApellidos.Text.Trim();

            chofer.Cedula =
                txtCedula.Text.Trim();

            chofer.FechaNacimiento =
                dtpFechaNacimiento.Value.Date;

            chofer.NumeroLicencia =
                txtNumeroLicencia.Text.Trim();

            chofer.FechaVencimientoLicencia =
                dtpVencimientoLicencia.Value.Date;

            chofer.Telefono =
                NormalizarOpcional(
                    txtTelefono.Text);

            chofer.Direccion =
                NormalizarOpcional(
                    txtDireccion.Text);

            return chofer;
        }

        private void EstablecerCargando(
            bool cargando)
        {
            Cursor =
                cargando
                    ? Cursors.WaitCursor
                    : Cursors.Default;

            txtNombres.Enabled =
                !cargando;

            txtApellidos.Enabled =
                !cargando;

            txtCedula.Enabled =
                !cargando;

            dtpFechaNacimiento.Enabled =
                !cargando;

            txtNumeroLicencia.Enabled =
                !cargando;

            dtpVencimientoLicencia.Enabled =
                !cargando;

            txtTelefono.Enabled =
                !cargando;

            txtDireccion.Enabled =
                !cargando;

            btnCancelar.Enabled =
                !cargando;

            if (!cargando)
            {
                btnGuardar.Enabled =
                    _choferOriginal != null ||
                    !EsEdicion;
            }
            else
            {
                btnGuardar.Enabled =
                    false;
            }
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnGuardar);

            ConfigurarBotonSecundario(
                btnCancelar);

            pnlContenido.BackColor =
                Color.FromArgb(
                    242,
                    242,
                    242);

            pnlFormulario.BackColor =
                Color.White;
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

        private static bool EsCedulaValida(
            string cedula)
        {
            if (string.IsNullOrWhiteSpace(
                    cedula) ||
                cedula.Length != 11)
            {
                return false;
            }

            foreach (char caracter in cedula)
            {
                if (!char.IsDigit(
                        caracter))
                {
                    return false;
                }
            }

            return true;
        }

        private static string NormalizarOpcional(
            string valor)
        {
            if (string.IsNullOrWhiteSpace(
                    valor))
            {
                return null;
            }

            return valor.Trim();
        }

        private static DateTime AjustarFechaNacimiento(
            DateTime fecha)
        {
            if (fecha.Date >
                DateTime.Today)
            {
                return DateTime.Today;
            }

            return fecha.Date;
        }
    }
}