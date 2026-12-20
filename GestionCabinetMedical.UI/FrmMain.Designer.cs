namespace GestionCabinetMedical.UI
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitre = new Label();
            menuStrip1 = new MenuStrip();
            patientsToolStripMenuItem = new ToolStripMenuItem();
            listeDesPatientsToolStripMenuItem = new ToolStripMenuItem();
            ajouterUnPatientToolStripMenuItem = new ToolStripMenuItem();
            médecinsToolStripMenuItem = new ToolStripMenuItem();
            listeDesMédecinsToolStripMenuItem = new ToolStripMenuItem();
            ajouterUnMédecinToolStripMenuItem = new ToolStripMenuItem();
            agendaToolStripMenuItem = new ToolStripMenuItem();
            consulterLagendaToolStripMenuItem = new ToolStripMenuItem();
            créneauxLibresToolStripMenuItem = new ToolStripMenuItem();
            rendezvousToolStripMenuItem1 = new ToolStripMenuItem();
            planifierUnRendezvousToolStripMenuItem = new ToolStripMenuItem();
            annulerUnRendezvousToolStripMenuItem = new ToolStripMenuItem();
            lblSousTitre = new Label();
            btnQuitter = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Anchor = AnchorStyles.Top;
            lblTitre.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblTitre.Location = new Point(211, 33);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(600, 40);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "GESTION DU CABINET MÉDICAL";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            lblTitre.Click += lblTitre_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { patientsToolStripMenuItem, médecinsToolStripMenuItem, agendaToolStripMenuItem, rendezvousToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1078, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // patientsToolStripMenuItem
            // 
            patientsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listeDesPatientsToolStripMenuItem, ajouterUnPatientToolStripMenuItem });
            patientsToolStripMenuItem.Name = "patientsToolStripMenuItem";
            patientsToolStripMenuItem.Size = new Size(89, 29);
            patientsToolStripMenuItem.Text = "Patients";
            // 
            // listeDesPatientsToolStripMenuItem
            // 
            listeDesPatientsToolStripMenuItem.Name = "listeDesPatientsToolStripMenuItem";
            listeDesPatientsToolStripMenuItem.Size = new Size(257, 34);
            listeDesPatientsToolStripMenuItem.Text = "Liste des patients";
            listeDesPatientsToolStripMenuItem.Click += listeDesPatientsToolStripMenuItem_Click;
            // 
            // ajouterUnPatientToolStripMenuItem
            // 
            ajouterUnPatientToolStripMenuItem.Name = "ajouterUnPatientToolStripMenuItem";
            ajouterUnPatientToolStripMenuItem.Size = new Size(257, 34);
            ajouterUnPatientToolStripMenuItem.Text = "Ajouter un patient";
            ajouterUnPatientToolStripMenuItem.Click += ajouterUnPatientToolStripMenuItem_Click;
            // 
            // médecinsToolStripMenuItem
            // 
            médecinsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listeDesMédecinsToolStripMenuItem, ajouterUnMédecinToolStripMenuItem });
            médecinsToolStripMenuItem.Name = "médecinsToolStripMenuItem";
            médecinsToolStripMenuItem.Size = new Size(103, 29);
            médecinsToolStripMenuItem.Text = "Médecins";
            // 
            // listeDesMédecinsToolStripMenuItem
            // 
            listeDesMédecinsToolStripMenuItem.Name = "listeDesMédecinsToolStripMenuItem";
            listeDesMédecinsToolStripMenuItem.Size = new Size(269, 34);
            listeDesMédecinsToolStripMenuItem.Text = "Liste des médecins";
            listeDesMédecinsToolStripMenuItem.Click += listeDesMédecinsToolStripMenuItem_Click;
            // 
            // ajouterUnMédecinToolStripMenuItem
            // 
            ajouterUnMédecinToolStripMenuItem.Name = "ajouterUnMédecinToolStripMenuItem";
            ajouterUnMédecinToolStripMenuItem.Size = new Size(269, 34);
            ajouterUnMédecinToolStripMenuItem.Text = "Ajouter un médecin";
            ajouterUnMédecinToolStripMenuItem.Click += ajouterUnMédecinToolStripMenuItem_Click;
            // 
            // agendaToolStripMenuItem
            // 
            agendaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { consulterLagendaToolStripMenuItem, créneauxLibresToolStripMenuItem });
            agendaToolStripMenuItem.Name = "agendaToolStripMenuItem";
            agendaToolStripMenuItem.Size = new Size(90, 29);
            agendaToolStripMenuItem.Text = "Agenda";
            // 
            // consulterLagendaToolStripMenuItem
            // 
            consulterLagendaToolStripMenuItem.Name = "consulterLagendaToolStripMenuItem";
            consulterLagendaToolStripMenuItem.Size = new Size(261, 34);
            consulterLagendaToolStripMenuItem.Text = "Consulter l'agenda";
            consulterLagendaToolStripMenuItem.Click += consulterLagendaToolStripMenuItem_Click;
            // 
            // créneauxLibresToolStripMenuItem
            // 
            créneauxLibresToolStripMenuItem.Name = "créneauxLibresToolStripMenuItem";
            créneauxLibresToolStripMenuItem.Size = new Size(261, 34);
            créneauxLibresToolStripMenuItem.Text = "Créneaux libres";
            créneauxLibresToolStripMenuItem.Click += créneauxLibresToolStripMenuItem_Click_1;
            // 
            // rendezvousToolStripMenuItem1
            // 
            rendezvousToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { planifierUnRendezvousToolStripMenuItem, annulerUnRendezvousToolStripMenuItem });
            rendezvousToolStripMenuItem1.Name = "rendezvousToolStripMenuItem1";
            rendezvousToolStripMenuItem1.Size = new Size(130, 29);
            rendezvousToolStripMenuItem1.Text = "Rendez-vous";
            rendezvousToolStripMenuItem1.Click += rendezvousToolStripMenuItem1_Click;
            // 
            // planifierUnRendezvousToolStripMenuItem
            // 
            planifierUnRendezvousToolStripMenuItem.Name = "planifierUnRendezvousToolStripMenuItem";
            planifierUnRendezvousToolStripMenuItem.Size = new Size(304, 34);
            planifierUnRendezvousToolStripMenuItem.Text = "Planifier un rendez-vous";
            planifierUnRendezvousToolStripMenuItem.Click += planifierUnRendezvousToolStripMenuItem_Click;
            // 
            // annulerUnRendezvousToolStripMenuItem
            // 
            annulerUnRendezvousToolStripMenuItem.Name = "annulerUnRendezvousToolStripMenuItem";
            annulerUnRendezvousToolStripMenuItem.Size = new Size(304, 34);
            annulerUnRendezvousToolStripMenuItem.Text = "Annuler un rendez-vous";
            annulerUnRendezvousToolStripMenuItem.Click += annulerUnRendezvousToolStripMenuItem_Click;
            // 
            // lblSousTitre
            // 
            lblSousTitre.AutoSize = true;
            lblSousTitre.Font = new Font("Segoe UI", 11F);
            lblSousTitre.Location = new Point(211, 64);
            lblSousTitre.Name = "lblSousTitre";
            lblSousTitre.Size = new Size(569, 30);
            lblSousTitre.TabIndex = 2;
            lblSousTitre.Text = "Bienvenue dans le système de gestion du cabinet médical";
            // 
            // btnQuitter
            // 
            btnQuitter.Location = new Point(931, 516);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(135, 46);
            btnQuitter.TabIndex = 3;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 594);
            Controls.Add(btnQuitter);
            Controls.Add(lblSousTitre);
            Controls.Add(lblTitre);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion du cabinet médical";
            Load += FrmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem patientsToolStripMenuItem;
        private ToolStripMenuItem médecinsToolStripMenuItem;
        private ToolStripMenuItem agendaToolStripMenuItem;
        private ToolStripMenuItem rendezvousToolStripMenuItem1;
        private ToolStripMenuItem listeDesPatientsToolStripMenuItem;
        private ToolStripMenuItem ajouterUnPatientToolStripMenuItem;
        private ToolStripMenuItem listeDesMédecinsToolStripMenuItem;
        private ToolStripMenuItem ajouterUnMédecinToolStripMenuItem;
        private ToolStripMenuItem consulterLagendaToolStripMenuItem;
        private ToolStripMenuItem créneauxLibresToolStripMenuItem;
        private ToolStripMenuItem planifierUnRendezvousToolStripMenuItem;
        private ToolStripMenuItem annulerUnRendezvousToolStripMenuItem;
        private Label lblSousTitre;
        private Button btnQuitter;
    }
}
