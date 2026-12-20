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
    public partial class FrmAgenda : Form
    {
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly RendezVousManager _rendezVousManager = new RendezVousManager();
        public FrmAgenda()
        {
            InitializeComponent();
            ChargerMedecins();
        }
        private void ChargerMedecins()
        {
            var medecins = _medecinManager.ObtenirTous();

            medecins.Insert(0, new Medecin
            {
                IdMedecin = 0,
                Nom = "-- Sélectionner un médecin --",
                Prenom = "",
                Specialite = ""
            });

            foreach (var medecin in medecins)
            {
                medecin.Nom = medecin.Prenom + " " + medecin.Nom;
            }

            cmbMedecin.DataSource = medecins;
            cmbMedecin.DisplayMember = "Nom";
            cmbMedecin.ValueMember = "IdMedecin";
            cmbMedecin.SelectedIndex = 0;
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

            dgvAgenda.DataSource = _rendezVousManager.ObtenirAgendaPlanifie(
                idMedecin, date);
        }

        private void btnCreneauxLibres_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedValue == null ||
                Convert.ToInt32(cmbMedecin.SelectedValue) == 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            var creneaux = _rendezVousManager.CreneauxLibres(
                idMedecin, date, 30);

            if (creneaux.Count == 0)
            {
                MessageBox.Show("Aucun créneau libre pour cette journée.");
                return;
            }

            dgvAgenda.DataSource = creneaux.Select(c => new
            {
                Date = c.ToString("dd/MM/yyyy"),
                HeureDisponible = c.ToString("HH:mm")
            }).ToList();
        }

        private void btnExporterCSV_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedValue == null ||
                Convert.ToInt32(cmbMedecin.SelectedValue) == 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.");
                return;
            }

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            using (SaveFileDialog dialogue = new SaveFileDialog())
            {
                dialogue.Filter = "Fichier CSV (*.csv)|*.csv";
                dialogue.FileName = "Agenda_" + date.ToString("yyyyMMdd") + ".csv";

                if (dialogue.ShowDialog() == DialogResult.OK)
                {
                    _rendezVousManager.ExporterAgendaCSV(idMedecin, date, dialogue.FileName);

                    MessageBox.Show("Agenda exporté avec succès.");
                }
            }
        }

        private void FrmAgenda_Load(object sender, EventArgs e)
        {

        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
