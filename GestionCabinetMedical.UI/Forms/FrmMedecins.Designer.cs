namespace GestionCabinetMedical.UI.Forms
{
    partial class FrmMedecins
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
            label1 = new Label();
            dgvMedecins = new DataGridView();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnActualiser = new Button();
            btnQuitter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMedecins).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(255, 9);
            label1.Name = "label1";
            label1.Size = new Size(395, 45);
            label1.TabIndex = 0;
            label1.Text = "GESTION DES MÉDECINS";
            // 
            // dgvMedecins
            // 
            dgvMedecins.AllowUserToAddRows = false;
            dgvMedecins.AllowUserToDeleteRows = false;
            dgvMedecins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedecins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedecins.Location = new Point(12, 126);
            dgvMedecins.MultiSelect = false;
            dgvMedecins.Name = "dgvMedecins";
            dgvMedecins.ReadOnly = true;
            dgvMedecins.RowHeadersWidth = 62;
            dgvMedecins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedecins.Size = new Size(954, 297);
            dgvMedecins.TabIndex = 1;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(35, 438);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 34);
            btnAjouter.TabIndex = 2;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(164, 438);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(112, 34);
            btnModifier.TabIndex = 3;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(291, 438);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(112, 34);
            btnSupprimer.TabIndex = 4;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.Location = new Point(409, 438);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(112, 34);
            btnActualiser.TabIndex = 5;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Location = new Point(845, 438);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(121, 44);
            btnQuitter.TabIndex = 6;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // FrmMedecins
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 494);
            Controls.Add(btnQuitter);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(dgvMedecins);
            Controls.Add(label1);
            Name = "FrmMedecins";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des médecins";
            ((System.ComponentModel.ISupportInitialize)dgvMedecins).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvMedecins;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnActualiser;
        private Button btnQuitter;
    }
}