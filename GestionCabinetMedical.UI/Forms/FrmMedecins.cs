using GestionCabinetMedical.BLL;
using GestionCabinetMedical.BLL.Managers;
using GestionCabinetMedical.BLL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmMedecins : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();
        public FrmMedecins()
        {
            InitializeComponent();
            ChargerMedecins();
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
            this.Close();
        }
    }
}
