using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GestionCabinetMedical.UI.Forms;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI
{
    public partial class FrmMain : Form
    {
        // Couleurs principales utilisées dans le tableau de bord.
        private readonly Color bleuFonce = Color.FromArgb(20, 35, 60);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        // Managers utilisés pour récupérer les statistiques depuis la base de données.
        private readonly PatientManager patientManager = new PatientManager();
        private readonly MedecinManager medecinManager = new MedecinManager();
        private readonly RendezVousManager rendezVousManager = new RendezVousManager();
        // Indique si l'utilisateur souhaite se déconnecter.
        public bool DeconnexionDemandee { get; private set; } = false;

        // Contrôles de la date et de l'heure.
        private Label? lblDateHeure;
        private System.Windows.Forms.Timer? timerHorloge;

        // Labels affichant les valeurs des quatre statistiques.
        private Label? lblNombrePatients;
        private Label? lblNombreMedecins;
        private Label? lblRendezVousAujourdhui;
        private Label? lblRendezVousAnnules;

        // Cartes statistiques, conservées pour adapter leur largeur au redimensionnement.
        private Panel? cartePatients;
        private Panel? carteMedecins;
        private Panel? carteRendezVous;
        private Panel? carteAnnulations;

        public FrmMain()
        {
            InitializeComponent();
            ConstruireInterface();
        }

        // Construit l'ensemble de l'interface du tableau de bord.
        private void ConstruireInterface()
        {
            Text = "Cabinet Médical | Tableau de bord";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 700);
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            MaximizeBox = true;
            MinimizeBox = true;

            // Masque les anciens contrôles du Designer qui ne sont plus utilisés ici.
            menuStrip1.Visible = false;
            lblTitre.Visible = false;
            lblSousTitre.Visible = false;

            // ---------------------------------------------------------
            // BARRE LATÉRALE
            // ---------------------------------------------------------
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 275,
                BackColor = bleuFonce
            };

            Controls.Add(sidebar);
            sidebar.BringToFront();

            // Affiche le logo du cabinet si le fichier est présent.
            PictureBox logo = new PictureBox
            {
                Location = new Point(45, 25),
                Size = new Size(155, 95),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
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

            sidebar.Controls.Add(logo);

            // Nom du cabinet sous le logo.
            Label lblNomCabinet = new Label
            {
                Text = "CABINET MÉDICAL",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 135),
                Size = new Size(225, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };

            sidebar.Controls.Add(lblNomCabinet);

            Label lblNavigation = new Label
            {
                Text = "NAVIGATION",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(145, 165, 190),
                Location = new Point(25, 205),
                Size = new Size(190, 25)
            };

            sidebar.Controls.Add(lblNavigation);

            // Boutons permettant d'ouvrir les différents modules.
            AjouterBoutonMenu(sidebar, "⌂   Tableau de bord", 245,
                () => { });

            AjouterBoutonMenu(sidebar, "♙   Patients", 300,
                () => OuvrirFormulaire(new FrmPatients()));

            AjouterBoutonMenu(sidebar, "✚   Médecins", 355,
                () => OuvrirFormulaire(new FrmMedecins()));

            AjouterBoutonMenu(sidebar, "▦   Agenda", 410,
                () => OuvrirFormulaire(new FrmAgenda()));

            AjouterBoutonMenu(sidebar, "◷   Rendez-vous", 465,
                () => OuvrirFormulaire(new FrmRendezVous()));

            AjouterBoutonMenu(sidebar, "✖   Annuler un RDV", 520,
                () => OuvrirFormulaire(new FrmAnnulerRendezVous()));

            // Séparateur au-dessus du bouton Quitter.
            Panel ligne = new Panel
            {
                Location = new Point(20, 590),
                Size = new Size(205, 1),
                BackColor = Color.FromArgb(65, 85, 110)
            };

            sidebar.Controls.Add(ligne);

            Button btnQuitterMenu = new Button
            {
                Text = "⏻   Quitter l'application",
                Location = new Point(15, 610),
                Size = new Size(215, 48),
                BackColor = Color.FromArgb(190, 55, 65),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnQuitterMenu.FlatAppearance.BorderSize = 0;
            btnQuitterMenu.Click += (s, e) => Close();
            sidebar.Controls.Add(btnQuitterMenu);
            // Bouton de déconnexion.
            Button btnDeconnexion = new Button
            {
                Text = "↪   Déconnexion",
                Location = new Point(15, 665),
                Size = new Size(215, 45),
                BackColor = Color.FromArgb(45, 115, 190),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnDeconnexion.FlatAppearance.BorderSize = 0;

            btnDeconnexion.Click += (s, e) =>
            {
                DialogResult resultat = MessageBox.Show(
                    "Voulez-vous vraiment vous déconnecter ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultat == DialogResult.Yes)
                {
                    DeconnexionDemandee = true;
                    Close();
                }
            };

            sidebar.Controls.Add(btnDeconnexion);

            // ---------------------------------------------------------
            // ZONE PRINCIPALE
            // ---------------------------------------------------------
            Panel contenu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = fond,
                Padding = new Padding(30, 25, 30, 20)
            };

            Controls.Add(contenu);
            contenu.BringToFront();

            // Titre principal.
            Label titre = new Label
            {
                Text = "Tableau de bord",
                Font = new Font("Segoe UI", 25F, FontStyle.Bold),
                ForeColor = bleuFonce,
                Location = new Point(30, 25),
                Size = new Size(500, 55)
            };

            contenu.Controls.Add(titre);

            Label sousTitre = new Label
            {
                Text = "Bienvenue dans votre espace de gestion médicale.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(110, 120, 135),
                Location = new Point(33, 82),
                Size = new Size(550, 28)
            };

            contenu.Controls.Add(sousTitre);

            // Date et heure mises à jour chaque seconde.
            lblDateHeure = new Label
            {
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = bleu,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(350, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            lblDateHeure.Location = new Point(
                contenu.ClientSize.Width - 380, 35);

            contenu.Controls.Add(lblDateHeure);

            timerHorloge = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };

            timerHorloge.Tick += (s, e) =>
            {
                if (lblDateHeure != null)
                {
                    lblDateHeure.Text = DateTime.Now.ToString(
                        "dddd dd MMMM yyyy | HH:mm:ss");
                }
            };

            timerHorloge.Start();

            lblDateHeure.Text = DateTime.Now.ToString(
                "dddd dd MMMM yyyy | HH:mm:ss");

            // Ligne de séparation sous l'en-tête.
            Panel separation = new Panel
            {
                Location = new Point(30, 130),
                Size = new Size(contenu.ClientSize.Width - 60, 2),
                BackColor = Color.FromArgb(220, 226, 235),
                Anchor = AnchorStyles.Top | AnchorStyles.Left |
                         AnchorStyles.Right
            };

            contenu.Controls.Add(separation);

            // ---------------------------------------------------------
            // CARTES DES STATISTIQUES
            // ---------------------------------------------------------
            // Chaque carte affiche une valeur récupérée depuis la base de données.
            cartePatients = CreerCarteStatistique(
                "PATIENTS",
                "0",
                Color.FromArgb(45, 115, 190),
                out lblNombrePatients);

            carteMedecins = CreerCarteStatistique(
                "MÉDECINS",
                "0",
                Color.FromArgb(28, 150, 125),
                out lblNombreMedecins);

            carteRendezVous = CreerCarteStatistique(
                "RDV AUJOURD'HUI",
                "0",
                Color.FromArgb(125, 90, 190),
                out lblRendezVousAujourdhui);

            carteAnnulations = CreerCarteStatistique(
                "RDV ANNULÉS",
                "0",
                Color.FromArgb(190, 85, 75),
                out lblRendezVousAnnules);

            contenu.Controls.Add(cartePatients);
            contenu.Controls.Add(carteMedecins);
            contenu.Controls.Add(carteRendezVous);
            contenu.Controls.Add(carteAnnulations);

            // Positionne les quatre cartes sur une même ligne.
            PositionnerCartesStatistiques(contenu);

            // Charge les valeurs réelles depuis la base de données.
            ChargerStatistiques();

            // ---------------------------------------------------------
            // ACTIONS RAPIDES
            // ---------------------------------------------------------
            Label lblActions = new Label
            {
                Text = "ACTIONS RAPIDES",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = bleuFonce,
                Location = new Point(35, 280),
                Size = new Size(400, 40)
            };

            contenu.Controls.Add(lblActions);

            Label lblDescription = new Label
            {
                Text = "Accédez rapidement aux principales opérations du cabinet.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(110, 120, 135),
                Location = new Point(38, 320),
                Size = new Size(650, 30)
            };

            contenu.Controls.Add(lblDescription);

            // Animation ECG affichée dans la partie droite du tableau de bord.
            AnimationECG animation = new AnimationECG
            {
                Location = new Point(480, 350),
                Size = new Size(650, 350),
                Anchor = AnchorStyles.Top | AnchorStyles.Left |
                         AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = fond
            };

            contenu.Controls.Add(animation);
            animation.SendToBack();

            // Bouton d'accès rapide à l'ajout d'un patient.
            Button btnAjouterPatient = CreerBoutonAction(
                "＋",
                "Ajouter un patient",
                "Créer un nouveau dossier patient",
                Color.FromArgb(45, 115, 190));

            btnAjouterPatient.Location = new Point(35, 365);
            btnAjouterPatient.Click += (s, e) =>
                OuvrirFormulaire(new FrmAjouterPatient());

            contenu.Controls.Add(btnAjouterPatient);

            // Bouton d'accès rapide à l'ajout d'un médecin.
            Button btnAjouterMedecin = CreerBoutonAction(
                "＋",
                "Ajouter un médecin",
                "Enregistrer un nouveau médecin",
                Color.FromArgb(28, 150, 125));

            btnAjouterMedecin.Location = new Point(35, 470);
            btnAjouterMedecin.Click += (s, e) =>
                OuvrirFormulaire(new FrmAjouterMedecin());

            contenu.Controls.Add(btnAjouterMedecin);

            // Bouton d'accès rapide à la planification d'un rendez-vous.
            Button btnPlanifier = CreerBoutonAction(
                "＋",
                "Planifier un rendez-vous",
                "Programmer une consultation",
                Color.FromArgb(125, 90, 190));

            btnPlanifier.Location = new Point(35, 575);
            btnPlanifier.Click += (s, e) =>
                OuvrirFormulaire(new FrmRendezVous());

            contenu.Controls.Add(btnPlanifier);

            // Mention de copyright en bas de la fenêtre.
            Label lblCopyright = new Label
            {
                Text = "© 2026 Collège LaSalle | Support et contacts | Tous droits réservés.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(110, 120, 135),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, contenu.ClientSize.Height - 35),
                Size = new Size(contenu.ClientSize.Width - 60, 25),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left |
                         AnchorStyles.Right
            };

            contenu.Controls.Add(lblCopyright);

            // Adapte les positions et dimensions lorsque la fenêtre est redimensionnée.
            contenu.Resize += (s, e) =>
            {
                if (lblDateHeure != null)
                {
                    lblDateHeure.Location = new Point(
                        contenu.ClientSize.Width - 380, 35);
                }

                separation.Width = contenu.ClientSize.Width - 60;

                lblCopyright.Location = new Point(
                    30, contenu.ClientSize.Height - 35);

                lblCopyright.Width = contenu.ClientSize.Width - 60;

                PositionnerCartesStatistiques(contenu);
            };
        }

        // Crée une carte visuelle pour une statistique du tableau de bord.
        private Panel CreerCarteStatistique(
            string titre,
            string valeurInitiale,
            Color couleur,
            out Label labelValeur)
        {
            Panel carte = new Panel
            {
                Size = new Size(220, 135),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            // Petite bande colorée sur le côté gauche de la carte.
            Panel bande = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(5, 103),
                BackColor = couleur
            };

            carte.Controls.Add(bande);

            Label labelTitre = new Label
            {
                Text = titre,
                Location = new Point(18, 15),
                Size = new Size(180, 28),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(105, 115, 130)
            };

            carte.Controls.Add(labelTitre);

            labelValeur = new Label
            {
                Text = valeurInitiale,
                Location = new Point(18, 45),
                Size = new Size(180, 75),
                Font = new Font("Segoe UI", 27F, FontStyle.Bold),
                ForeColor = couleur
            };

            carte.Controls.Add(labelValeur);

            return carte;
        }

        // Répartit les quatre cartes de façon régulière dans la zone principale.
        private void PositionnerCartesStatistiques(Panel contenu)
        {
            if (cartePatients == null ||
                carteMedecins == null ||
                carteRendezVous == null ||
                carteAnnulations == null)
            {
                return;
            }

            int margeGauche = 30;
            int espace = 15;
            int largeurDisponible = contenu.ClientSize.Width - 60;
            int largeurCarte = (largeurDisponible - (espace * 3)) / 4;

            // Empêche les cartes de devenir trop petites sur une fenêtre étroite.
            largeurCarte = Math.Max(150, largeurCarte);

            cartePatients.Location = new Point(margeGauche, 150);
            carteMedecins.Location = new Point(
                margeGauche + largeurCarte + espace, 150);
            carteRendezVous.Location = new Point(
                margeGauche + (largeurCarte + espace) * 2, 150);
            carteAnnulations.Location = new Point(
                margeGauche + (largeurCarte + espace) * 3, 150);

            cartePatients.Width = largeurCarte;
            carteMedecins.Width = largeurCarte;
            carteRendezVous.Width = largeurCarte;
            carteAnnulations.Width = largeurCarte;
        }

        // Récupère les quatre statistiques à partir des managers de la couche BLL.
        private void ChargerStatistiques()
        {
            try
            {
                if (lblNombrePatients != null)
                    lblNombrePatients.Text = patientManager.CompterPatients().ToString();

                if (lblNombreMedecins != null)
                    lblNombreMedecins.Text = medecinManager.CompterMedecins().ToString();

                if (lblRendezVousAujourdhui != null)
                {
                    lblRendezVousAujourdhui.Text =
                        rendezVousManager.CompterRendezVousAujourdhui().ToString();
                }

                if (lblRendezVousAnnules != null)
                {
                    lblRendezVousAnnules.Text =
                        rendezVousManager.CompterRendezVousAnnules().ToString();
                }
            }
            catch (Exception ex)
            {
                // Informe l'utilisateur si les statistiques ne peuvent pas être chargées.
                MessageBox.Show(
                    "Impossible de charger les statistiques du tableau de bord.\n\n" +
                    "Vérifiez la connexion à la base de données.\n\n" +
                    "Détail : " + ex.Message,
                    "Erreur de chargement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ---------------------------------------------------------
        // NAVIGATION
        // ---------------------------------------------------------
        private void AjouterBoutonMenu(
            Panel parent,
            string texteBouton,
            int y,
            Action action)
        {
            Button bouton = new Button
            {
                Text = texteBouton,
                Location = new Point(15, y),
                Size = new Size(245, 45),
                BackColor = bleuFonce,
                ForeColor = Color.FromArgb(225, 235, 245),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            bouton.FlatAppearance.BorderSize = 0;

            // Le bouton n'est pas sélectionné au départ.
            bouton.Tag = false;

            // Change la couleur du bouton lorsque la souris le survole.
            bouton.MouseEnter += (s, e) =>
            {
                bouton.BackColor = Color.FromArgb(45, 115, 190);
                bouton.ForeColor = Color.White;
            };

            bouton.MouseLeave += (s, e) =>
            {
                bouton.BackColor = bouton.Tag is bool actif && actif
                    ? Color.FromArgb(45, 115, 190)
                    : bleuFonce;

                bouton.ForeColor = Color.White;
            };

            bouton.Click += (s, e) =>
            {
                // Désélectionne les autres boutons du menu.
                foreach (Control controle in parent.Controls)
                {
                    if (controle is Button autreBouton)
                    {
                        autreBouton.Tag = false;
                        autreBouton.BackColor = bleuFonce;
                        autreBouton.ForeColor = Color.FromArgb(225, 235, 245);
                    }
                }

                // Met en évidence le bouton sélectionné.
                bouton.Tag = true;
                bouton.BackColor = Color.FromArgb(45, 115, 190);
                bouton.ForeColor = Color.White;

                action();
            };

            parent.Controls.Add(bouton);
        }

        // ---------------------------------------------------------
        // ACTIONS RAPIDES
        // ---------------------------------------------------------
        // Construit un bouton d'action avec un titre et une description.
        private Button CreerBoutonAction(
            string symbole,
            string titre,
            string description,
            Color couleur)
        {
            Button bouton = new Button
            {
                Text = symbole + "   " + titre + Environment.NewLine +
                       description,
                Size = new Size(390, 90),
                BackColor = Color.White,
                ForeColor = couleur,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 10, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            bouton.FlatAppearance.BorderSize = 1;
            bouton.FlatAppearance.BorderColor =
                Color.FromArgb(220, 226, 235);

            bouton.MouseEnter += (s, e) =>
            {
                bouton.BackColor = Color.FromArgb(235, 242, 250);
            };

            bouton.MouseLeave += (s, e) =>
            {
                bouton.BackColor = Color.White;
            };

            return bouton;
        }

        // Ouvre un formulaire secondaire et recharge les statistiques à sa fermeture.
        private void OuvrirFormulaire(Form formulaire)
        {
            using (formulaire)
            {
                formulaire.ShowDialog(this);
            }

            // Actualise les compteurs après une éventuelle modification des données.
            ChargerStatistiques();
        }

        // ---------------------------------------------------------
        // ÉVÉNEMENTS EXISTANTS DU DESIGNER
        // ---------------------------------------------------------
        private void lblTitre_Click(object sender, EventArgs e) { }

        private void rendezvousToolStripMenuItem1_Click(
            object sender, EventArgs e)
        { }

        private void créneauxLibresToolStripMenuItem_Click(
            object sender, EventArgs e)
        { }

        private void listeDesPatientsToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmPatients());
        }

        private void listeDesMédecinsToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmMedecins());
        }

        private void FrmMain_Load(object sender, EventArgs e) { }

        private void consulterLagendaToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAgenda());
        }

        private void planifierUnRendezvousToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmRendezVous());
        }

        private void annulerUnRendezvousToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAnnulerRendezVous());
        }

        private void créneauxLibresToolStripMenuItem_Click_1(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAgenda());
        }

        private void ajouterUnMédecinToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAjouterMedecin());
        }

        private void ajouterUnPatientToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAjouterPatient());
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Arrête et libère le timer lorsque le tableau de bord est fermé.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerHorloge?.Stop();
            timerHorloge?.Dispose();

            base.OnFormClosed(e);
        }
    }
}
