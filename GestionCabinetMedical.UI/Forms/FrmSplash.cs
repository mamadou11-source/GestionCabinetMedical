using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmSplash : Form
    {
        // Couleurs du cabinet médical.
        private readonly Color bleuFonce = Color.FromArgb(20, 35, 60);
        private readonly Color vert = Color.FromArgb(28, 150, 125);

        // Contrôles de l'écran de démarrage.
        private ProgressBar barreChargement;
        private Label lblPourcentage;
        private System.Windows.Forms.Timer timerChargement;

        private int progression = 0;

        public FrmSplash()
        {
            InitializeComponent();
            ConstruireInterface();
        }

        // Construction de l'interface du Splash Screen.
        private void ConstruireInterface()
        {
            Text = "Cabinet Médical";
            Size = new Size(650, 430);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.White;
            ShowInTaskbar = false;

            // Bande supérieure bleu foncé.
            Panel bande = new Panel
            {
                Dock = DockStyle.Top,
                Height = 12,
                BackColor = bleuFonce
            };

            Controls.Add(bande);

            // Logo du cabinet.
            PictureBox logo = new PictureBox
            {
                Size = new Size(150, 110),
                Location = new Point(250, 40),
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

            Controls.Add(logo);

            // Nom du cabinet.
            Label lblNom = new Label
            {
                Text = "CABINET MÉDICAL",
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = bleuFonce,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(50, 175),
                Size = new Size(550, 50)
            };

            Controls.Add(lblNom);

            // Message d'accueil.
            Label lblMessage = new Label
            {
                Text = "Votre santé, notre priorité",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(110, 120, 135),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(50, 240),
                Size = new Size(550, 35)
            };

            Controls.Add(lblMessage);

            // Barre de chargement.
            barreChargement = new ProgressBar
            {
                Location = new Point(100, 300),
                Size = new Size(450, 12),
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Style = ProgressBarStyle.Continuous
            };

            Controls.Add(barreChargement);

            // Pourcentage de chargement.
            lblPourcentage = new Label
            {
                Text = "Chargement... 0 %",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = vert,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(100, 325),
                Size = new Size(450, 25)
            };

            Controls.Add(lblPourcentage);

            // Mention en bas de l'écran.
            Label lblCopyright = new Label
            {
                Text = "© 2026 Collège LaSalle | Tous droits réservés.",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 30
            };

            Controls.Add(lblCopyright);

            // Timer qui anime la barre de progression.
            timerChargement = new System.Windows.Forms.Timer
            {
                Interval = 35
            };

            timerChargement.Tick += TimerChargement_Tick;
            timerChargement.Start();
        }

        // Augmente progressivement la barre de chargement.
        private void TimerChargement_Tick(object? sender, EventArgs e)
        {
            progression += 2;

            if (progression > 100)
                progression = 100;

            barreChargement.Value = progression;
            lblPourcentage.Text = $"Chargement... {progression} %";

            // Ferme le Splash Screen lorsque le chargement est terminé.
            if (progression >= 100)
            {
                timerChargement.Stop();
                Close();
            }
        }

        // Libère les ressources du timer.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerChargement.Stop();
            timerChargement.Dispose();

            base.OnFormClosed(e);
        }

        // Événement de chargement du formulaire.
        private void FrmSplash_Load(object sender, EventArgs e)
        {
        }

    }
}
