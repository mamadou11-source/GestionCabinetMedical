using System;
using System.Drawing;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmInitialisation : Form
    {
        private readonly AuthentificationManager _authManager =
            new AuthentificationManager();

        private TextBox txtMotDePasseAdmin;
        private TextBox txtConfirmationAdmin;
        private TextBox txtMotDePasseProfesseur;
        private TextBox txtConfirmationProfesseur;
        private Button btnCreerComptes;
        private Label lblMessage;

        public FrmInitialisation()
        {
            InitializeComponent();
            ConstruireInterface();
        }

        // Construction de l'interface.
        private void ConstruireInterface()
        {
            Text = "Initialisation des comptes";
            Size = new Size(650, 650);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitre = new Label
            {
                Text = "INITIALISATION DES COMPTES",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 90),
                Location = new Point(70, 30),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(lblTitre);

            Label lblAdmin = new Label
            {
                Text = "COMPTE ADMINISTRATEUR",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 80, 135),
                Location = new Point(65, 100),
                Size = new Size(500, 30)
            };

            Controls.Add(lblAdmin);

            AjouterChamp("Mot de passe administrateur",
                ref txtMotDePasseAdmin, 145);

            AjouterChamp("Confirmer le mot de passe",
                ref txtConfirmationAdmin, 215);

            Label lblProfesseur = new Label
            {
                Text = "COMPTE PROFESSEUR",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 80, 135),
                Location = new Point(65, 300),
                Size = new Size(500, 30)
            };

            Controls.Add(lblProfesseur);

            AjouterChamp("Mot de passe professeur",
                ref txtMotDePasseProfesseur, 345);

            AjouterChamp("Confirmer le mot de passe",
                ref txtConfirmationProfesseur, 415);

            lblMessage = new Label
            {
                Location = new Point(65, 485),
                Size = new Size(500, 30),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9)
            };

            Controls.Add(lblMessage);

            btnCreerComptes = new Button
            {
                Text = "CRÉER LES DEUX COMPTES",
                Location = new Point(150, 535),
                Size = new Size(350, 45),
                BackColor = Color.FromArgb(25, 80, 135),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnCreerComptes.FlatAppearance.BorderSize = 0;
            btnCreerComptes.Click += BtnCreerComptes_Click;

            Controls.Add(btnCreerComptes);
        }

        // Ajoute un champ de mot de passe.
        private void AjouterChamp(
            string titre,
            ref TextBox textBox,
            int positionY)
        {
            Label label = new Label
            {
                Text = titre,
                Location = new Point(65, positionY),
                Size = new Size(500, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Controls.Add(label);

            textBox = new TextBox
            {
                Location = new Point(65, positionY + 27),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 11),
                UseSystemPasswordChar = true
            };

            Controls.Add(textBox);
        }

        // Vérifie les informations et crée les comptes.
        private void BtnCreerComptes_Click(object sender, EventArgs e)
        {
            string admin = txtMotDePasseAdmin.Text;
            string confirmationAdmin = txtConfirmationAdmin.Text;

            string professeur = txtMotDePasseProfesseur.Text;
            string confirmationProfesseur =
                txtConfirmationProfesseur.Text;

            if (string.IsNullOrWhiteSpace(admin) ||
                string.IsNullOrWhiteSpace(professeur) ||
                string.IsNullOrWhiteSpace(confirmationAdmin) ||
                string.IsNullOrWhiteSpace(confirmationProfesseur))
            {
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            if (admin.Length < 12 || professeur.Length < 12)
            {
                lblMessage.Text =
                    "Chaque mot de passe doit contenir au moins 12 caractères.";
                return;
            }

            if (admin != confirmationAdmin ||
                professeur != confirmationProfesseur)
            {
                lblMessage.Text =
                    "Les mots de passe et leurs confirmations ne correspondent pas.";
                return;
            }

            try
            {
                _authManager.CreerUtilisateur(
                    "admin", admin, "Administrateur");

                _authManager.CreerUtilisateur(
                    "mourad", professeur, "Professeur");

                MessageBox.Show(
                    "Les deux comptes ont été créés avec succès.",
                    "Initialisation terminée",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la création des comptes : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Événement de chargement du formulaire.
        private void FrmInitialisation_Load(object sender, EventArgs e)
        {
        }
    }
}