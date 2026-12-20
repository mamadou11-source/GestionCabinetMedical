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

namespace GestionCabinetMedical.UI.Forms
{
    public partial class FrmAjouterMedecin : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();
        public FrmAjouterMedecin()
        {
            InitializeComponent();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtSpecialite.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            Medecin medecin = new Medecin
            {
                Nom = txtNom.Text.Trim(),
                Prenom = txtPrenom.Text.Trim(),
                Specialite = txtSpecialite.Text.Trim()
            };

            _medecinManager.Ajouter(medecin);

            MessageBox.Show("Médecin ajouté avec succès.");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
