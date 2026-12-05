using System;
using System.Drawing;
using System.Windows.Forms;

namespace PATITAS_OFICIAL
{
    public class LoginForm : Form
    {
        private readonly string rol;
        private readonly TextBox txtUsuario;
        private readonly TextBox txtClave;
        private readonly Color navy = Color.FromArgb(24, 39, 61);
        private readonly Color teal = Color.FromArgb(0, 166, 155);

        public LoginForm(string rolSolicitado)
        {
            rol = rolSolicitado;
            Text = "PATITASS UNIDAS | Inicio de sesión";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(480, 510);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(244, 247, 250);
            Font = new Font("Segoe UI", 10);

            Panel cabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = 125,
                BackColor = navy
            };
            Controls.Add(cabecera);

            Label icono = new Label
            {
                Text = rol == "Administrador" ? "⚙" : "🐾",
                Font = new Font("Segoe UI Emoji", 32),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(35, 29)
            };
            cabecera.Controls.Add(icono);

            Label titulo = new Label
            {
                Text = "Acceso " + rol,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(105, 34)
            };
            cabecera.Controls.Add(titulo);

            Label subtitulo = new Label
            {
                Text = "Ingresa tus credenciales para continuar",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(215, 225, 235),
                AutoSize = true,
                Location = new Point(108, 72)
            };
            cabecera.Controls.Add(subtitulo);

            Controls.Add(new Label
            {
                Text = "Nombre de usuario",
                Location = new Point(45, 160),
                AutoSize = true,
                ForeColor = navy,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });

            txtUsuario = new TextBox
            {
                Location = new Point(45, 187),
                Size = new Size(370, 36),
                Font = new Font("Segoe UI", 11)
            };
            Controls.Add(txtUsuario);

            Controls.Add(new Label
            {
                Text = "Contraseña",
                Location = new Point(45, 245),
                AutoSize = true,
                ForeColor = navy,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });

            txtClave = new TextBox
            {
                Location = new Point(45, 272),
                Size = new Size(370, 36),
                Font = new Font("Segoe UI", 11),
                UseSystemPasswordChar = true
            };
            Controls.Add(txtClave);

            CheckBox mostrar = new CheckBox
            {
                Text = "Mostrar contraseña",
                Location = new Point(45, 315),
                AutoSize = true,
                ForeColor = Color.FromArgb(112, 125, 140)
            };
            mostrar.CheckedChanged += (s, e) => txtClave.UseSystemPasswordChar = !mostrar.Checked;
            Controls.Add(mostrar);

            Button ingresar = new Button
            {
                Text = "INICIAR SESIÓN",
                Location = new Point(45, 360),
                Size = new Size(370, 45),
                BackColor = teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            ingresar.FlatAppearance.BorderSize = 0;
            ingresar.Click += Ingresar_Click;
            Controls.Add(ingresar);

            Button volver = new Button
            {
                Text = "Volver",
                Location = new Point(45, 415),
                Size = new Size(370, 30),
                BackColor = Color.Transparent,
                ForeColor = navy,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            volver.FlatAppearance.BorderSize = 0;
            volver.Click += (s, e) => Close();
            Controls.Add(volver);

            AcceptButton = ingresar;
            CancelButton = volver;
        }

        private void Ingresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Escribe tu usuario y contraseña.", "PET CARE",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string nombre;
                if (UsuarioService.Validar(txtUsuario.Text.Trim(), txtClave.Text, rol, out nombre))
                {
                    MessageBox.Show("Bienvenido/a, " + nombre + ".", "PET CARE",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos, o la cuenta no tiene el rol solicitado.",
                        "PET CARE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Clear();
                    txtClave.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo validar el acceso.\n\n" + ex.Message,
                    "PET CARE", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
