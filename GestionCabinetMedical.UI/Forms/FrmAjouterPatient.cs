using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionCabinetMedical.BLL;
using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmAjouterPatient : Form
    {
        private readonly PatientManager _patientManager = new PatientManager();
        public FrmAjouterPatient()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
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

            Patient patient = new Patient
            {
                Nom = txtNom.Text.Trim(),
                Prenom = txtPrenom.Text.Trim(),
                DateNaissance = dtpDateNaissance.Value.Date,
                Telephone = string.IsNullOrWhiteSpace(txtTelephone.Text)
                    ? null : txtTelephone.Text.Trim(),
                Courriel = string.IsNullOrWhiteSpace(txtCourriel.Text)
                    ? null : txtCourriel.Text.Trim()
            };

            _patientManager.Ajouter(patient);

            MessageBox.Show("Patient ajouté avec succès.");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
