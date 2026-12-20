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
    public partial class FrmPatients : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();
        public FrmPatients()
        {
            InitializeComponent();
        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmPatients_Load(object sender, EventArgs e)
        {
            ChargerPatients();

        }
        private void ChargerPatients()
        {
            dgvPatients.DataSource = _patientManager.ObtenirTous();
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un patient.");
                return;
            }

            int idPatient = Convert.ToInt32(
                dgvPatients.SelectedRows[0].Cells["IdPatient"].Value);

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce patient ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                _patientManager.Supprimer(idPatient);

                MessageBox.Show("Patient supprimé avec succès.");

                ChargerPatients();
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerPatients();

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            FrmAjouterPatient frm = new FrmAjouterPatient();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                ChargerPatients();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un patient.");
                return;
            }

            Patient patient = (Patient)dgvPatients.SelectedRows[0].DataBoundItem;

            FrmModifierPatient frm = new FrmModifierPatient(patient);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                ChargerPatients();
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string nom = txtRecherche.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                ChargerPatients();
                return;
            }

            dgvPatients.DataSource = _patientManager.RechercherParNom(nom);
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
