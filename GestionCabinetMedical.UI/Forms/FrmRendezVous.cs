using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;
using GestionCabinetMedical.BLL;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmRendezVous : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly RendezVousManager _rendezVousManager = new RendezVousManager();
        public FrmRendezVous()
        {
            InitializeComponent();
            ChargerPatients();
            ChargerMedecins();
        }
        private void ChargerPatients()
        {
            var patients = _patientManager.ObtenirTous();

            cmbPatient.DataSource = patients;
            cmbPatient.DisplayMember = "Nom";
            cmbPatient.ValueMember = "IdPatient";
        }
        private void ChargerMedecins()
        {
            var medecins = _medecinManager.ObtenirTous();

            cmbMedecin.DataSource = medecins;
            cmbMedecin.DisplayMember = "Nom";
            cmbMedecin.ValueMember = "IdMedecin";
        }

        private void FrmRendezVous_Load(object sender, EventArgs e)
        {

        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null || cmbMedecin.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un patient et un médecin.");
                return;
            }

            int idPatient = Convert.ToInt32(cmbPatient.SelectedValue);
            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);

            DateTime debut = dtpDateHeure.Value;
            int duree = (int)nudDuree.Value;
            string motif = txtMotif.Text.Trim();

            try
            {
                _rendezVousManager.Planifier(
                    idPatient,
                    idMedecin,
                    debut,
                    duree,
                    motif);

                MessageBox.Show("Rendez-vous planifié avec succès.");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Rendez-vous refusé",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitre_Click(object sender, EventArgs e)
        {

        }
    }
}
