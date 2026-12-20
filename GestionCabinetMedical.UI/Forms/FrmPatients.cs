using GestionCabinetMedical.BLL.Managers;
using GestionCabinetMedical.BLL.Models;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmPatients : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        public FrmPatients()
        {
            InitializeComponent();
            AppliquerDesign();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            ForeColor = Color.FromArgb(45, 55, 72);
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Gestion des patients";
            Size = new Size(1100, 680);
            MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;

            // Bandeau du titre : espace réservé au logo à gauche
            lblTitre.Text = "GESTION DES PATIENTS";
            lblTitre.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.BackColor = bleuFonce;
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            lblTitre.Location = new Point(150, 0);
            lblTitre.Size = new Size(ClientSize.Width - 150, 85);
            lblTitre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Logo du cabinet médical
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

            // Recherche
            lblRecherche.Text = "Rechercher un patient par nom";
            lblRecherche.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRecherche.ForeColor = bleuFonce;
            lblRecherche.Location = new Point(35, 115);

            txtRecherche.Font = new Font("Segoe UI", 11F);
            txtRecherche.Location = new Point(35, 145);
            txtRecherche.Size = new Size(300, 35);

            StyliserBouton(btnRechercher, bleu, Color.White);
            btnRechercher.Location = new Point(350, 143);
            btnRechercher.Size = new Size(140, 40);
            btnRechercher.Text = "Rechercher";

            // Tableau des patients
            dgvPatients.Location = new Point(35, 205);
            dgvPatients.Size = new Size(ClientSize.Width - 70, 320);
            dgvPatients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                AnchorStyles.Left | AnchorStyles.Right;

            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.BorderStyle = BorderStyle.None;
            dgvPatients.EnableHeadersVisualStyles = false;
            dgvPatients.ColumnHeadersDefaultCellStyle.BackColor = bleuFonce;
            dgvPatients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPatients.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvPatients.ColumnHeadersHeight = 45;
            dgvPatients.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvPatients.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvPatients.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 250);
            dgvPatients.DefaultCellStyle.SelectionForeColor = bleuFonce;
            dgvPatients.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 250);
            dgvPatients.RowTemplate.Height = 38;
            dgvPatients.GridColor = Color.FromArgb(225, 230, 238);

            // Boutons
            StyliserBouton(btnAjouter, Color.FromArgb(28, 150, 125), Color.White);
            StyliserBouton(btnModifier, bleu, Color.White);
            StyliserBouton(btnSupprimer, Color.FromArgb(190, 55, 65), Color.White);
            StyliserBouton(btnActualiser, Color.FromArgb(90, 105, 125), Color.White);
            StyliserBouton(btnQuitter, bleuFonce, Color.White);

            btnAjouter.Location = new Point(35, 550);
            btnModifier.Location = new Point(165, 550);
            btnSupprimer.Location = new Point(295, 550);
            btnActualiser.Location = new Point(425, 550);

            btnAjouter.Size = new Size(115, 42);
            btnModifier.Size = new Size(115, 42);
            btnSupprimer.Size = new Size(115, 42);
            btnActualiser.Size = new Size(115, 42);

            btnQuitter.Size = new Size(130, 42);
            btnQuitter.Location = new Point(ClientSize.Width - 165, 550);
            btnQuitter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            Resize += (s, e) =>
            {
                lblTitre.Width = ClientSize.Width - 150;
                dgvPatients.Width = ClientSize.Width - 70;
                dgvPatients.Height = ClientSize.Height - 285;
                btnQuitter.Location = new Point(ClientSize.Width - 165, 550);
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

        private void ChargerPatients()
        {
            dgvPatients.DataSource = _patientManager.ObtenirTous();
        }

        private void FrmPatients_Load(object sender, EventArgs e)
        {
            ChargerPatients();
        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string nom = txtRecherche.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                ChargerPatients();
                return;
            }

            dgvPatients.DataSource = _patientManager.RechercherParNom(nom);
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            FrmAjouterPatient frm = new FrmAjouterPatient();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                ChargerPatients();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un patient.");
                return;
            }

            Patient patient = (Patient)dgvPatients.SelectedRows[0].DataBoundItem;

            FrmModifierPatient frm = new FrmModifierPatient(patient);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                ChargerPatients();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un patient.");
                return;
            }

            int idPatient = Convert.ToInt32(
                dgvPatients.SelectedRows[0].Cells["IdPatient"].Value);

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce patient ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                _patientManager.Supprimer(idPatient);
                MessageBox.Show("Patient supprimé avec succès.");
                ChargerPatients();
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            ChargerPatients();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}