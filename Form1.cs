
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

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

        public Form1()
        {
            InitializeComponent();
            InitializeDemoData();
            Navigate("Dashboard");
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

        // ------------------------------------------------------------------
        // Ayudas de interfaz
        // ------------------------------------------------------------------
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
                            MessageBox.Show("Completa el campo: " + fields[i].Label, "PET CARE", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            lblTitle.Text = "Panel de control";
            lblSubtitle.Text = "Resumen general del albergue y actividad reciente";
            btnAction.Visible = false;
            headerAction = null;
            pnlDynamic.Visible = false;
            pnlDashboard.Visible = true;

            lblTotalValue.Text = animals.Count.ToString();
            lblDispValue.Text = animals.Count(a => a.Status == "Disponible").ToString();
            lblAdopValue.Text = animals.Count(a => a.Status == "Adoptado").ToString();
            lblRecValue.Text = animals.Count(a => a.Status == "En recuperación").ToString();

            pnlSheltersList.Controls.Clear();
            AddBars(pnlSheltersList, shelters.Select(s => new KeyValuePair<string, int>(s.Name, animals.Count(a => a.ShelterId == s.Id))), 0, 0, 505);

            pnlRecentList.Controls.Clear();
            int ry = 0;
            foreach (Animal a in animals.OrderByDescending(x => x.RescueDate).Take(4))
            {
                AddLabel(pnlRecentList, a.Group == "Felino" ? "🐈" : "🐕", 0, ry, 17, false, Teal);
                AddLabel(pnlRecentList, a.Name, 44, ry, 10, true);
                AddLabel(pnlRecentList, a.Breed + " · " + a.Status, 44, ry + 22, 8.5F, false, Muted);
                ry += 52;
            }
        }

        // ------------------------------------------------------------------
        // Animales
        // ------------------------------------------------------------------
        private void ShowAnimals()
        {
            Panel page = BeginPage("Registro de animales", "Catálogo de animales · Selecciona una tarjeta para abrir su ficha",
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
            Animal a = existing ?? new Animal { RescueDate = DateTime.Today, Status = "Disponible", Group = "Canino", Sex = "Macho", Photo = "" };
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

            if (!Ask(editing ? "Editar animal" : "Registrar animal", fields)) return;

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

            if (!editing)
            {
                a.Id = NextId(animals, x => x.Id);
                animals.Add(a);
                ShowAnimals();
            }
            else
            {
                ShowAnimalDetail(a);
            }
        }

        // ------------------------------------------------------------------
        // Refugios
        // ------------------------------------------------------------------
        private void ShowShelters()
        {
            ShowGridPage("Refugios", "Refugios y albergues registrados", "+ Registrar refugio", () =>
            {
                var f = new List<Field>
                {
                    new Field { Label = "Nombre del refugio", Required = true },
                    new Field { Label = "Dirección" },
                    new Field { Label = "Responsable" },
                    new Field { Label = "Teléfono" }
                };
                if (!Ask("Registrar refugio", f)) return;
                shelters.Add(new Shelter { Id = NextId(shelters, x => x.Id), Name = f[0].Value, Address = f[1].Value, Responsible = f[2].Value, Phone = f[3].Value });
                Navigate(currentPage);
            },
            shelters.Select(s => new
            {
                Id = s.Id,
                Refugio = s.Name,
                Dirección = s.Address,
                Responsable = s.Responsible,
                Teléfono = s.Phone,
                Animales = animals.Count(a => a.ShelterId == s.Id)
            }).ToList());
        }

        // ------------------------------------------------------------------
        // Adoptantes y adopciones
        // ------------------------------------------------------------------
        private void ShowAdopters()
        {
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
                adopters.Add(new Adopter { Id = NextId(adopters, x => x.Id), Name = f[0].Value, LastName = f[1].Value, Phone = f[2].Value, Email = f[3].Value });
                Navigate(currentPage);
            },
            adopters.Select(a => new { Id = a.Id, Nombres = a.Name, Apellidos = a.LastName, Teléfono = a.Phone, Correo = a.Email }).ToList());
        }

        private void ShowAdoptions()
        {
            ShowGridPage("Adopciones", "Historial de animales entregados en adopción", "+ Registrar adopción", () =>
            {
                var available = animals.Where(a => a.Status != "Adoptado").Select(a => a.Id + " - " + a.Name).ToArray();
                var people = adopters.Select(a => a.Id + " - " + a.Name + " " + a.LastName).ToArray();
                if (available.Length == 0 || people.Length == 0)
                {
                    MessageBox.Show("Necesitas al menos un animal disponible y un adoptante registrado.", "PET CARE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var f = new List<Field>
                {
                    new Field { Label = "Animal", Options = available },
                    new Field { Label = "Adoptante", Options = people },
                    new Field { Label = "Fecha de adopción", IsDate = true, Value = DateTime.Today.ToString("yyyy-MM-dd") }
                };
                if (!Ask("Registrar adopción", f)) return;
                int animalId = ParseId(f[0].Value);
                adoptions.Add(new Adoption { Id = NextId(adoptions, x => x.Id), AnimalId = animalId, AdopterId = ParseId(f[1].Value), Date = DateTime.Parse(f[2].Value) });
                Animal an = animals.FirstOrDefault(x => x.Id == animalId);
                if (an != null) an.Status = "Adoptado";
                Navigate(currentPage);
            },
            adoptions.Select(ad =>
            {
                Adopter p = adopters.FirstOrDefault(x => x.Id == ad.AdopterId);
                return new { Id = ad.Id, Animal = AnimalName(ad.AnimalId), Adoptante = p == null ? "—" : p.Name + " " + p.LastName, Fecha = ad.Date.ToShortDateString() };
            }).ToList());
        }

        // ------------------------------------------------------------------
        // Salud, medicamentos y tratamientos
        // ------------------------------------------------------------------
        private void ShowHealth()
        {
            ShowGridPage("Historial médico", "Consultas y diagnósticos de los animales", "+ Registrar consulta", () =>
            {
                if (animals.Count == 0) return;
                var f = new List<Field>
                {
                    new Field { Label = "Animal", Options = animals.Select(a => a.Id + " - " + a.Name).ToArray() },
                    new Field { Label = "Fecha", IsDate = true, Value = DateTime.Today.ToString("yyyy-MM-dd") },
                    new Field { Label = "Veterinario", Required = true },
                    new Field { Label = "Diagnóstico", Required = true },
                    new Field { Label = "Observaciones" }
                };
                if (!Ask("Registrar consulta", f)) return;
                medicalRecords.Add(new MedicalRecord { Id = NextId(medicalRecords, x => x.Id), AnimalId = ParseId(f[0].Value), Date = DateTime.Parse(f[1].Value), Vet = f[2].Value, Diagnosis = f[3].Value, Notes = f[4].Value });
                Navigate(currentPage);
            },
            medicalRecords.OrderByDescending(r => r.Date).Select(r => new
            {
                Id = r.Id,
                Animal = AnimalName(r.AnimalId),
                Fecha = r.Date.ToShortDateString(),
                Veterinario = r.Vet,
                Diagnóstico = r.Diagnosis,
                Observaciones = r.Notes
            }).ToList());
        }

        private void ShowMedicines()
        {
            ShowGridPage("Medicamentos", "Catálogo de medicamentos disponibles", "+ Registrar medicamento", () =>
            {
                var f = new List<Field>
                {
                    new Field { Label = "Nombre", Required = true },
                    new Field { Label = "Presentación" },
                    new Field { Label = "Unidad de medida" },
                    new Field { Label = "Stock", Value = "0" },
                    new Field { Label = "Fecha de vencimiento", IsDate = true, Value = DateTime.Today.AddYears(1).ToString("yyyy-MM-dd") }
                };
                if (!Ask("Registrar medicamento", f)) return;
                int stock;
                medicines.Add(new Medicine { Id = NextId(medicines, x => x.Id), Name = f[0].Value, Presentation = f[1].Value, Unit = f[2].Value, Stock = int.TryParse(f[3].Value, out stock) ? stock : 0, Expiry = DateTime.Parse(f[4].Value) });
                Navigate(currentPage);
            },
            medicines.Select(m => new { Id = m.Id, Medicamento = m.Name, Presentación = m.Presentation, Unidad = m.Unit, Stock = m.Stock, Vence = m.Expiry.ToShortDateString() }).ToList());
        }

        private void ShowTreatments()
        {
            ShowGridPage("Tratamientos", "Tratamientos activos y su seguimiento", "+ Registrar tratamiento", () =>
            {
                if (animals.Count == 0) return;
                var f = new List<Field>
                {
                    new Field { Label = "Animal", Options = animals.Select(a => a.Id + " - " + a.Name).ToArray() },
                    new Field { Label = "Tratamiento", Required = true },
                    new Field { Label = "Medicamento", Options = medicines.Select(m => m.Name).ToArray() },
                    new Field { Label = "Dosis" },
                    new Field { Label = "Frecuencia" },
                    new Field { Label = "Duración" }
                };
                if (!Ask("Registrar tratamiento", f)) return;
                treatments.Add(new Treatment { Id = NextId(treatments, x => x.Id), AnimalId = ParseId(f[0].Value), Name = f[1].Value, Medicine = f[2].Value, Dose = f[3].Value, Frequency = f[4].Value, Duration = f[5].Value });
                Navigate(currentPage);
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
            }).ToList());
        }

        private void ShowInventory()
        {
            ShowGridPage("Inventario", "Control de existencias y vencimientos de medicamentos", null, null,
                medicines.Select(m => new
                {
                    Medicamento = m.Name,
                    Stock = m.Stock + " " + m.Unit,
                    Vence = m.Expiry.ToShortDateString(),
                    Estado = m.Stock < 15 ? "Stock bajo" : (m.Expiry < DateTime.Today.AddMonths(6) ? "Por vencer" : "Óptimo")
                }).ToList());
        }

        // ------------------------------------------------------------------
        // Estadísticas
        // ------------------------------------------------------------------
        private void ShowStatistics()
        {
            Panel page = BeginPage("Estadísticas", "Indicadores generales del albergue");

            Panel byStatus = NewCard(page, 0, 0, 545, 300);
            AddLabel(byStatus, "Animales por estado", 20, 18, 14, true, Navy);
            Panel statusList = new Panel { Location = new Point(20, 66), Size = new Size(505, 210) };
            byStatus.Controls.Add(statusList);
            AddBars(statusList, new[] { "Disponible", "En recuperación", "Adoptado" }
                .Select(s => new KeyValuePair<string, int>(s, animals.Count(a => a.Status == s))), 0, 0, 495);

            Panel byGroup = NewCard(page, 565, 0, 555, 300);
            AddLabel(byGroup, "Animales por grupo", 20, 18, 14, true, Navy);
            Panel groupList = new Panel { Location = new Point(20, 66), Size = new Size(515, 210) };
            byGroup.Controls.Add(groupList);
            AddBars(groupList, animals.GroupBy(a => a.Group).Select(g => new KeyValuePair<string, int>(g.Key, g.Count())), 0, 0, 505);

            Panel summary = NewCard(page, 0, 320, 1120, 110);
            AddLabel(summary, "Resumen", 20, 15, 14, true, Navy);
            AddLabel(summary, "Refugios: " + shelters.Count + "     Adoptantes: " + adopters.Count + "     Adopciones: " + adoptions.Count +
                              "     Consultas: " + medicalRecords.Count + "     Medicamentos: " + medicines.Count, 22, 56, 10, false, Muted);
        }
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
        public string Name { get; set; }
        public string Medicine { get; set; }
        public string Dose { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
    }
}