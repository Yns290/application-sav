namespace SAV.WinForms.Formulaires
{
    partial class FormMesTickets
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
            lblInfo = new Label();
            grilleTickets = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colCommande = new DataGridViewTextBoxColumn();
            colProduit = new DataGridViewTextBoxColumn();
            colQuantite = new DataGridViewTextBoxColumn();
            colSolution = new DataGridViewTextBoxColumn();
            colAgent = new DataGridViewTextBoxColumn();
            colStatut = new DataGridViewTextBoxColumn();
            btnDetail = new Button();
            btnRetour = new Button();
            ((System.ComponentModel.ISupportInitialize)grilleTickets).BeginInit();
            SuspendLayout();
            //
            // lblTitre
            //
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(20, 18);
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "Mes tickets SAV";
            //
            // lblInfo
            //
            lblInfo.AutoSize = true;
            lblInfo.ForeColor = Color.DimGray;
            lblInfo.Location = new Point(22, 55);
            lblInfo.Name = "lblInfo";
            lblInfo.Text = "Sélectionnez un ticket puis cliquez sur « Voir le détail » pour suivre son traitement.";
            //
            // grilleTickets
            //
            grilleTickets.AllowUserToAddRows = false;
            grilleTickets.AllowUserToDeleteRows = false;
            grilleTickets.AllowUserToResizeRows = false;
            grilleTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleTickets.BackgroundColor = Color.White;
            grilleTickets.Columns.AddRange(new DataGridViewColumn[] { colId, colDate, colCommande, colProduit, colQuantite, colSolution, colAgent, colStatut });
            grilleTickets.Location = new Point(20, 85);
            grilleTickets.MultiSelect = false;
            grilleTickets.Name = "grilleTickets";
            grilleTickets.ReadOnly = true;
            grilleTickets.RowHeadersVisible = false;
            grilleTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilleTickets.Size = new Size(1000, 300);
            grilleTickets.TabIndex = 0;
            grilleTickets.CellDoubleClick += grilleTickets_CellDoubleClick;
            //
            // colId
            //
            colId.FillWeight = 40F;
            colId.HeaderText = "N°";
            colId.Name = "colId";
            //
            // colDate
            //
            colDate.FillWeight = 70F;
            colDate.HeaderText = "Créé le";
            colDate.Name = "colDate";
            //
            // colCommande
            //
            colCommande.FillWeight = 90F;
            colCommande.HeaderText = "Commande";
            colCommande.Name = "colCommande";
            //
            // colProduit
            //
            colProduit.FillWeight = 130F;
            colProduit.HeaderText = "Article";
            colProduit.Name = "colProduit";
            //
            // colQuantite
            //
            colQuantite.FillWeight = 40F;
            colQuantite.HeaderText = "Qté";
            colQuantite.Name = "colQuantite";
            //
            // colSolution
            //
            colSolution.FillWeight = 90F;
            colSolution.HeaderText = "Solution souhaitée";
            colSolution.Name = "colSolution";
            //
            // colAgent
            //
            colAgent.FillWeight = 150F;
            colAgent.HeaderText = "Pris en charge par";
            colAgent.Name = "colAgent";
            //
            // colStatut
            //
            colStatut.FillWeight = 70F;
            colStatut.HeaderText = "Statut";
            colStatut.Name = "colStatut";
            //
            // btnDetail
            //
            btnDetail.Location = new Point(20, 400);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(180, 40);
            btnDetail.TabIndex = 1;
            btnDetail.Text = "Voir le détail";
            btnDetail.UseVisualStyleBackColor = true;
            btnDetail.Click += btnDetail_Click;
            //
            // btnRetour
            //
            btnRetour.Location = new Point(870, 400);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(150, 40);
            btnRetour.TabIndex = 2;
            btnRetour.Text = "Retour";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            //
            // FormMesTickets
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnRetour;
            ClientSize = new Size(1040, 460);
            Controls.Add(lblTitre);
            Controls.Add(lblInfo);
            Controls.Add(grilleTickets);
            Controls.Add(btnDetail);
            Controls.Add(btnRetour);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMesTickets";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Application SAV - Mes tickets";
            Load += FormMesTickets_Load;
            ((System.ComponentModel.ISupportInitialize)grilleTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblInfo;
        private DataGridView grilleTickets;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colCommande;
        private DataGridViewTextBoxColumn colProduit;
        private DataGridViewTextBoxColumn colQuantite;
        private DataGridViewTextBoxColumn colSolution;
        private DataGridViewTextBoxColumn colAgent;
        private DataGridViewTextBoxColumn colStatut;
        private Button btnDetail;
        private Button btnRetour;
    }
}
