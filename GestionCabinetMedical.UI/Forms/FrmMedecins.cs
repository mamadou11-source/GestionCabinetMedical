using GestionCabinetMedical.BLL.Managers;
using GestionCabinetMedical.BLL.Models;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmMedecins : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();

        private readonly Color bleuFonce = Color.FromArgb(24, 45, 75);
        private readonly Color bleu = Color.FromArgb(45, 115, 190);
        private readonly Color fond = Color.FromArgb(244, 247, 251);

        public FrmMedecins()
        {
            InitializeComponent();
            AppliquerDesign();
            ChargerMedecins();
        }

        private void AppliquerDesign()
        {
            BackColor = fond;
            ForeColor = Color.FromArgb(45, 55, 72);
            Font = new Font("Segoe UI", 10F);
            Text = "Cabinet Médical | Gestion des médecins";
            Size = new Size(1100, 680);
            MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;

            // Titre centré dans l'espace disponible à droite du logo
            label1.Text = "GESTION DES MÉDECINS";
            label1.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.BackColor = bleuFonce;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Location = new Point(150, 0);
            label1.Size = new Size(ClientSize.Width - 150, 85);
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Logo du cabinet médical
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

            // Tableau des médecins
            dgvMedecins.Location = new Point(35, 125);
            dgvMedecins.Size = new Size(ClientSize.Width - 70, 390);
            dgvMedecins.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                AnchorStyles.Left | AnchorStyles.Right;

            dgvMedecins.BackgroundColor = Color.White;
            dgvMedecins.BorderStyle = BorderStyle.None;
            dgvMedecins.EnableHeadersVisualStyles = false;

            dgvMedecins.ColumnHeadersDefaultCellStyle.BackColor = bleuFonce;
            dgvMedecins.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMedecins.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvMedecins.ColumnHeadersHeight = 45;

            dgvMedecins.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvMedecins.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvMedecins.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 250);
            dgvMedecins.DefaultCellStyle.SelectionForeColor = bleuFonce;

            dgvMedecins.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 250);

            dgvMedecins.RowTemplate.Height = 38;
            dgvMedecins.GridColor = Color.FromArgb(225, 230, 238);

            // Boutons
            StyliserBouton(btnAjouter, Color.FromArgb(28, 150, 125), Color.White);
            StyliserBouton(btnModifier, bleu, Color.White);
            StyliserBouton(btnSupprimer, Color.FromArgb(190, 55, 65), Color.White);
            StyliserBouton(btnActualiser, Color.FromArgb(90, 105, 125), Color.White);
            StyliserBouton(btnQuitter, bleuFonce, Color.White);

            btnAjouter.Location = new Point(35, 550);
            btnModifier.Location = new Point(165, 550);
            btnSupprimer.Location = new Point(295, 550);
            btnActualiser.Location = new Point(425, 550);

            btnAjouter.Size = new Size(115, 42);
            btnModifier.Size = new Size(115, 42);
            btnSupprimer.Size = new Size(115, 42);
            btnActualiser.Size = new Size(115, 42);

            btnQuitter.Size = new Size(130, 42);
            btnQuitter.Location = new Point(ClientSize.Width - 165, 550);
            btnQuitter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            Resize += (s, e) =>
            {
                label1.Width = ClientSize.Width - 150;
                dgvMedecins.Width = ClientSize.Width - 70;
                dgvMedecins.Height = ClientSize.Height - 215;
                btnQuitter.Location = new Point(ClientSize.Width - 165, 550);
            };
        }

        private void StyliserBouton(Button bouton, Color couleur, Color texte)
        {
            bouton.BackColor = couleur;
            bouton.ForeColor = texte;
            bouton.FlatStyle = FlatStyle.Flat;
            bouton.FlatAppearance.BorderSize = 0;
            bouton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            bouton.Cursor = Cursors.Hand;
            bouton.UseVisualStyleBackColor = false;
        }

        private void ChargerMedecins()
        {
            dgvMedecins.DataSource = _medecinManager.ObtenirTous();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            FrmAjouterMedecin frm = new FrmAjouterMedecin();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                ChargerMedecins();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvMedecins.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            Medecin medecin = (Medecin)dgvMedecins.SelectedRows[0].DataBoundItem;

            FrmModifierMedecin frm = new FrmModifierMedecin(medecin);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                ChargerMedecins();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvMedecins.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(
                dgvMedecins.SelectedRows[0].Cells["IdMedecin"].Value);

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce médecin ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                _medecinManager.Supprimer(idMedecin);

                MessageBox.Show("Médecin supprimé avec succès.");

                ChargerMedecins();
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerMedecins();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}