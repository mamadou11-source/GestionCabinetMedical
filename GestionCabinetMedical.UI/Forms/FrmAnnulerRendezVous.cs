using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmAnnulerRendezVous : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly RendezVousManager _rendezVousManager = new RendezVousManager();

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        public FrmAnnulerRendezVous()
        {
            InitializeComponent();
            AppliquerDesign();
            ChargerMedecins();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Annulation des rendez-vous";
            Size = new Size(1100, 680);
            MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterParent;

            // Titre
            lblTitre.Text = "ANNULER UN RENDEZ-VOUS";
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
            lblMedecin.Location = new Point(35, 120);

            cmbMedecin.Font = new Font("Segoe UI", 10F);
            cmbMedecin.Location = new Point(35, 150);
            cmbMedecin.Size = new Size(270, 38);
            cmbMedecin.FlatStyle = FlatStyle.Flat;

            // Date
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.ForeColor = bleuFonce;
            lblDate.Location = new Point(350, 120);

            dtpDate.Font = new Font("Segoe UI", 10F);
            dtpDate.Location = new Point(350, 150);
            dtpDate.Size = new Size(250, 35);

            // Tableau
            dgvRendezVous.Location = new Point(35, 220);
            dgvRendezVous.Size = new Size(ClientSize.Width - 70, 300);
            dgvRendezVous.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                  AnchorStyles.Left | AnchorStyles.Right;

            dgvRendezVous.BackgroundColor = Color.White;
            dgvRendezVous.BorderStyle = BorderStyle.None;
            dgvRendezVous.EnableHeadersVisualStyles = false;

            dgvRendezVous.ColumnHeadersDefaultCellStyle.BackColor = bleuFonce;
            dgvRendezVous.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRendezVous.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvRendezVous.ColumnHeadersHeight = 45;

            dgvRendezVous.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvRendezVous.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvRendezVous.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 250);
            dgvRendezVous.DefaultCellStyle.SelectionForeColor = bleuFonce;

            dgvRendezVous.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 250);

            dgvRendezVous.RowTemplate.Height = 38;
            dgvRendezVous.GridColor = Color.FromArgb(225, 230, 238);

            // Bouton rechercher
            StyliserBouton(btnRechercher, bleu, Color.White);
            btnRechercher.Text = "Afficher les rendez-vous";
            btnRechercher.Location = new Point(35, 550);
            btnRechercher.Size = new Size(260, 50);

            // Bouton annuler
            StyliserBouton(btnAnnulerRendezVous,
                Color.FromArgb(190, 55, 65), Color.White);
            btnAnnulerRendezVous.Text = "Annuler le rendez-vous";
            btnAnnulerRendezVous.Location = new Point(315, 550);
            btnAnnulerRendezVous.Size = new Size(270, 50);

            // Adaptation à la taille de la fenêtre
            Resize += (s, e) =>
            {
                lblTitre.Width = ClientSize.Width - 150;
                dgvRendezVous.Width = ClientSize.Width - 70;
                dgvRendezVous.Height = ClientSize.Height - 300;
            };
        }

        private void StyliserBouton(Button bouton, Color couleur, Color texte)
        {
            bouton.BackColor = couleur;
            bouton.ForeColor = texte;
            bouton.FlatStyle = FlatStyle.Flat;
            bouton.FlatAppearance.BorderSize = 0;
            bouton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            bouton.Cursor = Cursors.Hand;
            bouton.UseVisualStyleBackColor = false;
        }

        private void ChargerMedecins()
        {
            var medecins = _medecinManager.ObtenirTous();

            cmbMedecin.DataSource = medecins;
            cmbMedecin.DisplayMember = "Nom";
            cmbMedecin.ValueMember = "IdMedecin";
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            dgvRendezVous.DataSource = _rendezVousManager.ObtenirAgenda(
                idMedecin, date);
        }

        private void btnAnnulerRendezVous_Click(object sender, EventArgs e)
        {
            if (dgvRendezVous.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un rendez-vous.");
                return;
            }

            RendezVous rendezVous =
                (RendezVous)dgvRendezVous.SelectedRows[0].DataBoundItem;

            if (rendezVous.Statut != "Planifie")
            {
                MessageBox.Show("Ce rendez-vous ne peut plus être annulé.");
                return;
            }

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment annuler ce rendez-vous ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                _rendezVousManager.Annuler(rendezVous.IdRendezVous);

                MessageBox.Show("Rendez-vous annulé avec succès.");

                btnRechercher_Click(sender, e);
            }
        }
    }
}