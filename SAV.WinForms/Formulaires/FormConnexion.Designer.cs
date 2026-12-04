namespace SAV.WinForms.Formulaires
{
    partial class FormConnexion
    {
        /// <summary>Variable nécessaire au concepteur.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Nettoyage des ressources utilisées.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur : ce code décrit
        /// la fenêtre (position et texte de chaque élément). Visual Studio peut l'afficher
        /// en mode "dessin".
        /// </summary>
        private void InitializeComponent()
        {
            lblTitre = new Label();
            lblSousTitre = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblMotDePasse = new Label();
            txtMotDePasse = new TextBox();
            lblErreur = new Label();
            btnConnexion = new Button();
            SuspendLayout();
            //
            // lblTitre
            //
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitre.Location = new Point(30, 25);
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "Service Après-Vente";
            //
            // lblSousTitre
            //
            lblSousTitre.AutoSize = true;
            lblSousTitre.ForeColor = Color.DimGray;
            lblSousTitre.Location = new Point(32, 62);
            lblSousTitre.Name = "lblSousTitre";
            lblSousTitre.Text = "Connectez-vous pour continuer.";
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 100);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Adresse e-mail";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(30, 120);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(320, 23);
            txtEmail.TabIndex = 0;
            //
            // lblMotDePasse
            //
            lblMotDePasse.AutoSize = true;
            lblMotDePasse.Location = new Point(30, 157);
            lblMotDePasse.Name = "lblMotDePasse";
            lblMotDePasse.Text = "Mot de passe";
            //
            // txtMotDePasse
            //
            txtMotDePasse.Location = new Point(30, 177);
            txtMotDePasse.Name = "txtMotDePasse";
            txtMotDePasse.Size = new Size(320, 23);
            txtMotDePasse.TabIndex = 1;
            txtMotDePasse.UseSystemPasswordChar = true;
            //
            // lblErreur
            //
            lblErreur.AutoSize = true;
            lblErreur.ForeColor = Color.Firebrick;
            lblErreur.Location = new Point(30, 210);
            lblErreur.Name = "lblErreur";
            lblErreur.Text = "";
            //
            // btnConnexion
            //
            btnConnexion.Location = new Point(30, 238);
            btnConnexion.Name = "btnConnexion";
            btnConnexion.Size = new Size(320, 36);
            btnConnexion.TabIndex = 2;
            btnConnexion.Text = "Se connecter";
            btnConnexion.UseVisualStyleBackColor = true;
            btnConnexion.Click += btnConnexion_Click;
            //
            // FormConnexion
            //
            AcceptButton = btnConnexion;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 300);
            Controls.Add(lblTitre);
            Controls.Add(lblSousTitre);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblMotDePasse);
            Controls.Add(txtMotDePasse);
            Controls.Add(lblErreur);
            Controls.Add(btnConnexion);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormConnexion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Application SAV - Connexion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblSousTitre;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblMotDePasse;
        private TextBox txtMotDePasse;
        private Label lblErreur;
        private Button btnConnexion;
    }
}
