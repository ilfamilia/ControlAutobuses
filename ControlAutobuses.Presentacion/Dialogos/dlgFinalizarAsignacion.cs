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
    public partial class dlgFinalizarAsignacion : KryptonForm
    {
        private readonly AsignacionControlador _asignacionControlador;
        private readonly int _idAsignacion;

        private AsignacionDetalleDto _asignacion;

        public dlgFinalizarAsignacion()
        {
            InitializeComponent();
            ConfigurarEstilos();
        }

        public dlgFinalizarAsignacion(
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

            _idAsignacion =
                idAsignacion;
        }

        private void dlgFinalizarAsignacion_Load(
            object sender,
            EventArgs e)
        {
            if (_asignacionControlador == null)
            {
                return;
            }

            CargarAsignacion();
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void btnFinalizar_Click(
            object sender,
            EventArgs e)
        {
            FinalizarAsignacion();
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
                Cursor =
                    Cursors.WaitCursor;

                btnFinalizar.Enabled =
                    false;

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

                bool estaActiva =
                    string.Equals(
                        _asignacion.Estado,
                        "Activa",
                        StringComparison.OrdinalIgnoreCase);

                btnFinalizar.Enabled =
                    estaActiva;

                if (!estaActiva)
                {
                    MostrarAdvertencia(
                        "La asignación seleccionada ya no se encuentra activa.");
                }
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
                    "No fue posible cargar la asignación seleccionada.");
            }
            finally
            {
                Cursor =
                    Cursors.Default;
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

        private void FinalizarAsignacion()
        {
            if (_asignacion == null)
            {
                MostrarError(
                    "No hay una asignación válida para finalizar.");

                return;
            }

            if (!string.Equals(
                    _asignacion.Estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                MostrarAdvertencia(
                    "Solo las asignaciones activas pueden finalizarse.");

                return;
            }

            OcultarMensaje();

            try
            {
                btnFinalizar.Enabled =
                    false;

                btnCancelar.Enabled =
                    false;

                Cursor =
                    Cursors.WaitCursor;

                string observacion =
                    NormalizarObservacion(
                        txtObservacion.Text);

                _asignacionControlador
                    .Finalizar(
                        _idAsignacion,
                        observacion);

                MessageBox.Show(
                    this,
                    "La asignación fue finalizada correctamente.",
                    "Asignación finalizada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(
                    ex.Message);

                CargarAsignacion(
                    true);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(
                    ex.Message);
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible finalizar la asignación.");
            }
            finally
            {
                Cursor =
                    Cursors.Default;

                btnCancelar.Enabled =
                    true;

                if (DialogResult !=
                    DialogResult.OK)
                {
                    btnFinalizar.Enabled =
                        _asignacion != null
                        &&
                        string.Equals(
                            _asignacion.Estado,
                            "Activa",
                            StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        private static string NormalizarObservacion(
            string observacion)
        {
            if (string.IsNullOrWhiteSpace(
                    observacion))
            {
                return null;
            }

            return observacion.Trim();
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnFinalizar);

            ConfigurarBotonSecundario(
                btnCancelar);

            pnlResumen.BackColor =
                Color.White;

            lblMensaje.Visible =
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

        private void MostrarAdvertencia(
            string mensaje)
        {
            lblMensaje.Text =
                mensaje;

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

            lblMensaje.Visible =
                true;
        }

        private void MostrarError(
            string mensaje)
        {
            lblMensaje.Text =
                mensaje;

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

            lblMensaje.Visible =
                true;
        }

        private void OcultarMensaje()
        {
            lblMensaje.Visible =
                false;
        }
    }
}