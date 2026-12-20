namespace GestionCabinetMedical.UI.Forms
{
    partial class FrmRendezVous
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
            lblPatient = new Label();
            cmbPatient = new ComboBox();
            lblMedecin = new Label();
            cmbMedecin = new ComboBox();
            dtpDateHeure = new DateTimePicker();
            lblDateHeure = new Label();
            lblDuree = new Label();
            nudDuree = new NumericUpDown();
            lblMotif = new Label();
            txtMotif = new TextBox();
            btnAnnuler = new Button();
            btnEnregistrer = new Button();
            ((System.ComponentModel.ISupportInitialize)nudDuree).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(56, 9);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(455, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "GESTION DES RENDEZ-VOUS";
            lblTitre.Click += lblTitre_Click;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(12, 84);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(74, 25);
            lblPatient.TabIndex = 1;
            lblPatient.Text = "Patient :";
            // 
            // cmbPatient
            // 
            cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(92, 81);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(182, 33);
            cmbPatient.TabIndex = 2;
            // 
            // lblMedecin
            // 
            lblMedecin.AutoSize = true;
            lblMedecin.Location = new Point(12, 141);
            lblMedecin.Name = "lblMedecin";
            lblMedecin.Size = new Size(88, 25);
            lblMedecin.TabIndex = 3;
            lblMedecin.Text = "Médecin :";
            // 
            // cmbMedecin
            // 
            cmbMedecin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedecin.FormattingEnabled = true;
            cmbMedecin.Location = new Point(106, 138);
            cmbMedecin.Name = "cmbMedecin";
            cmbMedecin.Size = new Size(182, 33);
            cmbMedecin.TabIndex = 4;
            // 
            // dtpDateHeure
            // 
            dtpDateHeure.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDateHeure.Format = DateTimePickerFormat.Custom;
            dtpDateHeure.Location = new Point(145, 197);
            dtpDateHeure.Name = "dtpDateHeure";
            dtpDateHeure.ShowUpDown = true;
            dtpDateHeure.Size = new Size(300, 31);
            dtpDateHeure.TabIndex = 5;
            // 
            // lblDateHeure
            // 
            lblDateHeure.AutoSize = true;
            lblDateHeure.Location = new Point(12, 202);
            lblDateHeure.Name = "lblDateHeure";
            lblDateHeure.Size = new Size(127, 25);
            lblDateHeure.TabIndex = 6;
            lblDateHeure.Text = "Date et heure :";
            // 
            // lblDuree
            // 
            lblDuree.AutoSize = true;
            lblDuree.Location = new Point(12, 258);
            lblDuree.Name = "lblDuree";
            lblDuree.Size = new Size(146, 25);
            lblDuree.TabIndex = 7;
            lblDuree.Text = "Durée (minutes) :";
            // 
            // nudDuree
            // 
            nudDuree.Increment = new decimal(new int[] { 15, 0, 0, 0 });
            nudDuree.Location = new Point(164, 256);
            nudDuree.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudDuree.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            nudDuree.Name = "nudDuree";
            nudDuree.Size = new Size(180, 31);
            nudDuree.TabIndex = 8;
            nudDuree.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // lblMotif
            // 
            lblMotif.AutoSize = true;
            lblMotif.Location = new Point(12, 309);
            lblMotif.Name = "lblMotif";
            lblMotif.Size = new Size(64, 25);
            lblMotif.TabIndex = 9;
            lblMotif.Text = "Motif :";
            // 
            // txtMotif
            // 
            txtMotif.Location = new Point(92, 293);
            txtMotif.Multiline = true;
            txtMotif.Name = "txtMotif";
            txtMotif.Size = new Size(150, 46);
            txtMotif.TabIndex = 10;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(426, 375);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(112, 34);
            btnAnnuler.TabIndex = 11;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(268, 359);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(152, 67);
            btnEnregistrer.TabIndex = 12;
            btnEnregistrer.Text = "Enregistrer le rendez-vous";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // FrmRendezVous
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 494);
            Controls.Add(btnEnregistrer);
            Controls.Add(btnAnnuler);
            Controls.Add(txtMotif);
            Controls.Add(lblMotif);
            Controls.Add(nudDuree);
            Controls.Add(lblDuree);
            Controls.Add(lblDateHeure);
            Controls.Add(dtpDateHeure);
            Controls.Add(cmbMedecin);
            Controls.Add(lblMedecin);
            Controls.Add(cmbPatient);
            Controls.Add(lblPatient);
            Controls.Add(lblTitre);
            Name = "FrmRendezVous";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion des rendez-vous";
            Load += FrmRendezVous_Load;
            ((System.ComponentModel.ISupportInitialize)nudDuree).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblPatient;
        private ComboBox cmbPatient;
        private Label lblMedecin;
        private ComboBox cmbMedecin;
        private DateTimePicker dtpDateHeure;
        private Label lblDateHeure;
        private Label lblDuree;
        private NumericUpDown nudDuree;
        private Label lblMotif;
        private TextBox txtMotif;
        private Button btnAnnuler;
        private Button btnEnregistrer;
    }
}