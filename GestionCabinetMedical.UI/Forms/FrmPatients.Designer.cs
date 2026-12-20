namespace GestionCabinetMedical.UI.Forms
{
    partial class FrmPatients
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitre = new Label();
            dgvPatients = new DataGridView();
            lblRecherche = new Label();
            txtRecherche = new TextBox();
            btnRechercher = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnActualiser = new Button();
            btnQuitter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(256, 9);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(401, 37);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "GESTION DES PATIENTS";
            // 
            // dgvPatients
            // 
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AllowUserToDeleteRows = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Location = new Point(12, 149);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersWidth = 62;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(954, 272);
            dgvPatients.TabIndex = 1;
            dgvPatients.CellContentClick += dgvPatients_CellContentClick;
            // 
            // lblRecherche
            // 
            lblRecherche.AutoSize = true;
            lblRecherche.Location = new Point(12, 56);
            lblRecherche.Name = "lblRecherche";
            lblRecherche.Size = new Size(191, 25);
            lblRecherche.TabIndex = 2;
            lblRecherche.Text = "- Rechercher par nom :";
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(209, 56);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(150, 31);
            txtRecherche.TabIndex = 3;
            txtRecherche.TextChanged += txtRecherche_TextChanged;
            // 
            // btnRechercher
            // 
            btnRechercher.Location = new Point(12, 100);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(112, 34);
            btnRechercher.TabIndex = 4;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(12, 452);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 34);
            btnAjouter.TabIndex = 5;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(130, 452);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(112, 34);
            btnModifier.TabIndex = 6;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(256, 452);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(112, 34);
            btnSupprimer.TabIndex = 7;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.Location = new Point(384, 452);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(112, 34);
            btnActualiser.TabIndex = 8;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Location = new Point(820, 478);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(146, 54);
            btnQuitter.TabIndex = 9;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // FrmPatients
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 544);
            Controls.Add(btnQuitter);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(btnRechercher);
            Controls.Add(txtRecherche);
            Controls.Add(lblRecherche);
            Controls.Add(dgvPatients);
            Controls.Add(lblTitre);
            Name = "FrmPatients";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des patients";
            Load += FrmPatients_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private DataGridView dgvPatients;
        private Label lblRecherche;
        private TextBox txtRecherche;
        private Button btnRechercher;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnActualiser;
        private Button btnQuitter;
    }
}