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
    public partial class FrmModifierMedecin : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly Medecin _medecin;
        public FrmModifierMedecin()
        {
            InitializeComponent();
            _medecin = new Medecin();
        }

        public FrmModifierMedecin(Medecin medecin)
        {
            InitializeComponent();

            _medecin = medecin;

            txtNom.Text = medecin.Nom;
            txtPrenom.Text = medecin.Prenom;
            txtSpecialite.Text = medecin.Specialite;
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

            _medecin.Nom = txtNom.Text.Trim();
            _medecin.Prenom = txtPrenom.Text.Trim();
            _medecin.Specialite = txtSpecialite.Text.Trim();

            _medecinManager.Modifier(_medecin);

            MessageBox.Show("Médecin modifié avec succès.");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
