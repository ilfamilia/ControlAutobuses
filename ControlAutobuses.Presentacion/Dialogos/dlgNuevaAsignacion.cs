using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.Entidades.Entidades;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Dialogos
{
    public partial class dlgNuevaAsignacion : KryptonForm
    {
        private readonly AsignacionControlador _asignacionControlador;
        private readonly ChoferControlador _choferControlador;
        private readonly AutobusControlador _autobusControlador;
        private readonly RutaControlador _rutaControlador;

        private bool _cargandoRecursos;

        public dlgNuevaAsignacion()
        {
            InitializeComponent();

            ConfigurarEstilos();
            LimpiarResumenes();
        }

        public dlgNuevaAsignacion(
            AsignacionControlador asignacionControlador,
            ChoferControlador choferControlador,
            AutobusControlador autobusControlador,
            RutaControlador rutaControlador)
            : this()
        {
            _asignacionControlador =
                asignacionControlador
                ?? throw new ArgumentNullException(
                    nameof(asignacionControlador));

            _choferControlador =
                choferControlador
                ?? throw new ArgumentNullException(
                    nameof(choferControlador));

            _autobusControlador =
                autobusControlador
                ?? throw new ArgumentNullException(
                    nameof(autobusControlador));

            _rutaControlador =
                rutaControlador
                ?? throw new ArgumentNullException(
                    nameof(rutaControlador));
        }

        private void dlgNuevaAsignacion_Load(
            object sender,
            EventArgs e)
        {
            if (_asignacionControlador == null)
            {
                return;
            }

            CargarRecursosDisponibles();
        }

        private void cmbChofer_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoRecursos)
            {
                return;
            }

            ActualizarResumenChofer();
            ActualizarEstadoFormulario();
        }

        private void cmbAutobus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoRecursos)
            {
                return;
            }

            ActualizarResumenAutobus();
            ActualizarEstadoFormulario();
        }

        private void cmbRuta_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoRecursos)
            {
                return;
            }

            ActualizarResumenRuta();
            ActualizarEstadoFormulario();
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnCrear_Click(
            object sender,
            EventArgs e)
        {
            CrearAsignacion();
        }

        private void CargarRecursosDisponibles()
        {
            OcultarMensaje();

            bool cargaExitosa = false;

            try
            {
                _cargandoRecursos = true;

                Cursor = Cursors.WaitCursor;
                btnCrear.Enabled = false;

                List<Chofer> choferes =
                    _choferControlador.ListarDisponibles()
                    ?? new List<Chofer>();

                List<Autobus> autobuses =
                    _autobusControlador.ListarDisponibles()
                    ?? new List<Autobus>();

                List<Ruta> rutas =
                    _rutaControlador.ListarDisponibles()
                    ?? new List<Ruta>();

                CargarChoferes(choferes);
                CargarAutobuses(autobuses);
                CargarRutas(rutas);

                cargaExitosa = true;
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
                    "No fue posible cargar los recursos disponibles.");
            }
            finally
            {
                _cargandoRecursos = false;
                Cursor = Cursors.Default;

                ActualizarResumenChofer();
                ActualizarResumenAutobus();
                ActualizarResumenRuta();

                if (cargaExitosa)
                {
                    ActualizarEstadoFormulario();
                }
                else
                {
                    btnCrear.Enabled = false;
                }
            }
        }

        private void CargarChoferes(
            List<Chofer> choferes)
        {
            cmbChofer.BeginUpdate();
            cmbChofer.Items.Clear();

            foreach (Chofer chofer in choferes)
            {
                string texto =
                    string.Format(
                        "{0} {1} · Lic. {2}",
                        chofer.Nombres,
                        chofer.Apellidos,
                        chofer.NumeroLicencia);

                cmbChofer.Items.Add(
                    new OpcionCombo<Chofer>(
                        chofer,
                        texto));
            }

            cmbChofer.SelectedIndex =
                cmbChofer.Items.Count > 0
                    ? 0
                    : -1;

            cmbChofer.EndUpdate();
        }

        private void CargarAutobuses(
            List<Autobus> autobuses)
        {
            cmbAutobus.BeginUpdate();
            cmbAutobus.Items.Clear();

            foreach (Autobus autobus in autobuses)
            {
                string texto =
                    string.Format(
                        "{0} {1} · {2}",
                        autobus.Marca,
                        autobus.Modelo,
                        autobus.Placa);

                cmbAutobus.Items.Add(
                    new OpcionCombo<Autobus>(
                        autobus,
                        texto));
            }

            cmbAutobus.SelectedIndex =
                cmbAutobus.Items.Count > 0
                    ? 0
                    : -1;

            cmbAutobus.EndUpdate();
        }

        private void CargarRutas(
            List<Ruta> rutas)
        {
            cmbRuta.BeginUpdate();
            cmbRuta.Items.Clear();

            foreach (Ruta ruta in rutas)
            {
                string texto =
                    string.Format(
                        "{0} · {1}",
                        ruta.Codigo,
                        ruta.Nombre);

                cmbRuta.Items.Add(
                    new OpcionCombo<Ruta>(
                        ruta,
                        texto));
            }

            cmbRuta.SelectedIndex =
                cmbRuta.Items.Count > 0
                    ? 0
                    : -1;

            cmbRuta.EndUpdate();
        }

        private void ActualizarResumenChofer()
        {
            Chofer chofer =
                ObtenerChoferSeleccionado();

            if (chofer == null)
            {
                lblChoferNombre.Text =
                    "No hay chofer disponible";

                lblChoferDetalle.Text =
                    "Registra o habilita un chofer para continuar.";

                return;
            }

            lblChoferNombre.Text =
                string.Format(
                    "{0} {1}",
                    chofer.Nombres,
                    chofer.Apellidos);

            lblChoferDetalle.Text =
                string.Format(
                    "Cédula: {0}   ·   Licencia: {1}   ·   Vence: {2}",
                    chofer.Cedula,
                    chofer.NumeroLicencia,
                    chofer.FechaVencimientoLicencia
                        .ToString("dd/MM/yyyy"));
        }

        private void ActualizarResumenAutobus()
        {
            Autobus autobus =
                ObtenerAutobusSeleccionado();

            if (autobus == null)
            {
                lblAutobusNombre.Text =
                    "No hay autobús disponible";

                lblAutobusDetalle.Text =
                    "No existe una unidad disponible para asignar.";

                return;
            }

            lblAutobusNombre.Text =
                string.Format(
                    "{0} {1}",
                    autobus.Marca,
                    autobus.Modelo);

            lblAutobusDetalle.Text =
                string.Format(
                    "Placa: {0}   ·   Capacidad: {1} pasajeros   ·   Estado: {2}",
                    autobus.Placa,
                    autobus.CapacidadPasajeros,
                    autobus.Estado);
        }

        private void ActualizarResumenRuta()
        {
            Ruta ruta =
                ObtenerRutaSeleccionada();

            if (ruta == null)
            {
                lblRutaNombre.Text =
                    "No hay ruta disponible";

                lblRutaDetalle.Text =
                    "No existe una ruta activa y disponible.";

                return;
            }

            lblRutaNombre.Text =
                string.Format(
                    "{0} · {1}",
                    ruta.Codigo,
                    ruta.Nombre);

            string distancia =
                ruta.DistanciaKm.HasValue
                    ? string.Format(
                        "{0:0.##} km",
                        ruta.DistanciaKm.Value)
                    : "Sin distancia";

            string duracion =
                ruta.DuracionEstimadaMinutos.HasValue
                    ? string.Format(
                        "{0} min",
                        ruta.DuracionEstimadaMinutos.Value)
                    : "Sin duración";

            lblRutaDetalle.Text =
                string.Format(
                    "{0} → {1}   ·   {2}   ·   {3}",
                    ruta.Origen,
                    ruta.Destino,
                    distancia,
                    duracion);
        }

        private void ActualizarEstadoFormulario()
        {
            bool hayChofer =
                ObtenerChoferSeleccionado() != null;

            bool hayAutobus =
                ObtenerAutobusSeleccionado() != null;

            bool hayRuta =
                ObtenerRutaSeleccionada() != null;

            ActualizarEstadoBotonCrear();

            if (!hayChofer ||
                !hayAutobus ||
                !hayRuta)
            {
                MostrarAdvertenciaRecursos(
                    hayChofer,
                    hayAutobus,
                    hayRuta);
            }
            else
            {
                OcultarMensaje();
            }
        }

        private void ActualizarEstadoBotonCrear()
        {
            btnCrear.Enabled =
                ObtenerChoferSeleccionado() != null
                &&
                ObtenerAutobusSeleccionado() != null
                &&
                ObtenerRutaSeleccionada() != null;
        }

        private void MostrarAdvertenciaRecursos(
            bool hayChofer,
            bool hayAutobus,
            bool hayRuta)
        {
            if (!hayChofer)
            {
                MostrarAdvertencia(
                    "No hay choferes disponibles para crear una asignación.");

                return;
            }

            if (!hayAutobus)
            {
                MostrarAdvertencia(
                    "No hay autobuses disponibles para crear una asignación.");

                return;
            }

            if (!hayRuta)
            {
                MostrarAdvertencia(
                    "No hay rutas disponibles para crear una asignación.");

                return;
            }
        }

        private void CrearAsignacion()
        {
            OcultarMensaje();

            Chofer chofer =
                ObtenerChoferSeleccionado();

            Autobus autobus =
                ObtenerAutobusSeleccionado();

            Ruta ruta =
                ObtenerRutaSeleccionada();

            if (chofer == null ||
                autobus == null ||
                ruta == null)
            {
                MostrarAdvertencia(
                    "Debes seleccionar un chofer, un autobús y una ruta.");

                return;
            }

            try
            {
                btnCrear.Enabled = false;
                btnCancelar.Enabled = false;

                Cursor = Cursors.WaitCursor;

                AsignacionDisponibilidadDto disponibilidad =
                    _asignacionControlador
                        .ValidarDisponibilidad(
                            chofer.IdChofer,
                            autobus.IdAutobus,
                            ruta.IdRuta);

                if (!ValidarDisponibilidad(
                        disponibilidad))
                {
                    return;
                }

                Asignacion asignacion =
                    new Asignacion
                    {
                        IdChofer =
                            chofer.IdChofer,

                        IdAutobus =
                            autobus.IdAutobus,

                        IdRuta =
                            ruta.IdRuta,

                        Observaciones =
                            NormalizarObservacion(
                                txtObservaciones.Text)
                    };

                _asignacionControlador.Insertar(
                    asignacion);

                MessageBox.Show(
                    this,
                    "La asignación fue creada correctamente.",
                    "Asignación creada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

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
                    "No fue posible crear la asignación.");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnCancelar.Enabled = true;

                if (DialogResult !=
                    DialogResult.OK)
                {
                    ActualizarEstadoBotonCrear();
                }
            }
        }

        private bool ValidarDisponibilidad(
            AsignacionDisponibilidadDto disponibilidad)
        {
            if (disponibilidad == null)
            {
                MostrarError(
                    "No fue posible validar la disponibilidad de los recursos.");

                return false;
            }

            if (!disponibilidad.ChoferDisponible)
            {
                MostrarAdvertencia(
                    "El chofer seleccionado ya no se encuentra disponible.");

                return false;
            }

            if (!disponibilidad.AutobusDisponible)
            {
                MostrarAdvertencia(
                    "El autobús seleccionado ya no se encuentra disponible.");

                return false;
            }

            if (!disponibilidad.RutaDisponible)
            {
                MostrarAdvertencia(
                    "La ruta seleccionada ya no se encuentra disponible.");

                return false;
            }

            if (!disponibilidad.Disponible)
            {
                MostrarAdvertencia(
                    "Los recursos seleccionados ya no pueden utilizarse juntos.");

                return false;
            }

            return true;
        }

        private Chofer ObtenerChoferSeleccionado()
        {
            OpcionCombo<Chofer> opcion =
                cmbChofer.SelectedItem
                as OpcionCombo<Chofer>;

            return opcion?.Valor;
        }

        private Autobus ObtenerAutobusSeleccionado()
        {
            OpcionCombo<Autobus> opcion =
                cmbAutobus.SelectedItem
                as OpcionCombo<Autobus>;

            return opcion?.Valor;
        }

        private Ruta ObtenerRutaSeleccionada()
        {
            OpcionCombo<Ruta> opcion =
                cmbRuta.SelectedItem
                as OpcionCombo<Ruta>;

            return opcion?.Valor;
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

        private void LimpiarResumenes()
        {
            lblChoferNombre.Text = "—";
            lblChoferDetalle.Text = "—";

            lblAutobusNombre.Text = "—";
            lblAutobusDetalle.Text = "—";

            lblRutaNombre.Text = "—";
            lblRutaDetalle.Text = "—";
        }

        private void ConfigurarEstilos()
        {
            ConfigurarBotonPrincipal(
                btnCrear);

            ConfigurarBotonSecundario(
                btnCancelar);

            pnlResumenChofer.BackColor =
                Color.White;

            pnlResumenAutobus.BackColor =
                Color.White;

            pnlResumenRuta.BackColor =
                Color.White;

            lblMensaje.Visible = false;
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

        private sealed class OpcionCombo<T>
        {
            public OpcionCombo(
                T valor,
                string texto)
            {
                Valor = valor;
                Texto = texto;
            }

            public T Valor { get; }

            public string Texto { get; }

            public override string ToString()
            {
                return Texto;
            }
        }
    }
}