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
    public partial class FrmAnnulerRendezVous : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly RendezVousManager _rendezVousManager = new RendezVousManager();
        public FrmAnnulerRendezVous()
        {
            InitializeComponent();
            ChargerMedecins();
        }
        private void ChargerMedecins()
        {
            var medecins = _medecinManager.ObtenirTous();

            cmbMedecin.DataSource = medecins;
            cmbMedecin.DisplayMember = "Nom";
            cmbMedecin.ValueMember = "IdMedecin";
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            dgvRendezVous.DataSource = _rendezVousManager.ObtenirAgenda(
                idMedecin, date);
        }

        private void btnAnnulerRendezVous_Click(object sender, EventArgs e)
        {
            if (dgvRendezVous.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un rendez-vous.");
                return;
            }

            RendezVous rendezVous =
                (RendezVous)dgvRendezVous.SelectedRows[0].DataBoundItem;

            if (rendezVous.Statut != "Planifie")
            {
                MessageBox.Show("Ce rendez-vous ne peut plus être annulé.");
                return;
            }

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment annuler ce rendez-vous ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                _rendezVousManager.Annuler(rendezVous.IdRendezVous);

                MessageBox.Show("Rendez-vous annulé avec succès.");

                btnRechercher_Click(sender, e);
            }
        }
    }
}
