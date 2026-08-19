using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.Entidades.Enumeraciones;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgAutobus : KryptonForm
    {
        private readonly AutobusControlador _autobusControlador;
        private readonly int? _idAutobus;

        private Autobus _autobusOriginal;
        private bool _guardando;

        public dlgAutobus()
        {
            InitializeComponent();

            Height =
                680;

            ConfigurarFormulario();
            ConfigurarEstilos();
        }

        public dlgAutobus(
            AutobusControlador autobusControlador,
            int? idAutobus = null)
            : this()
        {
            _autobusControlador =
                autobusControlador
                ?? throw new ArgumentNullException(
                    nameof(autobusControlador));

            if (idAutobus.HasValue &&
                idAutobus.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idAutobus));
            }

            _idAutobus = idAutobus;

            ConfigurarModo();
        }

        private bool EsEdicion
        {
            get
            {
                return _idAutobus.HasValue;
            }
        }

        private void dlgAutobus_Load(
            object sender,
            EventArgs e)
        {
            if (_autobusControlador == null)
            {
                return;
            }

            if (EsEdicion)
            {
                CargarAutobus();
            }
            else
            {
                txtMarca.Focus();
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

        private void ConfigurarFormulario()
        {
            nudAnio.Minimum = 1900;
            nudAnio.Maximum =
                DateTime.Today.Year + 1;
            nudAnio.Value =
                DateTime.Today.Year;

            nudCapacidad.Minimum = 1;
            nudCapacidad.Maximum =
                short.MaxValue;
            nudCapacidad.Value = 30;

            nudKilometraje.Minimum = 0;
            nudKilometraje.Maximum =
                999999999.9M;
            nudKilometraje.DecimalPlaces = 1;
            nudKilometraje.Increment = 100M;
            nudKilometraje.ThousandsSeparator = true;

            dtpFechaAdquisicion.ShowCheckBox = true;
            dtpFechaAdquisicion.MaxDate =
                DateTime.Today;
            dtpFechaAdquisicion.Checked = false;
            dtpFechaAdquisicion.Value =
                DateTime.Today;

            lblError.Visible = false;
        }

        private void ConfigurarModo()
        {
            if (EsEdicion)
            {
                Text =
                    "Editar autobús";

                lblTitulo.Text =
                    "Editar autobús";

                lblDescripcion.Text =
                    "Actualiza la información general del autobús seleccionado.";

                btnGuardar.Values.Text =
                    "Guardar cambios";
            }
            else
            {
                Text =
                    "Nuevo autobús";

                lblTitulo.Text =
                    "Nuevo autobús";

                lblDescripcion.Text =
                    "Registra la información general del nuevo autobús.";

                btnGuardar.Values.Text =
                    "Registrar autobús";
            }
        }

        private void CargarAutobus()
        {
            OcultarError();

            try
            {
                EstablecerCargando(true);

                _autobusOriginal =
                    _autobusControlador.ObtenerPorId(
                        _idAutobus.Value);

                if (_autobusOriginal == null)
                {
                    MostrarError(
                        "No fue posible encontrar el autobús seleccionado.");

                    btnGuardar.Enabled = false;
                    return;
                }

                MostrarAutobus(
                    _autobusOriginal);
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
                    "No fue posible cargar la información del autobús.");

                btnGuardar.Enabled = false;
            }
            finally
            {
                EstablecerCargando(false);
            }
        }

        private void MostrarAutobus(
            Autobus autobus)
        {
            txtMarca.Text =
                autobus.Marca;

            txtModelo.Text =
                autobus.Modelo;

            txtPlaca.Text =
                autobus.Placa;

            txtColor.Text =
                autobus.Color;

            nudAnio.Value =
                AjustarValor(
                    autobus.Anio,
                    nudAnio.Minimum,
                    nudAnio.Maximum);

            txtNumeroChasis.Text =
                autobus.NumeroChasis;

            nudCapacidad.Value =
                AjustarValor(
                    autobus.CapacidadPasajeros,
                    nudCapacidad.Minimum,
                    nudCapacidad.Maximum);

            if (autobus.FechaAdquisicion.HasValue)
            {
                dtpFechaAdquisicion.Checked = true;
                dtpFechaAdquisicion.Value =
                    autobus.FechaAdquisicion.Value;
            }
            else
            {
                dtpFechaAdquisicion.Checked = false;
                dtpFechaAdquisicion.Value =
                    DateTime.Today;
            }

            nudKilometraje.Value =
                AjustarValor(
                    autobus.Kilometraje,
                    nudKilometraje.Minimum,
                    nudKilometraje.Maximum);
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

            Autobus autobus =
                ConstruirAutobus();

            try
            {
                _guardando = true;
                EstablecerCargando(true);

                if (EsEdicion)
                {
                    _autobusControlador.Actualizar(
                        autobus);

                    MessageBox.Show(
                        this,
                        "Los datos del autobús fueron actualizados correctamente.",
                        "Autobús actualizado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    _autobusControlador.Insertar(
                        autobus);

                    MessageBox.Show(
                        this,
                        "El autobús fue registrado correctamente.",
                        "Autobús registrado",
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
                        ? "No fue posible actualizar el autobús."
                        : "No fue posible registrar el autobús.");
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
            if (string.IsNullOrWhiteSpace(
                    txtMarca.Text))
            {
                MostrarError(
                    "Debes indicar la marca del autobús.");

                txtMarca.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtModelo.Text))
            {
                MostrarError(
                    "Debes indicar el modelo del autobús.");

                txtModelo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtPlaca.Text))
            {
                MostrarError(
                    "Debes indicar la placa del autobús.");

                txtPlaca.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtColor.Text))
            {
                MostrarError(
                    "Debes indicar el color del autobús.");

                txtColor.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtNumeroChasis.Text))
            {
                MostrarError(
                    "Debes indicar el número de chasis.");

                txtNumeroChasis.Focus();
                return false;
            }

            if (nudCapacidad.Value <= 0)
            {
                MostrarError(
                    "La capacidad de pasajeros debe ser mayor que cero.");

                nudCapacidad.Focus();
                return false;
            }

            if (nudKilometraje.Value < 0)
            {
                MostrarError(
                    "El kilometraje no puede ser negativo.");

                nudKilometraje.Focus();
                return false;
            }

            if (dtpFechaAdquisicion.Checked &&
                dtpFechaAdquisicion.Value.Date > DateTime.Today)
            {
                MostrarError(
                    "La fecha de adquisición del autobús no puede ser futura.");

                dtpFechaAdquisicion.Focus();
                return false;
            }

            return true;
        }

        private Autobus ConstruirAutobus()
        {
            Autobus autobus =
                new Autobus();

            if (_autobusOriginal != null)
            {
                autobus.IdAutobus =
                    _autobusOriginal.IdAutobus;

                autobus.Estado =
                    _autobusOriginal.Estado;

                autobus.EstaActivo =
                    _autobusOriginal.EstaActivo;

                autobus.FechaCreacion =
                    _autobusOriginal.FechaCreacion;

                autobus.FechaModificacion =
                    _autobusOriginal.FechaModificacion;
            }
            else
            {
                autobus.Estado =
                    EstadoAutobus.Disponible.ToString();

                autobus.EstaActivo = true;
            }

            autobus.Marca =
                txtMarca.Text.Trim();

            autobus.Modelo =
                txtModelo.Text.Trim();

            autobus.Placa =
                txtPlaca.Text.Trim();

            autobus.Color =
                txtColor.Text.Trim();

            autobus.Anio =
                Convert.ToInt16(
                    nudAnio.Value);

            autobus.NumeroChasis =
                txtNumeroChasis.Text.Trim();

            autobus.CapacidadPasajeros =
                Convert.ToInt16(
                    nudCapacidad.Value);

            autobus.FechaAdquisicion =
                dtpFechaAdquisicion.Checked
                    ? (DateTime?)
                        dtpFechaAdquisicion.Value.Date
                    : null;

            autobus.Kilometraje =
                nudKilometraje.Value;

            return autobus;
        }

        private void EstablecerCargando(
            bool cargando)
        {
            Cursor =
                cargando
                    ? Cursors.WaitCursor
                    : Cursors.Default;

            txtMarca.Enabled =
                !cargando;

            txtModelo.Enabled =
                !cargando;

            txtPlaca.Enabled =
                !cargando;

            txtColor.Enabled =
                !cargando;

            nudAnio.Enabled =
                !cargando;

            txtNumeroChasis.Enabled =
                !cargando;

            nudCapacidad.Enabled =
                !cargando;

            dtpFechaAdquisicion.Enabled =
                !cargando;

            nudKilometraje.Enabled =
                !cargando;

            btnCancelar.Enabled =
                !cargando;

            if (cargando)
            {
                btnGuardar.Enabled = false;
            }
            else
            {
                btnGuardar.Enabled =
                    _autobusOriginal != null ||
                    !EsEdicion;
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

        private static decimal AjustarValor(
            decimal valor,
            decimal minimo,
            decimal maximo)
        {
            if (valor < minimo)
            {
                return minimo;
            }

            if (valor > maximo)
            {
                return maximo;
            }

            return valor;
        }

        private static void ConfigurarBotonPrincipal(
            KryptonButton boton)
        {
            boton.Cursor = Cursors.Hand;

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

            boton.StateCommon.Border.Rounding = 8F;
            boton.StateCommon.Border.Width = 0;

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
            boton.Cursor = Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                Color.White;

            boton.StateCommon.Back.Color2 =
                Color.White;

            boton.StateCommon.Border.Color1 =
                Color.FromArgb(
                    197,
                    208,
                    217);

            boton.StateCommon.Border.Rounding = 8F;
            boton.StateCommon.Border.Width = 1;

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