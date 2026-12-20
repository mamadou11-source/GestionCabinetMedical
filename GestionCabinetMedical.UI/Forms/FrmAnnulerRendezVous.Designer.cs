namespace GestionCabinetMedical.UI.Forms
{
    partial class FrmAnnulerRendezVous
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
            dgvRendezVous = new DataGridView();
            btnRechercher = new Button();
            btnAnnulerRendezVous = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRendezVous).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(101, 9);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(458, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "ANNULER UN RENDEZ-VOUS";
            // 
            // lblMedecin
            // 
            lblMedecin.AutoSize = true;
            lblMedecin.Location = new Point(9, 66);
            lblMedecin.Name = "lblMedecin";
            lblMedecin.Size = new Size(88, 25);
            lblMedecin.TabIndex = 1;
            lblMedecin.Text = "Médecin :";
            // 
            // cmbMedecin
            // 
            cmbMedecin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedecin.FormattingEnabled = true;
            cmbMedecin.Location = new Point(103, 63);
            cmbMedecin.Name = "cmbMedecin";
            cmbMedecin.Size = new Size(182, 33);
            cmbMedecin.TabIndex = 2;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(9, 121);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(58, 25);
            lblDate.TabIndex = 3;
            lblDate.Text = "Date :";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(73, 116);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(300, 31);
            dtpDate.TabIndex = 4;
            // 
            // dgvRendezVous
            // 
            dgvRendezVous.AllowUserToAddRows = false;
            dgvRendezVous.AllowUserToDeleteRows = false;
            dgvRendezVous.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRendezVous.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRendezVous.Location = new Point(9, 158);
            dgvRendezVous.MultiSelect = false;
            dgvRendezVous.Name = "dgvRendezVous";
            dgvRendezVous.ReadOnly = true;
            dgvRendezVous.RowHeadersWidth = 62;
            dgvRendezVous.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRendezVous.Size = new Size(657, 164);
            dgvRendezVous.TabIndex = 5;
            // 
            // btnRechercher
            // 
            btnRechercher.Location = new Point(247, 328);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(198, 67);
            btnRechercher.TabIndex = 6;
            btnRechercher.Text = "Afficher les rendez-vous";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // btnAnnulerRendezVous
            // 
            btnAnnulerRendezVous.Location = new Point(451, 328);
            btnAnnulerRendezVous.Name = "btnAnnulerRendezVous";
            btnAnnulerRendezVous.Size = new Size(197, 67);
            btnAnnulerRendezVous.TabIndex = 7;
            btnAnnulerRendezVous.Text = "Annuler le rendez-vous";
            btnAnnulerRendezVous.UseVisualStyleBackColor = true;
            btnAnnulerRendezVous.Click += btnAnnulerRendezVous_Click;
            // 
            // FrmAnnulerRendezVous
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(678, 394);
            Controls.Add(btnAnnulerRendezVous);
            Controls.Add(btnRechercher);
            Controls.Add(dgvRendezVous);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(cmbMedecin);
            Controls.Add(lblMedecin);
            Controls.Add(lblTitre);
            Name = "FrmAnnulerRendezVous";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Annuler un rendez-vous";
            ((System.ComponentModel.ISupportInitialize)dgvRendezVous).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblMedecin;
        private ComboBox cmbMedecin;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private DataGridView dgvRendezVous;
        private Button btnRechercher;
        private Button btnAnnulerRendezVous;
    }
}