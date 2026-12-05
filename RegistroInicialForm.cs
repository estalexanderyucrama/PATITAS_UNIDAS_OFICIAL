using System;
using System.Drawing;
using System.Windows.Forms;

namespace PATITAS_OFICIAL
{
    public class RegistroInicialForm : Form
    {
        private TextBox txtNombre;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private TextBox txtConfirmar;

        public RegistroInicialForm()
        {
            Text = "PATITAS UNIDAS | Configuración inicial";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(470, 500);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(244, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label titulo = new Label
            {
                Text = "Crear administrador inicial",
                Location = new Point(30, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 39, 61)
            };
            Controls.Add(titulo);

            txtNombre = Campo("Nombre completo", 85);
            txtUsuario = Campo("Nombre de usuario", 155);
            txtClave = Campo("Contraseña", 225, true);
            txtConfirmar = Campo("Confirmar contraseña", 295, true);

            Button crear = new Button
            {
                Text = "CREAR ADMINISTRADOR",
                Location = new Point(30, 375),
                Size = new Size(390, 43),
                BackColor = Color.FromArgb(0, 166, 155),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            crear.FlatAppearance.BorderSize = 0;
            crear.Click += Crear_Click;
            Controls.Add(crear);
        }

        private TextBox Campo(string etiqueta, int y, bool password = false)
        {
            Controls.Add(new Label
            {
                Text = etiqueta,
                Location = new Point(30, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(24, 39, 61),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });

            TextBox caja = new TextBox
            {
                Location = new Point(30, y + 24),
                Size = new Size(390, 30),
                Font = new Font("Segoe UI", 10),
                UseSystemPasswordChar = password
            };
            Controls.Add(caja);
            return caja;
        }

        private void Crear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Completa todos los campos.", "PATITAS UNIDAS",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtClave.Text.Length < 8)
            {
                MessageBox.Show("La contraseña debe tener al menos 8 caracteres.", "PATITAS UNIDAS",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtClave.Text != txtConfirmar.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "PATITAS UNIDAS",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (UsuarioService.HayUsuarios())
                {
                    MessageBox.Show("Ya existe una cuenta. La configuración inicial está cerrada.",
                        "PATITAS UNIDAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                UsuarioService.CrearUsuario(txtNombre.Text.Trim(), txtUsuario.Text.Trim(),
                    txtClave.Text, "Administrador");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear la cuenta.\n\n" + ex.Message,
                    "PATITAS UNIDAS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
