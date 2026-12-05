using System.Drawing;
using System.Windows.Forms;

namespace PATITAS_OFICIAL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            lblFooter = new Label();
            btnEstadisticas = new Button();
            btnInventario = new Button();
            btnTratamientos = new Button();
            btnMedicamentos = new Button();
            btnSalud = new Button();
            btnAdopciones = new Button();
            btnAdoptantes = new Button();
            btnRefugios = new Button();
            btnAnimales = new Button();
            btnDashboard = new Button();
            lblMenuTitle = new Label();
            lblBrandSub = new Label();
            lblLogo = new Label();
            pnlContent = new Panel();
            pnlHost = new Panel();
            pnlDynamic = new Panel();
            pnlDashboard = new Panel();
            pnlWelcome = new Panel();
            lblWelcomeText = new Label();
            lblWelcomeTitle = new Label();
            pnlRecent = new Panel();
            pnlRecentList = new Panel();
            lblRecentTitle = new Label();
            pnlShelters = new Panel();
            pnlSheltersList = new Panel();
            lblSheltersTitle = new Label();
            cardRec = new Panel();
            lblRecValue = new Label();
            lblRecTitle = new Label();
            lblRecIcon = new Label();
            cardAdop = new Panel();
            lblAdopValue = new Label();
            lblAdopTitle = new Label();
            lblAdopIcon = new Label();
            cardDisp = new Panel();
            lblDispValue = new Label();
            lblDispTitle = new Label();
            lblDispIcon = new Label();
            cardTotal = new Panel();
            lblTotalValue = new Label();
            lblTotalTitle = new Label();
            lblTotalIcon = new Label();
            pnlHeader = new Panel();
            btnEliminar = new Button();
            btnRegistrarColaborador = new Button();
            btnAction = new Button();
            lblSubtitle = new Label();
            lblTitle = new Label();
            colorDialog1 = new ColorDialog();
            cmbTablaEliminar = new ComboBox();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlHost.SuspendLayout();
            pnlDashboard.SuspendLayout();
            pnlWelcome.SuspendLayout();
            pnlRecent.SuspendLayout();
            pnlShelters.SuspendLayout();
            cardRec.SuspendLayout();
            cardAdop.SuspendLayout();
            cardDisp.SuspendLayout();
            cardTotal.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.Gray;
            pnlSidebar.Controls.Add(lblFooter);
            pnlSidebar.Controls.Add(btnEstadisticas);
            pnlSidebar.Controls.Add(btnInventario);
            pnlSidebar.Controls.Add(btnTratamientos);
            pnlSidebar.Controls.Add(btnMedicamentos);
            pnlSidebar.Controls.Add(btnSalud);
            pnlSidebar.Controls.Add(btnAdopciones);
            pnlSidebar.Controls.Add(btnAdoptantes);
            pnlSidebar.Controls.Add(btnRefugios);
            pnlSidebar.Controls.Add(btnAnimales);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblMenuTitle);
            pnlSidebar.Controls.Add(lblBrandSub);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(245, 861);
            pnlSidebar.TabIndex = 1;
            // 
            // lblFooter
            // 
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(160, 176, 190);
            lblFooter.Location = new Point(24, 805);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(118, 30);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "PATITAS UNIDAS © 2026\r\nCuidado responsable";
            // 
            // btnEstadisticas
            // 
            btnEstadisticas.BackColor = Color.FromArgb(24, 39, 61);
            btnEstadisticas.Cursor = Cursors.Hand;
            btnEstadisticas.FlatAppearance.BorderSize = 0;
            btnEstadisticas.FlatStyle = FlatStyle.Flat;
            btnEstadisticas.Font = new Font("Segoe UI", 10F);
            btnEstadisticas.ForeColor = Color.FromArgb(230, 237, 243);
            btnEstadisticas.Location = new Point(13, 612);
            btnEstadisticas.Name = "btnEstadisticas";
            btnEstadisticas.Size = new Size(218, 43);
            btnEstadisticas.TabIndex = 1;
            btnEstadisticas.Tag = "Estadísticas";
            btnEstadisticas.Text = "▥    Estadísticas";
            btnEstadisticas.TextAlign = ContentAlignment.MiddleLeft;
            btnEstadisticas.UseVisualStyleBackColor = false;
            btnEstadisticas.Click += Nav_Click;
            btnEstadisticas.MouseEnter += Nav_MouseEnter;
            btnEstadisticas.MouseLeave += Nav_MouseLeave;
            // 
            // btnInventario
            // 
            btnInventario.BackColor = Color.FromArgb(24, 39, 61);
            btnInventario.Cursor = Cursors.Hand;
            btnInventario.FlatAppearance.BorderSize = 0;
            btnInventario.FlatStyle = FlatStyle.Flat;
            btnInventario.Font = new Font("Segoe UI", 10F);
            btnInventario.ForeColor = Color.FromArgb(230, 237, 243);
            btnInventario.Location = new Point(13, 561);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(218, 43);
            btnInventario.TabIndex = 2;
            btnInventario.Tag = "Inventario";
            btnInventario.Text = "▣    Inventario";
            btnInventario.TextAlign = ContentAlignment.MiddleLeft;
            btnInventario.UseVisualStyleBackColor = false;
            btnInventario.Click += Nav_Click;
            btnInventario.MouseEnter += Nav_MouseEnter;
            btnInventario.MouseLeave += Nav_MouseLeave;
            // 
            // btnTratamientos
            // 
            btnTratamientos.BackColor = Color.FromArgb(24, 39, 61);
            btnTratamientos.Cursor = Cursors.Hand;
            btnTratamientos.FlatAppearance.BorderSize = 0;
            btnTratamientos.FlatStyle = FlatStyle.Flat;
            btnTratamientos.Font = new Font("Segoe UI", 10F);
            btnTratamientos.ForeColor = Color.FromArgb(230, 237, 243);
            btnTratamientos.Location = new Point(13, 510);
            btnTratamientos.Name = "btnTratamientos";
            btnTratamientos.Size = new Size(218, 43);
            btnTratamientos.TabIndex = 3;
            btnTratamientos.Tag = "Tratamientos";
            btnTratamientos.Text = "▤    Tratamientos";
            btnTratamientos.TextAlign = ContentAlignment.MiddleLeft;
            btnTratamientos.UseVisualStyleBackColor = false;
            btnTratamientos.Click += Nav_Click;
            btnTratamientos.MouseEnter += Nav_MouseEnter;
            btnTratamientos.MouseLeave += Nav_MouseLeave;
            // 
            // btnMedicamentos
            // 
            btnMedicamentos.BackColor = Color.FromArgb(24, 39, 61);
            btnMedicamentos.Cursor = Cursors.Hand;
            btnMedicamentos.FlatAppearance.BorderSize = 0;
            btnMedicamentos.FlatStyle = FlatStyle.Flat;
            btnMedicamentos.Font = new Font("Segoe UI", 10F);
            btnMedicamentos.ForeColor = Color.FromArgb(230, 237, 243);
            btnMedicamentos.Location = new Point(13, 459);
            btnMedicamentos.Name = "btnMedicamentos";
            btnMedicamentos.Size = new Size(218, 43);
            btnMedicamentos.TabIndex = 4;
            btnMedicamentos.Tag = "Medicamentos";
            btnMedicamentos.Text = "💊    Medicamentos";
            btnMedicamentos.TextAlign = ContentAlignment.MiddleLeft;
            btnMedicamentos.UseVisualStyleBackColor = false;
            btnMedicamentos.Click += Nav_Click;
            btnMedicamentos.MouseEnter += Nav_MouseEnter;
            btnMedicamentos.MouseLeave += Nav_MouseLeave;
            // 
            // btnSalud
            // 
            btnSalud.BackColor = Color.FromArgb(24, 39, 61);
            btnSalud.Cursor = Cursors.Hand;
            btnSalud.FlatAppearance.BorderSize = 0;
            btnSalud.FlatStyle = FlatStyle.Flat;
            btnSalud.Font = new Font("Segoe UI", 10F);
            btnSalud.ForeColor = Color.FromArgb(230, 237, 243);
            btnSalud.Location = new Point(13, 408);
            btnSalud.Name = "btnSalud";
            btnSalud.Size = new Size(218, 43);
            btnSalud.TabIndex = 5;
            btnSalud.Tag = "Salud";
            btnSalud.Text = "✚    Salud";
            btnSalud.TextAlign = ContentAlignment.MiddleLeft;
            btnSalud.UseVisualStyleBackColor = false;
            btnSalud.Click += Nav_Click;
            btnSalud.MouseEnter += Nav_MouseEnter;
            btnSalud.MouseLeave += Nav_MouseLeave;
            // 
            // btnAdopciones
            // 
            btnAdopciones.BackColor = Color.FromArgb(24, 39, 61);
            btnAdopciones.Cursor = Cursors.Hand;
            btnAdopciones.FlatAppearance.BorderSize = 0;
            btnAdopciones.FlatStyle = FlatStyle.Flat;
            btnAdopciones.Font = new Font("Segoe UI", 10F);
            btnAdopciones.ForeColor = Color.FromArgb(230, 237, 243);
            btnAdopciones.Location = new Point(13, 357);
            btnAdopciones.Name = "btnAdopciones";
            btnAdopciones.Size = new Size(218, 43);
            btnAdopciones.TabIndex = 6;
            btnAdopciones.Tag = "Adopciones";
            btnAdopciones.Text = "♡    Adopciones";
            btnAdopciones.TextAlign = ContentAlignment.MiddleLeft;
            btnAdopciones.UseVisualStyleBackColor = false;
            btnAdopciones.Click += Nav_Click;
            btnAdopciones.MouseEnter += Nav_MouseEnter;
            btnAdopciones.MouseLeave += Nav_MouseLeave;
            // 
            // btnAdoptantes
            // 
            btnAdoptantes.BackColor = Color.FromArgb(24, 39, 61);
            btnAdoptantes.Cursor = Cursors.Hand;
            btnAdoptantes.FlatAppearance.BorderSize = 0;
            btnAdoptantes.FlatStyle = FlatStyle.Flat;
            btnAdoptantes.Font = new Font("Segoe UI", 10F);
            btnAdoptantes.ForeColor = Color.FromArgb(230, 237, 243);
            btnAdoptantes.Location = new Point(13, 306);
            btnAdoptantes.Name = "btnAdoptantes";
            btnAdoptantes.Size = new Size(218, 43);
            btnAdoptantes.TabIndex = 7;
            btnAdoptantes.Tag = "Adoptantes";
            btnAdoptantes.Text = "♥    Adoptantes";
            btnAdoptantes.TextAlign = ContentAlignment.MiddleLeft;
            btnAdoptantes.UseVisualStyleBackColor = false;
            btnAdoptantes.Click += Nav_Click;
            btnAdoptantes.MouseEnter += Nav_MouseEnter;
            btnAdoptantes.MouseLeave += Nav_MouseLeave;
            // 
            // btnRefugios
            // 
            btnRefugios.BackColor = Color.FromArgb(24, 39, 61);
            btnRefugios.Cursor = Cursors.Hand;
            btnRefugios.FlatAppearance.BorderSize = 0;
            btnRefugios.FlatStyle = FlatStyle.Flat;
            btnRefugios.Font = new Font("Segoe UI", 10F);
            btnRefugios.ForeColor = Color.FromArgb(230, 237, 243);
            btnRefugios.Location = new Point(13, 255);
            btnRefugios.Name = "btnRefugios";
            btnRefugios.Size = new Size(218, 43);
            btnRefugios.TabIndex = 8;
            btnRefugios.Tag = "Refugios";
            btnRefugios.Text = "⌂    Refugios";
            btnRefugios.TextAlign = ContentAlignment.MiddleLeft;
            btnRefugios.UseVisualStyleBackColor = false;
            btnRefugios.Click += Nav_Click;
            btnRefugios.MouseEnter += Nav_MouseEnter;
            btnRefugios.MouseLeave += Nav_MouseLeave;
            // 
            // btnAnimales
            // 
            btnAnimales.BackColor = Color.FromArgb(24, 39, 61);
            btnAnimales.Cursor = Cursors.Hand;
            btnAnimales.FlatAppearance.BorderSize = 0;
            btnAnimales.FlatStyle = FlatStyle.Flat;
            btnAnimales.Font = new Font("Segoe UI", 10F);
            btnAnimales.ForeColor = Color.FromArgb(230, 237, 243);
            btnAnimales.Location = new Point(13, 204);
            btnAnimales.Name = "btnAnimales";
            btnAnimales.Size = new Size(218, 43);
            btnAnimales.TabIndex = 9;
            btnAnimales.Tag = "Animales";
            btnAnimales.Text = "🐕    Animales";
            btnAnimales.TextAlign = ContentAlignment.MiddleLeft;
            btnAnimales.UseVisualStyleBackColor = false;
            btnAnimales.Click += Nav_Click;
            btnAnimales.MouseEnter += Nav_MouseEnter;
            btnAnimales.MouseLeave += Nav_MouseLeave;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(0, 166, 155);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(13, 153);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(218, 43);
            btnDashboard.TabIndex = 10;
            btnDashboard.Tag = "Dashboard";
            btnDashboard.Text = "▦    Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += Nav_Click;
            btnDashboard.MouseEnter += Nav_MouseEnter;
            btnDashboard.MouseLeave += Nav_MouseLeave;
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblMenuTitle.ForeColor = Color.FromArgb(150, 168, 185);
            lblMenuTitle.Location = new Point(25, 118);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(100, 13);
            lblMenuTitle.TabIndex = 11;
            lblMenuTitle.Text = "MENÚ PRINCIPAL";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblBrandSub.ForeColor = Color.FromArgb(180, 195, 208);
            lblBrandSub.Location = new Point(26, 67);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(146, 15);
            lblBrandSub.TabIndex = 12;
            lblBrandSub.Text = "GESTIÓN DE ALBERGUES";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(22, 24);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(198, 38);
            lblLogo.TabIndex = 13;
            lblLogo.Text = "🐾  PATITAS UNIDAS";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(244, 247, 250);
            pnlContent.Controls.Add(pnlHost);
            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(245, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(28, 18, 28, 24);
            pnlContent.Size = new Size(1179, 861);
            pnlContent.TabIndex = 0;
            // 
            // pnlHost
            // 
            pnlHost.Controls.Add(pnlDynamic);
            pnlHost.Controls.Add(pnlDashboard);
            pnlHost.Dock = DockStyle.Fill;
            pnlHost.Location = new Point(28, 108);
            pnlHost.Name = "pnlHost";
            pnlHost.Size = new Size(1123, 729);
            pnlHost.TabIndex = 1;
            // 
            // pnlDynamic
            // 
            pnlDynamic.Dock = DockStyle.Fill;
            pnlDynamic.Location = new Point(0, 0);
            pnlDynamic.Name = "pnlDynamic";
            pnlDynamic.Size = new Size(1123, 729);
            pnlDynamic.TabIndex = 1;
            pnlDynamic.Visible = false;
            // 
            // pnlDashboard
            // 
            pnlDashboard.Controls.Add(pnlWelcome);
            pnlDashboard.Controls.Add(pnlRecent);
            pnlDashboard.Controls.Add(pnlShelters);
            pnlDashboard.Controls.Add(cardRec);
            pnlDashboard.Controls.Add(cardAdop);
            pnlDashboard.Controls.Add(cardDisp);
            pnlDashboard.Controls.Add(cardTotal);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(0, 0);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(1123, 729);
            pnlDashboard.TabIndex = 0;
            // 
            // pnlWelcome
            // 
            pnlWelcome.BackColor = Color.White;
            pnlWelcome.Controls.Add(lblWelcomeText);
            pnlWelcome.Controls.Add(lblWelcomeTitle);
            pnlWelcome.Location = new Point(0, 466);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1121, 100);
            pnlWelcome.TabIndex = 0;
            pnlWelcome.Paint += Card_Paint;
            // 
            // lblWelcomeText
            // 
            lblWelcomeText.AutoSize = true;
            lblWelcomeText.Font = new Font("Segoe UI", 10F);
            lblWelcomeText.ForeColor = Color.FromArgb(112, 125, 140);
            lblWelcomeText.Location = new Point(22, 54);
            lblWelcomeText.Name = "lblWelcomeText";
            lblWelcomeText.Size = new Size(506, 19);
            lblWelcomeText.TabIndex = 0;
            lblWelcomeText.Text = "Administra animales, refugios, adopciones, salud e inventario desde un solo lugar.";
            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblWelcomeTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblWelcomeTitle.Location = new Point(20, 17);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(232, 28);
            lblWelcomeTitle.TabIndex = 1;
            lblWelcomeTitle.Text = "Bienvenido a PATITAS UNIDAS";
            // 
            // pnlRecent
            // 
            pnlRecent.BackColor = Color.White;
            pnlRecent.Controls.Add(pnlRecentList);
            pnlRecent.Controls.Add(lblRecentTitle);
            pnlRecent.Location = new Point(574, 150);
            pnlRecent.Name = "pnlRecent";
            pnlRecent.Size = new Size(547, 290);
            pnlRecent.TabIndex = 1;
            pnlRecent.Paint += Card_Paint;
            // 
            // pnlRecentList
            // 
            pnlRecentList.Location = new Point(20, 62);
            pnlRecentList.Name = "pnlRecentList";
            pnlRecentList.Size = new Size(505, 210);
            pnlRecentList.TabIndex = 0;
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblRecentTitle.Location = new Point(20, 18);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(329, 25);
            lblRecentTitle.TabIndex = 1;
            lblRecentTitle.Text = "Animales registrados recientemente";
            // 
            // pnlShelters
            // 
            pnlShelters.BackColor = Color.White;
            pnlShelters.Controls.Add(pnlSheltersList);
            pnlShelters.Controls.Add(lblSheltersTitle);
            pnlShelters.Location = new Point(0, 150);
            pnlShelters.Name = "pnlShelters";
            pnlShelters.Size = new Size(550, 290);
            pnlShelters.TabIndex = 2;
            pnlShelters.Paint += Card_Paint;
            // 
            // pnlSheltersList
            // 
            pnlSheltersList.Location = new Point(20, 66);
            pnlSheltersList.Name = "pnlSheltersList";
            pnlSheltersList.Size = new Size(510, 200);
            pnlSheltersList.TabIndex = 0;
            // 
            // lblSheltersTitle
            // 
            lblSheltersTitle.AutoSize = true;
            lblSheltersTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSheltersTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblSheltersTitle.Location = new Point(20, 18);
            lblSheltersTitle.Name = "lblSheltersTitle";
            lblSheltersTitle.Size = new Size(200, 25);
            lblSheltersTitle.TabIndex = 1;
            lblSheltersTitle.Text = "Animales por refugio";
            // 
            // cardRec
            // 
            cardRec.BackColor = Color.White;
            cardRec.Controls.Add(lblRecValue);
            cardRec.Controls.Add(lblRecTitle);
            cardRec.Controls.Add(lblRecIcon);
            cardRec.Location = new Point(861, 10);
            cardRec.Name = "cardRec";
            cardRec.Size = new Size(260, 112);
            cardRec.TabIndex = 3;
            cardRec.Paint += Card_Paint;
            // 
            // lblRecValue
            // 
            lblRecValue.AutoSize = true;
            lblRecValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblRecValue.ForeColor = Color.FromArgb(24, 39, 61);
            lblRecValue.Location = new Point(66, 45);
            lblRecValue.Name = "lblRecValue";
            lblRecValue.Size = new Size(40, 46);
            lblRecValue.TabIndex = 0;
            lblRecValue.Text = "1";
            // 
            // lblRecTitle
            // 
            lblRecTitle.AutoSize = true;
            lblRecTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblRecTitle.ForeColor = Color.FromArgb(112, 125, 140);
            lblRecTitle.Location = new Point(68, 20);
            lblRecTitle.Name = "lblRecTitle";
            lblRecTitle.Size = new Size(108, 13);
            lblRecTitle.TabIndex = 1;
            lblRecTitle.Text = "EN RECUPERACIÓN";
            // 
            // lblRecIcon
            // 
            lblRecIcon.AutoSize = true;
            lblRecIcon.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblRecIcon.ForeColor = Color.FromArgb(0, 166, 155);
            lblRecIcon.Location = new Point(16, 19);
            lblRecIcon.Name = "lblRecIcon";
            lblRecIcon.Size = new Size(42, 38);
            lblRecIcon.TabIndex = 2;
            lblRecIcon.Text = "✚";
            // 
            // cardAdop
            // 
            cardAdop.BackColor = Color.White;
            cardAdop.Controls.Add(lblAdopValue);
            cardAdop.Controls.Add(lblAdopTitle);
            cardAdop.Controls.Add(lblAdopIcon);
            cardAdop.Location = new Point(574, 10);
            cardAdop.Name = "cardAdop";
            cardAdop.Size = new Size(260, 112);
            cardAdop.TabIndex = 4;
            cardAdop.Paint += Card_Paint;
            // 
            // lblAdopValue
            // 
            lblAdopValue.AutoSize = true;
            lblAdopValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblAdopValue.ForeColor = Color.FromArgb(24, 39, 61);
            lblAdopValue.Location = new Point(66, 45);
            lblAdopValue.Name = "lblAdopValue";
            lblAdopValue.Size = new Size(40, 46);
            lblAdopValue.TabIndex = 0;
            lblAdopValue.Text = "1";
            // 
            // lblAdopTitle
            // 
            lblAdopTitle.AutoSize = true;
            lblAdopTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblAdopTitle.ForeColor = Color.FromArgb(112, 125, 140);
            lblAdopTitle.Location = new Point(68, 20);
            lblAdopTitle.Name = "lblAdopTitle";
            lblAdopTitle.Size = new Size(73, 13);
            lblAdopTitle.TabIndex = 1;
            lblAdopTitle.Text = "ADOPTADOS";
            // 
            // lblAdopIcon
            // 
            lblAdopIcon.AutoSize = true;
            lblAdopIcon.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblAdopIcon.ForeColor = Color.FromArgb(0, 166, 155);
            lblAdopIcon.Location = new Point(16, 19);
            lblAdopIcon.Name = "lblAdopIcon";
            lblAdopIcon.Size = new Size(43, 38);
            lblAdopIcon.TabIndex = 2;
            lblAdopIcon.Text = "⌂";
            // 
            // cardDisp
            // 
            cardDisp.BackColor = Color.White;
            cardDisp.Controls.Add(lblDispValue);
            cardDisp.Controls.Add(lblDispTitle);
            cardDisp.Controls.Add(lblDispIcon);
            cardDisp.Location = new Point(287, 10);
            cardDisp.Name = "cardDisp";
            cardDisp.Size = new Size(260, 112);
            cardDisp.TabIndex = 5;
            cardDisp.Paint += Card_Paint;
            // 
            // lblDispValue
            // 
            lblDispValue.AutoSize = true;
            lblDispValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblDispValue.ForeColor = Color.FromArgb(24, 39, 61);
            lblDispValue.Location = new Point(66, 45);
            lblDispValue.Name = "lblDispValue";
            lblDispValue.Size = new Size(40, 46);
            lblDispValue.TabIndex = 0;
            lblDispValue.Text = "2";
            // 
            // lblDispTitle
            // 
            lblDispTitle.AutoSize = true;
            lblDispTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDispTitle.ForeColor = Color.FromArgb(112, 125, 140);
            lblDispTitle.Location = new Point(68, 20);
            lblDispTitle.Name = "lblDispTitle";
            lblDispTitle.Size = new Size(76, 13);
            lblDispTitle.TabIndex = 1;
            lblDispTitle.Text = "DISPONIBLES";
            // 
            // lblDispIcon
            // 
            lblDispIcon.AutoSize = true;
            lblDispIcon.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblDispIcon.ForeColor = Color.FromArgb(0, 166, 155);
            lblDispIcon.Location = new Point(16, 19);
            lblDispIcon.Name = "lblDispIcon";
            lblDispIcon.Size = new Size(36, 38);
            lblDispIcon.TabIndex = 2;
            lblDispIcon.Text = "♥";
            // 
            // cardTotal
            // 
            cardTotal.BackColor = Color.White;
            cardTotal.Controls.Add(lblTotalValue);
            cardTotal.Controls.Add(lblTotalTitle);
            cardTotal.Controls.Add(lblTotalIcon);
            cardTotal.Location = new Point(0, 10);
            cardTotal.Name = "cardTotal";
            cardTotal.Size = new Size(260, 112);
            cardTotal.TabIndex = 6;
            cardTotal.Paint += Card_Paint;
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.FromArgb(24, 39, 61);
            lblTotalValue.Location = new Point(66, 45);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(40, 46);
            lblTotalValue.TabIndex = 0;
            lblTotalValue.Text = "4";
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTotalTitle.ForeColor = Color.FromArgb(112, 125, 140);
            lblTotalTitle.Location = new Point(68, 20);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(117, 13);
            lblTotalTitle.TabIndex = 1;
            lblTotalTitle.Text = "TOTAL DE ANIMALES";
            // 
            // lblTotalIcon
            // 
            lblTotalIcon.AutoSize = true;
            lblTotalIcon.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTotalIcon.ForeColor = Color.FromArgb(0, 166, 155);
            lblTotalIcon.Location = new Point(16, 19);
            lblTotalIcon.Name = "lblTotalIcon";
            lblTotalIcon.Size = new Size(56, 38);
            lblTotalIcon.TabIndex = 2;
            lblTotalIcon.Text = "🐾";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.Transparent;
            pnlHeader.Controls.Add(cmbTablaEliminar);
            pnlHeader.Controls.Add(btnEliminar);
            pnlHeader.Controls.Add(btnRegistrarColaborador);
            pnlHeader.Controls.Add(btnAction);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(28, 18);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1123, 90);
            pnlHeader.TabIndex = 0;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(192, 0, 0);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(594, 8);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(190, 40);
            btnEliminar.TabIndex = 0;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Visible = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRegistrarColaborador
            // 
            btnRegistrarColaborador.FlatStyle = FlatStyle.Flat;
            btnRegistrarColaborador.ForeColor = Color.Black;
            btnRegistrarColaborador.Location = new Point(797, 8);
            btnRegistrarColaborador.Name = "btnRegistrarColaborador";
            btnRegistrarColaborador.Size = new Size(122, 40);
            btnRegistrarColaborador.TabIndex = 3;
            btnRegistrarColaborador.Text = "Colaboradores";
            btnRegistrarColaborador.UseVisualStyleBackColor = true;
            btnRegistrarColaborador.Click += btnRegistrarColaborador_Click;
            // 
            // btnAction
            // 
            btnAction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAction.BackColor = Color.FromArgb(0, 166, 155);
            btnAction.Cursor = Cursors.Hand;
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAction.ForeColor = Color.White;
            btnAction.Location = new Point(933, 8);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(190, 40);
            btnAction.TabIndex = 0;
            btnAction.Text = "+ Registrar animal";
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Visible = false;
            btnAction.Click += BtnAction_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(112, 125, 140);
            lblSubtitle.Location = new Point(4, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(303, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Resumen general del albergue y actividad reciente";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(257, 42);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Panel de control";
            // 
            // cmbTablaEliminar
            // 
            cmbTablaEliminar.FormattingEnabled = true;
            cmbTablaEliminar.Location = new Point(409, 16);
            cmbTablaEliminar.Name = "cmbTablaEliminar";
            cmbTablaEliminar.Size = new Size(173, 25);
            cmbTablaEliminar.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(1424, 861);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1120, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PATITAS UNIDAS | Sistema de gestión de albergues";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlHost.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            pnlRecent.ResumeLayout(false);
            pnlRecent.PerformLayout();
            pnlShelters.ResumeLayout(false);
            pnlShelters.PerformLayout();
            cardRec.ResumeLayout(false);
            cardRec.PerformLayout();
            cardAdop.ResumeLayout(false);
            cardAdop.PerformLayout();
            cardDisp.ResumeLayout(false);
            cardDisp.PerformLayout();
            cardTotal.ResumeLayout(false);
            cardTotal.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Label lblBrandSub;
        private Label lblMenuTitle;
        private Button btnDashboard;
        private Button btnAnimales;
        private Button btnAdoptantes;
        private Button btnAdopciones;
        private Button btnSalud;
        private Button btnMedicamentos;
        private Button btnTratamientos;
        private Button btnInventario;
        private Button btnEstadisticas;
        private Label lblFooter;
        private Panel pnlContent;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnAction;
        private Panel pnlHost;
        private Panel pnlDynamic;
        private Panel pnlDashboard;
        private Panel cardTotal;
        private Label lblTotalIcon;
        private Label lblTotalTitle;
        private Label lblTotalValue;
        private Panel cardDisp;
        private Label lblDispIcon;
        private Label lblDispTitle;
        private Label lblDispValue;
        private Panel cardAdop;
        private Label lblAdopIcon;
        private Label lblAdopTitle;
        private Label lblAdopValue;
        private Panel cardRec;
        private Label lblRecIcon;
        private Label lblRecTitle;
        private Label lblRecValue;
        private Panel pnlShelters;
        private Label lblSheltersTitle;
        private Panel pnlSheltersList;
        private Panel pnlRecent;
        private Label lblRecentTitle;
        private Panel pnlRecentList;
        private Panel pnlWelcome;
        private Label lblWelcomeTitle;
        private Label lblWelcomeText;
        private Button btnRegistrarColaborador;
        private Button btnRefugios;
        private Button btnEliminar;
        private ComboBox cmbTablaEliminar;
        private ColorDialog colorDialog1;
    }
}
