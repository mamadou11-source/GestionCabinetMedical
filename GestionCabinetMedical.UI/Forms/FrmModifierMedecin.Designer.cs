namespace GestionCabinetMedical.UI.Forms
{
    partial class FrmModifierMedecin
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
            lblNom = new Label();
            lblPrenom = new Label();
            lblSpecialite = new Label();
            txtNom = new TextBox();
            txtSpecialite = new TextBox();
            txtPrenom = new TextBox();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(46, 9);
            label1.Name = "label1";
            label1.Size = new Size(384, 45);
            label1.TabIndex = 0;
            label1.Text = "MODIFIER UN MÉDECIN";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(20, 70);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(52, 25);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(20, 115);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(74, 25);
            lblPrenom.TabIndex = 2;
            lblPrenom.Text = "Prénom";
            // 
            // lblSpecialite
            // 
            lblSpecialite.AutoSize = true;
            lblSpecialite.Location = new Point(20, 160);
            lblSpecialite.Name = "lblSpecialite";
            lblSpecialite.Size = new Size(86, 25);
            lblSpecialite.TabIndex = 3;
            lblSpecialite.Text = "Spécialité";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(95, 64);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(150, 31);
            txtNom.TabIndex = 4;
            // 
            // txtSpecialite
            // 
            txtSpecialite.Location = new Point(112, 154);
            txtSpecialite.Name = "txtSpecialite";
            txtSpecialite.Size = new Size(150, 31);
            txtSpecialite.TabIndex = 5;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(111, 109);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(150, 31);
            txtPrenom.TabIndex = 6;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(207, 261);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(112, 34);
            btnEnregistrer.TabIndex = 7;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(337, 261);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(112, 34);
            btnAnnuler.TabIndex = 8;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FrmModifierMedecin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(478, 344);
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(txtPrenom);
            Controls.Add(txtSpecialite);
            Controls.Add(txtNom);
            Controls.Add(lblSpecialite);
            Controls.Add(lblPrenom);
            Controls.Add(lblNom);
            Controls.Add(label1);
            Name = "FrmModifierMedecin";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Modifier un médecin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblNom;
        private Label lblPrenom;
        private Label lblSpecialite;
        private TextBox txtNom;
        private TextBox txtSpecialite;
        private TextBox txtPrenom;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}