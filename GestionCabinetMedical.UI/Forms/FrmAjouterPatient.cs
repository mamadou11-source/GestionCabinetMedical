using System;
using System.Drawing;
using System.Windows.Forms;
using GestionCabinetMedical.BLL;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmAjouterPatient : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        public FrmAjouterPatient()
        {
            InitializeComponent();
            AppliquerDesign();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Ajouter un patient";
            Size = new Size(750, 650);
            MinimumSize = new Size(680, 580);
            StartPosition = FormStartPosition.CenterParent;

            lblTitre.Text = "NOUVEAU PATIENT";
            lblTitre.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.BackColor = bleuFonce;
            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblTitre.Location = new Point(0, 0);
            lblTitre.Size = new Size(ClientSize.Width, 85);
            lblTitre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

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

            dtpDateNaissance.Font = new Font("Segoe UI", 10F);
            dtpDateNaissance.Location = new Point(255, 260);
            dtpDateNaissance.Size = new Size(250, 35);

            StyliserBouton(btnEnregistrer,
                Color.FromArgb(28, 150, 125), Color.White);

            btnEnregistrer.Location = new Point(230, 485);
            btnEnregistrer.Size = new Size(190, 48);

            StyliserBouton(btnAnnuler,
                Color.FromArgb(190, 55, 65), Color.White);

            btnAnnuler.Location = new Point(440, 485);
            btnAnnuler.Size = new Size(190, 48);

            Resize += (s, e) =>
            {
                lblTitre.Width = ClientSize.Width;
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

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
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

            Patient patient = new Patient
            {
                Nom = txtNom.Text.Trim(),
                Prenom = txtPrenom.Text.Trim(),
                DateNaissance = dtpDateNaissance.Value.Date,
                Telephone = string.IsNullOrWhiteSpace(txtTelephone.Text)
                    ? null : txtTelephone.Text.Trim(),
                Courriel = string.IsNullOrWhiteSpace(txtCourriel.Text)
                    ? null : txtCourriel.Text.Trim()
            };

            _patientManager.Ajouter(patient);

            MessageBox.Show("Patient ajouté avec succès.");

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}