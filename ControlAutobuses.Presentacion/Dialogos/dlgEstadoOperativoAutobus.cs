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
    public partial class dlgEstadoOperativoAutobus : KryptonForm
    {
        private readonly AutobusControlador _autobusControlador;
        private readonly int _idAutobus;

        private Autobus _autobusActual;
        private bool _guardando;

        public dlgEstadoOperativoAutobus()
        {
            InitializeComponent();

            ConfigurarEstados();
            ConfigurarEstilos();
        }

        public dlgEstadoOperativoAutobus(
            AutobusControlador autobusControlador,
            int idAutobus)
            : this()
        {
            _autobusControlador =
                autobusControlador
                ?? throw new ArgumentNullException(
                    nameof(autobusControlador));

            if (idAutobus <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idAutobus));
            }

            _idAutobus = idAutobus;
        }

        private void dlgEstadoOperativoAutobus_Load(
            object sender,
            EventArgs e)
        {
            if (_autobusControlador == null)
            {
                return;
            }

            CargarAutobus();
        }

        private void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            CambiarEstado();
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void cmbEstado_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ActualizarDescripcionEstado();
            ActualizarEstadoBotonGuardar();
        }

        private void ConfigurarEstados()
        {
            cmbEstado.Items.Clear();

            cmbEstado.Items.Add(
                "Disponible");

            cmbEstado.Items.Add(
                "Mantenimiento");

            cmbEstado.Items.Add(
                "Fuera de servicio");

            cmbEstado.SelectedIndex = -1;
        }

        private void CargarAutobus(
            bool conservarMensaje = false)
        {
            if (!conservarMensaje)
            {
                OcultarError();
            }

            try
            {
                EstablecerCargando(true);

                _autobusActual = null;

                _autobusActual =
                    _autobusControlador.ObtenerPorId(
                        _idAutobus);

                if (_autobusActual == null)
                {
                    MostrarError(
                        "No fue posible encontrar el autobús seleccionado.");

                    btnGuardar.Enabled = false;
                    return;
                }

                lblValorAutobus.Text =
                    FormatearAutobus(
                        _autobusActual);

                lblValorPlaca.Text =
                    _autobusActual.Placa;

                lblValorEstadoActual.Text =
                    FormatearEstado(
                        _autobusActual.Estado);

                ConfigurarColorEstadoActual();

                SeleccionarEstadoActual();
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

        private void SeleccionarEstadoActual()
        {
            if (_autobusActual == null)
            {
                cmbEstado.SelectedIndex = -1;
                return;
            }

            if (string.Equals(
                    _autobusActual.Estado,
                    EstadoAutobus.Disponible.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                cmbEstado.SelectedIndex = 0;
            }
            else if (string.Equals(
                    _autobusActual.Estado,
                    EstadoAutobus.Mantenimiento.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                cmbEstado.SelectedIndex = 1;
            }
            else if (string.Equals(
                    _autobusActual.Estado,
                    EstadoAutobus.FueraDeServicio.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                cmbEstado.SelectedIndex = 2;
            }
            else
            {
                cmbEstado.SelectedIndex = -1;
            }
        }

        private void CambiarEstado()
        {
            if (_guardando)
            {
                return;
            }

            OcultarError();

            if (_autobusActual == null)
            {
                MostrarError(
                    "No existe un autobús cargado.");

                return;
            }

            if (cmbEstado.SelectedIndex < 0)
            {
                MostrarError(
                    "Debes seleccionar el nuevo estado operativo.");

                cmbEstado.Focus();
                return;
            }

            EstadoAutobus nuevoEstado =
                ObtenerEstadoSeleccionado();

            if (string.Equals(
                    _autobusActual.Estado,
                    nuevoEstado.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                MostrarError(
                    "Selecciona un estado diferente al estado operativo actual.");

                cmbEstado.Focus();
                return;
            }

            DialogResult confirmacion =
                MessageBox.Show(
                    this,
                    string.Format(
                        "¿Deseas cambiar el estado operativo del autobús {0} ({1}) de \"{2}\" a \"{3}\"?",
                        FormatearAutobus(
                            _autobusActual),
                        _autobusActual.Placa,
                        FormatearEstado(
                            _autobusActual.Estado),
                        FormatearEstado(
                            nuevoEstado.ToString())),
                    "Confirmar cambio de estado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

            if (confirmacion !=
                DialogResult.Yes)
            {
                return;
            }

            try
            {
                _guardando = true;
                EstablecerCargando(true);

                _autobusControlador
                    .CambiarEstadoOperativo(
                        _autobusActual.IdAutobus,
                        nuevoEstado);

                MessageBox.Show(
                    this,
                    "El estado operativo del autobús fue actualizado correctamente.",
                    "Estado actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                CargarAutobus(true);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cambiar el estado operativo del autobús.");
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

        private EstadoAutobus ObtenerEstadoSeleccionado()
        {
            switch (cmbEstado.SelectedIndex)
            {
                case 0:
                    return EstadoAutobus.Disponible;

                case 1:
                    return EstadoAutobus.Mantenimiento;

                case 2:
                    return EstadoAutobus.FueraDeServicio;

                default:
                    throw new InvalidOperationException(
                        "El estado operativo seleccionado no es válido.");
            }
        }

        private void ActualizarDescripcionEstado()
        {
            if (cmbEstado.SelectedIndex == 0)
            {
                lblAyudaEstado.Text =
                    "El autobús podrá utilizarse en nuevas asignaciones si cumple las demás condiciones de disponibilidad.";

                lblAyudaEstado.ForeColor =
                    Color.FromArgb(
                        46,
                        125,
                        50);
            }
            else if (cmbEstado.SelectedIndex == 1)
            {
                lblAyudaEstado.Text =
                    "Indica que el autobús se encuentra temporalmente en mantenimiento.";

                lblAyudaEstado.ForeColor =
                    Color.FromArgb(
                        183,
                        110,
                        0);
            }
            else if (cmbEstado.SelectedIndex == 2)
            {
                lblAyudaEstado.Text =
                    "Indica que el autobús está fuera de servicio y no está disponible para asignaciones.";

                lblAyudaEstado.ForeColor =
                    Color.FromArgb(
                        198,
                        40,
                        40);
            }
            else
            {
                lblAyudaEstado.Text =
                    "Selecciona el nuevo estado operativo.";

                lblAyudaEstado.ForeColor =
                    Color.FromArgb(
                        123,
                        146,
                        166);
            }
        }

        private void ConfigurarColorEstadoActual()
        {
            if (_autobusActual == null)
            {
                lblValorEstadoActual.ForeColor =
                    Color.FromArgb(
                        13,
                        13,
                        13);

                return;
            }

            if (string.Equals(
                    _autobusActual.Estado,
                    EstadoAutobus.Disponible.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                lblValorEstadoActual.ForeColor =
                    Color.FromArgb(
                        46,
                        125,
                        50);
            }
            else if (string.Equals(
                    _autobusActual.Estado,
                    EstadoAutobus.Mantenimiento.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                lblValorEstadoActual.ForeColor =
                    Color.FromArgb(
                        183,
                        110,
                        0);
            }
            else
            {
                lblValorEstadoActual.ForeColor =
                    Color.FromArgb(
                        198,
                        40,
                        40);
            }
        }

        private void EstablecerCargando(
            bool cargando)
        {
            Cursor =
                cargando
                    ? Cursors.WaitCursor
                    : Cursors.Default;

            cmbEstado.Enabled =
                !cargando;

            btnCancelar.Enabled =
                !cargando;

            if (cargando)
            {
                btnGuardar.Enabled =
                    false;
            }
            else
            {
                ActualizarEstadoBotonGuardar();
            }
        }

        private void ActualizarEstadoBotonGuardar()
        {
            if (_guardando ||
                _autobusActual == null ||
                cmbEstado.SelectedIndex < 0)
            {
                btnGuardar.Enabled = false;
                return;
            }

            EstadoAutobus estadoSeleccionado =
                ObtenerEstadoSeleccionado();

            btnGuardar.Enabled =
                !string.Equals(
                    _autobusActual.Estado,
                    estadoSeleccionado.ToString(),
                    StringComparison.OrdinalIgnoreCase);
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

            pnlTarjeta.BackColor =
                Color.White;

            lblAyudaEstado.ForeColor =
                Color.FromArgb(
                    123,
                    146,
                    166);
        }

        private static string FormatearAutobus(
            Autobus autobus)
        {
            if (autobus == null)
            {
                return "—";
            }

            return string.Format(
                "{0} {1}",
                autobus.Marca,
                autobus.Modelo).Trim();
        }

        private static string FormatearEstado(
            string estado)
        {
            if (string.Equals(
                    estado,
                    EstadoAutobus.FueraDeServicio.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Fuera de servicio";
            }

            return string.IsNullOrWhiteSpace(
                estado)
                    ? "—"
                    : estado;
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