namespace SAV.WinForms.Formulaires
{
    partial class FormCreerTicket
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
            lblArticle = new Label();
            lblQuantiteAchetee = new Label();
            lblQuantite = new Label();
            numQuantite = new NumericUpDown();
            lblMotif = new Label();
            cboMotif = new ComboBox();
            lblEtat = new Label();
            cboEtat = new ComboBox();
            lblSolution = new Label();
            cboSolution = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblObligatoire = new Label();
            btnValider = new Button();
            btnAnnuler = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantite).BeginInit();
            SuspendLayout();
            //
            // lblTitre
            //
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(20, 18);
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "Nouveau ticket SAV";
            //
            // lblArticle
            //
            lblArticle.AutoSize = true;
            lblArticle.Location = new Point(22, 58);
            lblArticle.Name = "lblArticle";
            lblArticle.Text = "Article :";
            //
            // lblQuantiteAchetee
            //
            lblQuantiteAchetee.AutoSize = true;
            lblQuantiteAchetee.ForeColor = Color.DimGray;
            lblQuantiteAchetee.Location = new Point(22, 82);
            lblQuantiteAchetee.Name = "lblQuantiteAchetee";
            lblQuantiteAchetee.Text = "Quantité achetée :";
            //
            // lblQuantite
            //
            lblQuantite.AutoSize = true;
            lblQuantite.Location = new Point(22, 125);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Text = "Quantité concernée *";
            //
            // numQuantite
            //
            numQuantite.Location = new Point(200, 122);
            numQuantite.Name = "numQuantite";
            numQuantite.Size = new Size(80, 23);
            numQuantite.TabIndex = 0;
            //
            // lblMotif
            //
            lblMotif.AutoSize = true;
            lblMotif.Location = new Point(22, 165);
            lblMotif.Name = "lblMotif";
            lblMotif.Text = "Motif *";
            //
            // cboMotif
            //
            cboMotif.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMotif.Location = new Point(200, 162);
            cboMotif.Name = "cboMotif";
            cboMotif.Size = new Size(260, 23);
            cboMotif.TabIndex = 1;
            //
            // lblEtat
            //
            lblEtat.AutoSize = true;
            lblEtat.Location = new Point(22, 205);
            lblEtat.Name = "lblEtat";
            lblEtat.Text = "État de l'article *";
            //
            // cboEtat
            //
            cboEtat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEtat.Location = new Point(200, 202);
            cboEtat.Name = "cboEtat";
            cboEtat.Size = new Size(260, 23);
            cboEtat.TabIndex = 2;
            //
            // lblSolution
            //
            lblSolution.AutoSize = true;
            lblSolution.Location = new Point(22, 245);
            lblSolution.Name = "lblSolution";
            lblSolution.Text = "Solution souhaitée *";
            //
            // cboSolution
            //
            cboSolution.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSolution.Location = new Point(200, 242);
            cboSolution.Name = "cboSolution";
            cboSolution.Size = new Size(260, 23);
            cboSolution.TabIndex = 3;
            //
            // lblDescription
            //
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(22, 285);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description du problème *";
            //
            // txtDescription
            //
            txtDescription.Location = new Point(20, 307);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(560, 120);
            txtDescription.TabIndex = 4;
            //
            // lblObligatoire
            //
            lblObligatoire.AutoSize = true;
            lblObligatoire.ForeColor = Color.DimGray;
            lblObligatoire.Location = new Point(22, 435);
            lblObligatoire.Name = "lblObligatoire";
            lblObligatoire.Text = "* champ obligatoire";
            //
            // btnValider
            //
            btnValider.Location = new Point(280, 465);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(150, 40);
            btnValider.TabIndex = 5;
            btnValider.Text = "Créer le ticket";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            //
            // btnAnnuler
            //
            btnAnnuler.DialogResult = DialogResult.Cancel;
            btnAnnuler.Location = new Point(440, 465);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(140, 40);
            btnAnnuler.TabIndex = 6;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            //
            // FormCreerTicket
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnAnnuler;
            ClientSize = new Size(600, 525);
            Controls.Add(lblTitre);
            Controls.Add(lblArticle);
            Controls.Add(lblQuantiteAchetee);
            Controls.Add(lblQuantite);
            Controls.Add(numQuantite);
            Controls.Add(lblMotif);
            Controls.Add(cboMotif);
            Controls.Add(lblEtat);
            Controls.Add(cboEtat);
            Controls.Add(lblSolution);
            Controls.Add(cboSolution);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblObligatoire);
            Controls.Add(btnValider);
            Controls.Add(btnAnnuler);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCreerTicket";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Application SAV - Créer un ticket";
            Load += FormCreerTicket_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantite).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblArticle;
        private Label lblQuantiteAchetee;
        private Label lblQuantite;
        private NumericUpDown numQuantite;
        private Label lblMotif;
        private ComboBox cboMotif;
        private Label lblEtat;
        private ComboBox cboEtat;
        private Label lblSolution;
        private ComboBox cboSolution;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblObligatoire;
        private Button btnValider;
        private Button btnAnnuler;
    }
}
