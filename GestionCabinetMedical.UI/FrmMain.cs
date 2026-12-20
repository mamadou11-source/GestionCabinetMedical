using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GestionCabinetMedical.UI.Forms;

namespace GestionCabinetMedical.UI
{
    public partial class FrmMain : Form
    {
        private readonly Color bleuFonce = Color.FromArgb(20, 35, 60);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        private Label? lblDateHeure;
        private System.Windows.Forms.Timer? timerHorloge;

        public FrmMain()
        {
            InitializeComponent();
            ConstruireInterface();
        }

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

            menuStrip1.Visible = false;
            lblTitre.Visible = false;
            lblSousTitre.Visible = false;

            // BARRE LATERALE
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 245,
                BackColor = bleuFonce
            };

            Controls.Add(sidebar);
            sidebar.BringToFront();

            // LOGO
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

            // NOM DU CABINET
            Label lblNomCabinet = new Label
            {
                Text = "CABINET MÉDICAL",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 135),
                Size = new Size(205, 35),
                TextAlign = ContentAlignment.MiddleCenter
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

            // BOUTONS DE NAVIGATION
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

            Panel ligne = new Panel
            {
                Location = new Point(20, 535),
                Size = new Size(205, 1),
                BackColor = Color.FromArgb(65, 85, 110)
            };

            sidebar.Controls.Add(ligne);

            Button btnQuitterMenu = new Button
            {
                Text = "⏻   Quitter l'application",
                Location = new Point(15, 565),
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

            // ZONE PRINCIPALE
            Panel contenu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = fond,
                Padding = new Padding(30, 25, 30, 20)
            };

            Controls.Add(contenu);
            contenu.BringToFront();

            // TITRE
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

            // DATE ET HEURE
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

            // SEPARATION
            Panel separation = new Panel
            {
                Location = new Point(30, 130),
                Size = new Size(contenu.ClientSize.Width - 60, 2),
                BackColor = Color.FromArgb(220, 226, 235),
                Anchor = AnchorStyles.Top | AnchorStyles.Left |
                         AnchorStyles.Right
            };

            contenu.Controls.Add(separation);

            // TITRE ACTIONS RAPIDES
            Label lblActions = new Label
            {
                Text = "ACTIONS RAPIDES",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = bleuFonce,
                Location = new Point(35, 180),
                Size = new Size(400, 40)
            };

            contenu.Controls.Add(lblActions);

            Label lblDescription = new Label
            {
                Text = "Accédez rapidement aux principales opérations du cabinet.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(110, 120, 135),
                Location = new Point(38, 225),
                Size = new Size(650, 30)
            };

            contenu.Controls.Add(lblDescription);

            // Animation ECG
            AnimationECG animation = new AnimationECG
            {
                Location = new Point(480, 250),
                Size = new Size(650, 420),
                Anchor = AnchorStyles.Top | AnchorStyles.Left |
                         AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = fond
            };

            contenu.Controls.Add(animation);
            animation.SendToBack();

            // AJOUTER PATIENT
            Button btnAjouterPatient = CreerBoutonAction(
                "＋",
                "Ajouter un patient",
                "Créer un nouveau dossier patient",
                Color.FromArgb(45, 115, 190));

            btnAjouterPatient.Location = new Point(35, 290);
            btnAjouterPatient.Click += (s, e) =>
                OuvrirFormulaire(new FrmAjouterPatient());

            contenu.Controls.Add(btnAjouterPatient);

            // AJOUTER MEDECIN
            Button btnAjouterMedecin = CreerBoutonAction(
                "＋",
                "Ajouter un médecin",
                "Enregistrer un nouveau médecin",
                Color.FromArgb(28, 150, 125));

            btnAjouterMedecin.Location = new Point(35, 410);
            btnAjouterMedecin.Click += (s, e) =>
                OuvrirFormulaire(new FrmAjouterMedecin());

            contenu.Controls.Add(btnAjouterMedecin);

            // PLANIFIER RENDEZ-VOUS
            Button btnPlanifier = CreerBoutonAction(
                "＋",
                "Planifier un rendez-vous",
                "Programmer une consultation",
                Color.FromArgb(125, 90, 190));

            btnPlanifier.Location = new Point(35, 530);
            btnPlanifier.Click += (s, e) =>
                OuvrirFormulaire(new FrmRendezVous());

            contenu.Controls.Add(btnPlanifier);

            // COPYRIGHT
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

            // ADAPTATION AU REDIMENSIONNEMENT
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
            };
        }

        // NAVIGATION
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
                Size = new Size(215, 45),
                BackColor = bleuFonce,
                ForeColor = Color.FromArgb(225, 235, 245),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            bouton.FlatAppearance.BorderSize = 0;

            bouton.MouseEnter += (s, e) =>
            {
                bouton.BackColor = Color.FromArgb(45, 115, 190);
                bouton.ForeColor = Color.White;
            };

            bouton.MouseLeave += (s, e) =>
            {
                bouton.BackColor = bleuFonce;
                bouton.ForeColor = Color.FromArgb(225, 235, 245);
            };

            bouton.Click += (s, e) => action();

            parent.Controls.Add(bouton);
        }

        // ACTIONS RAPIDES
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

        // OUVERTURE DES FORMULAIRES
        private void OuvrirFormulaire(Form formulaire)
        {
            using (formulaire)
            {
                formulaire.ShowDialog(this);
            }
        }

        // EVENEMENTS EXISTANTS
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerHorloge?.Stop();
            timerHorloge?.Dispose();

            base.OnFormClosed(e);
        }
    }
}