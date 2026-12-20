using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmModifierPatient : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();
        private readonly Patient _patient;

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        public FrmModifierPatient()
        {
            InitializeComponent();
            _patient = new Patient();
            AppliquerDesign();
        }

        public FrmModifierPatient(Patient patient)
        {
            InitializeComponent();

            _patient = patient;

            txtNom.Text = patient.Nom;
            txtPrenom.Text = patient.Prenom;
            dtpDateNaissance.Value = patient.DateNaissance;
            txtTelephone.Text = patient.Telephone;
            txtCourriel.Text = patient.Courriel;

            AppliquerDesign();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Modifier un patient";
            Size = new Size(750, 650);
            MinimumSize = new Size(680, 580);
            StartPosition = FormStartPosition.CenterParent;

            // Titre
            lblTitre.Text = "MODIFIER UN PATIENT";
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
            StyliserLabel(lblNom);
            StyliserLabel(lblPrenom);
            StyliserLabel(lblDateNaissance);
            StyliserLabel(lblTelephone);
            StyliserLabel(lblCourriel);

            lblNom.Location = new Point(45, 125);
            lblPrenom.Location = new Point(45, 195);
            lblDateNaissance.Location = new Point(45, 265);
            lblTelephone.Location = new Point(45, 335);
            lblCourriel.Location = new Point(45, 405);

            // Champs texte
            StyliserChamp(txtNom);
            StyliserChamp(txtPrenom);
            StyliserChamp(txtTelephone);
            StyliserChamp(txtCourriel);

            txtNom.Location = new Point(230, 120);
            txtPrenom.Location = new Point(230, 190);
            txtTelephone.Location = new Point(230, 330);
            txtCourriel.Location = new Point(230, 400);

            txtNom.Size = new Size(400, 35);
            txtPrenom.Size = new Size(400, 35);
            txtTelephone.Size = new Size(400, 35);
            txtCourriel.Size = new Size(400, 35);

            // Date de naissance
            dtpDateNaissance.Font = new Font("Segoe UI", 10F);
            dtpDateNaissance.Location = new Point(255, 260);
            dtpDateNaissance.Size = new Size(250, 35);

            // Bouton enregistrer
            StyliserBouton(btnEnregistrer,
                Color.FromArgb(28, 150, 125), Color.White);

            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.Location = new Point(230, 485);
            btnEnregistrer.Size = new Size(190, 48);

            // Bouton annuler
            StyliserBouton(btnAnnuler,
                Color.FromArgb(190, 55, 65), Color.White);

            btnAnnuler.Location = new Point(440, 485);
            btnAnnuler.Size = new Size(190, 48);

            // Adaptation à la taille de la fenêtre
            Resize += (s, e) =>
            {
                lblTitre.Width = ClientSize.Width - 150;
            };
        }

        private void StyliserLabel(Label label)
        {
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = bleuFonce;
        }

        private void StyliserChamp(TextBox champ)
        {
            champ.Font = new Font("Segoe UI", 10F);
            champ.BorderStyle = BorderStyle.FixedSingle;
            champ.BackColor = Color.White;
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

        private void FrmModifierPatient_Load(object sender, EventArgs e)
        {
        }

        private void lblTitre_Click(object sender, EventArgs e)
        {
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Veuillez remplir le nom et le prénom.");
                return;
            }

            _patient.Nom = txtNom.Text.Trim();
            _patient.Prenom = txtPrenom.Text.Trim();
            _patient.DateNaissance = dtpDateNaissance.Value.Date;
            _patient.Telephone = string.IsNullOrWhiteSpace(txtTelephone.Text)
                ? null : txtTelephone.Text.Trim();
            _patient.Courriel = string.IsNullOrWhiteSpace(txtCourriel.Text)
                ? null : txtCourriel.Text.Trim();

            _patientManager.Modifier(_patient);

            MessageBox.Show("Patient modifié avec succès.");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}