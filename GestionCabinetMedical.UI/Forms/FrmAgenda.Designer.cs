namespace GestionCabinetMedical.UI.Forms
{
    partial class FrmAgenda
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
            lblMedecin = new Label();
            cmbMedecin = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            btnRechercher = new Button();
            dgvAgenda = new DataGridView();
            btnCreneauxLibres = new Button();
            btnExporterCSV = new Button();
            btnQuitter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(228, 9);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(454, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "AGENDA DES RENDEZ-VOUS";
            // 
            // lblMedecin
            // 
            lblMedecin.AutoSize = true;
            lblMedecin.Location = new Point(32, 74);
            lblMedecin.Name = "lblMedecin";
            lblMedecin.Size = new Size(88, 25);
            lblMedecin.TabIndex = 1;
            lblMedecin.Text = "Médecin :";
            // 
            // cmbMedecin
            // 
            cmbMedecin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedecin.FormattingEnabled = true;
            cmbMedecin.Location = new Point(126, 71);
            cmbMedecin.Name = "cmbMedecin";
            cmbMedecin.Size = new Size(182, 33);
            cmbMedecin.TabIndex = 2;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(32, 133);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(58, 25);
            lblDate.TabIndex = 3;
            lblDate.Text = "Date :";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(96, 128);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(300, 31);
            dtpDate.TabIndex = 4;
            // 
            // btnRechercher
            // 
            btnRechercher.Location = new Point(418, 124);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(112, 34);
            btnRechercher.TabIndex = 5;
            btnRechercher.Text = "Afficher l'agenda";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // dgvAgenda
            // 
            dgvAgenda.AllowUserToAddRows = false;
            dgvAgenda.AllowUserToDeleteRows = false;
            dgvAgenda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAgenda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAgenda.Location = new Point(36, 215);
            dgvAgenda.MultiSelect = false;
            dgvAgenda.Name = "dgvAgenda";
            dgvAgenda.ReadOnly = true;
            dgvAgenda.RowHeadersWidth = 62;
            dgvAgenda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAgenda.Size = new Size(878, 280);
            dgvAgenda.TabIndex = 6;
            // 
            // btnCreneauxLibres
            // 
            btnCreneauxLibres.Location = new Point(712, 133);
            btnCreneauxLibres.Name = "btnCreneauxLibres";
            btnCreneauxLibres.Size = new Size(202, 76);
            btnCreneauxLibres.TabIndex = 7;
            btnCreneauxLibres.Text = "Afficher les créneaux libres";
            btnCreneauxLibres.UseVisualStyleBackColor = true;
            btnCreneauxLibres.Click += btnCreneauxLibres_Click;
            // 
            // btnExporterCSV
            // 
            btnExporterCSV.Location = new Point(712, 74);
            btnExporterCSV.Name = "btnExporterCSV";
            btnExporterCSV.Size = new Size(202, 55);
            btnExporterCSV.TabIndex = 8;
            btnExporterCSV.Text = "Exporter en CSV";
            btnExporterCSV.UseVisualStyleBackColor = true;
            btnExporterCSV.Click += btnExporterCSV_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Location = new Point(853, 513);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(127, 45);
            btnQuitter.TabIndex = 9;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // FrmAgenda
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 581);
            Controls.Add(btnQuitter);
            Controls.Add(btnExporterCSV);
            Controls.Add(btnCreneauxLibres);
            Controls.Add(dgvAgenda);
            Controls.Add(btnRechercher);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(cmbMedecin);
            Controls.Add(lblMedecin);
            Controls.Add(lblTitre);
            Name = "FrmAgenda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agenda des rendez-vous";
            Load += FrmAgenda_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblMedecin;
        private ComboBox cmbMedecin;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Button btnRechercher;
        private DataGridView dgvAgenda;
        private Button btnCreneauxLibres;
        private Button btnExporterCSV;
        private Button btnQuitter;
    }
}