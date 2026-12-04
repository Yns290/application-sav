namespace SAV.WinForms.Formulaires
{
    partial class FormDetailTicket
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

        private void InitializeComponent()
        {
            lblTitre = new Label();
            lblStatut = new Label();
            grpDemande = new GroupBox();
            lblEtiquetteClient = new Label();
            lblClient = new Label();
            lblEtiquetteCommande = new Label();
            lblCommande = new Label();
            lblEtiquetteArticle = new Label();
            lblArticle = new Label();
            lblEtiquetteQuantite = new Label();
            lblQuantite = new Label();
            lblEtiquetteMotif = new Label();
            lblMotif = new Label();
            lblEtiquetteEtat = new Label();
            lblEtat = new Label();
            lblEtiquetteSolution = new Label();
            lblSolution = new Label();
            lblEtiquetteDateCreation = new Label();
            lblDateCreation = new Label();
            lblEtiquetteDateModification = new Label();
            lblDateModification = new Label();
            lblDescription = new Label();
            txtDescription = new TextBox();
            grpTraitement = new GroupBox();
            lblAide = new Label();
            btnAccepter = new Button();
            btnRefuser = new Button();
            lblAutreStatut = new Label();
            cboStatut = new ComboBox();
            btnAppliquer = new Button();
            btnFermer = new Button();
            grpDemande.SuspendLayout();
            grpTraitement.SuspendLayout();
            SuspendLayout();
            //
            // lblTitre
            //
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(20, 18);
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "Ticket n°";
            //
            // lblStatut
            //
            lblStatut.AutoSize = true;
            lblStatut.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatut.Location = new Point(22, 55);
            lblStatut.Name = "lblStatut";
            lblStatut.Text = "Statut :";
            //
            // grpDemande
            //
            grpDemande.Controls.Add(lblEtiquetteClient);
            grpDemande.Controls.Add(lblClient);
            grpDemande.Controls.Add(lblEtiquetteCommande);
            grpDemande.Controls.Add(lblCommande);
            grpDemande.Controls.Add(lblEtiquetteArticle);
            grpDemande.Controls.Add(lblArticle);
            grpDemande.Controls.Add(lblEtiquetteQuantite);
            grpDemande.Controls.Add(lblQuantite);
            grpDemande.Controls.Add(lblEtiquetteMotif);
            grpDemande.Controls.Add(lblMotif);
            grpDemande.Controls.Add(lblEtiquetteEtat);
            grpDemande.Controls.Add(lblEtat);
            grpDemande.Controls.Add(lblEtiquetteSolution);
            grpDemande.Controls.Add(lblSolution);
            grpDemande.Controls.Add(lblEtiquetteDateCreation);
            grpDemande.Controls.Add(lblDateCreation);
            grpDemande.Controls.Add(lblEtiquetteDateModification);
            grpDemande.Controls.Add(lblDateModification);
            grpDemande.Location = new Point(20, 88);
            grpDemande.Name = "grpDemande";
            grpDemande.Size = new Size(600, 250);
            grpDemande.Text = "Demande";
            //
            // lblEtiquetteClient
            //
            lblEtiquetteClient.AutoSize = true;
            lblEtiquetteClient.ForeColor = Color.DimGray;
            lblEtiquetteClient.Location = new Point(15, 28);
            lblEtiquetteClient.Name = "lblEtiquetteClient";
            lblEtiquetteClient.Text = "Client";
            //
            // lblClient
            //
            lblClient.AutoSize = true;
            lblClient.Location = new Point(180, 28);
            lblClient.Name = "lblClient";
            lblClient.Text = "-";
            //
            // lblEtiquetteCommande
            //
            lblEtiquetteCommande.AutoSize = true;
            lblEtiquetteCommande.ForeColor = Color.DimGray;
            lblEtiquetteCommande.Location = new Point(15, 52);
            lblEtiquetteCommande.Name = "lblEtiquetteCommande";
            lblEtiquetteCommande.Text = "Commande";
            //
            // lblCommande
            //
            lblCommande.AutoSize = true;
            lblCommande.Location = new Point(180, 52);
            lblCommande.Name = "lblCommande";
            lblCommande.Text = "-";
            //
            // lblEtiquetteArticle
            //
            lblEtiquetteArticle.AutoSize = true;
            lblEtiquetteArticle.ForeColor = Color.DimGray;
            lblEtiquetteArticle.Location = new Point(15, 76);
            lblEtiquetteArticle.Name = "lblEtiquetteArticle";
            lblEtiquetteArticle.Text = "Article";
            //
            // lblArticle
            //
            lblArticle.AutoSize = true;
            lblArticle.Location = new Point(180, 76);
            lblArticle.Name = "lblArticle";
            lblArticle.Text = "-";
            //
            // lblEtiquetteQuantite
            //
            lblEtiquetteQuantite.AutoSize = true;
            lblEtiquetteQuantite.ForeColor = Color.DimGray;
            lblEtiquetteQuantite.Location = new Point(15, 100);
            lblEtiquetteQuantite.Name = "lblEtiquetteQuantite";
            lblEtiquetteQuantite.Text = "Quantité concernée";
            //
            // lblQuantite
            //
            lblQuantite.AutoSize = true;
            lblQuantite.Location = new Point(180, 100);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Text = "-";
            //
            // lblEtiquetteMotif
            //
            lblEtiquetteMotif.AutoSize = true;
            lblEtiquetteMotif.ForeColor = Color.DimGray;
            lblEtiquetteMotif.Location = new Point(15, 124);
            lblEtiquetteMotif.Name = "lblEtiquetteMotif";
            lblEtiquetteMotif.Text = "Motif";
            //
            // lblMotif
            //
            lblMotif.AutoSize = true;
            lblMotif.Location = new Point(180, 124);
            lblMotif.Name = "lblMotif";
            lblMotif.Text = "-";
            //
            // lblEtiquetteEtat
            //
            lblEtiquetteEtat.AutoSize = true;
            lblEtiquetteEtat.ForeColor = Color.DimGray;
            lblEtiquetteEtat.Location = new Point(15, 148);
            lblEtiquetteEtat.Name = "lblEtiquetteEtat";
            lblEtiquetteEtat.Text = "État de l'article";
            //
            // lblEtat
            //
            lblEtat.AutoSize = true;
            lblEtat.Location = new Point(180, 148);
            lblEtat.Name = "lblEtat";
            lblEtat.Text = "-";
            //
            // lblEtiquetteSolution
            //
            lblEtiquetteSolution.AutoSize = true;
            lblEtiquetteSolution.ForeColor = Color.DimGray;
            lblEtiquetteSolution.Location = new Point(15, 172);
            lblEtiquetteSolution.Name = "lblEtiquetteSolution";
            lblEtiquetteSolution.Text = "Solution souhaitée";
            //
            // lblSolution
            //
            lblSolution.AutoSize = true;
            lblSolution.Location = new Point(180, 172);
            lblSolution.Name = "lblSolution";
            lblSolution.Text = "-";
            //
            // lblEtiquetteDateCreation
            //
            lblEtiquetteDateCreation.AutoSize = true;
            lblEtiquetteDateCreation.ForeColor = Color.DimGray;
            lblEtiquetteDateCreation.Location = new Point(15, 196);
            lblEtiquetteDateCreation.Name = "lblEtiquetteDateCreation";
            lblEtiquetteDateCreation.Text = "Créé le";
            //
            // lblDateCreation
            //
            lblDateCreation.AutoSize = true;
            lblDateCreation.Location = new Point(180, 196);
            lblDateCreation.Name = "lblDateCreation";
            lblDateCreation.Text = "-";
            //
            // lblEtiquetteDateModification
            //
            lblEtiquetteDateModification.AutoSize = true;
            lblEtiquetteDateModification.ForeColor = Color.DimGray;
            lblEtiquetteDateModification.Location = new Point(15, 220);
            lblEtiquetteDateModification.Name = "lblEtiquetteDateModification";
            lblEtiquetteDateModification.Text = "Dernière modification";
            //
            // lblDateModification
            //
            lblDateModification.AutoSize = true;
            lblDateModification.Location = new Point(180, 220);
            lblDateModification.Name = "lblDateModification";
            lblDateModification.Text = "-";
            //
            // lblDescription
            //
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.DimGray;
            lblDescription.Location = new Point(22, 348);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description du problème (rédigée par le client)";
            //
            // txtDescription
            //
            txtDescription.BackColor = Color.White;
            txtDescription.Location = new Point(20, 370);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(600, 90);
            txtDescription.TabStop = false;
            //
            // grpTraitement
            //
            grpTraitement.Controls.Add(lblAide);
            grpTraitement.Controls.Add(btnAccepter);
            grpTraitement.Controls.Add(btnRefuser);
            grpTraitement.Controls.Add(lblAutreStatut);
            grpTraitement.Controls.Add(cboStatut);
            grpTraitement.Controls.Add(btnAppliquer);
            grpTraitement.Location = new Point(20, 472);
            grpTraitement.Name = "grpTraitement";
            grpTraitement.Size = new Size(600, 100);
            grpTraitement.Text = "Traitement SAV";
            //
            // lblAide
            //
            lblAide.AutoSize = true;
            lblAide.ForeColor = Color.DimGray;
            lblAide.Location = new Point(15, 24);
            lblAide.Name = "lblAide";
            lblAide.Text = "";
            //
            // btnAccepter
            //
            btnAccepter.Location = new Point(15, 50);
            btnAccepter.Name = "btnAccepter";
            btnAccepter.Size = new Size(110, 34);
            btnAccepter.TabIndex = 0;
            btnAccepter.Text = "Accepter";
            btnAccepter.UseVisualStyleBackColor = true;
            btnAccepter.Click += btnAccepter_Click;
            //
            // btnRefuser
            //
            btnRefuser.Location = new Point(135, 50);
            btnRefuser.Name = "btnRefuser";
            btnRefuser.Size = new Size(110, 34);
            btnRefuser.TabIndex = 1;
            btnRefuser.Text = "Refuser";
            btnRefuser.UseVisualStyleBackColor = true;
            btnRefuser.Click += btnRefuser_Click;
            //
            // lblAutreStatut
            //
            lblAutreStatut.AutoSize = true;
            lblAutreStatut.Location = new Point(270, 59);
            lblAutreStatut.Name = "lblAutreStatut";
            lblAutreStatut.Text = "Passer à :";
            //
            // cboStatut
            //
            cboStatut.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatut.Location = new Point(340, 56);
            cboStatut.Name = "cboStatut";
            cboStatut.Size = new Size(140, 23);
            cboStatut.TabIndex = 2;
            //
            // btnAppliquer
            //
            btnAppliquer.Location = new Point(490, 50);
            btnAppliquer.Name = "btnAppliquer";
            btnAppliquer.Size = new Size(95, 34);
            btnAppliquer.TabIndex = 3;
            btnAppliquer.Text = "Appliquer";
            btnAppliquer.UseVisualStyleBackColor = true;
            btnAppliquer.Click += btnAppliquer_Click;
            //
            // btnFermer
            //
            btnFermer.Location = new Point(470, 585);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(150, 36);
            btnFermer.TabIndex = 4;
            btnFermer.Text = "Fermer";
            btnFermer.UseVisualStyleBackColor = true;
            btnFermer.Click += btnFermer_Click;
            //
            // FormDetailTicket
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnFermer;
            ClientSize = new Size(640, 636);
            Controls.Add(lblTitre);
            Controls.Add(lblStatut);
            Controls.Add(grpDemande);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(grpTraitement);
            Controls.Add(btnFermer);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDetailTicket";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Application SAV - Ticket";
            Load += FormDetailTicket_Load;
            grpDemande.ResumeLayout(false);
            grpDemande.PerformLayout();
            grpTraitement.ResumeLayout(false);
            grpTraitement.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblStatut;
        private GroupBox grpDemande;
        private Label lblEtiquetteClient;
        private Label lblClient;
        private Label lblEtiquetteCommande;
        private Label lblCommande;
        private Label lblEtiquetteArticle;
        private Label lblArticle;
        private Label lblEtiquetteQuantite;
        private Label lblQuantite;
        private Label lblEtiquetteMotif;
        private Label lblMotif;
        private Label lblEtiquetteEtat;
        private Label lblEtat;
        private Label lblEtiquetteSolution;
        private Label lblSolution;
        private Label lblEtiquetteDateCreation;
        private Label lblDateCreation;
        private Label lblEtiquetteDateModification;
        private Label lblDateModification;
        private Label lblDescription;
        private TextBox txtDescription;
        private GroupBox grpTraitement;
        private Label lblAide;
        private Button btnAccepter;
        private Button btnRefuser;
        private Label lblAutreStatut;
        private ComboBox cboStatut;
        private Button btnAppliquer;
        private Button btnFermer;
    }
}
