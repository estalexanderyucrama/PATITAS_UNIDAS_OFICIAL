namespace PATITAS_OFICIAL
{
    partial class RegistroColaboradorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelEncabezado;
        private System.Windows.Forms.Label lblLogo, lblSubtitulo, lblTitulo, lblDescripcion;
        private System.Windows.Forms.Label lblNombre, lblUsuario, lblClave, lblConfirmar, lblRol;
        private System.Windows.Forms.TextBox txtNombre, txtUsuario, txtClave, txtConfirmar;
        private System.Windows.Forms.Button btnRegistrar, btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelEncabezado = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblClave = new System.Windows.Forms.Label();
            this.lblConfirmar = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.txtConfirmar = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.panelEncabezado.SuspendLayout();
            this.SuspendLayout();

            // Encabezado
            this.panelEncabezado.BackColor = System.Drawing.Color.FromArgb(24, 39, 61);
            this.panelEncabezado.Controls.Add(this.lblLogo);
            this.panelEncabezado.Controls.Add(this.lblSubtitulo);
            this.panelEncabezado.Location = new System.Drawing.Point(0, 0);
            this.panelEncabezado.Size = new System.Drawing.Size(504, 105);
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(25, 12);
            this.lblLogo.Text = " CARPETE";
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(30, 70);
            this.lblSubtitulo.Text = "GESTIÓN DE COLABORADORES";

            // Título y descripción
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(24, 39, 61);
            this.lblTitulo.Location = new System.Drawing.Point(35, 120);
            this.lblTitulo.Text = "Registrar colaborador";
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescripcion.ForeColor = System.Drawing.Color.Gray;
            this.lblDescripcion.Location = new System.Drawing.Point(38, 165);
            this.lblDescripcion.Text = "Ingrese los datos para crear una nueva cuenta.";

            // Etiquetas
            ConfigurarEtiqueta(this.lblNombre, "Nombre completo", 205);
            ConfigurarEtiqueta(this.lblUsuario, "Nombre de usuario", 270);
            ConfigurarEtiqueta(this.lblClave, "Contraseña", 335);
            ConfigurarEtiqueta(this.lblConfirmar, "Confirmar contraseña", 400);

            // Campos de texto
            ConfigurarCampo(this.txtNombre, 230, false);
            ConfigurarCampo(this.txtUsuario, 295, false);
            ConfigurarCampo(this.txtClave, 360, true);
            ConfigurarCampo(this.txtConfirmar, 425, true);

            // Rol
            this.lblRol.AutoSize = true;
            this.lblRol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRol.ForeColor = System.Drawing.Color.FromArgb(0, 166, 155);
            this.lblRol.Location = new System.Drawing.Point(40, 470);
            this.lblRol.Text = "ROL ASIGNADO: COLABORADOR";

            // Botón registrar
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(0, 166, 155);
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(35, 510);
            this.btnRegistrar.Size = new System.Drawing.Size(270, 42);
            this.btnRegistrar.Text = "REGISTRAR COLABORADOR";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.Registrar_Click);

            // Botón cancelar
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(24, 39, 61);
            this.btnCancelar.Location = new System.Drawing.Point(315, 510);
            this.btnCancelar.Size = new System.Drawing.Size(145, 42);
            this.btnCancelar.Text = "CANCELAR";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // Formulario
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this.ClientSize = new System.Drawing.Size(504, 570);
            this.Controls.Add(this.panelEncabezado);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.lblClave);
            this.Controls.Add(this.txtClave);
            this.Controls.Add(this.lblConfirmar);
            this.Controls.Add(this.txtConfirmar);
            this.Controls.Add(this.lblRol);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnCancelar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PATITAS UNIDAS | Registrar colaborador";
            this.panelEncabezado.ResumeLayout(false);
            this.panelEncabezado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigurarEtiqueta(System.Windows.Forms.Label etiqueta, string texto, int y)
        {
            etiqueta.AutoSize = true;
            etiqueta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            etiqueta.ForeColor = System.Drawing.Color.FromArgb(24, 39, 61);
            etiqueta.Location = new System.Drawing.Point(40, y);
            etiqueta.Text = texto;
        }

        private void ConfigurarCampo(System.Windows.Forms.TextBox campo, int y, bool password)
        {
            campo.Location = new System.Drawing.Point(40, y);
            campo.Size = new System.Drawing.Size(420, 27);
            campo.Font = new System.Drawing.Font("Segoe UI", 10F);
            campo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            campo.UseSystemPasswordChar = password;
        }
    }
}
