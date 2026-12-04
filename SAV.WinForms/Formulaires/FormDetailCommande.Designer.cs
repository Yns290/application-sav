namespace SAV.WinForms.Formulaires
{
    partial class FormDetailCommande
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
            lblInfos = new Label();
            lblConsigne = new Label();
            grilleLignes = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colReference = new DataGridViewTextBoxColumn();
            colProduit = new DataGridViewTextBoxColumn();
            colQuantite = new DataGridViewTextBoxColumn();
            colPrixUnitaire = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            lblTotal = new Label();
            btnCreerTicket = new Button();
            btnRetour = new Button();
            ((System.ComponentModel.ISupportInitialize)grilleLignes).BeginInit();
            SuspendLayout();
            //
            // lblTitre
            //
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(20, 18);
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "Commande";
            //
            // lblInfos
            //
            lblInfos.AutoSize = true;
            lblInfos.Location = new Point(22, 55);
            lblInfos.Name = "lblInfos";
            lblInfos.Text = "Passée le";
            //
            // lblConsigne
            //
            lblConsigne.AutoSize = true;
            lblConsigne.ForeColor = Color.DimGray;
            lblConsigne.Location = new Point(22, 82);
            lblConsigne.Name = "lblConsigne";
            lblConsigne.Text = "Un problème avec un article ? Sélectionnez-le puis cliquez sur « Signaler un problème ».";
            //
            // grilleLignes
            //
            grilleLignes.AllowUserToAddRows = false;
            grilleLignes.AllowUserToDeleteRows = false;
            grilleLignes.AllowUserToResizeRows = false;
            grilleLignes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleLignes.BackgroundColor = Color.White;
            grilleLignes.Columns.AddRange(new DataGridViewColumn[] { colId, colReference, colProduit, colQuantite, colPrixUnitaire, colTotal });
            grilleLignes.Location = new Point(20, 110);
            grilleLignes.MultiSelect = false;
            grilleLignes.Name = "grilleLignes";
            grilleLignes.ReadOnly = true;
            grilleLignes.RowHeadersVisible = false;
            grilleLignes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilleLignes.Size = new Size(720, 260);
            grilleLignes.TabIndex = 0;
            //
            // colId
            //
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.Visible = false;
            //
            // colReference
            //
            colReference.FillWeight = 70F;
            colReference.HeaderText = "Référence";
            colReference.Name = "colReference";
            //
            // colProduit
            //
            colProduit.FillWeight = 160F;
            colProduit.HeaderText = "Article";
            colProduit.Name = "colProduit";
            //
            // colQuantite
            //
            colQuantite.FillWeight = 60F;
            colQuantite.HeaderText = "Quantité";
            colQuantite.Name = "colQuantite";
            //
            // colPrixUnitaire
            //
            colPrixUnitaire.FillWeight = 80F;
            colPrixUnitaire.HeaderText = "Prix unitaire";
            colPrixUnitaire.Name = "colPrixUnitaire";
            //
            // colTotal
            //
            colTotal.FillWeight = 80F;
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            //
            // lblTotal
            //
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(440, 378);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(300, 20);
            lblTotal.Text = "Total de la commande :";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnCreerTicket
            //
            btnCreerTicket.Location = new Point(20, 415);
            btnCreerTicket.Name = "btnCreerTicket";
            btnCreerTicket.Size = new Size(320, 40);
            btnCreerTicket.TabIndex = 1;
            btnCreerTicket.Text = "Signaler un problème (créer un ticket SAV)";
            btnCreerTicket.UseVisualStyleBackColor = true;
            btnCreerTicket.Click += btnCreerTicket_Click;
            //
            // btnRetour
            //
            btnRetour.Location = new Point(590, 415);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(150, 40);
            btnRetour.TabIndex = 2;
            btnRetour.Text = "Retour";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            //
            // FormDetailCommande
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnRetour;
            ClientSize = new Size(760, 475);
            Controls.Add(lblTitre);
            Controls.Add(lblInfos);
            Controls.Add(lblConsigne);
            Controls.Add(grilleLignes);
            Controls.Add(lblTotal);
            Controls.Add(btnCreerTicket);
            Controls.Add(btnRetour);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDetailCommande";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Application SAV - Détail de la commande";
            Load += FormDetailCommande_Load;
            ((System.ComponentModel.ISupportInitialize)grilleLignes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblInfos;
        private Label lblConsigne;
        private DataGridView grilleLignes;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colReference;
        private DataGridViewTextBoxColumn colProduit;
        private DataGridViewTextBoxColumn colQuantite;
        private DataGridViewTextBoxColumn colPrixUnitaire;
        private DataGridViewTextBoxColumn colTotal;
        private Label lblTotal;
        private Button btnCreerTicket;
        private Button btnRetour;
    }
}
