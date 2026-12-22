using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;
using GestionCabinetMedical.BLL;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmRendezVous : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly RendezVousManager _rendezVousManager = new RendezVousManager();

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        // Contrôles du statut
        private Label lblStatut;
        private TextBox txtStatut;

        public FrmRendezVous()
        {
            InitializeComponent();

            // Initialisation de l'interface
            AppliquerDesign();
            ChargerPatients();
            ChargerMedecins();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Planification d'un rendez-vous";
            Size = new Size(850, 750);
            MinimumSize = new Size(750, 700);
            StartPosition = FormStartPosition.CenterParent;

            // Titre
            lblTitre.Text = "PLANIFIER UN RENDEZ-VOUS";
            lblTitre.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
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

            // Labels
            StyliserLabel(lblPatient);
            StyliserLabel(lblMedecin);
            StyliserLabel(lblDateHeure);
            StyliserLabel(lblDuree);
            StyliserLabel(lblMotif);

            lblPatient.Location = new Point(45, 125);
            lblMedecin.Location = new Point(45, 205);
            lblDateHeure.Location = new Point(45, 285);
            lblDuree.Location = new Point(45, 365);
            lblMotif.Location = new Point(45, 445);

            // Listes déroulantes
            StyliserCombo(cmbPatient);
            StyliserCombo(cmbMedecin);

            cmbPatient.Location = new Point(230, 120);
            cmbMedecin.Location = new Point(230, 200);
            cmbPatient.Size = new Size(450, 38);
            cmbMedecin.Size = new Size(450, 38);

            // Date et heure
            dtpDateHeure.Font = new Font("Segoe UI", 10F);
            dtpDateHeure.Location = new Point(230, 280);
            dtpDateHeure.Size = new Size(300, 38);

            // Durée
            nudDuree.Font = new Font("Segoe UI", 11F);
            nudDuree.Location = new Point(230, 360);
            nudDuree.Size = new Size(150, 38);
            nudDuree.BackColor = Color.White;

            // Motif
            txtMotif.Font = new Font("Segoe UI", 10F);
            txtMotif.Location = new Point(230, 440);
            txtMotif.Size = new Size(450, 90);
            txtMotif.Multiline = true;
            txtMotif.ScrollBars = ScrollBars.Vertical;
            txtMotif.BorderStyle = BorderStyle.FixedSingle;

            // Statut automatique et non modifiable
            lblStatut = new Label
            {
                Text = "Statut :",
                Location = new Point(45, 555),
                Size = new Size(150, 30)
            };

            StyliserLabel(lblStatut);

            txtStatut = new TextBox
            {
                Text = "Planifié",
                Location = new Point(230, 550),
                Size = new Size(200, 35),
                ReadOnly = true,
                BackColor = Color.White,
                ForeColor = bleuFonce,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };

            Controls.Add(lblStatut);
            Controls.Add(txtStatut);

            // Bouton enregistrer
            StyliserBouton(btnEnregistrer,
                Color.FromArgb(28, 150, 125), Color.White);

            btnEnregistrer.Text = "Enregistrer le rendez-vous";
            btnEnregistrer.Location = new Point(230, 620);
            btnEnregistrer.Size = new Size(300, 48);

            // Bouton annuler
            StyliserBouton(btnAnnuler,
                Color.FromArgb(190, 55, 65), Color.White);

            btnAnnuler.Location = new Point(550, 620);
            btnAnnuler.Size = new Size(170, 48);

            // Adaptation de la fenêtre
            Resize += (s, e) =>
            {
                lblTitre.Width = ClientSize.Width - 150;
            };
        }

        // Style des labels
        private void StyliserLabel(Label label)
        {
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = bleuFonce;
        }

        // Style des listes déroulantes
        private void StyliserCombo(ComboBox combo)
        {
            combo.Font = new Font("Segoe UI", 10F);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.BackColor = Color.White;
            combo.FlatStyle = FlatStyle.Flat;
        }

        // Style des boutons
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

        // Chargement des patients
        private void ChargerPatients()
        {
            var patients = _patientManager.ObtenirTous();

            cmbPatient.DataSource = patients;
            cmbPatient.DisplayMember = "Nom";
            cmbPatient.ValueMember = "IdPatient";
        }

        // Chargement des médecins
        private void ChargerMedecins()
        {
            var medecins = _medecinManager.ObtenirTous();

            cmbMedecin.DataSource = medecins;
            cmbMedecin.DisplayMember = "Nom";
            cmbMedecin.ValueMember = "IdMedecin";
        }

        private void FrmRendezVous_Load(object sender, EventArgs e)
        {
        }

        // Enregistrement du rendez-vous
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null || cmbMedecin.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un patient et un médecin.");
                return;
            }

            int idPatient = Convert.ToInt32(cmbPatient.SelectedValue);
            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);

            DateTime debut = dtpDateHeure.Value;
            int duree = (int)nudDuree.Value;
            string motif = txtMotif.Text.Trim();

            try
            {
                _rendezVousManager.Planifier(
                    idPatient,
                    idMedecin,
                    debut,
                    duree,
                    motif);

                MessageBox.Show("Rendez-vous planifié avec succès.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Rendez-vous refusé",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Fermeture du formulaire
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblTitre_Click(object sender, EventArgs e)
        {
        }
    }
}