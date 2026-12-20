using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmAgenda : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly RendezVousManager _rendezVousManager = new RendezVousManager();

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        public FrmAgenda()
        {
            InitializeComponent();
            AppliquerDesign();
            ChargerMedecins();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Agenda des rendez-vous";
            Size = new Size(1150, 720);
            MinimumSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;

            // Titre
            lblTitre.Text = "AGENDA DES RENDEZ-VOUS";
            lblTitre.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.BackColor = bleuFonce;
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            lblTitre.Location = new Point(150, 0);
            lblTitre.Size = new Size(ClientSize.Width - 150, 85);
            lblTitre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Logo
            PictureBox logo = new PictureBox
            {
                Location = new Point(15, 5),
                Size = new Size(135, 75),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            string cheminLogo = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Image",
                "logo.png");

            if (File.Exists(cheminLogo))
            {
                using (Image image = Image.FromFile(cheminLogo))
                {
                    logo.Image = new Bitmap(image);
                }
            }

            Controls.Add(logo);
            logo.BringToFront();

            // Médecin
            lblMedecin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMedecin.ForeColor = bleuFonce;
            lblMedecin.Location = new Point(35, 115);

            cmbMedecin.Font = new Font("Segoe UI", 10F);
            cmbMedecin.Location = new Point(35, 145);
            cmbMedecin.Size = new Size(260, 35);

            // Date
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.ForeColor = bleuFonce;
            lblDate.Location = new Point(330, 115);

            dtpDate.Font = new Font("Segoe UI", 10F);
            dtpDate.Location = new Point(330, 145);
            dtpDate.Size = new Size(230, 35);

            // Bouton rechercher
            StyliserBouton(btnRechercher, bleu, Color.White);
            btnRechercher.Text = "Afficher l'agenda";
            btnRechercher.Location = new Point(590, 143);
            btnRechercher.Size = new Size(155, 42);

            // Bouton créneaux libres
            StyliserBouton(btnCreneauxLibres,
                Color.FromArgb(28, 150, 125), Color.White);
            btnCreneauxLibres.Location = new Point(35, 200);
            btnCreneauxLibres.Size = new Size(210, 42);

            // Bouton export CSV
            StyliserBouton(btnExporterCSV,
                Color.FromArgb(125, 90, 190), Color.White);
            btnExporterCSV.Location = new Point(265, 200);
            btnExporterCSV.Size = new Size(175, 42);

            // Tableau
            dgvAgenda.Location = new Point(35, 270);
            dgvAgenda.Size = new Size(ClientSize.Width - 70, 330);
            dgvAgenda.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                               AnchorStyles.Left | AnchorStyles.Right;

            dgvAgenda.BackgroundColor = Color.White;
            dgvAgenda.BorderStyle = BorderStyle.None;
            dgvAgenda.EnableHeadersVisualStyles = false;
            dgvAgenda.ColumnHeadersDefaultCellStyle.BackColor = bleuFonce;
            dgvAgenda.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAgenda.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvAgenda.ColumnHeadersHeight = 45;

            dgvAgenda.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvAgenda.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvAgenda.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 250);
            dgvAgenda.DefaultCellStyle.SelectionForeColor = bleuFonce;

            dgvAgenda.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 250);

            dgvAgenda.RowTemplate.Height = 38;
            dgvAgenda.GridColor = Color.FromArgb(225, 230, 238);

            // Bouton quitter
            StyliserBouton(btnQuitter, bleuFonce, Color.White);
            btnQuitter.Size = new Size(130, 42);
            btnQuitter.Location = new Point(ClientSize.Width - 165, 625);
            btnQuitter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // Adaptation à la taille de la fenêtre
            Resize += (s, e) =>
            {
                lblTitre.Width = ClientSize.Width - 150;
                dgvAgenda.Width = ClientSize.Width - 70;
                dgvAgenda.Height = ClientSize.Height - 350;

                btnQuitter.Location = new Point(
                    ClientSize.Width - 165,
                    ClientSize.Height - 65);
            };
        }

        private void StyliserBouton(Button bouton, Color couleur, Color texte)
        {
            bouton.BackColor = couleur;
            bouton.ForeColor = texte;
            bouton.FlatStyle = FlatStyle.Flat;
            bouton.FlatAppearance.BorderSize = 0;
            bouton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            bouton.Cursor = Cursors.Hand;
            bouton.UseVisualStyleBackColor = false;
        }

        private void ChargerMedecins()
        {
            var medecins = _medecinManager.ObtenirTous();

            medecins.Insert(0, new Medecin
            {
                IdMedecin = 0,
                Nom = "-- Sélectionner un médecin --",
                Prenom = "",
                Specialite = ""
            });

            foreach (var medecin in medecins)
            {
                if (medecin.IdMedecin != 0)
                {
                    medecin.Nom = medecin.Prenom + " " + medecin.Nom;
                }
            }

            cmbMedecin.DataSource = medecins;
            cmbMedecin.DisplayMember = "Nom";
            cmbMedecin.ValueMember = "IdMedecin";
            cmbMedecin.SelectedIndex = 0;
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedValue == null ||
                Convert.ToInt32(cmbMedecin.SelectedValue) == 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            dgvAgenda.DataSource = _rendezVousManager.ObtenirAgendaPlanifie(
                idMedecin, date);
        }

        private void btnCreneauxLibres_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedValue == null ||
                Convert.ToInt32(cmbMedecin.SelectedValue) == 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            var creneaux = _rendezVousManager.CreneauxLibres(
                idMedecin, date, 30);

            if (creneaux.Count == 0)
            {
                MessageBox.Show("Aucun créneau libre pour cette journée.");
                return;
            }

            dgvAgenda.DataSource = creneaux.Select(c => new
            {
                Date = c.ToString("dd/MM/yyyy"),
                HeureDisponible = c.ToString("HH:mm")
            }).ToList();
        }

        private void btnExporterCSV_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedValue == null ||
                Convert.ToInt32(cmbMedecin.SelectedValue) == 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            using (SaveFileDialog dialogue = new SaveFileDialog())
            {
                dialogue.Filter = "Fichier CSV (*.csv)|*.csv";
                dialogue.FileName = "Agenda_" + date.ToString("yyyyMMdd") + ".csv";

                if (dialogue.ShowDialog() == DialogResult.OK)
                {
                    _rendezVousManager.ExporterAgendaCSV(
                        idMedecin, date, dialogue.FileName);

                    MessageBox.Show("Agenda exporté avec succès.");
                }
            }
        }

        private void FrmAgenda_Load(object sender, EventArgs e)
        {
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}