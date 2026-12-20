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
    }
}
