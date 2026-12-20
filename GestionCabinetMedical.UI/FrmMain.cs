using GestionCabinetMedical.UI.Forms;

namespace GestionCabinetMedical.UI
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void lblTitre_Click(object sender, EventArgs e)
        {

        }

        private void rendezvousToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void créneauxLibresToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listeDesPatientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPatients frm = new FrmPatients();
            frm.ShowDialog();
        }

        private void listeDesMédecinsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMedecins frm = new FrmMedecins();
            frm.ShowDialog();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }

        private void consulterLagendaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAgenda frm = new FrmAgenda();
            frm.ShowDialog();
        }

        private void planifierUnRendezvousToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRendezVous frm = new FrmRendezVous();
            frm.ShowDialog();
        }

        private void annulerUnRendezvousToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAnnulerRendezVous frm = new FrmAnnulerRendezVous();
            frm.ShowDialog();
        }

        private void créneauxLibresToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmAgenda frm = new FrmAgenda();
            frm.ShowDialog();
        }

        private void ajouterUnMédecinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAjouterMedecin frm = new FrmAjouterMedecin();
            frm.ShowDialog();
        }

        private void ajouterUnPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAjouterPatient frm = new FrmAjouterPatient();
            frm.ShowDialog();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
