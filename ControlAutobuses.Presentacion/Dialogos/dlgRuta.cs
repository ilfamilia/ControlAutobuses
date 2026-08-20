using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;
using ControlAutobuses.Presentacion.Estilos;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgRuta : KryptonForm
    {
        private readonly RutaControlador _rutaControlador;
        private readonly int? _idRuta;

        private Ruta _rutaActual;

        public dlgRuta()
        {
            InitializeComponent();

            ConfigurarEstilos();
            ConfigurarBarraTitulo();
            ConfigurarControlesOpcionales();
        }

        public dlgRuta(
            RutaControlador rutaControlador,
            int? idRuta = null)
            : this()
        {
            _rutaControlador =
                rutaControlador
                ?? throw new ArgumentNullException(
                    nameof(rutaControlador));

            _idRuta =
                idRuta;

            ConfigurarModo();
        }

        private bool EsEdicion
        {
            get
            {
                return _idRuta.HasValue;
            }
        }

        private void dlgRuta_Load(
            object sender,
            EventArgs e)
        {
            if (_rutaControlador == null)
            {
                return;
            }

            if (EsEdicion)
            {
                CargarRuta();
            }
            else
            {
                txtCodigo.Focus();
            }
        }

        private void chkDistancia_CheckedChanged(
            object sender,
            EventArgs e)
        {
            nudDistancia.Enabled =
                chkDistancia.Checked;
        }

        private void chkDuracion_CheckedChanged(
            object sender,
            EventArgs e)
        {
            nudDuracion.Enabled =
                chkDuracion.Checked;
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

        private void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            Guardar();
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

        private void ConfigurarModo()
        {
            if (EsEdicion)
            {
                Text =
                    "Editar ruta";

                lblTitulo.Text =
                    "Editar ruta";

                lblDescripcionTitulo.Text =
                    "Actualiza la información operativa de la ruta seleccionada.";

                btnGuardar.Values.Text =
                    "Guardar cambios";
            }
            else
            {
                Text =
                    "Nueva ruta";

                lblTitulo.Text =
                    "Nueva ruta";

                lblDescripcionTitulo.Text =
                    "Registra una nueva ruta para la operación del sistema.";

                btnGuardar.Values.Text =
                    "Registrar ruta";
            }
        }

        private void ConfigurarControlesOpcionales()
        {
            nudDistancia.Enabled =
                chkDistancia.Checked;

            nudDuracion.Enabled =
                chkDuracion.Checked;
        }

        private void CargarRuta()
        {
            OcultarError();

            try
            {
                Cursor =
                    Cursors.WaitCursor;

                _rutaActual =
                    _rutaControlador.ObtenerPorId(
                        _idRuta.Value);

                if (_rutaActual == null)
                {
                    MostrarError(
                        "No fue posible encontrar la ruta seleccionada.");

                    btnGuardar.Enabled =
                        false;

                    return;
                }

                txtCodigo.Text =
                    _rutaActual.Codigo;

                txtNombre.Text =
                    _rutaActual.Nombre;

                txtOrigen.Text =
                    _rutaActual.Origen;

                txtDestino.Text =
                    _rutaActual.Destino;

                txtDescripcion.Text =
                    _rutaActual.Descripcion
                    ?? string.Empty;

                chkDistancia.Checked =
                    _rutaActual.DistanciaKm.HasValue;

                if (_rutaActual.DistanciaKm.HasValue)
                {
                    decimal distancia =
                        _rutaActual.DistanciaKm.Value;

                    if (distancia >
                        nudDistancia.Maximum)
                    {
                        distancia =
                            nudDistancia.Maximum;
                    }

                    nudDistancia.Value =
                        distancia;
                }

                chkDuracion.Checked =
                    _rutaActual.DuracionEstimadaMinutos.HasValue;

                if (_rutaActual.DuracionEstimadaMinutos.HasValue)
                {
                    decimal duracion =
                        _rutaActual.DuracionEstimadaMinutos.Value;

                    if (duracion >
                        nudDuracion.Maximum)
                    {
                        duracion =
                            nudDuracion.Maximum;
                    }

                    nudDuracion.Value =
                        duracion;
                }

                ConfigurarControlesOpcionales();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(
                    ex.Message);

                btnGuardar.Enabled =
                    false;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(
                    ex.Message);

                btnGuardar.Enabled =
                    false;
            }
            catch (SqlException)
            {
                MostrarError(
                    "No fue posible cargar los datos de la ruta.");

                btnGuardar.Enabled =
                    false;
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
        }

        private void Guardar()
        {
            if (_rutaControlador == null)
            {
                MostrarError(
                    "No se pudo inicializar el controlador de rutas.");

                return;
            }

            OcultarError();

            Ruta ruta =
                CrearRutaDesdeFormulario();

            try
            {
                Cursor =
                    Cursors.WaitCursor;

                btnGuardar.Enabled =
                    false;

                if (EsEdicion)
                {
                    _rutaControlador.Actualizar(
                        ruta);

                    MessageBox.Show(
                        this,
                        "Los datos de la ruta fueron actualizados correctamente.",
                        "Ruta actualizada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    _rutaControlador.Insertar(
                        ruta);

                    MessageBox.Show(
                        this,
                        "La ruta fue registrada correctamente.",
                        "Ruta registrada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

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
                        ? "No fue posible actualizar la ruta."
                        : "No fue posible registrar la ruta.");

                btnGuardar.Enabled =
                    true;
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
        }

        private Ruta CrearRutaDesdeFormulario()
        {
            Ruta ruta =
                new Ruta
                {
                    Codigo =
                        txtCodigo.Text,

                    Nombre =
                        txtNombre.Text,

                    Origen =
                        txtOrigen.Text,

                    Destino =
                        txtDestino.Text,

                    Descripcion =
                        string.IsNullOrWhiteSpace(
                            txtDescripcion.Text)
                            ? null
                            : txtDescripcion.Text,

                    DistanciaKm =
                        chkDistancia.Checked
                            ? (decimal?)nudDistancia.Value
                            : null,

                    DuracionEstimadaMinutos =
                        chkDuracion.Checked
                            ? (short?)Decimal.ToInt16(
                                nudDuracion.Value)
                            : null
                };

            if (EsEdicion &&
                _rutaActual != null)
            {
                ruta.IdRuta =
                    _rutaActual.IdRuta;

                ruta.EstaActiva =
                    _rutaActual.EstaActiva;

                ruta.FechaCreacion =
                    _rutaActual.FechaCreacion;

                ruta.FechaModificacion =
                    _rutaActual.FechaModificacion;
            }
            else
            {
                ruta.EstaActiva =
                    true;
            }

            return ruta;
        }

        private void ConfigurarEstilos()
        {
            BackColor =
                PaletaColores.Borde;

            pnlBarraTitulo.BackColor =
                PaletaColores.BarraSuperior;

            lblNombreAplicacion.ForeColor =
                PaletaColores.Navy;

            pnlEncabezado.BackColor =
                PaletaColores.Navy;

            pnlContenido.BackColor =
                PaletaColores.Superficie;

            pnlAcciones.BackColor =
                PaletaColores.Superficie;

            lblTitulo.ForeColor =
                PaletaColores.TextoSobreOscuro;

            lblDescripcionTitulo.ForeColor =
                PaletaColores.Borde;

            lblError.BackColor =
                PaletaColores.FondoAplicacion;

            lblError.ForeColor =
                PaletaColores.Error;

            lblError.Text =
                string.Empty;

            lblError.Visible =
                true;

            EstilosBotones.AplicarPrincipal(
                btnGuardar);

            EstilosBotones.AplicarSecundario(
                btnCancelar);
        }

        private void MostrarError(
            string mensaje)
        {
            lblError.BackColor =
                PaletaColores.FondoError;

            lblError.Text =
                mensaje;

            lblError.Visible =
                true;
        }

        private void OcultarError()
        {
            lblError.BackColor =
                PaletaColores.FondoAplicacion;

            lblError.Text =
                string.Empty;

            lblError.Visible =
                true;
        }
    }
}