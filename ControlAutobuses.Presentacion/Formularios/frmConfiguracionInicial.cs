using ControlAutobuses.Controladores.Controladores;
using ControlAutobuses.Entidades.DTOs;
using ControlAutobuses.LogicaNegocio.Excepciones;
using Krypton.Toolkit;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ControlAutobuses.Presentacion.Formularios
{
    public partial class frmConfiguracionInicial : KryptonForm
    {
        private readonly UsuarioControlador _usuarioControlador;
        private CredencialTemporalDto _credencialTemporal;

        public frmConfiguracionInicial()
        {
            InitializeComponent();
        }

        public frmConfiguracionInicial(
            UsuarioControlador usuarioControlador)
            : this()
        {
            _usuarioControlador = usuarioControlador
                ?? throw new ArgumentNullException(
                    nameof(usuarioControlador));
        }

        private void btnCrearAdministrador_Click(
            object sender,
            EventArgs e)
        {
            lblError.Visible = false;

            try
            {
                btnCrearAdministrador.Enabled = false;

                _credencialTemporal =
                    _usuarioControlador.CrearAdministradorInicial(
                        txtNombreUsuario.Text,
                        txtNombreCompleto.Text);

                MostrarResultado();
            }
            catch (ExcepcionNegocio ex)
            {
                MostrarError(ex.Message);
                btnCrearAdministrador.Enabled = true;
            }
        }

        private void MostrarResultado()
        {
            lblContrasenaTemporal.Text =
                _credencialTemporal.ContrasenaTemporal;

            pnlDatos.Visible = false;
            pnlResultado.Visible = true;

            AcceptButton = btnFinalizar;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void btnCopiar_Click(
            object sender,
            EventArgs e)
        {
            if (_credencialTemporal == null ||
                string.IsNullOrWhiteSpace(
                    _credencialTemporal.ContrasenaTemporal))
            {
                return;
            }

            Clipboard.SetText(
                _credencialTemporal.ContrasenaTemporal);

            btnCopiar.Values.Text = "Copiada";
        }

        private void btnFinalizar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (_credencialTemporal != null &&
                DialogResult != DialogResult.OK)
            {
                MessageBox.Show(
                    this,
                    "Debes guardar la contraseña temporal y finalizar la configuración antes de cerrar esta ventana.",
                    "Configuración inicial pendiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                e.Cancel = true;
                return;
            }

            base.OnFormClosing(e);
        }
    }
}