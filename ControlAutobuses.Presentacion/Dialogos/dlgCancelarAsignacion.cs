using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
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
            ConfigurarBarraTitulo();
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
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void btnCerrarVentana_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void ConfigurarBarraTitulo()
        {
            ComportamientoVentanaDialogo.AplicarFijo(
                this,
                pnlBarraTitulo,
                lblNombreAplicacion);

            EstilosBotones.AplicarCerrarVentana(
                btnCerrarVentana);

            btnCerrarVentana.Values.Text =
                string.Empty;

            btnCerrarVentana.Values.Image =
                Iconos.Ventana.Cerrar;

            btnCerrarVentana.StateCommon
                .Content.Image.ImageH =
                PaletteRelativeAlign.Center;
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

            bool estaActiva =
                string.Equals(
                    _asignacion.Estado,
                    "Activa",
                    StringComparison.OrdinalIgnoreCase);

            lblValorEstado.ForeColor =
                estaActiva
                    ? PaletaColores.Exito
                    : PaletaColores.Advertencia;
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
            BackColor =
                PaletaColores.TextoDeshabilitado;

            pnlBarraTitulo.BackColor =
                PaletaColores.BarraSuperior;

            lblNombreAplicacion.ForeColor =
                PaletaColores.Navy;

            pnlEncabezado.BackColor =
                PaletaColores.Navy;

            pnlContenido.BackColor =
                PaletaColores.FondoAplicacion;

            pnlResumen.BackColor =
                PaletaColores.Superficie;

            pnlAcciones.BackColor =
                PaletaColores.Superficie;

            lblTitulo.ForeColor =
                PaletaColores.TextoSobreOscuro;

            lblDescripcion.ForeColor =
                PaletaColores.Borde;

            lblMotivo.ForeColor =
                PaletaColores.Navy;

            lblMotivoAyuda.ForeColor =
                PaletaColores.Error;

            EstilosBotones.AplicarPeligro(
                btnCancelarAsignacion);

            EstilosBotones.AplicarSecundario(
                btnVolver);

            lblMensaje.Visible =
                false;
        }

        private void MostrarAdvertencia(
            string mensaje)
        {
            lblMensaje.Text = mensaje;

            lblMensaje.ForeColor =
                PaletaColores.Advertencia;

            lblMensaje.BackColor =
                PaletaColores.FondoAdvertencia;

            lblMensaje.Visible = true;
        }

        private void MostrarError(
            string mensaje)
        {
            lblMensaje.Text = mensaje;

            lblMensaje.ForeColor =
                PaletaColores.Error;

            lblMensaje.BackColor =
                PaletaColores.FondoError;

            lblMensaje.Visible = true;
        }

        private void OcultarMensaje()
        {
            lblMensaje.Visible = false;
        }
    }
}