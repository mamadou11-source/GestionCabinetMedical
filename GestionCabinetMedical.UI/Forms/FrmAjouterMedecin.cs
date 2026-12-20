using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmAjouterMedecin : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        public FrmAjouterMedecin()
        {
            InitializeComponent();
            AppliquerDesign();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Ajouter un médecin";
            Size = new Size(750, 520);
            MinimumSize = new Size(650, 450);
            StartPosition = FormStartPosition.CenterParent;

            // Titre
            lblTitre.Text = "AJOUTER UN MÉDECIN";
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
            StyliserLabel(lblSpecialite);

            lblNom.Location = new Point(45, 145);
            lblPrenom.Location = new Point(45, 225);
            lblSpecialite.Location = new Point(45, 305);

            // Champs
            StyliserChamp(txtNom);
            StyliserChamp(txtPrenom);
            StyliserChamp(txtSpecialite);

            txtNom.Location = new Point(230, 140);
            txtPrenom.Location = new Point(230, 220);
            txtSpecialite.Location = new Point(230, 300);

            txtNom.Size = new Size(400, 35);
            txtPrenom.Size = new Size(400, 35);
            txtSpecialite.Size = new Size(400, 35);

            // Bouton enregistrer
            StyliserBouton(btnEnregistrer,
                Color.FromArgb(28, 150, 125), Color.White);

            btnEnregistrer.Location = new Point(230, 390);
            btnEnregistrer.Size = new Size(190, 48);
            btnEnregistrer.Text = "Enregistrer";

            // Bouton annuler
            StyliserBouton(btnAnnuler,
                Color.FromArgb(190, 55, 65), Color.White);

            btnAnnuler.Location = new Point(440, 390);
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

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtSpecialite.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            Medecin medecin = new Medecin
            {
                Nom = txtNom.Text.Trim(),
                Prenom = txtPrenom.Text.Trim(),
                Specialite = txtSpecialite.Text.Trim()
            };

            _medecinManager.Ajouter(medecin);

            MessageBox.Show("Médecin ajouté avec succès.");

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}