namespace ControlAutobuses.Presentacion.Dialogos
{
    partial class dlgCredencialTemporal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(
            bool disposing)
        {
            if (disposing &&
                components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblDescripcionTitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.lblEstadoCopia = new System.Windows.Forms.Label();
            this.btnCopiarContrasena = new Krypton.Toolkit.KryptonButton();
            this.txtContrasenaTemporal = new System.Windows.Forms.TextBox();
            this.lblContrasenaTemporal = new System.Windows.Forms.Label();
            this.txtNombreUsuario = new System.Windows.Forms.TextBox();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.pnlAdvertencia = new System.Windows.Forms.Panel();
            this.lblAdvertencia = new System.Windows.Forms.Label();
            this.pnlAcciones = new System.Windows.Forms.Panel();
            this.btnCerrar = new Krypton.Toolkit.KryptonButton();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlAdvertencia.SuspendLayout();
            this.pnlAcciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            this.pnlEncabezado.Controls.Add(this.lblDescripcionTitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Padding = new System.Windows.Forms.Padding(32, 16, 32, 14);
            this.pnlEncabezado.Size = new System.Drawing.Size(620, 88);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblDescripcionTitulo
            // 
            this.lblDescripcionTitulo.AutoSize = true;
            this.lblDescripcionTitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescripcionTitulo.ForeColor = System.Drawing.Color.FromArgb(197, 208, 217);
            this.lblDescripcionTitulo.Location = new System.Drawing.Point(32, 54);
            this.lblDescripcionTitulo.Name = "lblDescripcionTitulo";
            this.lblDescripcionTitulo.Size = new System.Drawing.Size(395, 20);
            this.lblDescripcionTitulo.TabIndex = 1;
            this.lblDescripcionTitulo.Text = "Entrega estas credenciales al usuario de forma segura.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(32, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(255, 35);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Credencial temporal";
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.White;
            this.pnlContenido.Controls.Add(this.lblEstadoCopia);
            this.pnlContenido.Controls.Add(this.btnCopiarContrasena);
            this.pnlContenido.Controls.Add(this.txtContrasenaTemporal);
            this.pnlContenido.Controls.Add(this.lblContrasenaTemporal);
            this.pnlContenido.Controls.Add(this.txtNombreUsuario);
            this.pnlContenido.Controls.Add(this.lblNombreUsuario);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlContenido.Location = new System.Drawing.Point(0, 88);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(32, 20, 32, 16);
            this.pnlContenido.Size = new System.Drawing.Size(620, 230);
            this.pnlContenido.TabIndex = 1;
            // 
            // lblEstadoCopia
            // 
            this.lblEstadoCopia.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEstadoCopia.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblEstadoCopia.Location = new System.Drawing.Point(32, 174);
            this.lblEstadoCopia.Name = "lblEstadoCopia";
            this.lblEstadoCopia.Size = new System.Drawing.Size(556, 24);
            this.lblEstadoCopia.TabIndex = 5;
            this.lblEstadoCopia.Text = "Contraseña copiada al portapapeles.";
            this.lblEstadoCopia.Visible = false;
            // 
            // btnCopiarContrasena
            // 
            this.btnCopiarContrasena.Location = new System.Drawing.Point(416, 120);
            this.btnCopiarContrasena.Name = "btnCopiarContrasena";
            this.btnCopiarContrasena.Size = new System.Drawing.Size(172, 40);
            this.btnCopiarContrasena.TabIndex = 4;
            this.btnCopiarContrasena.Values.Text = "Copiar contraseña";
            this.btnCopiarContrasena.Click += new System.EventHandler(this.btnCopiarContrasena_Click);
            // 
            // txtContrasenaTemporal
            // 
            this.txtContrasenaTemporal.BackColor = System.Drawing.Color.FromArgb(255, 243, 214);
            this.txtContrasenaTemporal.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.txtContrasenaTemporal.Location = new System.Drawing.Point(32, 126);
            this.txtContrasenaTemporal.Name = "txtContrasenaTemporal";
            this.txtContrasenaTemporal.ReadOnly = true;
            this.txtContrasenaTemporal.Size = new System.Drawing.Size(372, 29);
            this.txtContrasenaTemporal.TabIndex = 3;
            this.txtContrasenaTemporal.TabStop = false;
            // 
            // lblContrasenaTemporal
            // 
            this.lblContrasenaTemporal.AutoSize = true;
            this.lblContrasenaTemporal.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblContrasenaTemporal.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblContrasenaTemporal.Location = new System.Drawing.Point(32, 98);
            this.lblContrasenaTemporal.Name = "lblContrasenaTemporal";
            this.lblContrasenaTemporal.Size = new System.Drawing.Size(153, 20);
            this.lblContrasenaTemporal.TabIndex = 2;
            this.lblContrasenaTemporal.Text = "Contraseña temporal";
            // 
            // txtNombreUsuario
            // 
            this.txtNombreUsuario.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
            this.txtNombreUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreUsuario.Location = new System.Drawing.Point(32, 46);
            this.txtNombreUsuario.Name = "txtNombreUsuario";
            this.txtNombreUsuario.ReadOnly = true;
            this.txtNombreUsuario.Size = new System.Drawing.Size(556, 30);
            this.txtNombreUsuario.TabIndex = 1;
            this.txtNombreUsuario.TabStop = false;
            // 
            // lblNombreUsuario
            // 
            this.lblNombreUsuario.AutoSize = true;
            this.lblNombreUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNombreUsuario.ForeColor = System.Drawing.Color.FromArgb(64, 91, 115);
            this.lblNombreUsuario.Location = new System.Drawing.Point(32, 20);
            this.lblNombreUsuario.Name = "lblNombreUsuario";
            this.lblNombreUsuario.Size = new System.Drawing.Size(139, 20);
            this.lblNombreUsuario.TabIndex = 0;
            this.lblNombreUsuario.Text = "Nombre de usuario";
            // 
            // pnlAdvertencia
            // 
            this.pnlAdvertencia.BackColor = System.Drawing.Color.FromArgb(255, 243, 214);
            this.pnlAdvertencia.Controls.Add(this.lblAdvertencia);
            this.pnlAdvertencia.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAdvertencia.Location = new System.Drawing.Point(0, 318);
            this.pnlAdvertencia.Name = "pnlAdvertencia";
            this.pnlAdvertencia.Padding = new System.Windows.Forms.Padding(32, 14, 32, 14);
            this.pnlAdvertencia.Size = new System.Drawing.Size(620, 84);
            this.pnlAdvertencia.TabIndex = 2;
            // 
            // lblAdvertencia
            // 
            this.lblAdvertencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAdvertencia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdvertencia.ForeColor = System.Drawing.Color.FromArgb(183, 110, 0);
            this.lblAdvertencia.Location = new System.Drawing.Point(32, 14);
            this.lblAdvertencia.Name = "lblAdvertencia";
            this.lblAdvertencia.Size = new System.Drawing.Size(556, 56);
            this.lblAdvertencia.TabIndex = 0;
            this.lblAdvertencia.Text = "Importante: esta contraseña se mostrará una sola vez. El usuario deberá cambiarla obligatoriamente al iniciar sesión por primera vez.";
            this.lblAdvertencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.BackColor = System.Drawing.Color.White;
            this.pnlAcciones.Controls.Add(this.btnCerrar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcciones.Location = new System.Drawing.Point(0, 402);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Padding = new System.Windows.Forms.Padding(32, 16, 32, 16);
            this.pnlAcciones.Size = new System.Drawing.Size(620, 72);
            this.pnlAcciones.TabIndex = 3;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(438, 16);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(150, 40);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Values.Text = "Entendido";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // dlgCredencialTemporal
            // 
            this.AcceptButton = this.btnCerrar;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(620, 474);
            this.Controls.Add(this.pnlAcciones);
            this.Controls.Add(this.pnlAdvertencia);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "dlgCredencialTemporal";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Credencial temporal";
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            this.pnlAdvertencia.ResumeLayout(false);
            this.pnlAcciones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblDescripcionTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.TextBox txtNombreUsuario;
        private System.Windows.Forms.Label lblContrasenaTemporal;
        private System.Windows.Forms.TextBox txtContrasenaTemporal;
        private Krypton.Toolkit.KryptonButton btnCopiarContrasena;
        private System.Windows.Forms.Label lblEstadoCopia;
        private System.Windows.Forms.Panel pnlAdvertencia;
        private System.Windows.Forms.Label lblAdvertencia;
        private System.Windows.Forms.Panel pnlAcciones;
        private Krypton.Toolkit.KryptonButton btnCerrar;
    }
}