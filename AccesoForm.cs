using System;
using System.Drawing;
using System.Windows.Forms;

namespace PATITAS_OFICIAL
{
    public class AccesoForm : Form
    {
        private readonly Color navy = Color.FromArgb(24, 39, 61);
        private readonly Color teal = Color.FromArgb(0, 166, 155);
        private readonly Color fondo = Color.FromArgb(244, 247, 250);

        public AccesoForm()
        {
            Text = "PET CARE | Acceso";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 570);
            MinimumSize = new Size(820, 520);
            BackColor = fondo;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Panel lateral = new Panel
            {
                Dock = DockStyle.Left,
                Width = 330,
                BackColor = navy
            };
            Controls.Add(lateral);

            Label huella = new Label
            {
                Text = "🐾",
                Font = new Font("Segoe UI Emoji", 58),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(112, 105)
            };
            lateral.Controls.Add(huella);

            Label marca = new Label
            {
                Text = "PET CARE",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(76, 205)
            };
            lateral.Controls.Add(marca);

            Label lema = new Label
            {
                Text = "Cuidamos vidas,\nprotegemos huellas.",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(210, 222, 232),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(77, 255)
            };
            lateral.Controls.Add(lema);

            Label titulo = new Label
            {
                Text = "Bienvenido",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true,
                Location = new Point(390, 55)
            };
            Controls.Add(titulo);

            Label subtitulo = new Label
            {
                Text = "Selecciona el tipo de cuenta para continuar",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(112, 125, 140),
                AutoSize = true,
                Location = new Point(393, 103)
            };
            Controls.Add(subtitulo);

            Panel admin = CrearTarjeta("ADMINISTRADOR", "Acceso completo a la gestión del refugio",
                "Entrar como administrador", 155, true);
            Panel colaborador = CrearTarjeta("COLABORADOR", "Acceso a las tareas operativas autorizadas",
                "Entrar como colaborador", 325, false);
            Controls.Add(admin);
            Controls.Add(colaborador);

            Button configurar = new Button
            {
                Text = "Configurar primera cuenta administradora",
                Location = new Point(395, 495),
                Size = new Size(420, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = fondo,
                ForeColor = teal,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            configurar.FlatAppearance.BorderSize = 0;
            configurar.Click += (s, e) => ConfigurarAdministrador();
            Controls.Add(configurar);

            Shown += (s, e) =>
            {
                try
                {
                    if (!UsuarioService.HayUsuarios())
                        configurar.Visible = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo comprobar la tabla USUARIO.\n\n" + ex.Message +
                        "\n\nVerifica la conexión y ejecuta CrearTablaUsuario.sql.",
                        "PET CARE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        private Panel CrearTarjeta(string titulo, string descripcion, string textoBoton, int y, bool esAdmin)
        {
            Panel tarjeta = new Panel
            {
                Location = new Point(390, y),
                Size = new Size(435, 145),
                BackColor = Color.White
            };
            tarjeta.Paint += (s, e) =>
                ControlPaint.DrawBorder(e.Graphics, tarjeta.ClientRectangle,
                    Color.FromArgb(225, 232, 238), ButtonBorderStyle.Solid);

            Label nombre = new Label
            {
                Text = (esAdmin ? "⚙  " : "🐾  ") + titulo,
                Location = new Point(22, 17),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = navy
            };
            tarjeta.Controls.Add(nombre);

            Label detalle = new Label
            {
                Text = descripcion,
                Location = new Point(24, 52),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(112, 125, 140)
            };
            tarjeta.Controls.Add(detalle);

            Button entrar = new Button
            {
                Text = textoBoton,
                Location = new Point(22, 88),
                Size = new Size(385, 40),
                BackColor = esAdmin ? navy : teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            entrar.FlatAppearance.BorderSize = 0;
            entrar.Click += (s, e) => AbrirLogin(esAdmin ? "Administrador" : "Colaborador");
            tarjeta.Controls.Add(entrar);
            return tarjeta;
        }

        private void AbrirLogin(string rol)
        {
            using (LoginForm login = new LoginForm(rol))
            {
                if (login.ShowDialog(this) == DialogResult.OK)
                {
                    using (Form1 principal = new Form1(rol))
                        principal.ShowDialog(this);
                }
            }
        }

        private void ConfigurarAdministrador()
        {
            using (RegistroInicialForm registro = new RegistroInicialForm())
            {
                if (registro.ShowDialog(this) == DialogResult.OK)
                    MessageBox.Show("Cuenta administradora creada. Ya puedes iniciar sesión.",
                        "PET CARE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
