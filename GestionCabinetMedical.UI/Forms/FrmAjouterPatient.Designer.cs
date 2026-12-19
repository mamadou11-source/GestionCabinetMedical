namespace GestionCabinetMedical.UI.Forms
{
    partial class FrmAjouterPatient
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
            lblNom = new Label();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            lblPrenom = new Label();
            lblDateNaissance = new Label();
            dtpDateNaissance = new DateTimePicker();
            txtTelephone = new TextBox();
            lblTelephone = new Label();
            txtCourriel = new TextBox();
            lblCourriel = new Label();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(59, 9);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(313, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "NOUVEAU PATIENT";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(17, 69);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(61, 25);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom :";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(84, 66);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(150, 31);
            txtNom.TabIndex = 2;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(84, 111);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(150, 31);
            txtPrenom.TabIndex = 4;
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(-5, 117);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(83, 25);
            lblPrenom.TabIndex = 3;
            lblPrenom.Text = "Prénom :";
            // 
            // lblDateNaissance
            // 
            lblDateNaissance.AutoSize = true;
            lblDateNaissance.Location = new Point(-3, 160);
            lblDateNaissance.Name = "lblDateNaissance";
            lblDateNaissance.Size = new Size(163, 25);
            lblDateNaissance.TabIndex = 5;
            lblDateNaissance.Text = "Date de naissance :";
            // 
            // dtpDateNaissance
            // 
            dtpDateNaissance.Format = DateTimePickerFormat.Short;
            dtpDateNaissance.Location = new Point(166, 155);
            dtpDateNaissance.Name = "dtpDateNaissance";
            dtpDateNaissance.Size = new Size(300, 31);
            dtpDateNaissance.TabIndex = 6;
            dtpDateNaissance.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(104, 197);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(150, 31);
            txtTelephone.TabIndex = 8;
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(-3, 200);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(101, 25);
            lblTelephone.TabIndex = 7;
            lblTelephone.Text = "Téléphone :";
            // 
            // txtCourriel
            // 
            txtCourriel.Location = new Point(104, 234);
            txtCourriel.Name = "txtCourriel";
            txtCourriel.Size = new Size(150, 31);
            txtCourriel.TabIndex = 10;
            // 
            // lblCourriel
            // 
            lblCourriel.AutoSize = true;
            lblCourriel.Location = new Point(-3, 237);
            lblCourriel.Name = "lblCourriel";
            lblCourriel.Size = new Size(82, 25);
            lblCourriel.TabIndex = 9;
            lblCourriel.Text = "Courriel :";
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(209, 305);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(112, 34);
            btnEnregistrer.TabIndex = 11;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(340, 305);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(112, 34);
            btnAnnuler.TabIndex = 12;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FrmAjouterPatient
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 394);
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(txtCourriel);
            Controls.Add(lblCourriel);
            Controls.Add(txtTelephone);
            Controls.Add(lblTelephone);
            Controls.Add(dtpDateNaissance);
            Controls.Add(lblDateNaissance);
            Controls.Add(txtPrenom);
            Controls.Add(lblPrenom);
            Controls.Add(txtNom);
            Controls.Add(lblNom);
            Controls.Add(lblTitre);
            Name = "FrmAjouterPatient";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ajouter un patient";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblNom;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private Label lblPrenom;
        private Label lblDateNaissance;
        private DateTimePicker dtpDateNaissance;
        private TextBox txtTelephone;
        private Label lblTelephone;
        private TextBox txtCourriel;
        private Label lblCourriel;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}