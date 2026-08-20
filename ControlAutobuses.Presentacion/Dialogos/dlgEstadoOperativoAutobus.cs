using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.Entidades.Enumeraciones;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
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
            ConfigurarBarraTitulo();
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
                    PaletaColores.Exito;
            }
            else if (cmbEstado.SelectedIndex == 1)
            {
                lblAyudaEstado.Text =
                    "Indica que el autobús se encuentra temporalmente en mantenimiento.";

                lblAyudaEstado.ForeColor =
                    PaletaColores.Advertencia;
            }
            else if (cmbEstado.SelectedIndex == 2)
            {
                lblAyudaEstado.Text =
                    "Indica que el autobús está fuera de servicio y no está disponible para asignaciones.";

                lblAyudaEstado.ForeColor =
                    PaletaColores.Error;
            }
            else
            {
                lblAyudaEstado.Text =
                    "Selecciona el nuevo estado operativo.";

                lblAyudaEstado.ForeColor =
                    PaletaColores.TextoDeshabilitado;
            }
        }

        private void ConfigurarColorEstadoActual()
        {
            if (_autobusActual == null)
            {
                lblValorEstadoActual.ForeColor =
                    PaletaColores.TextoPrincipal;

                return;
            }

            if (string.Equals(
                    _autobusActual.Estado,
                    EstadoAutobus.Disponible.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                lblValorEstadoActual.ForeColor =
                    PaletaColores.Exito;
            }
            else if (string.Equals(
                    _autobusActual.Estado,
                    EstadoAutobus.Mantenimiento.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                lblValorEstadoActual.ForeColor =
                    PaletaColores.Advertencia;
            }
            else
            {
                lblValorEstadoActual.ForeColor =
                    PaletaColores.Error;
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

            pnlTarjeta.BackColor =
                PaletaColores.Superficie;

            pnlAcciones.BackColor =
                PaletaColores.Superficie;

            lblTitulo.ForeColor =
                PaletaColores.TextoSobreOscuro;

            lblDescripcion.ForeColor =
                PaletaColores.Borde;

            lblNuevoEstado.ForeColor =
                PaletaColores.Navy;

            lblAyudaEstado.ForeColor =
                PaletaColores.TextoDeshabilitado;

            lblError.BackColor =
                PaletaColores.FondoError;

            lblError.ForeColor =
                PaletaColores.Error;

            EstilosBotones.AplicarPrincipal(
                btnGuardar);

            EstilosBotones.AplicarSecundario(
                btnCancelar);

            lblError.Visible =
                false;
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