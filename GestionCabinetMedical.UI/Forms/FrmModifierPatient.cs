using System;
using System.Windows.Forms;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmModifierPatient : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();
        private readonly Patient _patient;

        public FrmModifierPatient()
        {
            InitializeComponent();
            _patient = new Patient();
        }

        public FrmModifierPatient(Patient patient)
        {
            InitializeComponent();

            _patient = patient;

            txtNom.Text = patient.Nom;
            txtPrenom.Text = patient.Prenom;
            dtpDateNaissance.Value = patient.DateNaissance;
            txtTelephone.Text = patient.Telephone;
            txtCourriel.Text = patient.Courriel;
        }

        private void FrmModifierPatient_Load(object sender, EventArgs e)
        {
        }

        private void lblTitre_Click(object sender, EventArgs e)
        {
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Veuillez remplir le nom et le prénom.");
                return;
            }

            _patient.Nom = txtNom.Text.Trim();
            _patient.Prenom = txtPrenom.Text.Trim();
            _patient.DateNaissance = dtpDateNaissance.Value.Date;
            _patient.Telephone = string.IsNullOrWhiteSpace(txtTelephone.Text)
                ? null : txtTelephone.Text.Trim();
            _patient.Courriel = string.IsNullOrWhiteSpace(txtCourriel.Text)
                ? null : txtCourriel.Text.Trim();

            _patientManager.Modifier(_patient);

            MessageBox.Show("Patient modifié avec succès.");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}