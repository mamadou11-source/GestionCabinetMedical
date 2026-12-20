using System;
using System.Drawing;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmLogin : Form
    {
        private TextBox txtUtilisateur;
        private TextBox txtMotDePasse;
        private CheckBox chkAfficherMotDePasse;
        private Button btnConnexion;
        private Label lblMessage;
        private readonly AuthentificationManager _authManager =
    new AuthentificationManager();

        public FrmLogin()
        {
            InitializeComponent();

            ConstruireInterface();
        }

        // Construction de l'interface de connexion.
        private void ConstruireInterface()
        {
            // Paramètres de la fenêtre.
            Text = "Connexion - Cabinet Médical";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            // Panneau principal.
            Panel panneau = new Panel
            {
                Size = new Size(420, 460),
                Location = new Point(225, 55),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            Controls.Add(panneau);

            // Titre.
            Label lblTitre = new Label
            {
                Text = "CABINET MÉDICAL",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 90),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 35),
                Size = new Size(360, 45)
            };

            panneau.Controls.Add(lblTitre);

            // Sous-titre.
            Label lblSousTitre = new Label
            {
                Text = "Connectez-vous à votre espace",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 85),
                Size = new Size(360, 30)
            };

            panneau.Controls.Add(lblSousTitre);

            // Identifiant.
            Label lblUtilisateur = new Label
            {
                Text = "Nom d'utilisateur",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(45, 145),
                Size = new Size(320, 25)
            };

            panneau.Controls.Add(lblUtilisateur);

            txtUtilisateur = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(45, 175),
                Size = new Size(330, 35)
            };

            panneau.Controls.Add(txtUtilisateur);

            // Mot de passe.
            Label lblMotDePasse = new Label
            {
                Text = "Mot de passe",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(45, 230),
                Size = new Size(320, 25)
            };

            panneau.Controls.Add(lblMotDePasse);

            txtMotDePasse = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(45, 260),
                Size = new Size(330, 35),
                UseSystemPasswordChar = true
            };

            panneau.Controls.Add(txtMotDePasse);

            // Afficher ou masquer le mot de passe.
            chkAfficherMotDePasse = new CheckBox
            {
                Text = "Afficher le mot de passe",
                Font = new Font("Segoe UI", 9),
                Location = new Point(45, 305),
                AutoSize = true
            };

            chkAfficherMotDePasse.CheckedChanged += (s, e) =>
            {
                txtMotDePasse.UseSystemPasswordChar =
                    !chkAfficherMotDePasse.Checked;
            };

            panneau.Controls.Add(chkAfficherMotDePasse);

            // Message d'erreur.
            lblMessage = new Label
            {
                Text = "",
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9),
                Location = new Point(45, 340),
                Size = new Size(330, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            panneau.Controls.Add(lblMessage);

            // Bouton de connexion.
            btnConnexion = new Button
            {
                Text = "SE CONNECTER",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(25, 80, 135),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(45, 380),
                Size = new Size(330, 45),
                Cursor = Cursors.Hand
            };

            btnConnexion.FlatAppearance.BorderSize = 0;

            panneau.Controls.Add(btnConnexion);
            // Déclenche la vérification lors du clic.
            btnConnexion.Click += BtnConnexion_Click;

            // Copyright.
            Label lblCopyright = new Label
            {
                Text = "© 2026 Collège LaSalle | Tous droits réservés.",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 530),
                Size = new Size(900, 25)
            };

            Controls.Add(lblCopyright);
        }
        // Événement de chargement du formulaire.
        private void FrmLogin_Load(object sender, EventArgs e)
        {
        }
        // Vérifie les identifiants de connexion.
        // Vérifie les identifiants de connexion.
        private void BtnConnexion_Click(object sender, EventArgs e)
        {
            string nomUtilisateur = txtUtilisateur.Text.Trim();
            string motDePasse = txtMotDePasse.Text;

            // Vérification des champs.
            if (string.IsNullOrWhiteSpace(nomUtilisateur) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            try
            {
                // Vérification des identifiants.
                bool connexionReussie = _authManager.Authentifier(
                    nomUtilisateur,
                    motDePasse,
                    out string role);

                if (connexionReussie)
                {
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Connexion réussie !";

                    MessageBox.Show(
                        $"Bienvenue {nomUtilisateur} !",
                        "Connexion réussie",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Identifiant ou mot de passe incorrect.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Une erreur est survenue : " + ex.Message,
                    "Erreur de connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}