
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PATITAS_OFICIAL
{
    public partial class Form1 : Form
    {
        // Paleta
        private static readonly Color Navy = Color.FromArgb(24, 39, 61);
        private static readonly Color Teal = Color.FromArgb(0, 166, 155);
        private static readonly Color Bg = Color.FromArgb(244, 247, 250);
        private static readonly Color Ink = Color.FromArgb(42, 54, 69);
        private static readonly Color Muted = Color.FromArgb(112, 125, 140);
        private static readonly Color Line = Color.FromArgb(229, 234, 239);

        // Datos en memoria
        private readonly List<Animal> animals = new List<Animal>();
        private readonly List<Shelter> shelters = new List<Shelter>();
        private readonly List<Medicine> medicines = new List<Medicine>();
        private readonly List<Adopter> adopters = new List<Adopter>();
        private readonly List<Adoption> adoptions = new List<Adoption>();
        private readonly List<MedicalRecord> medicalRecords = new List<MedicalRecord>();
        private readonly List<Treatment> treatments = new List<Treatment>();

        private Action headerAction;
        private string currentPage = "Dashboard";

        private readonly string rolActual;

        public Form1() : this("Administrador")
        {
            // Constructor de compatibilidad.
        }

        public Form1(string rol)
        {
            InitializeComponent();

            // Comprobar conexión con SQL Server
            if (Conexion.Probar())
            {
                MessageBox.Show(
                    "Conexión correcta con la base de datos PATITAS",
                    "Conexión exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

            rolActual = rol;

            Navigate("Dashboard");
        }
        private void AplicarPermisosPorRol()
        {
            bool esAdministrador = rolActual.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase
            );

            // Solo el administrador puede ver estas opciones.
            btnEstadisticas.Visible = esAdministrador;
            btnRegistrarColaborador.Visible = esAdministrador;
        }

        // ------------------------------------------------------------------
        // Datos de demostración
        // ------------------------------------------------------------------
        private void InitializeDemoData()
        {
            shelters.Add(new Shelter { Id = 1, Name = "Refugio Esperanza", Address = "Av. Principal 123", Responsible = "María López", Phone = "70000001" });
            shelters.Add(new Shelter { Id = 2, Name = "Huellitas del Sur", Address = "Zona Central", Responsible = "Carlos Pérez", Phone = "70000002" });

            animals.Add(new Animal { Id = 1, Name = "Firulais", Group = "Canino", Breed = "Mestizo", Sex = "Macho", Age = 2, Color = "Blanco y café", Status = "En recuperación", ShelterId = 1, RescueDate = DateTime.Today.AddMonths(-2), Photo = "" });
            animals.Add(new Animal { Id = 2, Name = "Luna", Group = "Canino", Breed = "Labrador", Sex = "Hembra", Age = 3, Color = "Dorado", Status = "Disponible", ShelterId = 1, RescueDate = DateTime.Today.AddMonths(-1), Photo = "" });
            animals.Add(new Animal { Id = 3, Name = "Michi", Group = "Felino", Breed = "Criollo", Sex = "Macho", Age = 1, Color = "Gris", Status = "Adoptado", ShelterId = 2, RescueDate = DateTime.Today.AddMonths(-5), Photo = "" });
            animals.Add(new Animal { Id = 4, Name = "Rocky", Group = "Canino", Breed = "Pastor alemán", Sex = "Macho", Age = 4, Color = "Negro y café", Status = "Disponible", ShelterId = 2, RescueDate = DateTime.Today.AddDays(-20), Photo = "" });

            medicines.Add(new Medicine { Id = 1, Name = "Antiséptico", Presentation = "Solución", Unit = "ml", Stock = 12, Expiry = DateTime.Today.AddMonths(8) });
            medicines.Add(new Medicine { Id = 2, Name = "Antiparasitario", Presentation = "Tabletas", Unit = "unidades", Stock = 25, Expiry = DateTime.Today.AddMonths(5) });

            adopters.Add(new Adopter { Id = 1, Name = "Ana", LastName = "Gómez", Phone = "70000003", Email = "ana@email.com" });
            adoptions.Add(new Adoption { Id = 1, AnimalId = 3, AdopterId = 1, Date = DateTime.Today.AddMonths(-1) });

            medicalRecords.Add(new MedicalRecord { Id = 1, AnimalId = 1, Date = DateTime.Today.AddDays(-4), Vet = "Dr. Ramírez", Diagnosis = "Lesiones en la piel", Notes = "Control semanal" });
            treatments.Add(new Treatment { Id = 1, AnimalId = 1, Name = "Tratamiento dermatológico", Medicine = "Antiséptico", Dose = "Aplicar según indicación veterinaria", Frequency = "Cada 24 horas", Duration = "7 días" });
        }

        // ------------------------------------------------------------------
        // Eventos del diseñador
        // ------------------------------------------------------------------
        private void Nav_Click(object sender, EventArgs e)
        {
            Navigate((string)((Button)sender).Tag);
        }

        private void Nav_MouseEnter(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.BackColor.ToArgb() != Teal.ToArgb()) b.BackColor = Color.FromArgb(39, 58, 82);
        }

        private void Nav_MouseLeave(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.BackColor.ToArgb() != Teal.ToArgb()) b.BackColor = Navy;
        }

        private void BtnAction_Click(object sender, EventArgs e)
        {
            headerAction?.Invoke();
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            ControlPaint.DrawBorder(e.Graphics, c.ClientRectangle, Line, ButtonBorderStyle.Solid);
        }

        // ------------------------------------------------------------------
        // Navegación
        // ------------------------------------------------------------------
        private void Navigate(string page)
        {
            if (page == "Estadísticas" &&
                !rolActual.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Este módulo está disponible únicamente para el administrador.",
                    "PATITAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentPage = page;
            foreach (Control c in pnlSidebar.Controls)
            {
                if (c is Button b) b.BackColor = (string)b.Tag == page ? Teal : Navy;
            }

            switch (page)
            {
                case "Dashboard": ShowDashboard(); break;
                case "Animales": ShowAnimals(); break;
                case "Refugios": ShowShelters(); break;
                case "Adoptantes": ShowAdopters(); break;
                case "Adopciones": ShowAdoptions(); break;
                case "Salud": ShowHealth(); break;
                case "Medicamentos": ShowMedicines(); break;
                case "Tratamientos": ShowTreatments(); break;
                case "Inventario": ShowInventory(); break;
                case "Estadísticas": ShowStatistics(); break;
            }
        }

        private Panel BeginPage(string title, string subtitle, string actionText = null, Action action = null)
        {
            lblTitle.Text = title;
            lblSubtitle.Text = subtitle;
            headerAction = action;
            btnAction.Text = actionText ?? "";
            btnAction.Visible = actionText != null;

            pnlDashboard.Visible = false;
            foreach (Control c in pnlDynamic.Controls.Cast<Control>().ToList())
            {
                pnlDynamic.Controls.Remove(c);
                c.Dispose();
            }
            pnlDynamic.Visible = true;
            return pnlDynamic;
        }


        private Label AddLabel(Control parent, string text, int x, int y, float size = 10, bool bold = false, Color? color = null)
        {
            Label l = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color ?? Ink,
                BackColor = Color.Transparent
            };
            parent.Controls.Add(l);
            return l;
        }

        private Panel NewCard(Control parent, int x, int y, int w, int h)
        {
            Panel p = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = Color.White };
            p.Paint += Card_Paint;
            parent.Controls.Add(p);
            return p;
        }

        private Button NewButton(string text, int x, int y, int width, bool primary = true)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 38),
                BackColor = primary ? Teal : Color.FromArgb(232, 238, 243),
                ForeColor = primary ? Color.White : Navy,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void AddBars(Control parent, IEnumerable<KeyValuePair<string, int>> data, int x, int y, int width)
        {
            var list = data.ToList();
            int max = list.Count == 0 ? 1 : Math.Max(1, list.Max(d => d.Value));
            foreach (var d in list)
            {
                AddLabel(parent, d.Key, x, y, 10, true);
                AddLabel(parent, d.Value + (d.Value == 1 ? " animal" : " animales"), x + width - 90, y, 9, false, Muted);
                Panel barBg = new Panel { Location = new Point(x, y + 27), Size = new Size(width, 10), BackColor = Color.FromArgb(235, 240, 244) };
                Panel bar = new Panel { Location = new Point(0, 0), Size = new Size(Math.Max(8, (int)((long)width * d.Value / max)), 10), BackColor = Teal };
                barBg.Controls.Add(bar);
                parent.Controls.Add(barBg);
                y += 58;
            }
        }

        private DataGridView MakeGrid(System.Collections.IList data)
        {
            DataGridView g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Line,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42
            };
            g.RowTemplate.Height = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 240, 237);
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 253);
            g.DataSource = data;
            return g;
        }

        private void ShowGridPage(string title, string subtitle, string actionText, Action action, System.Collections.IList rows)
        {
            Panel page = BeginPage(title, subtitle, actionText, action);
            Panel host = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
            host.Paint += Card_Paint;
            host.Controls.Add(MakeGrid(rows));
            page.Controls.Add(host);
        }

        private static Image LoadImage(string path)
        {
            try
            {
                using (var fs = File.OpenRead(path))
                using (var img = Image.FromStream(fs))
                {
                    return new Bitmap(img);
                }
            }
            catch { return null; }
        }

        private static int ParseId(string option)
        {
            int id;
            return int.TryParse((option ?? "").Split(' ')[0], out id) ? id : 0;
        }

        private string AnimalName(int id)
        {
            Animal a = animals.FirstOrDefault(x => x.Id == id);
            return a == null ? "—" : a.Name;
        }

        private static int NextId<T>(IEnumerable<T> list, Func<T, int> id)
        {
            return list.Any() ? list.Max(id) + 1 : 1;
        }

        // ------------------------------------------------------------------
        // Cuadro de diálogo genérico para formularios
        // ------------------------------------------------------------------
        private class Field
        {
            public string Label;
            public string[] Options;
            public bool IsDate;
            public bool IsFile;
            public bool Required;
            public string Value = "";
        }

        private bool Ask(string title, List<Field> fields)
        {
            using (Form f = new Form())
            {
                f.Text = title;
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.BackColor = Bg;
                f.Font = new Font("Segoe UI", 9.5F);

                Label head = new Label { Text = title, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Navy, AutoSize = true, Location = new Point(24, 16) };
                f.Controls.Add(head);

                int y = 62;
                List<Control> inputs = new List<Control>();
                foreach (Field fld in fields)
                {
                    f.Controls.Add(new Label { Text = fld.Label + (fld.Required ? " *" : ""), Location = new Point(24, y), AutoSize = true, ForeColor = Muted, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
                    Control c;
                    if (fld.IsDate)
                    {
                        DateTime d;
                        c = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.TryParse(fld.Value, out d) ? d : DateTime.Today };
                    }
                    else if (fld.Options != null)
                    {
                        ComboBox cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                        cb.Items.AddRange(fld.Options);
                        int idx = Array.IndexOf(fld.Options, fld.Value);
                        if (idx >= 0) cb.SelectedIndex = idx; else if (cb.Items.Count > 0) cb.SelectedIndex = 0;
                        c = cb;
                    }
                    else
                    {
                        c = new TextBox { Text = fld.Value };
                    }
                    c.Location = new Point(24, y + 20);
                    c.Width = fld.IsFile ? 310 : 392;
                    f.Controls.Add(c);
                    inputs.Add(c);

                    if (fld.IsFile)
                    {
                        TextBox target = (TextBox)c;
                        Button pick = NewButton("Examinar", 342, y + 18, 74, false);
                        pick.Height = 28;
                        pick.Click += (s, e) =>
                        {
                            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp" })
                            {
                                if (ofd.ShowDialog() == DialogResult.OK) target.Text = ofd.FileName;
                            }
                        };
                        f.Controls.Add(pick);
                    }
                    y += 62;
                }

                Button save = NewButton("Guardar", 24, y + 8, 190);
                Button cancel = NewButton("Cancelar", 226, y + 8, 190, false);
                cancel.DialogResult = DialogResult.Cancel;
                save.Click += (s, e) =>
                {
                    for (int i = 0; i < fields.Count; i++)
                    {
                        if (fields[i].Required && string.IsNullOrWhiteSpace(inputs[i].Text))
                        {
                            MessageBox.Show("Completa el campo: " + fields[i].Label, "PATITAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            inputs[i].Focus();
                            return;
                        }
                    }
                    f.DialogResult = DialogResult.OK;
                };
                f.Controls.Add(save);
                f.Controls.Add(cancel);
                f.CancelButton = cancel;
                f.ClientSize = new Size(440, y + 66);

                if (f.ShowDialog(this) != DialogResult.OK) return false;

                for (int i = 0; i < fields.Count; i++)
                {
                    DateTimePicker dp = inputs[i] as DateTimePicker;
                    fields[i].Value = dp != null ? dp.Value.ToString("yyyy-MM-dd") : inputs[i].Text.Trim();
                }
                return true;
            }
        }

        // ------------------------------------------------------------------
        // Dashboard (los controles base están en el Diseñador)
        // ------------------------------------------------------------------

        private void ShowDashboard()
        {
            // Actualizar los datos desde SQL Server
            CargarAnimalesDesdeBD();
            CargarRefugiosDesdeBD();

            lblTitle.Text = "Panel de control";
            lblSubtitle.Text = "Resumen general del albergue y actividad reciente";

            btnAction.Visible = false;
            headerAction = null;
            pnlDynamic.Visible = false;
            pnlDashboard.Visible = true;

            // Contadores
            lblTotalValue.Text = animals.Count.ToString();

            lblDispValue.Text = animals.Count(a =>
                string.Equals(a.Status?.Trim(), "Disponible",
                StringComparison.OrdinalIgnoreCase)).ToString();

            lblAdopValue.Text = animals.Count(a =>
                string.Equals(a.Status?.Trim(), "Adoptado",
                StringComparison.OrdinalIgnoreCase)).ToString();

            lblRecValue.Text = animals.Count(a =>
                string.Equals(a.Status?.Trim(), "En recuperacion",
                StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(a.Status?.Trim(), "En recuperación",
                StringComparison.OrdinalIgnoreCase)).ToString();

            // Animales por refugio
            pnlSheltersList.Controls.Clear();

            AddBars(
                pnlSheltersList,
                shelters.Select(s =>
                    new KeyValuePair<string, int>(
                        s.Name,
                        animals.Count(a => a.ShelterId == s.Id)
                    )
                ),
                0, 0, 505
            );

            // Animales registrados recientemente
            pnlRecentList.Controls.Clear();

            int ry = 0;

            foreach (Animal a in animals.OrderByDescending(x => x.RescueDate).Take(4))
            {
                AddLabel(
                    pnlRecentList,
                    a.Group == "Felino" ? "🐈" : "🐕",
                    0, ry, 17, false, Teal
                );

                AddLabel(pnlRecentList, a.Name, 44, ry, 10, true);

                AddLabel(
                    pnlRecentList,
                    a.Breed + " · " + a.Status,
                    44, ry + 22, 8.5F, false, Muted
                );

                ry += 52;
            }
        }


        // ------------------------------------------------------------------
        // Animales
        // ------------------------------------------------------------------
        private void ShowAnimals()
        {
            CargarRefugiosDesdeBD();

            CargarAnimalesDesdeBD();

            Panel page = BeginPage("Registro de animales",
                "Catálogo de animales · Selecciona una tarjeta para abrir su ficha",
                "+ Registrar animal", () => OpenAnimalForm(null));
            FlowLayoutPanel list = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true, BackColor = Bg, Padding = new Padding(0, 6, 0, 0) };
            Panel bar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Bg };

            TextBox search = new TextBox { Location = new Point(0, 6), Size = new Size(320, 30), Font = new Font("Segoe UI", 10) };
            search.PlaceholderText = "Buscar por nombre, raza o estado...";
            ComboBox filter = new ComboBox { Location = new Point(335, 6), Size = new Size(190, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            filter.Items.AddRange(new object[] { "Todos los estados", "Disponible", "Adoptado", "En recuperación" });
            filter.SelectedIndex = 0;
            bar.Controls.Add(search);
            bar.Controls.Add(filter);

            page.Controls.Add(list);
            page.Controls.Add(bar);

            Action refresh = () =>
            {
                list.SuspendLayout();
                list.Controls.Clear();
                string q = search.Text.Trim().ToLowerInvariant();
                foreach (Animal a in animals.Where(x =>
                    (filter.SelectedIndex == 0 || x.Status == filter.SelectedItem.ToString()) &&
                    (q == "" || (x.Name + " " + x.Breed + " " + x.Status).ToLowerInvariant().Contains(q))))
                {
                    list.Controls.Add(AnimalCard(a));
                }
                list.ResumeLayout();
            };
            search.TextChanged += (s, e) => refresh();
            filter.SelectedIndexChanged += (s, e) => refresh();
            refresh();
        }

        private void CargarAnimalesDesdeBD()
        {
            animals.Clear();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
    SELECT
        A.Id_animal,
        A.Nombre,
        A.Especie,
        A.Raza,
        A.Sexo,
        A.Edad_aproximada,
        A.Color,
        A.Fecha_rescate,
        A.Estado_actual,
        A.Fotografia,
        ISNULL(
            (
                SELECT TOP 1 AR.Id_refugio
                FROM dbo.ANIMAL_REFUGIO AR
                WHERE AR.Id_animal = A.Id_animal
                  AND AR.Fecha_salida IS NULL
                ORDER BY AR.Fecha_ingreso DESC
            ), 0
        ) AS Id_refugio
    FROM dbo.ANIMAL A";
                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Animal a = new Animal();

                            a.Id = Convert.ToInt32(reader["Id_animal"]);
                            a.Name = reader["Nombre"].ToString();
                            a.Group = reader["Especie"].ToString();
                            a.Breed = reader["Raza"] == DBNull.Value ? "" : reader["Raza"].ToString();
                            a.Sex = reader["Sexo"] == DBNull.Value ? "" : reader["Sexo"].ToString();

                            a.Age = reader["Edad_aproximada"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(reader["Edad_aproximada"]);

                            a.Color = reader["Color"].ToString();

                            a.RescueDate = reader["Fecha_rescate"] == DBNull.Value
                                ? DateTime.Today
                                : Convert.ToDateTime(reader["Fecha_rescate"]);

                            a.Status = reader["Estado_actual"].ToString();
                            a.Photo = reader["Fotografia"] == DBNull.Value
                                ? ""
                                : reader["Fotografia"].ToString();

                            // La relación con el refugio se cargará después.
                            a.ShelterId = Convert.ToInt32(reader["Id_refugio"]);

                            animals.Add(a);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los animales desde SQL Server:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private Color StatusColor(string status)
        {
            if (status == "Adoptado") return Color.SeaGreen;
            if (status == "Disponible") return Teal;
            return Color.DarkOrange;
        }

        private Control AnimalCard(Animal a)
        {
            Panel card = new Panel { Size = new Size(215, 258), BackColor = Color.White, Margin = new Padding(0, 0, 16, 16), Cursor = Cursors.Hand };
            card.Paint += Card_Paint;

            PictureBox pic = new PictureBox { Location = new Point(10, 10), Size = new Size(195, 125), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(235, 242, 245) };
            Image img = string.IsNullOrWhiteSpace(a.Photo) || !File.Exists(a.Photo) ? null : LoadImage(a.Photo);
            if (img != null) pic.Image = img;
            else pic.Controls.Add(new Label { Text = a.Group == "Felino" ? "🐈" : "🐕", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Emoji", 44), BackColor = Color.Transparent });
            card.Controls.Add(pic);

            AddLabel(card, a.Name, 12, 145, 13, true, Navy);
            AddLabel(card, a.Breed + " · " + a.Age + (a.Age == 1 ? " año" : " años"), 12, 173, 8.5F, false, Muted);
            AddLabel(card, "● " + a.Status, 12, 199, 9, true, StatusColor(a.Status));
            AddLabel(card, "Ver ficha  →", 12, 226, 9, true, Navy);

            Hook(card, a);
            return card;
        }

        private void Hook(Control c, Animal a)
        {
            c.Click += (s, e) => ShowAnimalDetail(a);
            foreach (Control child in c.Controls) Hook(child, a);
        }

        private void ShowAnimalDetail(Animal a)
        {
            Panel page = BeginPage("Ficha del animal", "Información general, refugio, adopción y seguimiento médico",
                "Editar datos", () => OpenAnimalForm(a));

            Button back = NewButton("← Volver al catálogo", 0, 0, 180, false);
            back.Click += (s, e) => ShowAnimals();
            page.Controls.Add(back);

            Panel profile = NewCard(page, 0, 55, 1120, 185);
            PictureBox photo = new PictureBox { Location = new Point(20, 20), Size = new Size(145, 145), BackColor = Color.FromArgb(235, 242, 245), SizeMode = PictureBoxSizeMode.Zoom };
            Image img = string.IsNullOrWhiteSpace(a.Photo) || !File.Exists(a.Photo) ? null : LoadImage(a.Photo);
            if (img != null) photo.Image = img;
            else photo.Controls.Add(new Label { Text = a.Group == "Felino" ? "🐈" : "🐕", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Emoji", 48), BackColor = Color.Transparent });
            profile.Controls.Add(photo);
            AddLabel(profile, a.Name, 190, 25, 21, true, Navy);
            AddLabel(profile, "ID: " + a.Id + "     " + a.Group + "     " + a.Breed, 192, 68, 10, false, Muted);
            AddLabel(profile, "Estado: " + a.Status, 192, 98, 11, true, StatusColor(a.Status));
            Shelter sh = shelters.FirstOrDefault(x => x.Id == a.ShelterId);
            AddLabel(profile, "Refugio: " + (sh == null ? "Sin asignar" : sh.Name), 192, 128, 10, true);

            Panel info = NewCard(page, 0, 260, 545, 180);
            AddLabel(info, "Datos generales", 18, 15, 14, true, Navy);
            AddLabel(info, "Sexo: " + a.Sex, 20, 58);
            AddLabel(info, "Edad aproximada: " + a.Age + " años", 20, 85);
            AddLabel(info, "Color: " + a.Color, 20, 112);
            AddLabel(info, "Fecha de rescate: " + a.RescueDate.ToShortDateString(), 20, 139);

            Panel med = NewCard(page, 565, 260, 555, 180);
            AddLabel(med, "Salud y medicamentos", 18, 15, 14, true, Navy);
            int consultas = medicalRecords.Count(x => x.AnimalId == a.Id);
            var meds = treatments.Where(x => x.AnimalId == a.Id).ToList();
            AddLabel(med, "Consultas registradas: " + consultas, 20, 58);
            AddLabel(med, "Tratamientos: " + meds.Count, 20, 85);
            AddLabel(med, meds.Count > 0 ? "Medicamento: " + meds[0].Medicine : "Sin medicamentos asignados", 20, 112, 9, false, Muted);
            Button health = NewButton("Ver historial médico", 20, 134, 190, false);
            health.Click += (s, e) => Navigate("Salud");
            med.Controls.Add(health);

            Panel adoption = NewCard(page, 0, 460, 1120, 95);
            AddLabel(adoption, "Situación de adopción", 18, 14, 13, true, Navy);
            AddLabel(adoption, a.Status == "Adoptado" ? "Este animal figura como adoptado." : "Este animal todavía no figura como adoptado.", 20, 50, 10, false, Muted);
        }


        private void OpenAnimalForm(Animal existing)
        {
            bool editing = existing != null;

            Animal a = existing ?? new Animal
            {
                RescueDate = DateTime.Today,
                Status = "Disponible",
                Group = "Canino",
                Sex = "Macho",
                Photo = ""
            };

            Shelter current = shelters.FirstOrDefault(x => x.Id == a.ShelterId);

            var fields = new List<Field>
    {
        new Field { Label = "Nombre", Value = a.Name ?? "", Required = true },
        new Field { Label = "Grupo", Options = new[] { "Canino", "Felino", "Otro" }, Value = a.Group },
        new Field { Label = "Raza", Value = a.Breed ?? "" },
        new Field { Label = "Sexo", Options = new[] { "Macho", "Hembra" }, Value = a.Sex },
        new Field { Label = "Edad aproximada (años)", Value = editing ? a.Age.ToString() : "" },
        new Field { Label = "Color", Value = a.Color ?? "" },
        new Field { Label = "Estado", Options = new[] { "Disponible", "Adoptado", "En recuperación" }, Value = a.Status },
        new Field { Label = "Refugio", Options = shelters.Select(s => s.Name).ToArray(), Value = current == null ? "" : current.Name },
        new Field { Label = "Fecha de rescate", IsDate = true, Value = a.RescueDate.ToString("yyyy-MM-dd") },
        new Field { Label = "Foto (opcional)", IsFile = true, Value = a.Photo ?? "" }
    };

            if (!Ask(editing ? "Editar animal" : "Registrar animal", fields))
                return;

            int age;

            a.Name = fields[0].Value;
            a.Group = fields[1].Value;
            a.Breed = fields[2].Value;
            a.Sex = fields[3].Value;
            a.Age = int.TryParse(fields[4].Value, out age) ? age : 0;
            a.Color = fields[5].Value;
            a.Status = fields[6].Value;

            Shelter sh = shelters.FirstOrDefault(s => s.Name == fields[7].Value);
            a.ShelterId = sh == null ? 0 : sh.Id;

            a.RescueDate = DateTime.Parse(fields[8].Value);
            a.Photo = fields[9].Value;

            // REGISTRAR NUEVO ANIMAL EN SQL SERVER
            if (!editing)
            {
                try
                {
                    using (SqlConnection con = Conexion.ObtenerConexion())
                    {
                        using (SqlTransaction trans = con.BeginTransaction())
                        {
                            try
                            {
                                string consulta = @"
                            INSERT INTO dbo.ANIMAL
                            (
                                Nombre,
                                Especie,
                                Raza,
                                Sexo,
                                Edad_aproximada,
                                Color,
                                Fecha_rescate,
                                Estado_actual,
                                Fotografia
                            )
                            VALUES
                            (
                                @Nombre,
                                @Especie,
                                @Raza,
                                @Sexo,
                                @Edad,
                                @Color,
                                @Fecha,
                                @Estado,
                                @Foto
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                using (SqlCommand cmd = new SqlCommand(consulta, con, trans))
                                {
                                    cmd.Parameters.AddWithValue("@Nombre", a.Name);
                                    cmd.Parameters.AddWithValue("@Especie", a.Group);

                                    cmd.Parameters.AddWithValue("@Raza",
                                        string.IsNullOrWhiteSpace(a.Breed)
                                            ? (object)DBNull.Value : a.Breed);

                                    cmd.Parameters.AddWithValue("@Sexo", a.Sex);

                                    cmd.Parameters.AddWithValue("@Edad",
                                        string.IsNullOrWhiteSpace(fields[4].Value)
                                            ? (object)DBNull.Value : a.Age);

                                    cmd.Parameters.AddWithValue("@Color",
                                        string.IsNullOrWhiteSpace(a.Color)
                                            ? (object)DBNull.Value : a.Color);

                                    cmd.Parameters.AddWithValue("@Fecha", a.RescueDate);
                                    cmd.Parameters.AddWithValue("@Estado", a.Status);

                                    cmd.Parameters.AddWithValue("@Foto",
                                        string.IsNullOrWhiteSpace(a.Photo)
                                            ? (object)DBNull.Value : a.Photo);

                                    a.Id = Convert.ToInt32(cmd.ExecuteScalar());
                                }

                                // Registrar la relación con el refugio
                                if (a.ShelterId > 0)
                                {
                                    string relacion = @"
                                INSERT INTO dbo.ANIMAL_REFUGIO
                                (
                                    Id_animal,
                                    Id_refugio,
                                    Fecha_ingreso
                                )
                                VALUES
                                (
                                    @Animal,
                                    @Refugio,
                                    CONVERT(date, GETDATE())
                                )";

                                    using (SqlCommand cmd = new SqlCommand(relacion, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Animal", a.Id);
                                        cmd.Parameters.AddWithValue("@Refugio", a.ShelterId);

                                        cmd.ExecuteNonQuery();
                                    }
                                }

                                trans.Commit();
                            }
                            catch
                            {
                                trans.Rollback();
                                throw;
                            }
                        }
                    }

                    MessageBox.Show(
                        "¡Animal registrado correctamente en SQL Server!",
                        "PATITAS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Navigate("Animales");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al registrar el animal:\n" + ex.Message,
                        "PATITAS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }

            else
            {
                try
                {
                    using (SqlConnection con = Conexion.ObtenerConexion())
                    {
                        using (SqlTransaction trans = con.BeginTransaction())
                        {
                            try
                            {
                                // 1. Actualizar los datos del animal
                                string actualizarAnimal = @"
                        UPDATE dbo.ANIMAL
                        SET
                            Nombre = @Nombre,
                            Especie = @Especie,
                            Raza = @Raza,
                            Sexo = @Sexo,
                            Edad_aproximada = @Edad,
                            Color = @Color,
                            Fecha_rescate = @Fecha,
                            Estado_actual = @Estado,
                            Fotografia = @Foto
                        WHERE Id_animal = @Id";

                                using (SqlCommand cmd = new SqlCommand(
                                    actualizarAnimal, con, trans))
                                {
                                    cmd.Parameters.AddWithValue("@Id", a.Id);
                                    cmd.Parameters.AddWithValue("@Nombre", a.Name);
                                    cmd.Parameters.AddWithValue("@Especie", a.Group);

                                    cmd.Parameters.AddWithValue("@Raza",
                                        string.IsNullOrWhiteSpace(a.Breed)
                                            ? (object)DBNull.Value : a.Breed);

                                    cmd.Parameters.AddWithValue("@Sexo", a.Sex);

                                    cmd.Parameters.AddWithValue("@Edad",
                                        string.IsNullOrWhiteSpace(fields[4].Value)
                                            ? (object)DBNull.Value : a.Age);

                                    cmd.Parameters.AddWithValue("@Color",
                                        string.IsNullOrWhiteSpace(a.Color)
                                            ? (object)DBNull.Value : a.Color);

                                    cmd.Parameters.AddWithValue("@Fecha", a.RescueDate);
                                    cmd.Parameters.AddWithValue("@Estado", a.Status);

                                    cmd.Parameters.AddWithValue("@Foto",
                                        string.IsNullOrWhiteSpace(a.Photo)
                                            ? (object)DBNull.Value : a.Photo);

                                    int filas = cmd.ExecuteNonQuery();

                                    if (filas == 0)
                                        throw new Exception("No se encontró el animal.");
                                }

                                // 2. Actualizar la relación con el refugio
                                string actualizarRefugio;

                                if (a.ShelterId > 0)
                                {
                                    actualizarRefugio = @"
                            IF EXISTS (
                                SELECT 1
                                FROM dbo.ANIMAL_REFUGIO
                                WHERE Id_animal = @Animal
                                  AND Fecha_salida IS NULL
                            )
                            BEGIN
                                UPDATE dbo.ANIMAL_REFUGIO
                                SET Id_refugio = @Refugio
                                WHERE Id_animal = @Animal
                                  AND Fecha_salida IS NULL;
                            END
                            ELSE
                            BEGIN
                                INSERT INTO dbo.ANIMAL_REFUGIO
                                (Id_animal, Id_refugio, Fecha_ingreso)
                                VALUES
                                (@Animal, @Refugio, CONVERT(date, GETDATE()));
                            END";

                                    using (SqlCommand cmd = new SqlCommand(
                                        actualizarRefugio, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Animal", a.Id);
                                        cmd.Parameters.AddWithValue("@Refugio", a.ShelterId);
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    string cerrarRefugio = @"
                            UPDATE dbo.ANIMAL_REFUGIO
                            SET Fecha_salida = CONVERT(date, GETDATE())
                            WHERE Id_animal = @Animal
                              AND Fecha_salida IS NULL";

                                    using (SqlCommand cmd = new SqlCommand(
                                        cerrarRefugio, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Animal", a.Id);
                                        cmd.ExecuteNonQuery();
                                    }
                                }

                                trans.Commit();
                            }
                            catch
                            {
                                trans.Rollback();
                                throw;
                            }
                        }
                    }

                    MessageBox.Show(
                        "Animal actualizado correctamente en SQL Server.",
                        "PATITAS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Navigate("Animales");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al actualizar el animal:\n" + ex.Message,
                        "PATITAS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }

        }

        // ------------------------------------------------------------------
        // Refugios
        // ------------------------------------------------------------------

        private void ShowShelters()
        {
            CargarRefugiosDesdeBD();

            ShowGridPage(
                "Refugios",
                "Refugios y albergues registrados",
                "+ Registrar refugio",
                () =>
                {
                    var f = new List<Field>
                    {
                new Field { Label = "Nombre del refugio", Required = true },
                new Field { Label = "Dirección" },
                new Field { Label = "Responsable" },
                new Field { Label = "Teléfono" }
                    };

                    if (!Ask("Registrar refugio", f)) return;

                    try
                    {
                        using (SqlConnection con = Conexion.ObtenerConexion())
                        {
                            string consulta = @"
                        INSERT INTO dbo.REFUGIO
                        (Nombre, Direccion, Responsable, Telefono)
                        VALUES
                        (@Nombre, @Direccion, @Responsable, @Telefono)";

                            using (SqlCommand cmd = new SqlCommand(consulta, con))
                            {
                                cmd.Parameters.AddWithValue("@Nombre", f[0].Value);

                                cmd.Parameters.AddWithValue("@Direccion",
                                    string.IsNullOrWhiteSpace(f[1].Value)
                                    ? (object)DBNull.Value : f[1].Value);

                                cmd.Parameters.AddWithValue("@Responsable",
                                    string.IsNullOrWhiteSpace(f[2].Value)
                                    ? (object)DBNull.Value : f[2].Value);

                                cmd.Parameters.AddWithValue("@Telefono",
                                    string.IsNullOrWhiteSpace(f[3].Value)
                                    ? (object)DBNull.Value : f[3].Value);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show(
                            "Refugio registrado correctamente.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        CargarRefugiosDesdeBD();
                        Navigate(currentPage);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error al registrar el refugio:\n" + ex.Message,
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                },
                shelters.Select(s => new
                {
                    Id = s.Id,
                    Refugio = s.Name,
                    Dirección = s.Address,
                    Responsable = s.Responsible,
                    Teléfono = s.Phone,
                    Animales = ObtenerCantidadAnimalesRefugio(s.Id)
                }).ToList()
            );
        }

        private void CargarRefugiosDesdeBD()
        {
            shelters.Clear();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT Id_refugio, Nombre, Direccion,
                       Responsable, Telefono
                FROM dbo.REFUGIO";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Shelter s = new Shelter();

                            s.Id = Convert.ToInt32(reader["Id_refugio"]);
                            s.Name = reader["Nombre"].ToString();
                            s.Address = reader["Direccion"] == DBNull.Value
                                ? "" : reader["Direccion"].ToString();
                            s.Responsible = reader["Responsable"] == DBNull.Value
                                ? "" : reader["Responsable"].ToString();
                            s.Phone = reader["Telefono"] == DBNull.Value
                                ? "" : reader["Telefono"].ToString();

                            shelters.Add(s);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los refugios:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private int ObtenerCantidadAnimalesRefugio(int idRefugio)
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT COUNT(*)
                FROM dbo.ANIMAL_REFUGIO
                WHERE Id_refugio = @Id
                AND Fecha_salida IS NULL";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", idRefugio);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return 0;
            }
        }




        // ------------------------------------------------------------------
        // Adoptantes y adopciones
        // ------------------------------------------------------------------

        private void ShowAdopters()
        {
            CargarAdoptantesDesdeBD();

            ShowGridPage("Adoptantes", "Personas registradas para adoptar", "+ Registrar adoptante", () =>
            {
                var f = new List<Field>
        {
            new Field { Label = "Nombres", Required = true },
            new Field { Label = "Apellidos", Required = true },
            new Field { Label = "Teléfono" },
            new Field { Label = "Correo electrónico" }
        };

                if (!Ask("Registrar adoptante", f)) return;

                try
                {
                    using (SqlConnection con = Conexion.ObtenerConexion())
                    {
                        string consulta = @"
                    INSERT INTO dbo.ADOPTANTE
                    (Nombre, Apellido, Telefono, Correo, Fecha_registro)
                    VALUES
                    (@Nombre, @Apellido, @Telefono, @Correo, CONVERT(date, GETDATE()))";

                        using (SqlCommand cmd = new SqlCommand(consulta, con))
                        {
                            cmd.Parameters.AddWithValue("@Nombre", f[0].Value);
                            cmd.Parameters.AddWithValue("@Apellido", f[1].Value);

                            cmd.Parameters.AddWithValue("@Telefono",
                                string.IsNullOrWhiteSpace(f[2].Value)
                                ? (object)DBNull.Value : f[2].Value);

                            cmd.Parameters.AddWithValue("@Correo",
                                string.IsNullOrWhiteSpace(f[3].Value)
                                ? (object)DBNull.Value : f[3].Value);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Adoptante registrado correctamente en la base de datos.");

                    CargarAdoptantesDesdeBD();
                    Navigate("Adoptantes");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al registrar el adoptante:\n" + ex.Message,
                        "PATITAS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            },
            adopters.Select(a => new
            {
                Id = a.Id,
                Nombres = a.Name,
                Apellidos = a.LastName,
                Teléfono = a.Phone,
                Correo = a.Email
            }).ToList());
        }

        private void CargarAdoptantesDesdeBD()
        {
            adopters.Clear();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT Id_adoptante, Nombre, Apellido, Telefono, Correo
                FROM dbo.ADOPTANTE";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Adopter a = new Adopter();

                            a.Id = Convert.ToInt32(reader["Id_adoptante"]);
                            a.Name = reader["Nombre"].ToString();
                            a.LastName = reader["Apellido"].ToString();

                            a.Phone = reader["Telefono"] == DBNull.Value
                                ? ""
                                : reader["Telefono"].ToString();

                            a.Email = reader["Correo"] == DBNull.Value
                                ? ""
                                : reader["Correo"].ToString();

                            adopters.Add(a);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los adoptantes:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        private void ShowAdoptions()
        {
            CargarAnimalesDesdeBD();
            CargarAdoptantesDesdeBD();
            CargarAdopcionesDesdeBD();

            ShowGridPage(
                "Adopciones",
                "Historial de animales entregados en adopción",
                "+ Registrar adopción",
                () =>
                {
                    var available = animals
                        .Where(a => a.Status != "Adoptado")
                        .Select(a => a.Id + " - " + a.Name)
                        .ToArray();

                    var people = adopters
                        .Select(a => a.Id + " - " + a.Name + " " + a.LastName)
                        .ToArray();

                    if (available.Length == 0 || people.Length == 0)
                    {
                        MessageBox.Show(
                            "Necesitas al menos un animal disponible y un adoptante registrado.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    var f = new List<Field>
                    {
                new Field { Label = "Animal", Options = available },
                new Field { Label = "Adoptante", Options = people },
                new Field
                {
                    Label = "Fecha de adopción",
                    IsDate = true,
                    Value = DateTime.Today.ToString("yyyy-MM-dd")
                }
                    };

                    if (!Ask("Registrar adopción", f)) return;

                    try
                    {
                        int animalId = ParseId(f[0].Value);
                        int adoptanteId = ParseId(f[1].Value);
                        DateTime fecha = DateTime.Parse(f[2].Value);

                        using (SqlConnection con = Conexion.ObtenerConexion())
                        {
                            using (SqlTransaction trans = con.BeginTransaction())
                            {
                                try
                                {
                                    // Guardar la adopción
                                    string insertar = @"
                                INSERT INTO dbo.ADOPCION
                                (
                                    Id_animal,
                                    Id_adoptante,
                                    Fecha_adopcion,
                                    Estado_adopcion,
                                    Observaciones
                                )
                                VALUES
                                (
                                    @Animal,
                                    @Adoptante,
                                    @Fecha,
                                    'Adoptada',
                                    NULL
                                )";

                                    using (SqlCommand cmd = new SqlCommand(insertar, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Animal", animalId);
                                        cmd.Parameters.AddWithValue("@Adoptante", adoptanteId);
                                        cmd.Parameters.AddWithValue("@Fecha", fecha);

                                        cmd.ExecuteNonQuery();
                                    }

                                    // Actualizar el estado del animal
                                    string actualizar = @"
                                UPDATE dbo.ANIMAL
                                SET Estado_actual = 'Adoptado'
                                WHERE Id_animal = @Animal";

                                    using (SqlCommand cmd = new SqlCommand(actualizar, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Animal", animalId);

                                        int filas = cmd.ExecuteNonQuery();

                                        if (filas == 0)
                                        {
                                            throw new Exception("No se encontró el animal seleccionado.");
                                        }
                                    }

                                    // Confirmar ambas operaciones
                                    trans.Commit();
                                }
                                catch
                                {
                                    trans.Rollback();
                                    throw;
                                }
                            }
                        }

                        MessageBox.Show(
                            "¡Adopción registrada correctamente!",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        Navigate("Adopciones");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error al registrar la adopción:\n" + ex.Message,
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                },
                adoptions.Select(ad =>
                {
                    Adopter p = adopters.FirstOrDefault(x => x.Id == ad.AdopterId);

                    return new
                    {
                        Id = ad.Id,
                        Animal = AnimalName(ad.AnimalId),
                        Adoptante = p == null
                            ? "—"
                            : p.Name + " " + p.LastName,
                        Fecha = ad.Date.ToShortDateString()
                    };
                }).ToList()
            );
        }


        private void CargarAdopcionesDesdeBD()
        {
            adoptions.Clear();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT
                    Id_adopcion,
                    Id_animal,
                    Id_adoptante,
                    Fecha_adopcion
                FROM dbo.ADOPCION";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Adoption ad = new Adoption();

                            ad.Id = Convert.ToInt32(reader["Id_adopcion"]);
                            ad.AnimalId = Convert.ToInt32(reader["Id_animal"]);
                            ad.AdopterId = Convert.ToInt32(reader["Id_adoptante"]);
                            ad.Date = Convert.ToDateTime(reader["Fecha_adopcion"]);

                            adoptions.Add(ad);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las adopciones:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ------------------------------------------------------------------
        // Salud, medicamentos y tratamientos
        // ------------------------------------------------------------------

        private void ShowHealth()
        {
            CargarAnimalesDesdeBD();
            CargarHistorialMedicoDesdeBD();

            ShowGridPage(
                "Historial médico",
                "Consultas y diagnósticos de los animales",
                "+ Registrar consulta",
                () =>
                {
                    if (animals.Count == 0)
                    {
                        MessageBox.Show(
                            "Primero debes registrar un animal.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    var f = new List<Field>
                    {
                new Field
                {
                    Label = "Animal",
                    Options = animals.Select(a => a.Id + " - " + a.Name).ToArray()
                },
                new Field
                {
                    Label = "Fecha",
                    IsDate = true,
                    Value = DateTime.Today.ToString("yyyy-MM-dd")
                },
                new Field { Label = "Veterinario", Required = true },
                new Field { Label = "Diagnóstico", Required = true },
                new Field { Label = "Observaciones" }
                    };

                    if (!Ask("Registrar consulta", f)) return;

                    try
                    {
                        int animalId = ParseId(f[0].Value);
                        DateTime fecha = DateTime.Parse(f[1].Value);

                        using (SqlConnection con = Conexion.ObtenerConexion())
                        {
                            string consulta = @"
                        INSERT INTO dbo.HISTORIAL_MEDICO
                        (
                            Id_animal,
                            Fecha_consulta,
                            Veterinario,
                            Diagnostico,
                            Observaciones
                        )
                        VALUES
                        (
                            @Animal,
                            @Fecha,
                            @Veterinario,
                            @Diagnostico,
                            @Observaciones
                        )";

                            using (SqlCommand cmd = new SqlCommand(consulta, con))
                            {
                                cmd.Parameters.AddWithValue("@Animal", animalId);
                                cmd.Parameters.AddWithValue("@Fecha", fecha);
                                cmd.Parameters.AddWithValue("@Veterinario", f[2].Value);
                                cmd.Parameters.AddWithValue("@Diagnostico", f[3].Value);

                                cmd.Parameters.AddWithValue(
                                    "@Observaciones",
                                    string.IsNullOrWhiteSpace(f[4].Value)
                                        ? (object)DBNull.Value
                                        : f[4].Value
                                );

                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show(
                            "Consulta médica registrada correctamente.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        Navigate("Salud");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error al registrar la consulta:\n" + ex.Message,
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                },
                medicalRecords.OrderByDescending(r => r.Date).Select(r => new
                {
                    Id = r.Id,
                    Animal = AnimalName(r.AnimalId),
                    Fecha = r.Date.ToShortDateString(),
                    Veterinario = r.Vet,
                    Diagnóstico = r.Diagnosis,
                    Observaciones = r.Notes
                }).ToList()
            );
        }

        private void CargarHistorialMedicoDesdeBD()
        {
            medicalRecords.Clear();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT
                    Id_historial_medico,
                    Id_animal,
                    Fecha_consulta,
                    Veterinario,
                    Diagnostico,
                    Observaciones
                FROM dbo.HISTORIAL_MEDICO";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MedicalRecord registro = new MedicalRecord();

                            registro.Id = Convert.ToInt32(
                                reader["Id_historial_medico"]
                            );

                            registro.AnimalId = Convert.ToInt32(
                                reader["Id_animal"]
                            );

                            registro.Date = Convert.ToDateTime(
                                reader["Fecha_consulta"]
                            );

                            registro.Vet = reader["Veterinario"] == DBNull.Value
                                ? ""
                                : reader["Veterinario"].ToString();

                            registro.Diagnosis = reader["Diagnostico"] == DBNull.Value
                                ? ""
                                : reader["Diagnostico"].ToString();

                            registro.Notes = reader["Observaciones"] == DBNull.Value
                                ? ""
                                : reader["Observaciones"].ToString();

                            medicalRecords.Add(registro);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar el historial médico:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        private void ShowMedicines()
        {
            CargarMedicamentosDesdeBD();

            ShowGridPage(
                "Medicamentos",
                "Catálogo de medicamentos disponibles",
                "+ Registrar medicamento",
                () =>
                {
                    var f = new List<Field>
                    {
                new Field { Label = "Nombre", Required = true },
                new Field { Label = "Presentación" },
                new Field { Label = "Unidad de medida" },
                new Field { Label = "Stock", Value = "0" },
                new Field
                {
                    Label = "Fecha de vencimiento",
                    IsDate = true,
                    Value = DateTime.Today.AddYears(1).ToString("yyyy-MM-dd")
                }
                    };

                    if (!Ask("Registrar medicamento", f)) return;

                    try
                    {
                        int stock;

                        if (!int.TryParse(f[3].Value, out stock) || stock < 0)
                        {
                            MessageBox.Show("El stock debe ser un número entero igual o mayor que cero.");
                            return;
                        }

                        DateTime vencimiento;

                        if (!DateTime.TryParse(f[4].Value, out vencimiento))
                        {
                            MessageBox.Show("La fecha de vencimiento no es válida.");
                            return;
                        }

                        if (vencimiento.Date < DateTime.Today)
                        {
                            MessageBox.Show("La fecha de vencimiento no puede ser anterior a hoy.");
                            return;
                        }

                        using (SqlConnection con = Conexion.ObtenerConexion())
                        {
                            using (SqlTransaction trans = con.BeginTransaction())
                            {
                                try
                                {
                                    // 1. Registrar el medicamento
                                    string insertarMedicamento = @"
                                INSERT INTO dbo.MEDICAMENTO
                                (Nombre, Presentacion, Unidad_medida)
                                VALUES
                                (@Nombre, @Presentacion, @Unidad);

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                    int medicamentoId;

                                    using (SqlCommand cmd = new SqlCommand(
                                        insertarMedicamento, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Nombre", f[0].Value);

                                        cmd.Parameters.AddWithValue(
                                            "@Presentacion",
                                            string.IsNullOrWhiteSpace(f[1].Value)
                                                ? (object)DBNull.Value : f[1].Value
                                        );

                                        cmd.Parameters.AddWithValue(
                                            "@Unidad",
                                            string.IsNullOrWhiteSpace(f[2].Value)
                                                ? (object)DBNull.Value : f[2].Value
                                        );

                                        medicamentoId = Convert.ToInt32(cmd.ExecuteScalar());
                                    }

                                    // 2. Registrar el lote y su stock
                                    string insertarLote = @"
                                INSERT INTO dbo.LOTE_MEDICAMENTO
                                (
                                    Id_medicamento,
                                    Donante,
                                    Fecha_recepcion,
                                    Fecha_vencimiento,
                                    Cantidad_recibida,
                                    Cantidad_disponible
                                )
                                VALUES
                                (
                                    @IdMedicamento,
                                    NULL,
                                    CONVERT(date, GETDATE()),
                                    @Vencimiento,
                                    @Stock,
                                    @Stock
                                )";

                                    using (SqlCommand cmd = new SqlCommand(
                                        insertarLote, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@IdMedicamento", medicamentoId);
                                        cmd.Parameters.AddWithValue("@Vencimiento", vencimiento);
                                        cmd.Parameters.AddWithValue("@Stock", stock);

                                        cmd.ExecuteNonQuery();
                                    }

                                    trans.Commit();
                                }
                                catch
                                {
                                    trans.Rollback();
                                    throw;
                                }
                            }
                        }

                        MessageBox.Show(
                            "Medicamento registrado correctamente.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        Navigate("Medicamentos");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error al registrar el medicamento:\n" + ex.Message,
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                },
                medicines.Select(m => new
                {
                    Id = m.Id,
                    Medicamento = m.Name,
                    Presentación = m.Presentation,
                    Unidad = m.Unit,
                    Stock = m.Stock,
                    Vence = m.Stock == 0 ? "Sin stock" : m.Expiry.ToShortDateString()
                }).ToList()
            );
        }

        private void CargarMedicamentosDesdeBD()
        {
            medicines.Clear();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT
                    M.Id_medicamento,
                    M.Nombre,
                    M.Presentacion,
                    M.Unidad_medida,
                    ISNULL(SUM(L.Cantidad_disponible), 0) AS Stock,
                    MIN(
                        CASE
                            WHEN L.Cantidad_disponible > 0
                            THEN L.Fecha_vencimiento
                        END
                    ) AS Fecha_vencimiento
                FROM dbo.MEDICAMENTO M
                LEFT JOIN dbo.LOTE_MEDICAMENTO L
                    ON M.Id_medicamento = L.Id_medicamento
                GROUP BY
                    M.Id_medicamento,
                    M.Nombre,
                    M.Presentacion,
                    M.Unidad_medida
                ORDER BY M.Nombre";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Medicine m = new Medicine();

                            m.Id = Convert.ToInt32(reader["Id_medicamento"]);
                            m.Name = reader["Nombre"].ToString();

                            m.Presentation = reader["Presentacion"] == DBNull.Value
                                ? ""
                                : reader["Presentacion"].ToString();

                            m.Unit = reader["Unidad_medida"] == DBNull.Value
                                ? ""
                                : reader["Unidad_medida"].ToString();

                            m.Stock = Convert.ToInt32(reader["Stock"]);

                            m.Expiry = reader["Fecha_vencimiento"] == DBNull.Value
                                ? DateTime.Today
                                : Convert.ToDateTime(reader["Fecha_vencimiento"]);

                            medicines.Add(m);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los medicamentos:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        private void ShowTreatments()
        {
            CargarAnimalesDesdeBD();
            CargarTratamientosDesdeBD();

            // Obtener historiales médicos disponibles
            List<string> historiales = new List<string>();

            // Obtener lotes de medicamentos disponibles
            List<string> lotes = new List<string>();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consultaHistorial = @"
                SELECT
                    H.Id_historial_medico,
                    A.Nombre,
                    ISNULL(H.Diagnostico, 'Sin diagnóstico') AS Diagnostico
                FROM dbo.HISTORIAL_MEDICO H
                INNER JOIN dbo.ANIMAL A
                    ON H.Id_animal = A.Id_animal
                ORDER BY H.Fecha_consulta DESC";

                    using (SqlCommand cmd = new SqlCommand(consultaHistorial, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            historiales.Add(
                                reader["Id_historial_medico"].ToString()
                                + " - "
                                + reader["Nombre"].ToString()
                                + " - "
                                + reader["Diagnostico"].ToString()
                            );
                        }
                    }

                    string consultaLotes = @"
                SELECT
                    L.Id_lote_medicamento,
                    M.Nombre,
                    L.Cantidad_disponible,
                    L.Fecha_vencimiento
                FROM dbo.LOTE_MEDICAMENTO L
                INNER JOIN dbo.MEDICAMENTO M
                    ON L.Id_medicamento = M.Id_medicamento
                WHERE L.Cantidad_disponible > 0
                  AND L.Fecha_vencimiento >= CONVERT(date, GETDATE())
                ORDER BY L.Fecha_vencimiento ASC";

                    using (SqlCommand cmd = new SqlCommand(consultaLotes, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lotes.Add(
                                reader["Id_lote_medicamento"].ToString()
                                + " - "
                                + reader["Nombre"].ToString()
                                + " - Stock: "
                                + reader["Cantidad_disponible"].ToString()
                                + " - Vence: "
                                + Convert.ToDateTime(reader["Fecha_vencimiento"]).ToShortDateString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al consultar los historiales y medicamentos:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            ShowGridPage(
                "Tratamientos",
                "Tratamientos activos y su seguimiento",
                "+ Registrar tratamiento",
                () =>
                {
                    if (historiales.Count == 0)
                    {
                        MessageBox.Show(
                            "Primero debes registrar una consulta médica en el módulo Salud.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    if (lotes.Count == 0)
                    {
                        MessageBox.Show(
                            "No hay lotes de medicamentos disponibles y vigentes en el inventario.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    var f = new List<Field>
                    {
                new Field
                {
                    Label = "Historial médico",
                    Options = historiales.ToArray()
                },
                new Field
                {
                    Label = "Nombre del tratamiento",
                    Required = true
                },
                new Field
                {
                    Label = "Medicamento y lote",
                    Options = lotes.ToArray()
                },
                new Field { Label = "Dosis" },
                new Field { Label = "Frecuencia" },
                new Field { Label = "Duración" },
                new Field
                {
                    Label = "Fecha de inicio",
                    IsDate = true,
                    Value = DateTime.Today.ToString("yyyy-MM-dd")
                }
                    };

                    if (!Ask("Registrar tratamiento", f)) return;

                    try
                    {
                        int historialId = ParseId(f[0].Value);
                        int loteId = ParseId(f[2].Value);
                        DateTime fechaInicio = DateTime.Parse(f[6].Value);

                        using (SqlConnection con = Conexion.ObtenerConexion())
                        {
                            using (SqlTransaction trans = con.BeginTransaction())
                            {
                                try
                                {
                                    // 1. Registrar el tratamiento
                                    string insertarTratamiento = @"
                                INSERT INTO dbo.TRATAMIENTO
                                (
                                    Id_historial_medico,
                                    Nombre_tratamiento,
                                    Fecha_inicio,
                                    Indicaciones
                                )
                                VALUES
                                (
                                    @Historial,
                                    @Nombre,
                                    @Fecha,
                                    NULL
                                );

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                    int tratamientoId;

                                    using (SqlCommand cmd = new SqlCommand(
                                        insertarTratamiento, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Historial", historialId);
                                        cmd.Parameters.AddWithValue("@Nombre", f[1].Value);
                                        cmd.Parameters.AddWithValue("@Fecha", fechaInicio);

                                        tratamientoId = Convert.ToInt32(cmd.ExecuteScalar());
                                    }

                                    // 2. Registrar el detalle del tratamiento
                                    string insertarDetalle = @"
                                INSERT INTO dbo.DETALLE_TRATAMIENTO
                                (
                                    Id_tratamiento,
                                    Id_lote_medicamento,
                                    Dosis,
                                    Frecuencia,
                                    Duracion
                                )
                                VALUES
                                (
                                    @Tratamiento,
                                    @Lote,
                                    @Dosis,
                                    @Frecuencia,
                                    @Duracion
                                )";

                                    using (SqlCommand cmd = new SqlCommand(
                                        insertarDetalle, con, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@Tratamiento", tratamientoId);
                                        cmd.Parameters.AddWithValue("@Lote", loteId);

                                        cmd.Parameters.AddWithValue(
                                            "@Dosis",
                                            string.IsNullOrWhiteSpace(f[3].Value)
                                                ? (object)DBNull.Value : f[3].Value
                                        );

                                        cmd.Parameters.AddWithValue(
                                            "@Frecuencia",
                                            string.IsNullOrWhiteSpace(f[4].Value)
                                                ? (object)DBNull.Value : f[4].Value
                                        );

                                        cmd.Parameters.AddWithValue(
                                            "@Duracion",
                                            string.IsNullOrWhiteSpace(f[5].Value)
                                                ? (object)DBNull.Value : f[5].Value
                                        );

                                        cmd.ExecuteNonQuery();
                                    }

                                    trans.Commit();
                                }
                                catch
                                {
                                    trans.Rollback();
                                    throw;
                                }
                            }
                        }

                        MessageBox.Show(
                            "Tratamiento registrado correctamente.",
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        Navigate("Tratamientos");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error al registrar el tratamiento:\n" + ex.Message,
                            "PATITAS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                },
                treatments.Select(t => new
                {
                    Id = t.Id,
                    Animal = AnimalName(t.AnimalId),
                    Tratamiento = t.Name,
                    Medicamento = t.Medicine,
                    Dosis = t.Dose,
                    Frecuencia = t.Frequency,
                    Duración = t.Duration
                }).ToList()
            );
        }


        private void CargarTratamientosDesdeBD()
        {
            treatments.Clear();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT
                    T.Id_tratamiento,
                    H.Id_animal,
                    H.Id_historial_medico,
                    T.Nombre_tratamiento,
                    T.Fecha_inicio,
                    D.Id_lote_medicamento,
                    M.Nombre AS Medicamento,
                    D.Dosis,
                    D.Frecuencia,
                    D.Duracion
                FROM dbo.TRATAMIENTO T
                INNER JOIN dbo.HISTORIAL_MEDICO H
                    ON T.Id_historial_medico = H.Id_historial_medico
                LEFT JOIN dbo.DETALLE_TRATAMIENTO D
                    ON T.Id_tratamiento = D.Id_tratamiento
                LEFT JOIN dbo.LOTE_MEDICAMENTO L
                    ON D.Id_lote_medicamento = L.Id_lote_medicamento
                LEFT JOIN dbo.MEDICAMENTO M
                    ON L.Id_medicamento = M.Id_medicamento
                ORDER BY T.Fecha_inicio DESC";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Treatment t = new Treatment();

                            t.Id = Convert.ToInt32(reader["Id_tratamiento"]);
                            t.AnimalId = Convert.ToInt32(reader["Id_animal"]);
                            t.HistorialMedicoId = Convert.ToInt32(
                                reader["Id_historial_medico"]
                            );

                            t.Name = reader["Nombre_tratamiento"].ToString();

                            t.StartDate = Convert.ToDateTime(reader["Fecha_inicio"]);

                            t.LoteMedicamentoId = reader["Id_lote_medicamento"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(reader["Id_lote_medicamento"]);

                            t.Medicine = reader["Medicamento"] == DBNull.Value
                                ? ""
                                : reader["Medicamento"].ToString();

                            t.Dose = reader["Dosis"] == DBNull.Value
                                ? ""
                                : reader["Dosis"].ToString();

                            t.Frequency = reader["Frecuencia"] == DBNull.Value
                                ? ""
                                : reader["Frecuencia"].ToString();

                            t.Duration = reader["Duracion"] == DBNull.Value
                                ? ""
                                : reader["Duracion"].ToString();

                            treatments.Add(t);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los tratamientos:\n" + ex.Message,
                    "PATITAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void ShowInventory()
        {
            // Actualizar los medicamentos desde SQL Server
            CargarMedicamentosDesdeBD();

            ShowGridPage(
                "Inventario",
                "Control de existencias y vencimientos de medicamentos",
                null,
                null,
                medicines.Select(m => new
                {
                    Medicamento = m.Name,
                    Stock = m.Stock + " " + m.Unit,
                    Vence = m.Stock == 0
                        ? "Sin existencias"
                        : m.Expiry.ToShortDateString(),

                    Estado = m.Stock == 0
                        ? "Sin stock"
                        : m.Stock < 15
                            ? "Stock bajo"
                            : m.Expiry < DateTime.Today
                                ? "Vencido"
                                : m.Expiry < DateTime.Today.AddMonths(6)
                                    ? "Por vencer"
                                    : "Óptimo"
                }).ToList()
            );
        }


        // ------------------------------------------------------------------
        // Estadísticas
        // ------------------------------------------------------------------


        private void ShowStatistics()
        {
            Panel page = BeginPage("Estadísticas", "Consulta los primeros ingresos de animales por refugio y especie");

            Label titulo = new Label
            {
                Text = "Estadísticas de ingresos",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 20)
            };
            page.Controls.Add(titulo);

            Label lblInicio = new Label
            {
                Text = "Fecha inicial:",
                Location = new Point(25, 75),
                AutoSize = true
            };
            page.Controls.Add(lblInicio);

            DateTimePicker fechaInicio = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(115, 70),
                Width = 130,
                Value = DateTime.Today.AddMonths(-1)
            };
            page.Controls.Add(fechaInicio);

            Label lblFin = new Label
            {
                Text = "Fecha final:",
                Location = new Point(270, 75),
                AutoSize = true
            };
            page.Controls.Add(lblFin);

            DateTimePicker fechaFin = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(355, 70),
                Width = 130,
                Value = DateTime.Today
            };
            page.Controls.Add(fechaFin);

            Panel graficoRefugio = NewCard(page, 25, 125, 520, 350);
            Panel graficoEspecie = NewCard(page, 565, 125, 520, 350);
            Panel resumen = NewCard(page, 25, 490, 1060, 90);

            Label lblTotal = new Label
            {
                Text = "Total de primeros ingresos: 0",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 25)
            };
            resumen.Controls.Add(lblTotal);

            Button btnFiltrar = new Button
            {
                Text = "Filtrar",
                Location = new Point(510, 70),
                Size = new Size(100, 30)
            };
            page.Controls.Add(btnFiltrar);

            btnFiltrar.Click += (sender, e) =>
            {
                if (fechaInicio.Value.Date > fechaFin.Value.Date)
                {
                    MessageBox.Show("La fecha inicial no puede ser posterior a la fecha final.");
                    return;
                }

                CargarEstadisticasIngresos(
                    fechaInicio.Value.Date,
                    fechaFin.Value.Date,
                    graficoRefugio,
                    graficoEspecie,
                    lblTotal
                );
            };

            CargarEstadisticasIngresos(
                fechaInicio.Value.Date,
                fechaFin.Value.Date,
                graficoRefugio,
                graficoEspecie,
                lblTotal
            );
        }


        // ----------------------------------------------------------------------
        // Modelos
        // ----------------------------------------------------------------------
        public class Animal
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Group { get; set; }
            public string Breed { get; set; }
            public string Sex { get; set; }
            public int Age { get; set; }
            public string Color { get; set; }
            public string Status { get; set; }
            public int ShelterId { get; set; }
            public DateTime RescueDate { get; set; }
            public string Photo { get; set; }
        }

        public class Shelter
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public string Responsible { get; set; }
            public string Phone { get; set; }
        }

        public class Medicine
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Presentation { get; set; }
            public string Unit { get; set; }
            public int Stock { get; set; }
            public DateTime Expiry { get; set; }
        }

        public class Adopter
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
        }

        public class Adoption
        {
            public int Id { get; set; }
            public int AnimalId { get; set; }
            public int AdopterId { get; set; }
            public DateTime Date { get; set; }
        }

        public class MedicalRecord
        {
            public int Id { get; set; }
            public int AnimalId { get; set; }
            public DateTime Date { get; set; }
            public string Vet { get; set; }
            public string Diagnosis { get; set; }
            public string Notes { get; set; }
        }


        public class Treatment
        {
            public int Id { get; set; }

            public int AnimalId { get; set; }

            public int HistorialMedicoId { get; set; }

            public int LoteMedicamentoId { get; set; }

            public string Name { get; set; }

            public string Medicine { get; set; }

            public string Dose { get; set; }

            public string Frequency { get; set; }

            public string Duration { get; set; }

            public DateTime StartDate { get; set; }

        }
    

    
private void CargarEstadisticasIngresos(
    DateTime inicio,
    DateTime fin,
    Panel graficoRefugio,
    Panel graficoEspecie,
    Label lblTotal)
        {
            List<KeyValuePair<string, int>> datosRefugio =
                new List<KeyValuePair<string, int>>();

            List<KeyValuePair<string, int>> datosEspecie =
                new List<KeyValuePair<string, int>>();

            int total = 0;

            string consulta = @"
        WITH PrimerIngreso AS
        (
            SELECT
                AR.Id_animal,
                AR.Id_refugio,
                AR.Fecha_ingreso,
                ROW_NUMBER() OVER
                (
                    PARTITION BY AR.Id_animal
                    ORDER BY AR.Fecha_ingreso ASC, AR.Id_refugio ASC
                ) AS Numero
            FROM dbo.ANIMAL_REFUGIO AR
        )
        SELECT
            R.Nombre AS Refugio,
            A.Especie,
            COUNT(*) AS Cantidad
        FROM PrimerIngreso PI
        INNER JOIN dbo.REFUGIO R
            ON PI.Id_refugio = R.Id_refugio
        INNER JOIN dbo.ANIMAL A
            ON PI.Id_animal = A.Id_animal
        WHERE PI.Numero = 1
          AND PI.Fecha_ingreso >= @Inicio
          AND PI.Fecha_ingreso < DATEADD(DAY, 1, @Fin)
        GROUP BY R.Nombre, A.Especie
        ORDER BY R.Nombre;";

            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                using (var comando = new Microsoft.Data.SqlClient.SqlCommand(consulta, conexion))
                {
                    comando.Parameters.Add("@Inicio", System.Data.SqlDbType.Date).Value = inicio.Date;
                    comando.Parameters.Add("@Fin", System.Data.SqlDbType.Date).Value = fin.Date;

                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            string refugio = lector["Refugio"].ToString();
                            string especie = lector["Especie"].ToString();
                            int cantidad = Convert.ToInt32(lector["Cantidad"]);

                            datosRefugio.Add(
                                new KeyValuePair<string, int>(refugio, cantidad));

                            datosEspecie.Add(
                                new KeyValuePair<string, int>(especie, cantidad));

                            total += cantidad;
                        }
                    }
                }

                var agrupadoRefugio = datosRefugio
                    .GroupBy(x => x.Key)
                    .Select(g => new KeyValuePair<string, int>(
                        g.Key, g.Sum(x => x.Value)))
                    .ToList();

                var agrupadoEspecie = datosEspecie
                    .GroupBy(x => x.Key)
                    .Select(g => new KeyValuePair<string, int>(
                        g.Key, g.Sum(x => x.Value)))
                    .ToList();

                lblTotal.Text = "Total de primeros ingresos: " + total;

                DibujarGraficoTorta(graficoRefugio, agrupadoRefugio);
                DibujarGraficoTorta(graficoEspecie, agrupadoEspecie);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las estadísticas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void DibujarGraficoTorta(
            Panel panel,
            List<KeyValuePair<string, int>> datos)
        {
            panel.Tag = datos;
            panel.Paint -= PanelGrafico_Paint;
            panel.Paint += PanelGrafico_Paint;
            panel.Invalidate();
        }


        private void PanelGrafico_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
                return;

            var datos = panel.Tag as List<KeyValuePair<string, int>>;

            if (datos == null || datos.Count == 0)
            {
                e.Graphics.DrawString(
                    "No hay datos para este período",
                    new Font("Segoe UI", 11),
                    Brushes.Gray,
                    new PointF(25, 80));

                return;
            }

            e.Graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int total = datos.Sum(x => x.Value);

            if (total == 0)
                return;

            Color[] colores =
            {
        Color.FromArgb(75, 31, 166),
        Color.FromArgb(57, 217, 138),
        Color.FromArgb(167, 135, 250),
        Color.FromArgb(255, 180, 80),
        Color.FromArgb(80, 160, 220),
        Color.FromArgb(230, 100, 130),
        Color.FromArgb(120, 190, 170)
    };

            string titulo = panel == null ? "" :
                (panel.Width == 520 ? "" : "");

            int inicio = 0;

            for (int i = 0; i < datos.Count; i++)
            {
                int angulo = (int)Math.Round(
                    datos[i].Value * 360.0 / total);

                using (SolidBrush brocha = new SolidBrush(colores[i % colores.Length]))
                {
                    e.Graphics.FillPie(
                        brocha,
                        25,
                        55,
                        210,
                        210,
                        inicio,
                        angulo);
                }

                inicio += angulo;
            }

            using (Font fuente = new Font("Segoe UI", 9))
            using (Font fuenteTitulo = new Font("Segoe UI", 12, FontStyle.Bold))
            {
                e.Graphics.DrawString(
                    "Distribución",
                    fuenteTitulo,
                    Brushes.Black,
                    new PointF(20, 15));

                int y = 65;

                for (int i = 0; i < datos.Count; i++)
                {
                    using (SolidBrush brocha = new SolidBrush(colores[i % colores.Length]))
                    {
                        e.Graphics.FillRectangle(brocha, 255, y + 3, 14, 14);
                    }

                    double porcentaje = datos[i].Value * 100.0 / total;

                    string texto = datos[i].Key + ": " +
                        datos[i].Value + " (" +
                        porcentaje.ToString("0.0") + "%)";

                    e.Graphics.DrawString(
                        texto,
                        fuente,
                        Brushes.Black,
                        new RectangleF(275, y, 225, 35));

                    y += 30;
                }
            }
        }

    } 
}