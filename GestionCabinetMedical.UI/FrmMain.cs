using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GestionCabinetMedical.UI.Forms;

namespace GestionCabinetMedical.UI
{
    public partial class FrmMain : Form
    {
        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);
        private readonly Color texte = Color.FromArgb(45, 55, 72);

        public FrmMain()
        {
            InitializeComponent();
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            Text = "Cabinet Médical | Tableau de bord";
            Size = new Size(1200, 760);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = fond;
            Font = new Font("Segoe UI", 10F);
            MaximizeBox = true;

            // Menu principal
            menuStrip1.BackColor = bleuFonce;
            menuStrip1.ForeColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            menuStrip1.Padding = new Padding(12, 8, 0, 8);
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(
                new CouleursMenu(bleuFonce, bleu));

            lblTitre.Visible = false;
            lblSousTitre.Visible = false;

            // Tableau de bord
            Panel tableau = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = fond,
                Padding = new Padding(35, 30, 35, 25)
            };

            Controls.Add(tableau);
            tableau.BringToFront();
            menuStrip1.BringToFront();

            // Logo
            PictureBox logo = new PictureBox
            {
                Location = new Point(38, 35),
                Size = new Size(125, 95),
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
            else
            {
                MessageBox.Show(
                    "Le fichier du logo est introuvable :\n" + cheminLogo,
                    "Logo introuvable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            tableau.Controls.Add(logo);

            // Titre
            Label titre = new Label
            {
                Text = "Cabinet Médical",
                Font = new Font("Segoe UI", 25F, FontStyle.Bold),
                ForeColor = bleuFonce,
                Location = new Point(180, 45),
                AutoSize = true
            };

            Label sousTitre = new Label
            {
                Text = "Gestion des patients, médecins et rendez-vous",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(110, 120, 135),
                Location = new Point(183, 105),
                AutoSize = true
            };

            tableau.Controls.Add(titre);
            tableau.Controls.Add(sousTitre);

            // Ligne de séparation
            Panel separation = new Panel
            {
                Location = new Point(38, 145),
                Size = new Size(1050, 2),
                BackColor = Color.FromArgb(220, 226, 235),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            tableau.Controls.Add(separation);

            // Cartes du tableau de bord
            AjouterCarte(tableau, "PATIENTS",
                "Consulter et gérer\nles dossiers patients",
                "01", Color.FromArgb(45, 115, 190),
                40, 165, () => OuvrirFormulaire(new FrmPatients()));

            AjouterCarte(tableau, "MÉDECINS",
                "Gérer les médecins\net leurs spécialités",
                "02", Color.FromArgb(28, 150, 125),
                560, 165, () => OuvrirFormulaire(new FrmMedecins()));

            AjouterCarte(tableau, "AGENDA",
                "Consulter les rendez-vous\net les créneaux libres",
                "03", Color.FromArgb(125, 90, 190),
                40, 365, () => OuvrirFormulaire(new FrmAgenda()));

            AjouterCarte(tableau, "RENDEZ-VOUS",
                "Planifier ou annuler\nun rendez-vous",
                "04", Color.FromArgb(220, 145, 55),
                560, 365, () => OuvrirFormulaire(new FrmRendezVous()));

            // Bouton quitter
            btnQuitter.Text = "Quitter l'application";
            btnQuitter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuitter.BackColor = Color.FromArgb(190, 55, 65);
            btnQuitter.ForeColor = Color.White;
            btnQuitter.FlatStyle = FlatStyle.Flat;
            btnQuitter.FlatAppearance.BorderSize = 0;
            btnQuitter.Size = new Size(190, 45);
            btnQuitter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnQuitter.Location = new Point(
                tableau.ClientSize.Width - 225,
                tableau.ClientSize.Height - 75);

            tableau.Controls.Add(btnQuitter);
            btnQuitter.BringToFront();

            // Pied de page
            Label lblCopyright = new Label
            {
                Text = "© 2026 Collège LaSalle | Support et contacts | Tous droits réservés.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(110, 120, 135),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(35, tableau.ClientSize.Height - 35),
                Size = new Size(tableau.ClientSize.Width - 260, 25),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            tableau.Controls.Add(lblCopyright);
            lblCopyright.BringToFront();

            // Adaptation au redimensionnement
            tableau.Resize += (s, e) =>
            {
                btnQuitter.Location = new Point(
                    tableau.ClientSize.Width - 225,
                    tableau.ClientSize.Height - 75);

                lblCopyright.Location = new Point(
                    35,
                    tableau.ClientSize.Height - 35);

                lblCopyright.Size = new Size(
                    tableau.ClientSize.Width - 260,
                    25);
            };
        }

        private void AjouterCarte(
            Panel parent,
            string titre,
            string description,
            string numero,
            Color couleur,
            int x,
            int y,
            Action action)
        {
            Panel carte = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(460, 165),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };

            Panel bande = new Panel
            {
                Dock = DockStyle.Left,
                Width = 8,
                BackColor = couleur
            };

            Label lblNumero = new Label
            {
                Text = numero,
                Font = new Font("Segoe UI", 25F, FontStyle.Bold),
                ForeColor = Color.FromArgb(225, 230, 238),
                Location = new Point(355, 15),
                AutoSize = true
            };

            Label lblTitreCarte = new Label
            {
                Text = titre,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = couleur,
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblDescription = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 10F),
                ForeColor = texte,
                Location = new Point(30, 70),
                AutoSize = true
            };

            Label lblAction = new Label
            {
                Text = "Ouvrir le module  →",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = couleur,
                Location = new Point(30, 125),
                AutoSize = true
            };

            carte.Controls.Add(bande);
            carte.Controls.Add(lblNumero);
            carte.Controls.Add(lblTitreCarte);
            carte.Controls.Add(lblDescription);
            carte.Controls.Add(lblAction);

            parent.Controls.Add(carte);

            carte.Click += (s, e) => action();

            foreach (Control controle in carte.Controls)
            {
                controle.Click += (s, e) => action();
            }
        }

        private void OuvrirFormulaire(Form formulaire)
        {
            using (formulaire)
            {
                formulaire.ShowDialog(this);
            }
        }

        private void lblTitre_Click(object sender, EventArgs e) { }

        private void rendezvousToolStripMenuItem1_Click(object sender, EventArgs e) { }

        private void créneauxLibresToolStripMenuItem_Click(object sender, EventArgs e) { }

        private void listeDesPatientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmPatients());
        }

        private void listeDesMédecinsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmMedecins());
        }

        private void FrmMain_Load(object sender, EventArgs e) { }

        private void consulterLagendaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAgenda());
        }

        private void planifierUnRendezvousToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmRendezVous());
        }

        private void annulerUnRendezvousToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAnnulerRendezVous());
        }

        private void créneauxLibresToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAgenda());
        }

        private void ajouterUnMédecinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAjouterMedecin());
        }

        private void ajouterUnPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new FrmAjouterPatient());
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Close();
        }

        private class CouleursMenu : ProfessionalColorTable
        {
            private readonly Color couleurFond;
            private readonly Color couleurSelection;

            public CouleursMenu(Color fond, Color selection)
            {
                couleurFond = fond;
                couleurSelection = selection;
            }

            public override Color MenuItemSelected => couleurSelection;
            public override Color MenuItemSelectedGradientBegin => couleurSelection;
            public override Color MenuItemSelectedGradientEnd => couleurSelection;
            public override Color MenuItemBorder => couleurSelection;
            public override Color MenuBorder => couleurFond;
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
        }
    }
}