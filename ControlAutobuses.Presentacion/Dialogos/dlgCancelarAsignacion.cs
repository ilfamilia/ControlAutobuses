using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgCancelarAsignacion : KryptonForm
    {
        private readonly AsignacionControlador _asignacionControlador;
        private readonly int _idAsignacion;

        private AsignacionDetalleDto _asignacion;

        public dlgCancelarAsignacion()
        {
            InitializeComponent();
            ConfigurarEstilos();
        }

        public dlgCancelarAsignacion(
            AsignacionControlador asignacionControlador,
            int idAsignacion)
            : this()
        {
            _asignacionControlador =
                asignacionControlador
                ?? throw new ArgumentNullException(
                    nameof(asignacionControlador));

            if (idAsignacion <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idAsignacion));
            }

            _idAsignacion = idAsignacion;
        }

        private void dlgCancelarAsignacion_Load(
            object sender,
            EventArgs e)
        {
            if (_asignacionControlador == null)
            {
                return;
            }

            CargarAsignacion();
        }

        private void txtMotivo_TextChanged(
            object sender,
            EventArgs e)
        {
            ActualizarEstadoBoton();
        }

        private void btnVolver_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnCancelarAsignacion_Click(
            object sender,
            EventArgs e)
        {
            CancelarAsignacion();
        }

        private void CargarAsignacion(
            bool conservarMensaje = false)
        {
            if (!conservarMensaje)
            {
                OcultarMensaje();
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnCancelarAsignacion.Enabled = false;

                _asignacion =
                    null;

                _asignacion =
                    _asignacionControlador
                        .ObtenerPorId(
                            _idAsignacion);

                if (_asignacion == null)
                {
                    MostrarError(
                        "No fue posible encontrar la asignación seleccionada.");

                    return;
                }

                MostrarAsignacion();

                if (!string.Equals(
                        _asignacion.Estado,
                        "Activa",
                        StringComparison.OrdinalIgnoreCase))
                {
                    MostrarAdvertencia(
                        "La asignación seleccionada ya no se encuentra activa.");

                    return;
                }

                ActualizarEstadoBoton();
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
                    "No fue posible cargar la asignación seleccionada.");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void MostrarAsignacion()
        {
            lblValorChofer.Text =
                _asignacion.NombreChofer;

            lblValorAutobus.Text =
                string.Format(
                    "{0} {1} · {2}",
                    _asignacion.MarcaAutobus,
                    _asignacion.ModeloAutobus,
                    _asignacion.PlacaAutobus);

            lblValorRuta.Text =
                string.Format(
                    "{0} · {1}",
                    _asignacion.CodigoRuta,
                    _asignacion.NombreRuta);

            lblValorTrayecto.Text =
                string.Format(
                    "{0} → {1}",
                    _asignacion.Origen,
                    _asignacion.Destino);

            lblValorInicio.Text =
                _asignacion.FechaHoraInicio
                    .ToString(
                        "dd/MM/yyyy HH:mm");

            lblValorEstado.Text =
                _asignacion.Estado;
        }

        private void ActualizarEstadoBoton()
        {
            bool asignacionActiva =
                _asignacion != null
                &&
                string.Equals(
                    _asignacion.Estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase);

            bool hayMotivo =
                !string.IsNullOrWhiteSpace(
                    txtMotivo.Text);

            btnCancelarAsignacion.Enabled =
                asignacionActiva
                &&
                hayMotivo;
        }

        private void CancelarAsignacion()
        {
            if (_asignacion == null)
            {
                MostrarError(
                    "No hay una asignación válida para cancelar.");

                return;
            }

            if (!string.Equals(
                    _asignacion.Estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                MostrarAdvertencia(
                    "Solo las asignaciones activas pueden cancelarse.");

                return;
            }

            string motivo =
                txtMotivo.Text?.Trim();

            if (string.IsNullOrWhiteSpace(
                    motivo))
            {
                MostrarAdvertencia(
                    "Debes indicar el motivo de la cancelación.");

                txtMotivo.Focus();
                return;
            }

            DialogResult confirmacion =
                MessageBox.Show(
                    this,
                    "¿Deseas cancelar esta asignación? Esta acción no puede revertirse.",
                    "Confirmar cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

            if (confirmacion !=
                DialogResult.Yes)
            {
                return;
            }

            OcultarMensaje();

            try
            {
                btnCancelarAsignacion.Enabled = false;
                btnVolver.Enabled = false;

                Cursor = Cursors.WaitCursor;

                _asignacionControlador.Cancelar(
                    _idAsignacion,
                    motivo);

                MessageBox.Show(
                    this,
                    "La asignación fue cancelada correctamente.",
                    "Asignación cancelada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);

                CargarAsignacion(
                    true);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cancelar la asignación.");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnVolver.Enabled = true;

                if (DialogResult !=
                    DialogResult.OK)
                {
                    ActualizarEstadoBoton();
                }
            }
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPeligro(
                btnCancelarAsignacion);

            ConfigurarBotonSecundario(
                btnVolver);

            pnlResumen.BackColor =
                Color.White;

            lblMensaje.Visible =
                false;
        }

        private static void ConfigurarBotonPeligro(
            KryptonButton boton)
        {
            boton.Cursor = Cursors.Hand;

            boton.StateCommon.Back.Color1 =
                Color.FromArgb(
                    198,
                    40,
                    40);

            boton.StateCommon.Back.Color2 =
                Color.FromArgb(
                    198,
                    40,
                    40);

            boton.StateCommon.Border.Rounding =
                8F;

            boton.StateCommon.Border.Width =
                0;

            boton.StateCommon.Content
                .ShortText.Color1 =
                Color.White;

            boton.StateCommon.Content
                .ShortText.Font =
                new Font(
                    "Segoe UI Semibold",
                    9F,
                    FontStyle.Bold);

            boton.StateTracking.Back.Color1 =
                Color.FromArgb(
                    170,
                    32,
                    32);

            boton.StateTracking.Back.Color2 =
                Color.FromArgb(
                    170,
                    32,
                    32);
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

        private void MostrarAdvertencia(
            string mensaje)
        {
            lblMensaje.Text = mensaje;

            lblMensaje.ForeColor =
                Color.FromArgb(
                    183,
                    110,
                    0);

            lblMensaje.BackColor =
                Color.FromArgb(
                    255,
                    243,
                    214);

            lblMensaje.Visible = true;
        }

        private void MostrarError(
            string mensaje)
        {
            lblMensaje.Text = mensaje;

            lblMensaje.ForeColor =
                Color.FromArgb(
                    198,
                    40,
                    40);

            lblMensaje.BackColor =
                Color.FromArgb(
                    255,
                    235,
                    238);

            lblMensaje.Visible = true;
        }

        private void OcultarMensaje()
        {
            lblMensaje.Visible = false;
        }
    }
}